using System;
using System.Collections.Generic;
using UnityEngine;

namespace _KTH._02_Scripts.Data
{
    [CreateAssetMenu(fileName = "EnemyList", menuName = "SO/Enemies/List", order = 0)]
    public class EnemyDataList : ScriptableObject
    {
        public List<AbstractEnemyData> dataList;

        private readonly Dictionary<string, AbstractEnemyData> _enemyDict = new();

        private void Awake()
        {
            AddEnemy();
        }

        private void AddEnemy()
        {
            foreach (var enemyData in dataList)
            {
                _enemyDict.Add(enemyData.ID, enemyData);
            }
        }
    }
}