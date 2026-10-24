using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using QuestModule.QuestConditions;
using QuestModule.Rewards;
using QuestModule.Tasks;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace QuestModule
{
    public enum QuestState
    {
        Inactive,
        Running,
        Complete,
        Cancel,
        WaitingForCompletion
    }
    [CreateAssetMenu(fileName = "Quest", menuName = "Quest/Quest")]
    public class Quest : ScriptableObject
    {
        public delegate void TaskSuccessChangedHandler(Quest quest, Task task, int currentSuccess, int prevSuccess);
        public delegate void CompletedHandler(Quest quest);
        public delegate void CanceledHandler(Quest quest);
        public delegate void NewTaskGroupHandler(Quest quest, TaskGroup currentTaskGroup, TaskGroup prevTaskGroup);
        
        [SerializeField] private Category category;
        [SerializeField] private Sprite icon;

        [Header("Text")]
        [SerializeField] private string codeName, displayName, description;
        
        [Header("Task")] [SerializeField]
        private TaskGroup[] taskGroups;
        
        [Header("Reward")]
        [SerializeField] private Reward[] rewards;
        
        [Header("Condition")]
        [SerializeField] private QuestCondition[] acceptConditions;
        [SerializeField] private QuestCondition[] cancelConditions;
        
        [Header("Option")]
        [SerializeField] private bool useAutoComplete;
        [SerializeField] private bool isCancelable;
        [SerializeField] private bool isSavable;
        private int currentTaskGroupIndex;
        
        public Category Category => category;
        public Sprite Icon => icon;
        
        public string CodeName => codeName;
        public string DisplayName => displayName;
        public string Description => description;
        
        public QuestState State { get; private set; }
        public TaskGroup CurrentTaskGroup => taskGroups[currentTaskGroupIndex];
        public IReadOnlyList<TaskGroup> TaskGroups => taskGroups;
        public IReadOnlyList<Reward> Rewards => rewards;

        public bool IsRegistered => State != QuestState.Inactive;
        public bool IsCompletable => State == QuestState.WaitingForCompletion;
        public bool IsComplete => State == QuestState.Complete;
        public bool IsCancel => State == QuestState.Cancel;
        public virtual bool IsSavable => isSavable;
        public virtual bool IsCancelable => isCancelable && cancelConditions.All(x => x.IsPass(this));
        public bool IsAcceptable => acceptConditions.All(x => x.IsPass(this));
        
        public event TaskSuccessChangedHandler onTaskSuccessChanged;
        public event CompletedHandler onCompleted;
        public event CanceledHandler onCanceled;
        public event NewTaskGroupHandler onNewTaskGroup;

        public void OnRegister()
        {
            Debug.Assert(!IsRegistered, "This quest has already been registered.");

            foreach (var taskGroup in taskGroups)
            {
                taskGroup.Setup(this);
                foreach (var task in taskGroup.Tasks)
                    task.onSuccessChanged += OnSuccessChanged;
            }

            State = QuestState.Running;
            CurrentTaskGroup.Start();
        }

        public void ReceiveReport(string category, object target, int successCount)
        {
            Debug.Assert(IsRegistered, "This quest has already been registered.");
            Debug.Assert(!IsCancel, "This quest has been canceled");

            if (IsComplete) return;
            
            CurrentTaskGroup.ReceiveReport(category, target, successCount);

            if (CurrentTaskGroup.IsAllTaskComplete)
            {
                if (currentTaskGroupIndex + 1 == taskGroups.Length)
                {
                    State = QuestState.WaitingForCompletion;
                    if (useAutoComplete)
                        Complete();
                }

                else
                {
                    var prevTaskGroup = taskGroups[currentTaskGroupIndex++];
                    prevTaskGroup.End();
                    CurrentTaskGroup.Start();
                    onNewTaskGroup?.Invoke(this, CurrentTaskGroup, prevTaskGroup);
                }
            }

            else
                State = QuestState.Running;
        }

        public void Complete()
        {
            CheckIsRunning();

            foreach (var taskGroup in taskGroups)
                taskGroup.Complete();
            
            State = QuestState.Complete;

            foreach (var reward in rewards)
                reward.Give(this);

            onCompleted?.Invoke(this);

            onTaskSuccessChanged = null;
            onCompleted = null;
            onCanceled = null;
            onNewTaskGroup = null;
        }

        public Quest Clone()
        {
            var clone = Instantiate(this);
            clone.taskGroups = taskGroups.Select(x => new TaskGroup(x)).ToArray();
            return clone;
        }

        public QuestSaveData ToSaveData()
        {
            return new QuestSaveData
            {
                codeName = codeName,
                state = State,
                taskGroupIndex = currentTaskGroupIndex,
                taskSuccessCounts = CurrentTaskGroup.Tasks.Select(x => x.CurrentSuccess).ToArray()
            };
        }

        public void LoadFrom(QuestSaveData saveData)
        {
            State = saveData.state;
            currentTaskGroupIndex = saveData.taskGroupIndex;

            for (int i = 0; i < currentTaskGroupIndex; i++)
            {
                var taskGroup = taskGroups[i];
                taskGroup.Start();
                taskGroup.Complete();
            }

            for (int i = 0; i < saveData.taskSuccessCounts.Length; i++)
            {
                CurrentTaskGroup.Start();
                CurrentTaskGroup.Tasks[i].CurrentSuccess = saveData.taskSuccessCounts[i];
            }
        }
        public virtual void Cancel()
        {
            CheckIsRunning();
            Debug.Assert(!IsCancelable, "This quest can't be canceled");
            
            State = QuestState.Cancel;
            onCanceled?.Invoke(this);
        }

        private void OnSuccessChanged(Task task, int currentSuccess, int prevSuccess)
            => onTaskSuccessChanged?.Invoke(this, task, currentSuccess, prevSuccess);

        // 유니티 에디터에서 개발 중일 때만 사용되는 매서드
        #if UNITY_EDITOR
        [Conditional("UNITY_EDITOR")]
        private void CheckIsRunning()
        {
            Debug.Assert(IsRegistered, "This quest has already been registered.");
            Debug.Assert(!IsCancel, "This quest has been canceled");
            Debug.Assert(!IsComplete, "This quest has already been completed.");
        }
        #endif
    }
}