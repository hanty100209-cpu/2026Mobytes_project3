using _KTH.Sample_1._02.Scripts.Modules.Quest;
using _KTH.Sample_1._02.Scripts.Modules.Quest.Tasks.Target;
using UnityEngine;
using UnityEngine.InputSystem;

namespace _KTH.Sample_1._02.Scripts.Test
{
    public class QuestSystemTest : MonoBehaviour
    {
        [SerializeField] private Quest quest;
        [SerializeField] private Category category;
        [SerializeField] private TaskTarget target;

        private void Start()
        {
            var questSystem = QuestSystem.Instance;

            questSystem.onQuestRegistered += quest =>
            {
                print($"New Quest:{quest.CodeName} Registered");
                print($"Active Quests Count: {questSystem.ActiveQuests.Count}");
            };

            questSystem.onQuestCompleted += quest =>
            {
                print($"Quest:{quest.CodeName} Registered");
                print($"Completed Quests Count: {questSystem.CompletedQuests.Count}");
            };

            var newQuest = questSystem.Register(quest);
            newQuest.onTaskSuccessChanged += (quest, task, currentSuccess, previousSuccess) =>
            {
                print($"Quest:{quest.CodeName}, Task:{task.CodeName}, CurrentSuccess:{currentSuccess}");
            };
        }

        private void Update()
        {
            if (Keyboard.current.spaceKey.wasPressedThisFrame) QuestSystem.Instance.ReceiveReport(category, target, 1);
        }
    }
}