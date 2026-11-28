using System.Collections.Generic;
using _00_Members._KTH._02_Scripts.Data;
using _00_Members._KTH._02_Scripts.UI;
using NUnit.Framework;
using UnityEngine;

public class CharactorCollector : MonoBehaviour
{
    [SerializeField] private CharacterListUI _characterListUI;
    public List<CharacterCardUI> allCharactors;

    public void Collect(UnitDataSO unitDataSo)
    {
        foreach (var charactor in allCharactors)
        {
            if (charactor.unit == unitDataSo)
            {
                charactor.Collect();
            }
        }
    }
    
}
