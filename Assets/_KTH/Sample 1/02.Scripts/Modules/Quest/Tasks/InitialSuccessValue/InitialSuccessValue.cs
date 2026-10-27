using UnityEngine;

namespace _KTH.Sample_1._02.Scripts.Modules.Quest.Tasks.InitialSuccessValue
{
    public abstract class InitialSuccessValue : ScriptableObject
    {
        public abstract int GetValue(Task task);
    }
}