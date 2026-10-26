using UnityEngine;

namespace _KTH.Sample_1._02.Scripts.Modules.Quest.Tasks.Target
{
    public abstract class TaskTarget : ScriptableObject
    {
        // QuestSystem에 보고된 Target이
        // Task에 설정한 Target과 같은지 확인하는 함수

        // 타입이 object인 이유: 실제 Target의 자료형은
        // 상속받는 자식에서 구현할 것이기 때문
        public abstract object Value { get; }
        public abstract bool IsEqual(object target);
    }
}