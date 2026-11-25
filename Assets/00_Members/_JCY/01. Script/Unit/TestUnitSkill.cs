using _JHY.Scripts;
using _KTH._02_Scripts.Data;
using UnityEngine;

public class TestUnitSkill : UnitAttack
{
    public override void Attack(Collider2D enemy, int damage)
    {
        base.Attack(enemy, damage);
    }

    public override void UseSkill(Collider2D enemy)
    {
        base.UseSkill(enemy);
    }
}
