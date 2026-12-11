using UnityEngine;

namespace JCY.CombatFX
{
    /// <summary>연출용 쿼드 오브젝트를 만드는 도우미. 1x1 유닛, 가운데가 원점.</summary>
    public static class JCY_FxQuad
    {
        private static Mesh _mesh;

        public static Mesh Mesh
        {
            get
            {
                if (_mesh != null) return _mesh;
                _mesh = new Mesh { name = "JCY_FxQuad" };
                _mesh.vertices = new[]
                {
                    new Vector3(-0.5f, -0.5f, 0f), new Vector3(0.5f, -0.5f, 0f),
                    new Vector3(-0.5f, 0.5f, 0f), new Vector3(0.5f, 0.5f, 0f),
                };
                _mesh.uv = new[] { new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 1), new Vector2(1, 1) };
                _mesh.triangles = new[] { 0, 2, 1, 2, 3, 1 };
                _mesh.RecalculateBounds();
                _mesh.hideFlags = HideFlags.DontSave;
                return _mesh;
            }
        }

        /// <summary>쿼드 렌더러가 달린 오브젝트를 만든다.</summary>
        public static MeshRenderer Create(string name, Transform parent, Material material, string sortingLayerName, int sortingOrder)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<MeshFilter>().sharedMesh = Mesh;
            var renderer = go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.sortingLayerName = sortingLayerName;
            renderer.sortingOrder = sortingOrder;
            return renderer;
        }
    }
}
