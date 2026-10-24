using System.Linq;
using _KTH.Sample_1._02.Scripts.Modules.Quest.Tasks.Action;
using _KTH.Sample_1._02.Scripts.Modules.Quest.Tasks.Target;
using UnityEngine;

namespace _KTH.Sample_1._02.Scripts.Modules.Quest.Tasks
{
    public enum TaskState
    {
        Inactive,
        Running,
        Complete
    }

    [CreateAssetMenu(fileName = "Task_", menuName = "Quest/Task/Task")]
    public class Task : ScriptableObject
    {
        [SerializeField] private Category category;

        [Header("Text")] [SerializeField] private string codeName;

        [SerializeField] private string description;

        [Header("Action")] [SerializeField] private TaskAction action;

        [Header("Target")] [SerializeField] private TaskTarget[] targets;

        [Header("Settings")] [SerializeField] private InitialSuccessValue.InitialSuccessValue initialSuccessValue;

        [SerializeField] private int needSuccessToComplete;
        [SerializeField] private bool canReceiveReportsDuringCompletion;
        private int currentSuccess;

        private TaskState state;

        public int CurrentSuccess
        {
            get => currentSuccess;
            set
            {
                var prevSuccess = currentSuccess;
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

        public event StateChangedHandler onStateChanged;
        public event SuccessChangedHandler onSuccessChanged;

        public void SetUp(Quest owner)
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

        // 성공한 횟수를 현재 성공 횟수에 대입
        public void ReceiveReport(int successCount)
        {
            // 첫번째 인자로 Task를 넣어주는 이유는 이런 모듈이나
            // event를 실행하는 주체가 누구인지 전달해주는게 여러모로 편리하다.
            // 개발을 하다보면 모듈이나 event가 실행되었는데, 이걸 누가 실행한지를 모르면,
            // 그걸 알아내기 위해 편법을 써야하는 경우가 많기 때문이다.

            // 따라서 가능하다면 누가 실행했는지를 인자로 전달해주는 편
            CurrentSuccess = action.Run(this, CurrentSuccess, successCount);
        }

        public void Complete()
        {
            CurrentSuccess = needSuccessToComplete;
        }

        public bool IsTarget(string category, object target)
        {
            return Category == category &&
                   targets.Any(x => x.IsEqual(target)) &&
                   (!IsComplete || (IsComplete && canReceiveReportsDuringCompletion));
        }

        #region Events

        public delegate void StateChangedHandler(Task task, TaskState currentState, TaskState prevState);

        public delegate void SuccessChangedHandler(Task task, int currentSuccess, int prevSuccess);

        #endregion
    }
}