using UnityEngine;

namespace QuestModule.Tasks.InitialSuccessValue
{
    public abstract class InitialSuccessValue : ScriptableObject
    {
        public abstract int GetValue(Task task);
    }
}
