using System.Collections.Generic;
using UnityEngine;

namespace _KTH.Sample_1._02.Scripts
{
    [CreateAssetMenu(fileName = "ResourceTypeListSO", menuName = "SO/Sample1/ResourceTypeListSO")]
    public class ResourceTypeListSO : ScriptableObject
    {
        public List<ResourceTypeSO> list;
    }
}