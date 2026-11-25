using _00_Members._KTH._02_Scripts.Units;
using _JHY.Scripts;
using UnityEngine;

namespace _00_Members._KTH._02_Scripts.Data
{
    public abstract class SkillDataSO : ScriptableObject
    {
        public abstract void Execute(Unit caster, JHY_HealthModule target);
    }
}
