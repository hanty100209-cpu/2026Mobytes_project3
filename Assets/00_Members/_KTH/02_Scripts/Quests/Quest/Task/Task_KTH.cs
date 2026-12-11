using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public enum TaskState
{
    Inactive,
    Running,
    Complete
}

[CreateAssetMenu(menuName = "Quest/Task/Task", fileName = "Task_")]
public class Task_KTH : ScriptableObject
{
    #region Events
    public delegate void StateChangedHandler(Task_KTH taskKth, TaskState currentState, TaskState prevState);
    public delegate void SuccessChangedHandler(Task_KTH taskKth, int currentSuccess, int prevSuccess);
    #endregion

    [SerializeField]
    private Category category;

    [Header("Text")]
    [SerializeField]
    private string codeName;
    [SerializeField]
    private string displayName;
    [SerializeField]
    private string description;

    [Header("Action")]
    [SerializeField]
    private TaskAction action;

    [Header("Target")]
    [SerializeField]
    private TaskTarget[] targets;

    [Header("Setting")]
    [SerializeField]
    private InitialSuccessValue initialSuccessValue;
    [SerializeField]
    private int needSuccessToComplete;
    [SerializeField]
    private bool canReceiveReportsDuringCompletion;

    private TaskState state;
    private int currentSuccess;

    public event StateChangedHandler onStateChanged;
    public event SuccessChangedHandler onSuccessChanged;

    public int CurrentSuccess
    {
        get => currentSuccess;
        set
        {
            int prevSuccess = currentSuccess;
            currentSuccess = Mathf.Clamp(value, 0, needSuccessToComplete);
            if (currentSuccess != prevSuccess)
            {
                State = currentSuccess == needSuccessToComplete ? TaskState.Complete : TaskState.Running;
                onSuccessChanged?.Invoke(this, currentSuccess, prevSuccess);
            }
        }
    }
    public Category Category => category;
    public string CodeName => codeName;
    public string DisplayName => string.IsNullOrEmpty(displayName) ? description : displayName;
    // 다국어: UI 테이블의 "quest_task_에셋이름" 키를 찾고, 없으면 에셋에 적힌 한국어를 쓴다
    // (codeName은 FirstVisit/FiveVisit 처럼 겹치는 경우가 있어서 에셋 이름을 키로 사용)
    // 실행 중에는 TaskGroup이 Task를 Instantiate로 복제해 이름 끝에 "(Clone)"이 붙으므로 떼고 쓴다
    public string LocalizedName => L10n.Get($"quest_task_{name.Replace("(Clone)", "").Trim()}", DisplayName);
    public string Description => description;
    public int NeedSuccessToComplete => needSuccessToComplete;
    public TaskState State
    {
        get => state;
        set
        {
            var prevState = state;
            state = value;
            onStateChanged?.Invoke(this, state, prevState);
        }
    }
    public bool IsComplete => State == TaskState.Complete;
    public Quest Owner { get; private set; }

    public void Setup(Quest owner)
    {
        Owner = owner;
    }

    public void Start()
    {
        State = TaskState.Running;
        if (initialSuccessValue)
            CurrentSuccess = initialSuccessValue.GetValue(this);
    }

    public void End()
    {
        onStateChanged = null;
        onSuccessChanged = null;
    }

    public void ReceiveReport(int successCount)
    {
        CurrentSuccess = CalculateSuccess(CurrentSuccess, successCount);
    }

    internal int CalculateSuccess(int previousSuccess, int successCount)
        => action.Run(this, previousSuccess, successCount);

    public void Complete()
    {
        CurrentSuccess = needSuccessToComplete;
    }

    public bool IsTarget(string category, object target)
        => MatchesReport(category, target) && (!IsComplete || canReceiveReportsDuringCompletion);

    internal bool MatchesReport(string category, object target)
        => Category == category && ContainsTarget(target);

    public bool ContainsTarget(object target) => targets.Any(x => x.IsEqual(target));
}

