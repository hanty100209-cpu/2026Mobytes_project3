using System;
using Unity.VisualScripting;
using UnityEngine;

public class UnitObj : MonoBehaviour
{
   [SerializeField] private UnitDataSO currentSO;
   public int Health { get; private set; }
   public float AttackRange { get; private set; }

   private void Initialize(UnitDataSO so)
   {
      currentSO = so;
      Health = so.MaxHealth;
      AttackRange = so.AttackRange;
   }
}
