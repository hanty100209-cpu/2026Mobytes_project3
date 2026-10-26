using UnityEngine;

// 성공 값으로 양수가 들어오면 Count하고,
// 음수가 들어오면 현재 성공 횟수를 0으로 초기화하는 Module
namespace _KTH.Sample_1._02.Scripts.Modules.Quest.Tasks.Action
{
    [CreateAssetMenu(fileName = "ContinousCount", menuName = "Quest/Task/Action/ContinousCount", order = 0)]
    public class ContinousCount : TaskAction
    {
        public override int Run(Task task, int currentSuccess, int successCount)
        {
            return successCount > 0 ? currentSuccess + successCount : 0;
        }
    }
}