using System;
using _JHY.Scripts;
using _KTH;
using Unity.VisualScripting;
using UnityEngine;

public class UnitObj : MonoBehaviour
{
   public UnitDataSO currentSO;
   public int CurrentLevel  { get; private set; }
   
   
   [field:SerializeField] public float AttackRange { get; private set; }
   [field:SerializeField] public float MaxAttackCool { get; private set; }
   [field:SerializeField] public int AttackDamage { get; private set; }
   [field:SerializeField] public int MaxCount { get; private set; }

   private int currentCount = 0;
   
   [field:SerializeField]
   public UnitAttack AttackCompo { get; private set; }
   public AgentRenderer RendererCompo { get; private set; }
   
   [SerializeField] private float attackColl;

   private void Awake()
   {
   //    RendererCompo = GetComponent<AgentRenderer>();
   }

   public void Initialize(UnitDataSO so)
   {
      currentSO = so;
      CurrentLevel = so.CurrentLevel;
      MaxAttackCool = so.AttackCool[CurrentLevel];
      AttackRange = so.AttackRange[CurrentLevel];
      AttackDamage = so.AttackDamage[CurrentLevel];
      MaxCount = so.MaxCount;
      currentCount = 0;

      AttackCompo = Instantiate(so.Skill, transform);
   }

   private void Update()
   {
       if (AttackCompo == null)
       {
           Debug.Log("어택 없음");
            return;
       }
       Collider2D enemyCol = AttackCompo.Detect(AttackRange);

       if (attackColl <= MaxAttackCool)
       {
           attackColl += Time.deltaTime;
       }
       
       if (enemyCol != null)
       {
           RendererCompo.Flipx(enemyCol.transform.position.x - transform.position.x);
           
           if (attackColl >= MaxAttackCool)
           {
               attackColl = 0;
               AttackCompo.Attack(enemyCol , AttackDamage);
               currentCount++;
           }

           if (currentCount >= MaxCount)
           {
               currentCount = 0;
               AttackCompo.UseSkill(enemyCol);
           }
       }
   }
}
