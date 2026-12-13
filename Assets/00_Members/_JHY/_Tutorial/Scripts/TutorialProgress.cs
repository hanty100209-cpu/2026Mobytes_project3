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
        private const string EditorSkipKey = "Mobytes.Tutorial.Skip";
        public static bool EditorSkip
        {
            get => UnityEditor.SessionState.GetBool(EditorSkipKey, false);
            set => UnityEditor.SessionState.SetBool(EditorSkipKey, value);
        }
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
                    return data.Get(HighestUnlockedStageKey, 1) > 1 ? TutorialStage.Done : TutorialStage.Battle;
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
