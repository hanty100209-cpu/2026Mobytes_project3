using UnityEngine;
using _KTH._02_Scripts.ShopItems;

public class SkillUseBtnItem_HTY : BtnItem
{
    [SerializeField] private MapSkillSO_HTY _skillSo;
    [SerializeField] private SkillSelectMode_HTY _selectMode;

    // UI 창에서 스킬을 클릭할 때마다 데이터를 세팅해주는 용도
    public void Setup(MapSkillSO_HTY skillSo)
    {
        _skillSo = skillSo;
    }

    // [사용] 버튼을 누르면 BtnItem의 Awake()에 의해 자동으로 Apply() 호출
    public override void Apply()
    {
        if (_skillSo == null || _selectMode == null) return;

        // 선택 모드 진입 (CheckUse면 내부에서 바로 스킬 발동, 아니면 드래그/타겟팅 대기)
        _selectMode.OnSelectMode(_skillSo);
    }
}
