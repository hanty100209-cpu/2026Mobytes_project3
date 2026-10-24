using UnityEngine;

namespace QuestModule.Tasks.Action
{
    [CreateAssetMenu(fileName = "PositiveCount", menuName = "Quest/Task/Action/PositiveCount")]
    public class PositiveCount : TaskAction
    {
        public override int Run(Task task, int currentSuccess, int successCount)
        {
            return successCount > 0 ? currentSuccess + successCount : currentSuccess;
        }
    }
}
