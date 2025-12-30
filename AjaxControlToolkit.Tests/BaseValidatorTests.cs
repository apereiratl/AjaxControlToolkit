using NUnit.Framework;

namespace AjaxControlToolkit.Tests {

    [TestFixture]
    public class BaseValidatorTests {

        [Test]
        public void MaskedEditValidatorInheritance() {
            var validator = new MaskedEditValidator();
            Assert.That(typeof(System.Web.UI.WebControls.BaseValidator), Is.EqualTo(validator.GetType().BaseType));
        }
    }
}
