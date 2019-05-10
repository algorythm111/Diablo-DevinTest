using EM.Tests.UI.Model.Diablo.Settings.Company;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System.Linq;
using EM.Tests.Core;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Settings.Company
{
    public class CompanyBrokersTests : BaseDiabloTest
    {
        [Priority(4)]
        [Test]
        public void CompanyGeneralUpdateFixSettings_TC18459()
        {
            const string participantTaxLocation = "Business/Work Address";
            const string fixSecurityId = "STWD";
            const string participantTaxLocation2 = "Residence Address";
            const string fixSecurityId2 = "ABCD";

            CompanyGeneral.Reload();
            CompanyGeneral.SelectParticipantTaxLocation(participantTaxLocation);
            CompanyGeneral.SelectFixSecurityId(fixSecurityId);
            CompanyGeneral.Actions.SaveAndExit();

            CompanyGeneral.Load();
            Assert.That(CompanyGeneral.ParticipantTaxLocation, Is.EqualTo(participantTaxLocation));
            Assert.That(CompanyGeneral.FixTicker, Is.EqualTo(fixSecurityId));

            CompanyGeneral.SelectParticipantTaxLocation(participantTaxLocation2);
            CompanyGeneral.SelectFixSecurityId(fixSecurityId2);
            CompanyGeneral.Actions.SaveAndExit();

            CompanyGeneral.Load();
            Assert.That(CompanyGeneral.ParticipantTaxLocation, Is.EqualTo(participantTaxLocation2));
            Assert.That(CompanyGeneral.FixTicker, Is.EqualTo(fixSecurityId2));
        }

        [Priority(4)]
        [Test]
        // Bug 29486:UX - Company Info Broker Company not saving in Diablo but saves in Legacy -- fixed
        public void CompanyBrokersAddBroker_TC18460()
        {
            string brokerName = TestData.Broker.BofAMerrillLynchTheEnsignGroup;

            CompanyBrokers.Reload();
            CompanyBrokers.AddBroker(brokerName);
            CompanyBrokers.Actions.Save().Close();

            TestTemporaryEntities.QueueDisposal(c =>
            {
                var company = c.GetCompany(CompanyId);
                company.CompanyBrokers = company.CompanyBrokers.Where(x => x.BrokerName != brokerName).ToList();
                c.UpdateCompany(company);
            });

            var brokerRecord = CompanyBrokers.Brokers.Single(x => x.BrokerName == brokerName);
            Assert.False(brokerRecord.Default16Sec);
            Assert.False(brokerRecord.DefaultNon16Sec);
            Assert.False(brokerRecord.Fix16Sec);
            Assert.False(brokerRecord.FixNon16Sec);
            Assert.False(brokerRecord.NonSds16Sec);
            Assert.False(brokerRecord.NonSdsNon16Sec);
            Assert.False(brokerRecord.Sds16Sec);
            Assert.False(brokerRecord.SdsNon16Sec);
        }

        [Priority(4)]
        [Test]
        // Bug 29486:UX - Company Info Broker Company not saving in Diablo but saves in Legacy -- fixed
        public void CompanyBrokersUpdateBrokerSettings_TC18461()
        {
            string brokerName = TestData.Broker.MerrillLynchTheFeldWeinsteinGroup;

            CompanyBrokers.Reload();
            if (CompanyBrokers.Brokers.Count(x => x.BrokerName == brokerName) == 1)
            {
                CompanyBrokers.Brokers.First(x => x.BrokerName == brokerName).BrokerSelected = true;
                CompanyBrokers.RemoveSelected();
                CompanyBrokers.Actions.Save().Close();
                CompanyBrokers.Reload();
            }
            try
            {
                CompanyBrokers.AddRecordClick();
                CompanyBrokers.SelectBroker(brokerName);
                var index = CompanyBrokers.Brokers.Count;
                CompanyBrokers.AddBroker();
                CompanyBrokers.Actions.Save().Close();
                Assert.That(brokerName, Is.EqualTo(CompanyBrokers.Brokers[index].BrokerName));
                Assert.False(CompanyBrokers.Brokers[index].Default16Sec);
                Assert.False(CompanyBrokers.Brokers[index].DefaultNon16Sec);
                Assert.False(CompanyBrokers.Brokers[index].Fix16Sec);
                Assert.False(CompanyBrokers.Brokers[index].FixNon16Sec);
                Assert.False(CompanyBrokers.Brokers[index].NonSds16Sec);
                Assert.False(CompanyBrokers.Brokers[index].NonSdsNon16Sec);
                Assert.False(CompanyBrokers.Brokers[index].Sds16Sec);
                Assert.False(CompanyBrokers.Brokers[index].SdsNon16Sec);
                CompanyBrokers.Brokers[index].Default16Sec = true;
                CompanyBrokers.Brokers[index].DefaultNon16Sec = true;
                CompanyBrokers.Brokers[index].Fix16Sec = true;
                CompanyBrokers.Brokers[index].FixNon16Sec = true;
                CompanyBrokers.Brokers[index].NonSds16Sec = true;
                CompanyBrokers.Brokers[index].NonSdsNon16Sec = true;
                CompanyBrokers.Brokers[index].Sds16Sec = true;
                CompanyBrokers.Brokers[index].SdsNon16Sec = true;
                CompanyBrokers.Actions.Save().Close();
                Assert.True(CompanyBrokers.Brokers[index].Default16Sec);
                Assert.True(CompanyBrokers.Brokers[index].DefaultNon16Sec);
                Assert.True(CompanyBrokers.Brokers[index].Fix16Sec);
                Assert.True(CompanyBrokers.Brokers[index].FixNon16Sec);
                Assert.True(CompanyBrokers.Brokers[index].NonSds16Sec);
                Assert.True(CompanyBrokers.Brokers[index].NonSdsNon16Sec);
                Assert.True(CompanyBrokers.Brokers[index].Sds16Sec);
                Assert.True(CompanyBrokers.Brokers[index].SdsNon16Sec);
            }
            finally
            {
                CompanyBrokers.Reload();
                if (CompanyBrokers.Brokers.Count(x => x.BrokerName == brokerName) == 1)
                {
                    CompanyBrokers.Brokers.First(x => x.BrokerName == brokerName).BrokerSelected = true;
                    CompanyBrokers.RemoveSelected();
                    CompanyBrokers.Actions.Save().Close();
                }
            }
        }

        [Test]
        [Priority(4)]
        // Bug 29486:UX - Company Info Broker Company not saving in Diablo but saves in Legacy -- fixed
        public void CompanyBrokersValidateCompanyTransactionDetails_TC18462()
        {
            string brokerName = TestData.Broker.MerrillLynchTheFeldWeinsteinGroup;

            CompanyBrokers.Reload();

            if (!CompanyBrokers.Brokers.Any(x => x.BrokerName == brokerName))
            {
                CompanyBrokers.AddRecordClick();
                CompanyBrokers.SelectBroker(brokerName);
                CompanyBrokers.AddBroker();
                CompanyBrokers.Actions.Save().Close();
            }
            CompanyBrokers.Load();
            CompanyBrokers.SelectBrokerCompany(brokerName);
            Assert.True(CompanyBrokers.CalculateSFCSection31FCC);
            Assert.That(CompanyBrokers.MaxValueAllowedSoldSharesFIX, Is.EqualTo("0"));
            Assert.That(CompanyBrokers.MinCommissionAmount, Is.EqualTo("0"));
            Assert.That(CompanyBrokers.MaxCommissionAmount, Is.EqualTo("0"));
            Assert.False(CompanyBrokers.DayLimitOrdersSupported);
            Assert.False(CompanyBrokers.DwacEligible);
            Assert.That(CompanyBrokers.DwacNumber, Is.EqualTo("0"));
            Assert.That(CompanyBrokers.DwacRequestTiming, Is.EqualTo("0"));
            Assert.That(CompanyBrokers.GtcOrderDays, Is.EqualTo("0"));
            Assert.That(CompanyBrokers.GtcOrderMonths, Is.EqualTo("0"));
            Assert.False(CompanyBrokers.GtcOrdersSupported);
        }

        [Test]
        [Priority(4)]
        public void CompanyBrokersRemoveBroker_TC18463()
        {
            string brokerName = TestData.Broker.MerrillLynchTheFeldWeinsteinGroup;

            CompanyBrokers.Reload();
            if (CompanyBrokers.Brokers.Count(x => x.BrokerName == brokerName) == 1)
            {
                CompanyBrokers.Brokers.First(x => x.BrokerName == brokerName).Checkbox.Select();
                CompanyBrokers.RemoveSelected();
                CompanyBrokers.Actions.Save().Close();
            }
            CompanyBrokers.AddBroker(brokerName);
            CompanyBrokers.Actions.Save<CompanyBrokers>();
            Assert.That(CompanyBrokers.Brokers.Where(x => x.BrokerName == brokerName), Has.Exactly(1).Items);

            CompanyBrokers.Brokers.Single(x => x.BrokerName == brokerName).Checkbox.Select();
            CompanyBrokers.RemoveSelected();
            CompanyBrokers.Actions.Save<CompanyBrokers>();
            Assert.That(CompanyBrokers.Brokers.Where(x => x.BrokerName == brokerName), Is.Empty);
        }
    }
}
