using System;
using _KTH.Sample_2._01_Scripts.Resources;
using UnityEngine;

namespace _KTH.Sample_2._01_Scripts.Buildings
{
    [CreateAssetMenu(fileName = "BuildingTypeSO", menuName = "SO/Sample2/BuildingTypeSO")]
    public class BuildingTypeSO : ScriptableObject
    {
        public string buildingName;
        public Transform prefab;
        public Sprite sprite;
        public bool canGenerate;

        [Header("Resource Generator Data")] public float coolTime;

        public ResourceTypeSO resourceType;
        public float detectRadius;
        public int maxAmount; // 한 번에 얻을 수 있는 최대 자원의 개수
        public Vector2 sameTypeDetectRange;

        public BuildingCost[] buildingCost;
        public BuildingCost repairCost;

        private void OnValidate()
        {
            if (prefab == null) return;
            buildingName = prefab.name;
        }

        public string CostText()
        {
            var str = "";
            foreach (var cost in buildingCost)
                str += "<color=#" + resourceType.color + ">" + cost.resourceType.resourceName[0] + ":" + cost.cost +
                       " " +
                       "</color>";

            return str;
        }
    }

    [Serializable]
    public struct BuildingCost
    {
        public ResourceTypeSO resourceType;
        public int cost;
    }
}