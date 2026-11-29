using System.Collections.Generic;
using _00_Members._KTH._02_Scripts.Data;
using UnityEngine;

[CreateAssetMenu(fileName = "CurrentUnitList", menuName = "Unit/CurrentUnitList", order = 1)]
public class CurrentUnitSO : ScriptableObject
{
    [SerializeField] private List<UnitDataSO> unitList;

    public void AddUnit(UnitDataSO unitDataSo)
    {
        unitList.Add(unitDataSo);
    }
    
    public void ClearUnit(UnitDataSO unitDataSo)
    {
        unitList.Clear();
    }
}
