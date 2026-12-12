using _00_Members._KTH._02_Scripts.Units.UnitComponent;
using UnityEngine;
using UnityEngine.EventSystems;

public class UnitAttackRange_HTY : MonoBehaviour
{
    private GameObject _myRangeObj;
    private UnitAttackBase _myUnitAttack;
    private float _myRange;

    public void Init(GameObject rangeObj,UnitAttackBase attackCompo)
    {
        _myRangeObj = rangeObj;
        _myUnitAttack = attackCompo;
    }


    public void Show()
    {
        _myRange = _myUnitAttack.GetRange() / 2 +1;
        _myRangeObj.transform.localScale = new Vector3(_myRange, _myRange, 1);
        _myRangeObj.SetActive(true);
    }

    public void Hide()
    {
        _myRangeObj.SetActive(false);
    }
}
