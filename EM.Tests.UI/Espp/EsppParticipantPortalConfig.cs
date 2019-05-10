using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Settings;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Espp
{
    [Category(TestCategory.BamlAndNonBaml)]
    public class EsppParticipantPortalConfig : BaseDiabloTest
    {
        public EsppParticipantPortalConfig()
            : base(LoginRole.ESPPPlanAdmin, true)
        {
        }

        [Test]
        [Priority(100)]
        public void EsppParticipantPortalConfigSave([Values(true, false)] bool showEsppElectionsWizardFlag)
        {
            var esppParticipantPortal = EsppApiClient.GetEsppParticipantPortal();
            EsppTestTemporaryEntities.QueueDisposal(c => c.UpdateParticipantPortal(esppParticipantPortal));

            EsppParticipantPortal.Reload();
            EsppParticipantPortal.SetShowEsppElectionWizard(showEsppElectionsWizardFlag);
            EsppParticipantPortal.Save();
            Assert.That(EsppParticipantPortal.ShowEsppElectionWizardSelected, Is.EqualTo(showEsppElectionsWizardFlag));
            EsppParticipantPortal.Reload();
            Assert.That(EsppParticipantPortal.ShowEsppElectionWizardSelected, Is.EqualTo(showEsppElectionsWizardFlag));
        }
    }
}
