using System;
using _KTH.Sample_1._02.Scripts;
using _KTH.Sample_1._02.Scripts.Data;
using _KTH.Sample_1._02.Scripts.Game;
using _KTH.Sample_1._02.Scripts.Game.Combat;
using _KTH.Sample_1._02.Scripts.Game.Combat.Enemies;

static class Program
{
    static void Check(bool condition, string message) { if (!condition) throw new Exception(message); }
    static (WaveManager wave, EnemySpawner spawn, ResourceManager money, PlayerHealthSystem hp) Create(int count = 2)
    {
        var spawn = new EnemySpawner();
        var money = new ResourceManager();
        var hp = new PlayerHealthSystem();
        var wave = new WaveManager { waves = new WaveData[count] };
        for (int i = 0; i < count; i++) wave.waves[i] = new WaveData { spawnGroups = new[] { new SpawnGroup { count = 1 } } };
        wave.Initialize(spawn, money, hp);
        return (wave, spawn, money, hp);
    }

    static void Main()
    {
        Run("소환 중 적 0은 완료가 아님", () => {
            var x = Create(); x.wave.StartWave();
            var enemy = new Enemy(); x.spawn.Spawn(enemy); enemy.Emit(EnemyExitReason.Died);
            Check(x.wave.CurrentWave == 0 && !x.wave.CanStartWave, "소환 중 조기 완료");
        });
        Run("소환 완료 후 마지막 적 제거 때 다음 웨이브", () => {
            var x = Create(); int completed = 0; x.wave.OnWaveCompleted += () => completed++;
            x.wave.StartWave(); var enemy = new Enemy(); x.spawn.Spawn(enemy); x.spawn.Complete();
            Check(!x.wave.CanStartWave, "생존 적이 있는데 시작 허용");
            enemy.Emit(EnemyExitReason.Died);
            Check(x.wave.CurrentWave == 1 && x.wave.CanStartWave && completed == 1, "완료 상태 오류");
        });
        Run("빈 웨이브 완료와 마지막 승리는 한번", () => {
            var x = Create(1); x.wave.waves[0].spawnGroups = Array.Empty<SpawnGroup>(); int wins = 0; x.wave.OnAllWavesCompleted += () => wins++;
            x.wave.StartWave(); x.spawn.Complete(); x.spawn.Complete(); x.wave.StartWave();
            Check(wins == 1 && !x.wave.CanStartWave && x.spawn.Starts == 1, "중복 승리");
        });
        Run("등록/사망 중복 통지에도 생존 수와 보상은 한번", () => {
            var x = Create(); x.wave.StartWave(); var enemy = new Enemy();
            x.spawn.Spawn(enemy); x.spawn.Spawn(enemy);
            Check(x.wave.AliveCount == 1, "중복 등록");
            enemy.Emit(EnemyExitReason.Died); enemy.Emit(EnemyExitReason.Died);
            Check(x.wave.AliveCount == 0 && x.money.Reward == 7, "중복 보상/제거");
        });
        Run("도착은 기지 피해만 적용", () => {
            var x = Create(); x.wave.StartWave(); var enemy = new Enemy(); x.spawn.Spawn(enemy);
            enemy.Emit(EnemyExitReason.ReachedGoal);
            Check(x.hp.Health == 90 && x.money.Reward == 0 && x.wave.AliveCount == 0, "도착 처리 오류");
        });
        Run("치명적 도착은 마지막 웨이브 승리보다 우선", () => {
            var x = Create(1); int wins = 0; x.hp.Health = 10;
            x.hp.OnDead += x.wave.StopWave;
            x.wave.OnAllWavesCompleted += () => wins++;
            x.wave.StartWave(); var enemy = new Enemy(); x.spawn.Spawn(enemy); x.spawn.Complete();
            enemy.Emit(EnemyExitReason.ReachedGoal);
            Check(wins == 0 && !x.wave.CanStartWave, "패배 뒤 승리");
        });
        Run("중단 시 적 반환, 보상/완료 없음", () => {
            var x = Create(); int done = 0; x.wave.OnWaveCompleted += () => done++;
            x.wave.StartWave(); var enemy = new Enemy(); x.spawn.Spawn(enemy);
            x.wave.StopWave(); x.spawn.Complete(); enemy.Emit(EnemyExitReason.Died);
            Check(enemy.Cancels == 1 && x.wave.AliveCount == 0 && x.money.Reward == 0 && done == 0, "중단 후 상태 변경");
        });
        Run("시작 연타와 다음 웨이브 재시작", () => {
            var x = Create(); x.wave.waves[0].spawnGroups = Array.Empty<SpawnGroup>(); x.wave.StartWave(); x.wave.StartWave();
            Check(x.spawn.Starts == 1, "중복 소환");
            x.spawn.Complete(); x.wave.StartWave();
            Check(x.spawn.Starts == 2 && !x.wave.CanStartWave, "다음 웨이브 시작 실패");
        });
        Run("소환 실패는 완료/승리 대신 중단", () => {
            var x = Create(1); x.wave.waves[0].spawnGroups = Array.Empty<SpawnGroup>(); int wins = 0; x.wave.OnAllWavesCompleted += () => wins++;
            x.wave.StartWave(); var enemy = new Enemy(); x.spawn.Spawn(enemy); x.spawn.Fail(); x.spawn.Complete();
            Check(wins == 0 && enemy.Cancels == 1 && !x.wave.CanStartWave, "실패가 승리로 처리됨");
        });
        Run("Initialize 중복 호출로 이벤트 중복 구독 안 함", () => {
            var x = Create(); int signals = 0; x.wave.OnAliveCountChanged += _ => signals++;
            x.wave.Initialize(x.spawn, x.money, x.hp); x.wave.StartWave(); x.spawn.Spawn(new Enemy());
            Check(signals == 1, "중복 구독");
        });
        Run("전체 그룹 수를 합산하고 소환할 때 증가하지 않음", () => {
            var x = Create();
            x.wave.waves[0].spawnGroups = new[] { new SpawnGroup { count = 2 }, new SpawnGroup { count = 3 } };
            x.wave.StartWave();
            Check(x.wave.RemainingCount == 5, "그룹 합계가 아님");
            var enemy = new Enemy(); x.spawn.Spawn(enemy);
            Check(x.wave.RemainingCount == 5, "소환 시 수가 변경됨");
            enemy.Emit(EnemyExitReason.Died); enemy.Emit(EnemyExitReason.Died);
            Check(x.wave.RemainingCount == 4, "사망당 한번 감소해야 함");
            var second = new Enemy(); x.spawn.Spawn(second); second.Emit(EnemyExitReason.ReachedGoal);
            Check(x.wave.RemainingCount == 3, "도착 시 감소 누락");
        });
        Run("다음 웨이브 시작 시 새 전체 수 설정", () => {
            var x = Create(); x.wave.waves[1].spawnGroups = new[] { new SpawnGroup { count = 4 } };
            x.wave.StartWave(); var enemy = new Enemy(); x.spawn.Spawn(enemy); x.spawn.Complete();
            enemy.Emit(EnemyExitReason.Died);
            Check(x.wave.RemainingCount == 0, "완료 시 0이어야 함");
            x.wave.StartWave(); Check(x.wave.RemainingCount == 4, "다음 웨이브 수 초기화 실패");
        });
        Console.WriteLine("PASS: 12 wave regression scenarios (Unity lifecycle not simulated)");
    }
    static void Run(string name, Action test) { test(); Console.WriteLine("PASS " + name); }
}


