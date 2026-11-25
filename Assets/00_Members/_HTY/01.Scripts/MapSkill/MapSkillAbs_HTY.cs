using System.Collections.Generic;
using UnityEngine;

public abstract class MapSkillAbs_HTY:ScriptableObject
{
    public abstract void UseSkill(List<Vector2Int> skillRange);

    protected void PlaySound()//나중에 디테일
    {

    }

    protected void UsePaticle()//나중에 디테일
    {

    }
}
