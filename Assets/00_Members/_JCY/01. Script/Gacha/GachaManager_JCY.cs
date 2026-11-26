using _00_Members._KTH._02_Scripts.Data;
using UnityEngine;

public class GachaManager_JCY : MonoBehaviour
{
    [SerializeField] private UnitDataListSO allUnitSO;
    [SerializeField] private GameObject gachaPanel;
    

    public void GachaStart(int count)
    {
        for (int i = 0; i < count; i++)
        {
           //allUnitSO.unitList[Random.Range(0, allUnitSO.unitList.Count)]
        }
    }
}
