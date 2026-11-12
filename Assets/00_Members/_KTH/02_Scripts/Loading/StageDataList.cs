using System.Collections.Generic;
using UnityEngine;

namespace _KTH._02_Scripts.Loading
{
    [CreateAssetMenu(fileName = "StageDataList", menuName = "SO/Stage/List")]
    public class StageDataList : ScriptableObject
    {
        public List<StageData> stageList = new();
    }
}
