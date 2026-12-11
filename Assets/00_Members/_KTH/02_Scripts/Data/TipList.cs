using UnityEngine;

namespace _KTH._02_Scripts.Loading
{
    [CreateAssetMenu(fileName = "TipData", menuName = "SO/Tip/list")]
    public class TipList : ScriptableObject
    {
        public TipData[] list;
    }

    [System.Serializable]
    public class TipData
    {
        // 다국어: UI 테이블의 키 (예: tip_01). 비어 있거나 테이블에 없으면 tipDescription(한국어)을 쓴다
        public string key;
        [TextArea] public string tipDescription;

        public string LocalizedDescription
        {
            get
            {
                string text = string.IsNullOrWhiteSpace(key) ? tipDescription : L10n.Get(key, tipDescription);
                // L10n은 테이블 번역에서만 "\n"을 줄바꿈으로 바꾸므로, 한국어 원문을 쓸 때도 똑같이 바꿔 준다
                return text?.Replace("\\n", "\n");
            }
        }
    }
}
