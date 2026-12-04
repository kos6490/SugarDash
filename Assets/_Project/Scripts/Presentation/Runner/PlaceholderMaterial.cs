using UnityEngine;

namespace SugarDash.Presentation.Runner
{
    /// <summary>
    /// 코드로 만드는 기본 도형(GameObject.CreatePrimitive)에 붙이는 URP 재질.
    /// 빌드에서는 CreatePrimitive가 옛 기본 재질을 붙여 URP에서 분홍색으로 보이므로, 이 재질로 바꿔 붙인다.
    /// 재질 파일은 Assets/_Project/Resources/PlaceholderLit.mat(URP Lit)이고, Resources 폴더라 빌드에 늘 들어간다.
    /// </summary>
    public static class PlaceholderMaterial
    {
        public const string ResourcePath = "PlaceholderLit";

        private static Material _base;

        /// <summary>기본 도형 재질. 파일이 없으면 null(그때는 CreatePrimitive의 재질을 그대로 쓴다).</summary>
        public static Material Base
        {
            get
            {
                if (_base == null) _base = Resources.Load<Material>(ResourcePath);
                return _base;
            }
        }

        /// <summary>renderer에 기본 도형 재질을 붙인다. 재질 파일이 없으면 그대로 둔다.</summary>
        public static void Apply(Renderer renderer)
        {
            var material = Base;
            if (renderer != null && material != null) renderer.sharedMaterial = material;
        }
    }
}
