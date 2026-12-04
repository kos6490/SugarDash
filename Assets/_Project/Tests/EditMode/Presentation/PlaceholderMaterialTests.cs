using NUnit.Framework;
using SugarDash.Presentation.Runner;

namespace SugarDash.Presentation.Tests
{
    public sealed class PlaceholderMaterialTests
    {
        [Test]
        public void Base_IsUrpMaterialInResources()
        {
            // 빌드에서 기본 도형이 분홍색으로 보이지 않으려면 URP 재질이 Resources에 있어야 한다.
            var material = PlaceholderMaterial.Base;
            Assert.IsNotNull(material, "Assets/_Project/Resources/PlaceholderLit.mat이 없다.");
            StringAssert.StartsWith("Universal Render Pipeline/", material.shader.name);
        }
    }
}
