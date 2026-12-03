using System;
using _00_Members._KTH._02_Scripts.Data;
using UnityEngine;

public class GachaStackManager_JCY : MonoBehaviour
{
    [SerializeField] private SetGachaStack_JCY baseGacha;
    [SerializeField] private RectTransform content;
    [SerializeField] private UnitDataSO so;

    private void Start()
    {
        for (int i = 0; i < 30; i++)
        {
            GachaStackInstan(so);
        }
    }

    public void GachaStackInstan(UnitDataSO unit)
    {
        SetGachaStack_JCY obj = Instantiate(baseGacha, content);
        obj.transform.SetAsFirstSibling();
        obj.Set(unit);
    }
}
