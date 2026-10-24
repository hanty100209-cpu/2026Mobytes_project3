using UnityEngine;

namespace QuestModule.Tasks.Target
{
    [CreateAssetMenu(fileName = "Target_", menuName = "Quest/Task/Target/String")] public class stringTarget : TaskTarget
    {
        [SerializeField] private string value;
    
        public override object Value => value;
        public override bool IsEqual(object target)
        {
            string targetAsString = target as string;
            if (targetAsString == null)
                return false;
        
            // 내가 설정한 value = 들어온 target의 문자열인가에 따라 결과 반환
            return value == targetAsString;
        }
    }
}
