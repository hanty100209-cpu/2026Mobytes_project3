using UnityEngine;

namespace QuestModule.Tasks.Action
{
    [CreateAssetMenu(fileName = "NegativeCount", menuName = "Quest/Task/Action/NegativeCount")]
    public class NegativeCount : TaskAction
    {
        public override int Run(Task task, int currentSuccess, int successCount)
        {
            return currentSuccess < 0 ? currentSuccess + successCount : currentSuccess;
        }
    }
}
