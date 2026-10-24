using _KTH.Sample_2._01_Scripts.Resources;
using TMPro;
using UnityEngine;

namespace _KTH.Sample_2._01_Scripts.UI
{
    public class ResourceBar : MonoBehaviour
    {
        [SerializeField] private Transform _bar;
        [SerializeField] private SpriteRenderer _icon;
        [SerializeField] private TextMeshPro _text;
        private ResourceGenerator _resourceGenerator;

        private void Awake()
        {
            _resourceGenerator = GetComponentInParent<ResourceGenerator>();
        }

        private void Start()
        {
            _icon.sprite = _resourceGenerator._buildingType.resourceType.sprite;
            _text.text = _resourceGenerator.MaxTimer.ToString("F1");
        }

        private void Update()
        {
            _bar.localScale = new Vector3(_resourceGenerator.GetTimeNormalize(), _bar.localScale.y, _bar.localScale.z);
        }
    }
}