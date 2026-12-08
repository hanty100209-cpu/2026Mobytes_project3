using UnityEngine;
using _KTH._02_Scripts.ShopItems;

public class SkillUseBtnItem_HTY : BtnItem
{
    [SerializeField] private MapSkillSO_HTY _skillSo;
    [SerializeField] private SkillSelectMode_HTY _selectMode;

    public void Setup(MapSkillSO_HTY skillSo)
    {
        _skillSo = skillSo;
    }

    public override void Apply()
    {
        if (_skillSo == null || _selectMode == null) return;
        _selectMode.OnSelectMode(_skillSo);
    }
}
