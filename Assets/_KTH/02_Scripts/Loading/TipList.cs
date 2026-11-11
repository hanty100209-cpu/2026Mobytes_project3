using UnityEngine;

namespace _KTH._02_Scripts.Loading
{
    [CreateAssetMenu(fileName = "TipData", menuName = "SO/Tip/list")]
    public class TipList : ScriptableObject
    {
        public TipData[] list;
    }

    [System.Serializable]
    public class TipData
    {
        public string tipDescription;
    }
}
