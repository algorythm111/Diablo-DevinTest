using EM.Tests.Core;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Misc
{
    [Category(TestCategory.BamlAndNonBaml)]
    public class ChangePassword : BaseDiabloTest
    {
        [Test]
        [Priority(1)]
        public void ChangePasswordDoesNotHangWhenSubmitWithNoData_TC31549()
        {
            DashboardPage.Load();
            var modal = NavBar.ChangePassword();
            modal.EnterLoginId(Username);
            modal.EnterCurrentPassword(string.Empty);
            modal.EnterNewPassword(string.Empty);
            modal.EnterConfirmPassword(string.Empty);

            var alert = modal.ChangePasswordExpectingError();
            Assert.That(alert.MessageText, Is.EqualTo("User not found or current password incorrect"));

            var fakeCurrentPassword = GetNextName();
            var fakeNewPassword = GetNextName();

            // test that input fiels a accesible by typing data
            modal.EnterLoginId(Username);
            modal.EnterCurrentPassword(fakeCurrentPassword);
            modal.EnterNewPassword(fakeNewPassword);
            modal.EnterConfirmPassword(fakeNewPassword);

            Assert.That(modal.LoginId, Is.EqualTo(Username));
            Assert.That(modal.CurrentPassword, Is.EqualTo(fakeCurrentPassword));
            Assert.That(modal.NewPassword, Is.EqualTo(fakeNewPassword));
            Assert.That(modal.ConfirmPassword, Is.EqualTo(fakeNewPassword));
        }
    }
}
