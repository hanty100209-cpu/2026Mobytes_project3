using UnityEngine;

namespace _KTH.Sample_2._01_Scripts.Resources
{
    [CreateAssetMenu(fileName = "ResourceTypeSO", menuName = "SO/Sample2/ResourceTypeSO")]
    public class ResourceTypeSO : ScriptableObject
    {
        public string resourceName;
        public Sprite sprite;
        public string color;
    }
}