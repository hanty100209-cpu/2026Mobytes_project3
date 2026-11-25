using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Quest/Task/Action/SimpleSet", fileName = "Simple Set")]
public class SimpleSet : TaskAction
{
    public override int Run(Task_KTH taskKth, int currentSuccess, int successCount)
    {
        return successCount;
    }
}
