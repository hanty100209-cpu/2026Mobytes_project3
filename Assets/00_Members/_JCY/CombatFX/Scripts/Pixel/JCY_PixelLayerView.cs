using UnityEngine;

namespace JCY.CombatFX.Pixel
{
    /// <summary>
    /// 도트 한 장(JCY_PixelFrame) 을 텍스처 두 장(색, 빛) 으로 올려 쿼드에 그리는 것.
    /// 쿼드는 JCY_PixelLayer 셰이더로 두 텍스처를 합쳐 보여 준다.
    /// </summary>
    public class JCY_PixelLayerView
    {
        private static readonly int ColorTexId = Shader.PropertyToID("_ColorTex");
        private static readonly int LightTexId = Shader.PropertyToID("_LightTex");
        private static readonly int AlphaId = Shader.PropertyToID("_Alpha");
        private static readonly int FlipXId = Shader.PropertyToID("_FlipX");

        public readonly JCY_PixelFrame Frame = new JCY_PixelFrame(1, 1);
        private readonly MeshRenderer _renderer;
        private readonly MaterialPropertyBlock _block = new MaterialPropertyBlock();
        private Texture2D _color, _light;

        public GameObject GameObject => _renderer.gameObject;

        public JCY_PixelLayerView(string name, Transform parent, Material material, string sortingLayerName, int sortingOrder)
        {
            _renderer = JCY_FxQuad.Create(name, parent, material, sortingLayerName, sortingOrder);
        }

        public void SetSorting(string sortingLayerName, int sortingOrder)
        {
            _renderer.sortingLayerName = sortingLayerName;
            _renderer.sortingOrder = sortingOrder;
        }

        private static Texture2D MakeTexture(int w, int h)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false, true)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.DontSave,
                name = "JCY_PixelLayer"
            };
            return tex;
        }

        /// <summary>프레임 크기·위치를 정한다 (연출 좌표, 왼쪽 위 기준).</summary>
        public void Setup(int ox, int oy, int w, int h)
        {
            Frame.Resize(w, h);
            Frame.Ox = ox;
            Frame.Oy = oy;
            if (_color == null || _color.width != Frame.W || _color.height != Frame.H)
            {
                Release();
                _color = MakeTexture(Frame.W, Frame.H);
                _light = MakeTexture(Frame.W, Frame.H);
            }
        }

        /// <param name="toWorld">연출 좌표 -> 월드 좌표.</param>
        /// <param name="drawW">화면에 그릴 크기(연출 픽셀). 타일처럼 늘려 그릴 때 프레임 크기와 다르다.</param>
        public void Present(System.Func<Vector2, Vector3> toWorld, float left, float top, float drawW, float drawH, bool flipX, float alpha)
        {
            _color.SetPixelData(Frame.Color, 0);
            _color.Apply(false, false);
            _light.SetPixelData(Frame.Light, 0);
            _light.Apply(false, false);

            var a = toWorld(new Vector2(left, top));
            var b = toWorld(new Vector2(left + drawW, top + drawH));
            var t = _renderer.transform;
            t.position = (a + b) * 0.5f;
            t.localScale = new Vector3(Mathf.Abs(b.x - a.x), Mathf.Abs(b.y - a.y), 1f);

            _renderer.GetPropertyBlock(_block);
            _block.SetTexture(ColorTexId, _color);
            _block.SetTexture(LightTexId, _light);
            _block.SetFloat(AlphaId, alpha);
            _block.SetFloat(FlipXId, flipX ? 1f : 0f);
            _renderer.SetPropertyBlock(_block);
            if (!_renderer.gameObject.activeSelf) _renderer.gameObject.SetActive(true);
        }

        // 같은 프레임을 여러 위치에 표시할 때 텍스처와 셰이더 값을 공유한다.
        public void ShowCopy(JCY_PixelLayerView source, Vector3 offset)
        {
            var src = source._renderer.transform;
            _renderer.transform.position = src.position + offset;
            _renderer.transform.localScale = src.localScale;
            _renderer.SetPropertyBlock(source._block);
            if (!GameObject.activeSelf) GameObject.SetActive(true);
        }

        public void Hide()
        {
            if (_renderer != null && _renderer.gameObject.activeSelf) _renderer.gameObject.SetActive(false);
        }

        public void Release()
        {
            if (_color != null) Object.Destroy(_color);
            if (_light != null) Object.Destroy(_light);
            _color = null;
            _light = null;
        }

        public void Destroy()
        {
            Release();
            if (_renderer != null) Object.Destroy(_renderer.gameObject);
        }
    }
}
