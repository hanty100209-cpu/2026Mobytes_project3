using UnityEngine;

namespace QuestModule.Tasks.Action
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
