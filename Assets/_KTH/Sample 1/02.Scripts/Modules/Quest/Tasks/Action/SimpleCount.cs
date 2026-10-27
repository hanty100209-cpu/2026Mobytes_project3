using UnityEngine;

// 현재 성공 Count에 받은 성공 Count를 더해서 전달하는 Module
namespace _KTH.Sample_1._02.Scripts.Modules.Quest.Tasks.Action
{
    [CreateAssetMenu(fileName = "SimpleCount", menuName = "Quest/Task/Action/SimpleCount")]
    public class SimpleCount : TaskAction
    {
        public override int Run(Task task, int currentSuccess, int successCount)
        {
            return currentSuccess + successCount;
        }
    }
}