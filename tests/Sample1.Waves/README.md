# Sample 1 웨이브 회귀 테스트

실행:

```powershell
dotnet run --project tests/Sample1.Waves/Sample1.Waves.csproj
```

실제 WaveManager.cs를 링크해서 소환 완료/생존 적, 보상, 도착 피해, 중복 통지, 패배 우선순위, 중단과 재시작을 검사한다. Unity, 스포너, 적, 재화/체력 컴포넌트는 대역이다. 따라서 이 테스트는 Unity 생명주기, 코루틴 실행, 물리, 풀링, Inspector 연결, UI 렌더링을 검증하지 않는다.

Unity에서 추가 확인할 순서:
1. Sample 1/01.Scenes/GameScene을 열고 실행한다. 최초 체력/골드/남은 적 수/웨이브가 표시되는지 확인한다.
2. BtnStartWave를 누른다. 진행 중 버튼 비활성화, 웨이브 시작 시 전체 그룹 수 합계 표시, 그룹별 소환 시 남은 수 유지를 확인한다.
3. 적 처치 시 골드가 한 번 증가하고 남은 적 수가 감소하는지 확인한다. 도착 시 골드 없이 기지 체력과 남은 적 수가 줄어야 한다.
4. 소환 중 잠깐 활성 적 수가 0이 되어도 다음 웨이브로 넘어가지 않아야 한다. 소환 완료 후 마지막 적이 제거되면 다음 웨이브 버튼이 다시 활성화되어야 한다.
5. 마지막 웨이브 종료는 승리 로그, 기지 체력 0은 게임 오버 로그가 한 번 발생해야 한다. 종료 시 남은 적은 보상 없이 반환된다.
6. 패널을 껐다 켠다. 현재 수치가 다시 표시되고 이벤트 중복/종료 시 NullReferenceException이 없어야 한다.

연결: 기존 GameManager의 wave/spawner/resource/health 필드를 그대로 사용한다. Canvas.prefab의 기존 TMP/goldType 참조를 보존하고 WaveUI.startButton에 기존 BtnStartWave를 연결했다. Pool 폴더 파일은 변경하지 않았다.

남은 적 표시 규칙: 웨이브 시작 시 모든 SpawnGroup.count 합계를 설정하고 소환 시에는 유지한다. 사망/도착한 등록 적마다 한 번 감소한다. 실패/게임 종료 시 중단 상태에서 0으로 정리하며 승리로 처리하지 않는다. 회귀 시나리오 12개를 실행한다.

