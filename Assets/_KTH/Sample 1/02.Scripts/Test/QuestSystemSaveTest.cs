using _KTH.Sample_1._02.Scripts.Modules.Quest;
using _KTH.Sample_1._02.Scripts.Modules.Quest.Tasks.Target;
using UnityEngine;
using UnityEngine.InputSystem;

namespace _KTH.Sample_1._02.Scripts.Test
{
    public class QuestSystemSaveTest : MonoBehaviour
    {
        [SerializeField] private Quest quest;
        [SerializeField] private Category category;
        [SerializeField] private TaskTarget target;

        private void Start()
        {
            var questSystem = QuestSystem.Instance;

            if (questSystem.ActiveQuests.Count == 0)
            {
                Debug.Log("Register");
                var newQuest = questSystem.Register(quest);
            }
            else
            {
                questSystem.onQuestCompleted += quest =>
                {
                    Debug.Log("Complete");
                    PlayerPrefs.DeleteAll();
                    PlayerPrefs.Save();
                };
            }
        }

        private void Update()
        {
            if (Keyboard.current.spaceKey.wasPressedThisFrame) QuestSystem.Instance.ReceiveReport(category, target, 1);
        }
    }
}