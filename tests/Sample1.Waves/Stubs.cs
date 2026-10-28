// Unity 생명주기/물리를 실행하지 않는 WaveManager 정책 회귀 테스트용 대역.
using System;
namespace UnityEngine {
    public class MonoBehaviour { }
    public static class Debug { public static void LogError(object value, object context = null) {} }
}
namespace _KTH.Sample_1._02.Scripts {
    public class ResourceTypeSO { }
    public class ResourceManager {
        public int Reward;
        public void AddResource(ResourceTypeSO type, int amount) { Reward += amount; }
    }
    public class PlayerHealthSystem {
        public int Health = 100;
        public event Action OnDead;
        public void TakeDamage(int amount) { Health -= amount; if (Health <= 0) OnDead?.Invoke(); }
    }
}
namespace _KTH.Sample_1._02.Scripts.Data { public class WaveData { public SpawnGroup[] spawnGroups; } public class SpawnGroup { public int count; } }
namespace _KTH.Sample_1._02.Scripts.Game.Combat.Enemies {
    public enum EnemyExitReason { Died, ReachedGoal, Cancelled }
    public class HealthModule { public int CurrentHP = 10; }
    public class Enemy {
        public ResourceTypeSO goldType = new();
        public int gold = 7;
        public HealthModule HealthCompo = new();
        public int Cancels;
        public event Action<Enemy, EnemyExitReason> OnExited;
        public void Emit(EnemyExitReason reason) => OnExited?.Invoke(this, reason);
        public void Cancel() { Cancels++; Emit(EnemyExitReason.Cancelled); }
    }
}
namespace _KTH.Sample_1._02.Scripts.Game.Combat {
    using _KTH.Sample_1._02.Scripts.Data;
    using _KTH.Sample_1._02.Scripts.Game.Combat.Enemies;
    public class EnemySpawner {
        public event Action<Enemy> OnEnemySpawned;
        public event Action OnSpawnCompleted;
        public event Action<string> OnSpawnFailed;
        public int Starts, Stops;
        public bool StartWave(WaveData wave) { Starts++; return true; }
        public void StopSpawning() { Stops++; }
        public void Spawn(Enemy enemy) => OnEnemySpawned?.Invoke(enemy);
        public void Complete() => OnSpawnCompleted?.Invoke();
        public void Fail() => OnSpawnFailed?.Invoke("missing pool");
    }
}

namespace _KTH.Sample_1._02.Scripts.CoreLib { }
namespace _KTH.Sample_1._02.Scripts {
    public class GameManager {
        public static GameManager Instance;
        public bool CanStartWave;
    }
}


