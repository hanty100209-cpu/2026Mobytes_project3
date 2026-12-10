using _KTH._02_Scripts;

namespace _00_Members._Tutorial
{
    public enum TutorialStage
    {
        Battle = 0,
        Gacha = 1,
        UnitSetup = 2,
        Shop = 3,
        Done = 4
    }

    public static class TutorialProgress
    {
        private const string Key = "TutorialStage";
        private const string HighestUnlockedStageKey = "HighestUnlockedStage";

#if UNITY_EDITOR
        // 에디터 테스트용: Tools/Tutorial 메뉴에서 켜면 튜토리얼 전체를 건너뜀 (세이브는 건드리지 않음, 빌드엔 영향 없음)
        public const string EditorSkipKey = "Tutorial_EditorSkip";
        public static bool EditorSkip => UnityEditor.EditorPrefs.GetBool(EditorSkipKey, false);
#endif

        public static TutorialStage Current
        {
            get
            {
#if UNITY_EDITOR
                if (EditorSkip) return TutorialStage.Done;
#endif
                var data = SaveManager.Instance.CurrentData;
                if (!data.Has(Key))
                {
                    return data.Has(HighestUnlockedStageKey) ? TutorialStage.Done : TutorialStage.Battle;
                }

                return (TutorialStage)data.Get(Key, 0);
            }
        }

        public static bool IsCompleted(TutorialStage stage) => Current > stage;


        public static void Complete(TutorialStage stage)
        {
            TutorialStage next = stage + 1;
            if (Current >= next) return;

            SaveManager.Instance.CurrentData.Set(Key, (int)next);
            SaveManager.Instance.Save();
        }
    }
}
