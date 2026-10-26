using UnityEngine;

namespace _KTH.Sample_1._02.Scripts.Modules.Quest.Tasks.Action
{
    public abstract class TaskAction : ScriptableObject
    {
        public abstract int Run(Task task, int currentSuccess, int successCount);
    }
}