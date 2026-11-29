using UnityEngine;

[CreateAssetMenu(menuName = "Quest/Task/Target/Any", fileName = "AnyTarget")]
public class AnyTarget : TaskTarget
{
    public override object Value => null;

    public override bool IsEqual(object target) => true;
}
