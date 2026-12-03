using UnityEngine;

[CreateAssetMenu(menuName = "Quest/Task/Action/HighestValue", fileName = "HighestValue")]
public class HighestValue : TaskAction
{
    public override int Run(Task_KTH taskKth, int currentSuccess, int successCount)
        => Mathf.Max(currentSuccess, successCount);
}
