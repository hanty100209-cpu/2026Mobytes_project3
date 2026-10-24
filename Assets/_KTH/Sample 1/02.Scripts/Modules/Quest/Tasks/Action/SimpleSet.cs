using UnityEngine;

namespace _KTH.Sample_1._02.Scripts.Modules.Quest.Tasks.Action
{
    [CreateAssetMenu(fileName = "SimpleSet", menuName = "Quest/Task/Action/SimpleSet")]
    public class SimpleSet : TaskAction
    {
        public override int Run(Task task, int currentSuccess, int nextSuccess)
        {
            currentSuccess = nextSuccess;
            return currentSuccess;
        }
    }
}