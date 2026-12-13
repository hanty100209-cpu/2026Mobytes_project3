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
    

    private bool locked;
    private ResourceManager resources;
    public bool Locked => locked;

    private void OnEnable()
    {
        resources = FindAnyObjectByType<ResourceManager>();
        if (resources != null) resources.OnResourceAmountChanged += Refresh;
        if (_myMapSkill != null) Init();
        UnityEngine.Localization.Settings.LocalizationSettings.SelectedLocaleChanged += OnLocaleChanged;
    }

    private void OnLocaleChanged(UnityEngine.Localization.Locale locale)
    {
        if (_myMapSkill != null) Init();
    }

    private void OnDisable()
    {
        UnityEngine.Localization.Settings.LocalizationSettings.SelectedLocaleChanged -= OnLocaleChanged;
        if (resources != null) resources.OnResourceAmountChanged -= Refresh;
    }

    public void Init()
    {
        _name.text = _myMapSkill.LocalizedName;
        _des.text = _myMapSkill.LocalizedDescription;
        if (_haveCountText != null) _haveCountText.text = _myMapSkill._cost.ToString();
        _icon.sprite = _myMapSkill._icon;
        Refresh();
    }

    private void Refresh()
    {
        bool available = !locked && _myMapSkill != null && resources != null && resources.BattleCoins >= _myMapSkill._cost;
        _btn.interactable = available;
        _btnImage.color = available ? new Color32(35, 155, 231, 255) : new Color32(72, 91, 116, 255);
        if (_haveCountText != null)
            _haveCountText.color = locked ? new Color32(170, 190, 209, 255)
                : available ? new Color32(255, 220, 117, 255) : new Color32(255, 141, 127, 255);
    }

    public void ResetLimit()
    {
        locked = false;
        Refresh();
    }

    public void LockBuy()
    {
        locked = true;
        Refresh();
    }
}
