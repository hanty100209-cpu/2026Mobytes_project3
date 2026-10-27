using System;
using System.Collections.Generic;
using System.Linq;
using _KTH.Sample_1._02.Scripts.Modules.Quest.Tasks.Target;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace _KTH.Sample_1._02.Scripts.Modules.Quest
{
    public class QuestSystem : MonoBehaviour
    {
        private static QuestSystem instance;
        private static bool isApplicationQuiting;

        private readonly List<Quest> activeAchievements = new();

        private readonly List<Quest> activeQuests = new();
        private readonly List<Quest> completedAchievements = new();
        private readonly List<Quest> completedQuests = new();
        private QuestDB achievementDB;

        private QuestDB questDB;

        public static QuestSystem Instance
        {
            get
            {
                if (!isApplicationQuiting && instance == null)
                {
                    instance = FindObjectOfType<QuestSystem>();
                    if (instance == null)
                    {
                        instance = new GameObject("QuestSystem").AddComponent<QuestSystem>();
                        DontDestroyOnLoad(instance.gameObject);
                    }
                }

                return instance;
            }
        }

        public IReadOnlyList<Quest> ActiveQuests => activeQuests;
        public IReadOnlyList<Quest> CompletedQuests => completedQuests;

        public IReadOnlyList<Quest> ActiveAchievements => activeAchievements;
        public IReadOnlyList<Quest> CompletedAchievements => completedAchievements;

        private void Awake()
        {
            questDB = Resources.Load<QuestDB>("QuestDB");
            achievementDB = Resources.Load<QuestDB>("AchievementDB");

            if (!Load())
                foreach (var achievement in achievementDB.Quests)
                    Register(achievement);
        }

        private void OnApplicationQuit()
        {
            isApplicationQuiting = true;
            Save();
        }

        public event QuestRegisteredHandler onQuestRegistered;
        public event QuestCompletedHandler onQuestCompleted;
        public event QuestCanceledHandler onQuestCanceled;

        public event QuestRegisteredHandler onAchievementRegistered;
        public event QuestCompletedHandler onAchievementCompleted;

        public Quest Register(Quest quest)
        {
            var newQuest = quest.Clone();

            if (newQuest is Achievement)
            {
                newQuest.onCompleted += OnAchievementCompleted;
                activeAchievements.Add(newQuest);

                newQuest.OnRegister();
                onAchievementRegistered?.Invoke(newQuest);
            }

            else
            {
                newQuest.onCompleted += OnQuestCompleted;
                newQuest.onCanceled += OnQuestCanceled;

                activeQuests.Add(newQuest);

                newQuest.OnRegister();
                onQuestRegistered?.Invoke(newQuest);
            }

            return newQuest;
        }

        public void ReceiveReport(string category, object target, int successCount)
        {
            ReceiveReport(activeQuests, category, target, successCount);
            ReceiveReport(activeAchievements, category, target, successCount);
        }

        public void ReceiveReport(Category category, TaskTarget target, int successCount)
        {
            ReceiveReport(category.CodeName, target.Value, successCount);
        }

        private void ReceiveReport(List<Quest> quests, string category, object target, int successCount)
        {
            foreach (var quest in quests.ToArray())
                quest.ReceiveReport(category, target, successCount);
        }

        public bool ContainsInActiveQuests(Quest quest)
        {
            return activeQuests.Any(x => x.CodeName == quest.CodeName);
        }

        public bool ContainsInCompletedQuests(Quest quest)
        {
            return completedQuests.Any(x => x.CodeName == quest.CodeName);
        }

        public bool ContainsInActiveAchievements(Quest quest)
        {
            return activeAchievements.Any(x => x.CodeName == quest.CodeName);
        }

        public bool ContainsInCompletedAchievements(Quest quest)
        {
            return completedAchievements.Any(x => x.CodeName == quest.CodeName);
        }

        private void Save()
        {
            var root = new JObject();
            root.Add(KActiveQuestsSaveDataPath, CreateSaveDatas(activeQuests));
            root.Add(KCompletedQuestsSaveDataPath, CreateSaveDatas(activeQuests));
            root.Add(KActiveAchievementsSaveDataPath, CreateSaveDatas(activeQuests));
            root.Add(KCompletedAchievementsSaveDataPath, CreateSaveDatas(activeQuests));

            PlayerPrefs.SetString(KSaveRootPath, root.ToString());
            PlayerPrefs.Save();
        }

        private bool Load()
        {
            if (PlayerPrefs.HasKey(KSaveRootPath))
            {
                var root = JObject.Parse(PlayerPrefs.GetString(KSaveRootPath));

                LoadSaveDatas(root[KActiveQuestsSaveDataPath], questDB, LoadActiveQuest);
                LoadSaveDatas(root[KCompletedQuestsSaveDataPath], questDB, LoadCompleteQuest);

                LoadSaveDatas(root[KActiveAchievementsSaveDataPath], achievementDB, LoadActiveQuest);
                LoadSaveDatas(root[KCompletedAchievementsSaveDataPath], achievementDB, LoadCompleteQuest);

                return true;
            }

            return false;
        }

        private JArray CreateSaveDatas(IReadOnlyList<Quest> quests)
        {
            var saveDatas = new JArray();
            foreach (var quest in quests)
                if (quest.IsSavable)
                    saveDatas.Add(JObject.FromObject(quest.ToSaveData()));

            return saveDatas;
        }

        private void LoadSaveDatas(JToken datasToken, QuestDB db, Action<QuestSaveData, Quest> onSuccess)
        {
            var datas = datasToken as JArray;
            foreach (var data in datas)
            {
                var saveData = data.ToObject<QuestSaveData>();
                var quest = db.FindQuestBy(saveData.codeName);
                onSuccess.Invoke(saveData, quest);
            }
        }

        private void LoadActiveQuest(QuestSaveData saveData, Quest quest)
        {
            var newQuest = Register(quest);
            newQuest.LoadFrom(saveData);
        }

        private void LoadCompleteQuest(QuestSaveData saveData, Quest quest)
        {
            var newQuest = quest.Clone();
            newQuest.LoadFrom(saveData);

            if (newQuest is Achievement)
                completedAchievements.Add(newQuest);
            else
                completedQuests.Add(newQuest);
        }

        #region Save Path

        private const string KSaveRootPath = "questSystem";
        private const string KActiveQuestsSaveDataPath = "activeQuests";
        private const string KCompletedQuestsSaveDataPath = "completedQuests";
        private const string KActiveAchievementsSaveDataPath = "activeAchievements";
        private const string KCompletedAchievementsSaveDataPath = "completedAchievements";

        #endregion

        #region Events

        public delegate void QuestRegisteredHandler(Quest newQuest);

        public delegate void QuestCompletedHandler(Quest quest);

        public delegate void QuestCanceledHandler(Quest quest);

        #endregion

        #region Callback

        private void OnQuestCompleted(Quest quest)
        {
            activeQuests.Remove(quest);
            completedQuests.Add(quest);

            onQuestCompleted?.Invoke(quest);
        }

        private void OnQuestCanceled(Quest quest)
        {
            activeQuests.Remove(quest);
            onQuestCanceled?.Invoke(quest);
            Destroy(quest, Time.deltaTime);
        }

        private void OnAchievementCompleted(Quest achievement)
        {
            activeAchievements.Remove(achievement);
            completedAchievements.Add(achievement);
            onAchievementCompleted?.Invoke(achievement);
        }

        #endregion
    }
}