using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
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
    private int _haveCount;
    

    private void Start()
    {
        Init();
    }

    private void Update()
    {
        if (Keyboard.current.uKey.wasPressedThisFrame)
        {
            GetCount();
        }
    }

    public void Init()
    {
        _name.text = _myMapSkill.LocalizedName;
        _des.text = _myMapSkill.LocalizedDescription;
        _haveCount = 0;
        _haveCountText.text = L10n.Get("owned_count", "보유 {0}개", _haveCount);
        _icon.sprite = _myMapSkill._icon;

        UpdateUI();
    }

    public void UpdateUI()
    {
        bool isZero = _haveCount <= 0;
        _btnImage.color = isZero? Color.grey: Color.green;
        _btn.enabled = !isZero;
        _haveCountText.text = L10n.Get("owned_count", "보유 {0}개", _haveCount);
    }

    public void GetCount()
    {
        _haveCount++;
        UpdateUI();
    }
    public void UseCount()
    {
        if (_haveCount <= 0)
        {
            _haveCount = 0;
            return;
        }
        _haveCount--;
        UpdateUI();
    }
}
