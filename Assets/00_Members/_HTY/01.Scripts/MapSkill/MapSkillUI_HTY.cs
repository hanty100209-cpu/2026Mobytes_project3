using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MapSkillUI_HTY : MonoBehaviour
{
    public MapSkillSO_HTY _myMapSkill;

    [Header("맵 스킬 Setting UI")]
    [SerializeField] private TextMeshProUGUI _name;
    [SerializeField] private TextMeshProUGUI _des;
    [SerializeField] private TextMeshProUGUI _haveCountText;
    [SerializeField] private Image _icon;
    [SerializeField] private Image _btnImage;
    [SerializeField] private Button _btn;
    

    private void Start()
    {
        Init();
    }

    public void Init()
    {
        _name.text = _myMapSkill.LocalizedName;
        _des.text = _myMapSkill.LocalizedDescription;
        if (_haveCountText != null) _haveCountText.text = _myMapSkill._cost.ToString();
        _icon.sprite = _myMapSkill._icon;
    }

    public void ResetLimit()
    {
        _btn.enabled = true;
        _btnImage.color = Color.green;
    }

    public void LockBuy()
    {
        _btn.enabled = false;
        _btnImage.color = Color.gray;
    }
}
