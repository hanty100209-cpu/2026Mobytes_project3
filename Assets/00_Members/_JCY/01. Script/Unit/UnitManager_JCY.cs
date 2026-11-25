using System;
using System.Collections.Generic;
using _KTH._02_Scripts.CoreLib;
using UnityEngine;

public class UnitManager_JCY : MonoSingleton<UnitManager_JCY>
{
    //전체 유닛
    public UnitDataSO[] allUnitSO;
    
    //현재 유닛
    public List<UnitDataSO>  currentUnitSO;
    
    //현재 유닛 출정 숫자
    public int unitCount = 5;

    public UnitObj Unit;

    private void Start()
    {
        UnitObj obj = Instantiate(Unit, transform.position, Quaternion.identity);
        obj.Initialize(currentUnitSO[0]);
    }

    public void ResetUnit()
    {
        currentUnitSO.Clear();
    }

    public void AddUnit(UnitDataSO data)
    {
        currentUnitSO.Add(data);
    }

    public void AllUnitSet()
    {
        
    }
}
