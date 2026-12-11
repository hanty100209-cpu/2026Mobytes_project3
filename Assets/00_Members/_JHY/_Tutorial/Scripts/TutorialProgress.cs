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
