using System.Collections.Generic;
using UnityEngine;

namespace _KTH.Sample_2._01_Scripts.Resources
{
    [CreateAssetMenu(fileName = "ResourceTypeListSO", menuName = "SO/Sample2/ResourceTypeListSO")]
    public class ResourceTypeListSO : ScriptableObject
    {
        public List<ResourceTypeSO> list;
    }
}