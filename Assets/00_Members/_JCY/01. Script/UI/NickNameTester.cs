using System;
using _00_Members._KTH._02_Scripts.UI;
using UnityEngine;

public class NickNameTester : MonoBehaviour
{
    [SerializeField] private Panels a;
    private void Start()
    {
        a.Open((int)PopupType.FistNickName);
    }
}
