using _00_Members._KTH._02_Scripts.Units.UnitComponent;
using UnityEngine;
using UnityEngine.EventSystems;

public class UnitAttackRange_HTY : MonoBehaviour,IPointerUpHandler
{
    private GameObject _myRange;
    private UnitAttackBase _myUnitAttack;

    public void Init(GameObject rangeObj,UnitAttackBase attackCompo)
    {
        _myRange = rangeObj;
        _myUnitAttack = attackCompo;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        //_myRange.transform.localScale = new Vector3(_myUnitAttack,,1);
    }
}
