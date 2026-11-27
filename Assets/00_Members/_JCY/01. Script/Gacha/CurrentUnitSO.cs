using System.Collections.Generic;
using _00_Members._KTH._02_Scripts.Data;
using UnityEngine;

[CreateAssetMenu(fileName = "UnitList", menuName = "SO/UnitList", order = 1)]
public class CurrentUnitSO : ScriptableObject
{
    [SerializeField] private List<UnitDataSO> unitList;

    public void AddUnit(UnitDataSO unitDataSo)
    {
        unitList.Add(unitDataSo);
    }
}
