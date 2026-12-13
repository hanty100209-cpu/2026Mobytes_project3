using _KTH._02_Scripts.Loading;
using UnityEngine;

namespace _00_Members._Tutorial
{
    public class TutorialEntry : MonoBehaviour
    {
        [SerializeField] private bool alwaysRunInEditor; 

        private void Start()
        {
            bool needTutorial = TutorialProgress.Current == TutorialStage.Battle;

#if UNITY_EDITOR
            if (alwaysRunInEditor) needTutorial = true;
#endif
            if (!needTutorial)
            {
#if UNITY_EDITOR
                if (TutorialProgress.EditorSkip)
                {
                    Debug.Log("[Tutorial] 에디터의 튜토리얼 건너뛰기 옵션이 켜져 있습니다.");
                    return;
                }
#endif
                Debug.Log($"[Tutorial] 저장된 진행도에 따라 전투를 건너뜀 ({TutorialProgress.Current})");
                return;
            }

            LoadManager.Instance.LoadTutorial();
        }
    }
}
