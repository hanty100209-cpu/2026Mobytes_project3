using _KTH._02_Scripts;
using Firebase.Auth;
using UnityEditor;
using UnityEngine;

namespace _00_Members._Tutorial
{
    // 테스트용 메뉴 (에디터 전용, 빌드에 포함 안 됨)
    public static class TutorialDebugMenu
    {
        // 게스트 로그인을 끊음 → 다음에 "게스트 로그인"을 누르면 새 계정으로 처음부터 시작
        [MenuItem("Tools/Tutorial/새 게스트로 시작 (게스트 로그아웃)")]
        private static void NewGuest()
        {
            if (!Application.isPlaying)
            {
                Debug.LogWarning("[Tutorial] 플레이 중에 사용해 주세요.");
                return;
            }

            TutorialProgress.EditorSkip = false;
            SaveManager.Instance.ResetData();   // 메모리의 데이터만 비움 (서버 데이터는 안 지움)
            FirebaseAuth.DefaultInstance.SignOut();
            // 플레이를 여기서 바로 끄면 Firebase 정리가 끝나기 전에 꺼져서 에디터가 멈출 수 있으므로 직접 끄게 함
            Debug.Log("[Tutorial] 게스트 로그아웃 완료. 플레이를 직접 끈 뒤 다시 플레이해서 게스트 로그인을 누르세요.");
        }

        private const string SkipMenu = "Tools/Tutorial/튜토리얼 건너뛰기 (에디터 전용)";

        // 체크하면 에디터에서만 튜토리얼 전체를 건너뜀. 세이브 데이터는 바뀌지 않음.
        [MenuItem(SkipMenu)]
        private static void ToggleSkip()
        {
            bool skip = !TutorialProgress.EditorSkip;
            TutorialProgress.EditorSkip = skip;
            Debug.Log(skip ? "[Tutorial] 튜토리얼 건너뛰기 켜짐" : "[Tutorial] 튜토리얼 건너뛰기 꺼짐");
        }

        [MenuItem(SkipMenu, true)]
        private static bool ToggleSkipValidate()
        {
            Menu.SetChecked(SkipMenu, TutorialProgress.EditorSkip);
            return true;
        }
    }
}
