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
                Debug.Log($"[Tutorial] 튜토리얼 전투를 건너뜀 (현재 진행도: {TutorialProgress.Current})");
                return;
            }

            FindAnyObjectByType<LoadManager>().LoadTutorial();
        }
    }
}
