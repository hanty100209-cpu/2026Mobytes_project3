using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using UnityEngine;

using Debug = UnityEngine.Debug;

public enum QuestState
{
    Inactive,
    Running,
    Complete,
    Cancel,
    WaitingForCompletion
}

[CreateAssetMenu(menuName = "Quest/Quest", fileName = "Quest_")]
public class Quest : ScriptableObject
{
    #region Events
    public delegate void TaskSuccessChangedHandler(Quest quest, Task_KTH taskKth, int currentSuccess, int prevSuccess);
    public delegate void CompletedHandler(Quest quest);
    public delegate void CanceledHandler(Quest quest);
    public delegate void NewTaskGroupHandler(Quest quest, TaskGroup currentTaskGroup, TaskGroup prevTaskGroup);
    #endregion

    [SerializeField]
    private Category category;
    [SerializeField]
    private Sprite icon;

    [Header("Text")]
    [SerializeField]
    private string codeName;
    [SerializeField]
    private string displayName;
    [SerializeField, TextArea]
    private string description;

    [Header("Task")]
    [SerializeField]
    private TaskGroup[] taskGroups;

    [Header("Reward")]
    [SerializeField]
    private Reward[] rewards;

    [Header("Option")]
    [SerializeField]
    private bool useAutoComplete;
    [SerializeField]
    private bool advanceGroupOnClick;
    [SerializeField]
    private bool useCumulativeGroupProgress;
    [SerializeField]
    private bool isCancelable;
    [SerializeField]
    private bool isSavable;

    [Header("Condition")]
    [SerializeField]
    private Condition[] acceptionConditions;
    [SerializeField]
    private Condition[] cancelConditions;

    private int currentTaskGroupIndex;
    private int cumulativeGroupProgress;
    
    private bool UsesGroupRewards => useCumulativeGroupProgress || CodeName == "Attendance";

    public Reward CurrentReward
    {
        get
        {
            int index = UsesGroupRewards ? currentTaskGroupIndex : 0;
            return rewards != null && index < rewards.Length ? rewards[index] : null;
        }
    }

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
    public bool IsComplatable => State == QuestState.WaitingForCompletion;
    public bool IsComplete => State == QuestState.Complete;
    public bool IsCancel => State == QuestState.Cancel;
    public virtual bool IsCancelable => isCancelable && cancelConditions.All(x => x.IsPass(this));
    public bool IsAcceptable => acceptionConditions.All(x => x.IsPass(this));
    public virtual bool IsSavable => isSavable;
    private bool HasNextTaskGroup => currentTaskGroupIndex + 1 < taskGroups.Length;

    public bool CanAdvanceTaskGroup =>
        advanceGroupOnClick &&
        State == QuestState.Running &&
        HasNextTaskGroup &&
        CurrentTaskGroup.IsAllTaskComplete;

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
        Debug.Assert(!IsCancel, "This quest has been canceled.");

        if (IsComplete || (!useCumulativeGroupProgress && CanAdvanceTaskGroup))
            return;

        if (useCumulativeGroupProgress)
        {
            var task = CurrentTaskGroup.Tasks[0];
            if (task.MatchesReport(category, target))
            {
                int finalGoal = taskGroups[taskGroups.Length - 1].Tasks[0].NeedSuccessToComplete;
                cumulativeGroupProgress = Mathf.Clamp(
                    task.CalculateSuccess(cumulativeGroupProgress, successCount), 0, finalGoal);
                task.CurrentSuccess = cumulativeGroupProgress;
            }
        }
        else
        {
            CurrentTaskGroup.ReceiveReport(category, target, successCount);
        }

        if (CurrentTaskGroup.IsAllTaskComplete)
        {
            if (!HasNextTaskGroup)
            {
                State = QuestState.WaitingForCompletion;
                if (useAutoComplete)
                    Complete();
            }
            else if (!advanceGroupOnClick)
            {
                MoveToNextTaskGroup();
            }
        }
        else
        {
            State = QuestState.Running;
        }
    }

    private void MoveToNextTaskGroup()
    {
        var prevTasKGroup = taskGroups[currentTaskGroupIndex++];
        prevTasKGroup.End();
        CurrentTaskGroup.Start();
        if (useCumulativeGroupProgress)
        {
            CurrentTaskGroup.Tasks[0].CurrentSuccess = cumulativeGroupProgress;
            if (!HasNextTaskGroup && CurrentTaskGroup.IsAllTaskComplete)
                State = QuestState.WaitingForCompletion;
        }
        else if (Category == "Attendance")
        {
            CurrentTaskGroup.Tasks[0].CurrentSuccess = prevTasKGroup.Tasks[0].CurrentSuccess;
        }
        onNewTaskGroup?.Invoke(this, CurrentTaskGroup, prevTasKGroup);
        if (useCumulativeGroupProgress && IsComplatable && useAutoComplete)
            Complete();
    }
    
    public bool TryAdvanceTaskGroup()
    {
        if (!CanAdvanceTaskGroup)
            return false;

        MoveToNextTaskGroup();
        return true;
    }
    

    public void Complete()
    {
        CheckIsRunning();

        foreach (var taskGroup in taskGroups)
            taskGroup.Complete();

        State = QuestState.Complete;

        
        if (UsesGroupRewards)
        {
            CurrentReward?.Give(this);
        }
        else
        {
            foreach (var reward in rewards)
                reward.Give(this);
        }

        onCompleted?.Invoke(this);

        onTaskSuccessChanged = null;
        onCompleted = null;
        onCanceled = null;
        onNewTaskGroup = null;
    }

    public virtual void Cancel()
    {
        CheckIsRunning();
        Debug.Assert(IsCancelable, "This quest can't be canceled");

        State = QuestState.Cancel;
        onCanceled?.Invoke(this);
    }

    public bool ContainsTarget(object target) => taskGroups.Any(x => x.ContainsTarget(target));

    public bool ContainsTarget(TaskTarget target) => ContainsTarget(target.Value);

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
            taskSuccessCounts = CurrentTaskGroup.Tasks.Select(x => x.CurrentSuccess).ToArray(),
            cumulativeGroupProgress = useCumulativeGroupProgress ? cumulativeGroupProgress : (int?)null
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

        CurrentTaskGroup.Start();
        int taskCount = Mathf.Min(saveData.taskSuccessCounts.Length, CurrentTaskGroup.Tasks.Count);
        for (int i = 0; i < taskCount; i++)
            CurrentTaskGroup.Tasks[i].CurrentSuccess = saveData.taskSuccessCounts[i];

        if (useCumulativeGroupProgress)
            cumulativeGroupProgress = saveData.cumulativeGroupProgress ?? CurrentTaskGroup.Tasks[0].CurrentSuccess;
    }

    private void OnSuccessChanged(Task_KTH taskKth, int currentSuccess, int prevSuccess)
        => onTaskSuccessChanged?.Invoke(this, taskKth, currentSuccess, prevSuccess);

    [Conditional("UNITY_EDITOR")]
    private void CheckIsRunning()
    {
        Debug.Assert(IsRegistered, "This quest has already been registered");
        Debug.Assert(!IsCancel, "This quest has been canceled.");
        Debug.Assert(!IsComplete, "This quest has already been completed");
    }
}
