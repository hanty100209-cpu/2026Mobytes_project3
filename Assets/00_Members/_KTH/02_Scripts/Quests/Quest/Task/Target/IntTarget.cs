using UnityEngine;

[CreateAssetMenu(menuName = "Quest/Task/Target/Integer", fileName = "IntTarget")]
public class IntTarget : TaskTarget
{
    [SerializeField] private int value;
    [SerializeField] private bool atLeast;

    public override object Value => value;

    public override bool IsEqual(object target)
        => target is int number && (atLeast ? number >= value : number == value);
}
