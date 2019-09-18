using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Tests.Core;
using EM.Tests.Core.Db;
using EM.Tests.Core.Factory;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Misc.TemporaryCompany
{
    public class BamlBroker : BaseDiabloTempCompanyTest
    {
        private const string BrokerName = "BAML";
        private const string BrokerInterfaceCode = "Boomi";

        [Test]
        [Priority(2)]
        public void GrantCodesInExpenseAccrualReport_TC38331()
        {
            var grantCodeNames = Enumerable.Range(0, 10).Select(x => GetNextName()).ToArray();
            var grantCodes = Enumerable.Range(0, 10).Select(x => GetNextName()).ToArray();
            var participantCodeNames = Enumerable.Range(0, 12).Select(x => GetNextName()).ToArray();
            var participantCodes = Enumerable.Range(0, 12).Select(x => GetNextName()).ToArray();

            Db.AddBrokerConnector(CompanyId, BrokerName, BrokerInterfaceCode);

            CompanyGeneral.Load();
            CompanyGeneral.EnterGrantUDFs(grantCodeNames);
            CompanyGeneral.GrantFlagUDF[0].Select();
            CompanyGeneral.EnterParticipantUDFs(participantCodeNames);
            CompanyGeneral.Actions.Save();

            var award = AwardFactory.CreateNQSO(FixtureEntityBin.EquityHolder.BusinessObject.Id, FixtureEntityBin.Plan.BusinessObject.Id, FixtureEntityBin.VestingTemplateCliff.BusinessObject.Id, DateTime.Today);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var participantDetailsProfile = new ParticipantDetailsProfile(Driver, FixtureEntityBin.EquityHolder.Id, SecuredPage).Load();
            participantDetailsProfile.EnterUserDefinedFields(participantCodes);
            participantDetailsProfile.Actions.Save();

            var awardProfile = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage).Load();
            awardProfile.UserDefinedFieldCheckBox(0).Select();
            for (int i = 1; i < grantCodes.Count(); i++)
                awardProfile.EnterUserDefinedField(i, grantCodes[i]);
            awardProfile.Actions.Save();

            using (var reportData = ReportsManager.RunCsv(ReportsEnum.OptionAwardsExpenseAccrualbyAwardType))
            {
                Assert.That(reportData.Rows[0].StringField("GRANTCODE1"), Is.EqualTo("true"));
                for (int i = 1; i < grantCodes.Count(); i++)
                    Assert.That(reportData.Rows[0].StringField("GRANTCODE" + (i + 1)), Is.EqualTo(grantCodes[i]));
                for (int i = 0; i < 10; i++)
                    Assert.That(reportData.Rows[0].StringField("USERCODE" + (i + 1)), Is.EqualTo(participantCodes[i]));
            }
        }
    }
}
