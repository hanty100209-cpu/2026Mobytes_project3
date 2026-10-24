using UnityEngine;

namespace _KTH.Sample_1._02.Scripts.Modules.Quest.Tasks.Target
{
    [CreateAssetMenu(fileName = "Target_", menuName = "Quest/Task/Target/GameObject")]
    public class GameObjectTarget : TaskTarget
    {
        [SerializeField] private GameObject value;
        public override object Value => value;

        public override bool IsEqual(object target)
        {
            var targetAsGameObject = target as GameObject;
            if (targetAsGameObject == null) return false;
            return targetAsGameObject.name.Contains(value.name);
        }
    }
}