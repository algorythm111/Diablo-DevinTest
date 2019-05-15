using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.ServiceModel;
using EM.Tests.Baml.RetrieveMerrillInfoReference;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Enums;
using EM.Tests.Core.WebApi;
using Microsoft.VisualStudio.TestTools.Common;
using Microsoft.VisualStudio.TestTools.LoadTesting;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace EM.Tests.Baml.WcfLoadTests
{
    [TestClass]
    public class WcfLoadTestCalls
    {
        private const string COMPANYCODE = "RUSH";
        private const string CHANNEL = "Web";
        private const string PLANCODE = "ES1";
        //private const string PLANNAME = "RUSH ENTERPRISES";
        private const int PASTOFFERINGPERIODNUMBER = 2;
        private const int ACTIVEOFFERINGPERIODNUMBER = 7;

        private const string ContextKeyForParticipantEnrolledInPastOfferingPeriod = "participantEnrolledInPastOfferingPeriod";
        private const string ContextKeyForParticipantEnrolledInActiveOfferingPeriod = "participantEnrolledInActiveOfferingPeriod";

        private static readonly TestData testData = new TestData();

        private RetrieveMerrillInfoClient bamlClient;
        private string participantEnrolledInPastOfferingPeriod;
        private string participantEnrolledInActiveOfferingPeriod;

        public TestContext TestContext { get; set; }
        public LoadTestUserContext LoadTestUserContext => (LoadTestUserContext)TestContext.Properties["$LoadTestUserContext"];

        public WcfLoadTestCalls()
        {
        }

        [TestInitialize]
        public void TestInitialize()
        {
            EnvironmentManager.Instance.ChangeEnvironment((string)TestContext.Properties["TargetEnv"]);
            var binding = new WSHttpBinding(EnvironmentManager.Instance.TestingEnvironment.BindingConfiguration);
            var endpointAddress = new EndpointAddress(EnvironmentManager.Instance.TestingEnvironment.EndpointAddress);
            bamlClient = new RetrieveMerrillInfoClient(binding, endpointAddress);

            // This must be called after selecting the test environment
            testData.Initialize();

            if (LoadTestUserContext != null)
            {
                if (LoadTestUserContext.ContainsKey(ContextKeyForParticipantEnrolledInPastOfferingPeriod))
                    participantEnrolledInPastOfferingPeriod = (string)LoadTestUserContext[ContextKeyForParticipantEnrolledInPastOfferingPeriod];
                if (LoadTestUserContext.ContainsKey(ContextKeyForParticipantEnrolledInActiveOfferingPeriod))
                    participantEnrolledInActiveOfferingPeriod = (string)LoadTestUserContext[ContextKeyForParticipantEnrolledInActiveOfferingPeriod];
            }
            else
            {
                participantEnrolledInPastOfferingPeriod = PickRandom(testData.ParticipantsEnrolledInPastOfferingPeriod);
                participantEnrolledInActiveOfferingPeriod = PickRandom(testData.ParticipantsEnrolledInActiveOfferingPeriod);
                //participantEnrolledInPastOfferingPeriod = "781001572";
                //participantEnrolledInActiveOfferingPeriod = "781001572";
            }
        }

        [TestCleanup]
        public void TestCleanup()
        {
            bamlClient.Close();
        }

        [TestMethod]
        [TestCategory("LoadTest")]
        public void UserInitialize()
        {
            if (LoadTestUserContext != null)
            {
                LoadTestUserContext.Add(ContextKeyForParticipantEnrolledInPastOfferingPeriod, PickRandom(testData.ParticipantsEnrolledInPastOfferingPeriod));
                LoadTestUserContext.Add(ContextKeyForParticipantEnrolledInActiveOfferingPeriod, PickRandom(testData.ParticipantsEnrolledInActiveOfferingPeriod));
            }
        }

        [TestMethod]
        [TestCategory("LoadTest")]
        public void Noop()
        {
            string requestId = StaticRandom.GetString();
            string ErrorDescription;
            string RequestId1;
            string ResponseMessage;
            bool SystemError;
            DateTime TimeEnd;
            DateTime TimeStart;
            int result = bamlClient.Test(
                CHANNEL,
                0,
                requestId,
                out ErrorDescription,
                out RequestId1,
                out ResponseMessage,
                out SystemError,
                out TimeEnd,
                out TimeStart);

            RecordTransactionTime(TestContext.TestName, TimeStart, TimeEnd);
            Assert.AreEqual(0, result, ErrorDescription);
            Assert.AreEqual(false, SystemError);
            Assert.AreEqual(requestId, RequestId1);
        }

        [TestMethod]
        [TestCategory("LoadTest")]
        public void GetHolderAccount()
        {
            string RequestId = StaticRandom.GetString();
            int ErrorCode;
            string ErrorDescription;
            string SOLTRNInd;
            bool SystemError;
            DateTime TimeEnd;
            DateTime TimeStart;
            Award[] result = bamlClient.GetHolderAccount(
                CHANNEL,
                COMPANYCODE,
                participantEnrolledInPastOfferingPeriod,
                ref RequestId,
                out ErrorCode,
                out ErrorDescription,
                out SOLTRNInd,
                out SystemError,
                out TimeEnd,
                out TimeStart);

            RecordTransactionTime(TestContext.TestName, TimeStart, TimeEnd);
            Assert.AreEqual(0, ErrorCode, ErrorDescription);
            Assert.AreEqual(false, SystemError);
        }

        [TestMethod]
        [TestCategory("LoadTest")]
        public void GetOfferingsDetails()
        {
            string RequestId = StaticRandom.GetString();
            string ErrorDescription;
            OfferingsAward[] OfferingsAwards;
            bool SystemError;
            DateTime TimeEnd;
            DateTime TimeStart;
            int result = bamlClient.GetOfferingsDetails(
               CHANNEL,
               COMPANYCODE,
               participantEnrolledInPastOfferingPeriod,
               ref RequestId,
               out ErrorDescription,
               out OfferingsAwards,
               out SystemError,
               out TimeEnd,
               out TimeStart);

            RecordTransactionTime(TestContext.TestName, TimeStart, TimeEnd);
            Assert.AreEqual(0, result, ErrorDescription);
            Assert.AreEqual(false, SystemError);
        }

        //[TestMethod]
        [Ignore]
        public void GetPurchaseActivityForAllParticipants()
        {
            var logDirectory = Path.Combine(EnvironmentManager.Instance.CurrentDirectory, EnvironmentManager.Instance.LogsFolder);
            var logFileName = Path.Combine(logDirectory, "GetPurchaseActivityForAllParticipants.log");

            using (StreamWriter log = new StreamWriter(logFileName))
            {
                foreach (var participant in testData.ParticipantsEnrolledInPastOfferingPeriod)
                {
                    string RequestId = StaticRandom.GetString();
                    DateTime DateFrom = new DateTime(2010, 1, 1);
                    DateTime DateTo = new DateTime(2020, 1, 1);
                    int LastItem = 0;
                    int MaxNoOfItems = 10000;
                    string TransactionType = "A"; // "A" means All
                    string ErrorDescription;
                    string MoreItems;
                    PurchaseActivityAward[] PurchaseActivityAwards;
                    bool SystemError;
                    DateTime TimeEnd;
                    DateTime TimeStart;
                    int result = bamlClient.GetPurchaseActivity(
                               CHANNEL,
                               PLANCODE,
                               COMPANYCODE,
                               DateFrom,
                               DateTo,
                               LastItem,
                               MaxNoOfItems,
                               participant,
                               ref RequestId,
                               TransactionType,
                               out ErrorDescription,
                               out MoreItems,
                               out PurchaseActivityAwards,
                               out SystemError,
                               out TimeEnd,
                               out TimeStart);

                    RecordTransactionTime(TestContext.TestName, TimeStart, TimeEnd);
                    log.WriteLine(
                        participant + "\t" +
                        (TimeEnd - TimeStart).TotalMilliseconds.ToString("0.000") + "\t" +
                        ErrorDescription + "\t" +
                        PurchaseActivityAwards.Length.ToString() + ": " + string.Join(", ", PurchaseActivityAwards.OrderBy(a => a.Date).Select(a => a.Date.ToShortDateString() + "/" + a.Amount)));
                    Assert.AreEqual(0, result, ErrorDescription);
                    Assert.AreEqual(false, SystemError);
                }
            }
        }

        [TestMethod]
        [TestCategory("LoadTest")]
        public void GetPurchaseActivity()
        {
            string RequestId = StaticRandom.GetString();
            DateTime DateFrom = new DateTime(2010, 1, 1);
            DateTime DateTo = new DateTime(2020, 1, 1);
            int LastItem = 0;
            int MaxNoOfItems = 25;
            string TransactionType = "A"; // "A" means All
            string ErrorDescription;
            string MoreItems;
            PurchaseActivityAward[] PurchaseActivityAwards;
            bool SystemError;
            DateTime TimeEnd;
            DateTime TimeStart;
            int result = bamlClient.GetPurchaseActivity(
                       CHANNEL,
                       PLANCODE,
                       COMPANYCODE,
                       DateFrom,
                       DateTo,
                       LastItem,
                       MaxNoOfItems,
                       participantEnrolledInPastOfferingPeriod,
                       ref RequestId,
                       TransactionType,
                       out ErrorDescription,
                       out MoreItems,
                       out PurchaseActivityAwards,
                       out SystemError,
                       out TimeEnd,
                       out TimeStart);

            RecordTransactionTime(TestContext.TestName, TimeStart, TimeEnd);
            Assert.AreEqual(0, result, ErrorDescription);
            Assert.AreEqual(false, SystemError);
        }

        [TestMethod]
        [TestCategory("LoadTest")]
        public void AwardInstruction()
        {
            string RequestId = StaticRandom.GetString();
            bool AllowPercentageElection;
            decimal AmountInLocalCurrency;
            decimal AnnualSalary;
            string AwardCurrencyCode;
            int AwardCurrencyPrecision;
            DateTime AwardDate;
            int AwardID1;
            decimal AwardPrice;
            string Description;
            string ElectionOption;
            decimal ElectionPercentage;
            decimal ElectionShares;
            DateTime EnrolmentEndDate;
            int ErrorCode;
            string ErrorDescription;
            string LumpSumChoice;
            string LumpSumElection;
            decimal MaxAmount;
            decimal MaxPercentage;
            decimal MaxShares;
            decimal MinAmount;
            decimal MinPercentage;
            decimal MinShares;
            decimal MultipleAmount;
            decimal MultiplePercent;
            decimal MultipleShares;
            int SharesPrecision;
            bool SystemError;
            DateTime TimeEnd;
            DateTime TimeStart;
            bool result = bamlClient.AwardInstruction(
                        ACTIVEOFFERINGPERIODNUMBER,
                        CHANNEL,
                        COMPANYCODE,
                        participantEnrolledInActiveOfferingPeriod,
                        ref RequestId,
                        out AllowPercentageElection,
                        out AmountInLocalCurrency,
                        out AnnualSalary,
                        out AwardCurrencyCode,
                        out AwardCurrencyPrecision,
                        out AwardDate,
                        out AwardID1,
                        out AwardPrice,
                        out Description,
                        out ElectionOption,
                        out ElectionPercentage,
                        out ElectionShares,
                        out EnrolmentEndDate,
                        out ErrorCode,
                        out ErrorDescription,
                        out LumpSumChoice,
                        out LumpSumElection,
                        out MaxAmount,
                        out MaxPercentage,
                        out MaxShares,
                        out MinAmount,
                        out MinPercentage,
                        out MinShares,
                        out MultipleAmount,
                        out MultiplePercent,
                        out MultipleShares,
                        out SharesPrecision,
                        out SystemError,
                        out TimeEnd,
                        out TimeStart);

            RecordTransactionTime(TestContext.TestName, TimeStart, TimeEnd);
            Assert.AreEqual(0, ErrorCode, ErrorDescription);
            Assert.AreEqual(false, SystemError);
        }

        [TestMethod]
        [TestCategory("LoadTest")]
        public void AwardEstimation()
        {
            string RequestId = StaticRandom.GetString();
            string ElectionOption = "Percentage";
            decimal ElectionValue = 5;
            bool LumpSumPayment = false;
            string AwardCurrencyCode;
            int AwardCurrencyPrecision;
            int AwardID1;
            decimal ElectionPercentage;
            decimal ElectionShares;
            int ErrorCode;
            string ErrorDescription;
            bool LumpSumElection;
            int SharesPrecision;
            bool SystemError;
            DateTime TimeEnd;
            DateTime TimeStart;
            decimal result = bamlClient.AwardEstimation(
                        ACTIVEOFFERINGPERIODNUMBER,
                        CHANNEL,
                        COMPANYCODE,
                        ref ElectionOption,
                        ElectionValue,
                        LumpSumPayment,
                        participantEnrolledInActiveOfferingPeriod,
                        ref RequestId,
                        out AwardCurrencyCode,
                        out AwardCurrencyPrecision,
                        out AwardID1,
                        out ElectionPercentage,
                        out ElectionShares,
                        out ErrorCode,
                        out ErrorDescription,
                        out LumpSumElection,
                        out SharesPrecision,
                        out SystemError,
                        out TimeEnd,
                        out TimeStart);

            RecordTransactionTime(TestContext.TestName, TimeStart, TimeEnd);
            Assert.AreEqual(0, ErrorCode, ErrorDescription);
            Assert.AreEqual(false, SystemError);
        }

        [TestMethod]
        [TestCategory("LoadTest")]
        public void RetrieveSolicitationDetails()
        {
            string RequestId = StaticRandom.GetString();
            string ErrorDescription;
            Lot[] Lots;
            bool SystemError;
            DateTime TimeEnd;
            DateTime TimeStart;
            int result = bamlClient.RetrieveSolicitationDetails(
               CHANNEL,
               COMPANYCODE,
               participantEnrolledInPastOfferingPeriod,
               ref RequestId,
               out ErrorDescription,
               out Lots,
               out SystemError,
               out TimeEnd,
               out TimeStart);

            RecordTransactionTime(TestContext.TestName, TimeStart, TimeEnd);
            Assert.AreEqual(0, result, ErrorDescription);
            Assert.AreEqual(false, SystemError);
        }

        [TestMethod]
        [TestCategory("LoadTest")]
        public void GetClassCodeInfo()
        {
            string RequestId = StaticRandom.GetString();
            int ErrorCode;
            string ErrorDescription;
            bool SystemError;
            DateTime TimeEnd;
            DateTime TimeStart;
            ClassItem[] result = bamlClient.GetClassCodeInfo(
                CHANNEL,
                COMPANYCODE,
                participantEnrolledInPastOfferingPeriod,
                ref RequestId,
                out ErrorCode,
                out ErrorDescription,
                out SystemError,
                out TimeEnd,
                out TimeStart);

            RecordTransactionTime(TestContext.TestName, TimeStart, TimeEnd);
            Assert.AreEqual(0, ErrorCode, ErrorDescription);
            Assert.AreEqual(false, SystemError);
        }

        [TestMethod]
        [TestCategory("LoadTest")]
        public void CancelEnrolmentDetails()
        {
            string RequestId = StaticRandom.GetString();
            string CancelChoice;
            int ErrorCode;
            string ErrorDescription;
            bool SystemError;
            DateTime TimeEnd;
            DateTime TimeStart;
            int result = bamlClient.CancelEnrolmentDetails(
                ACTIVEOFFERINGPERIODNUMBER,
                CHANNEL,
                COMPANYCODE,
                participantEnrolledInActiveOfferingPeriod,
                ref RequestId,
                out CancelChoice,
                out ErrorCode,
                out ErrorDescription,
                out SystemError,
                out TimeEnd,
                out TimeStart);

            RecordTransactionTime(TestContext.TestName, TimeStart, TimeEnd);
            Assert.AreEqual(0, ErrorCode, ErrorDescription);
            Assert.AreEqual(false, SystemError);
        }

        [TestMethod]
        [TestCategory("LoadTest")]
        public void SuspendResumeEnrolmentDetails()
        {
            string RequestId = StaticRandom.GetString();
            int ErrorCode;
            string ErrorDescription;
            string SuspendChoice;
            bool SystemError;
            DateTime TimeEnd;
            DateTime TimeStart;
            int result = bamlClient.SuspendResumeEnrolmentDetails(
                ACTIVEOFFERINGPERIODNUMBER,
                CHANNEL,
                COMPANYCODE,
                participantEnrolledInActiveOfferingPeriod,
                ref RequestId,
                out ErrorCode,
                out ErrorDescription,
                out SuspendChoice,
                out SystemError,
                out TimeEnd,
                out TimeStart);

            RecordTransactionTime(TestContext.TestName, TimeStart, TimeEnd);
            Assert.AreEqual(0, ErrorCode, ErrorDescription);
            Assert.AreEqual(false, SystemError);
        }

        private void RecordTransactionTime(string transactionName, DateTime timeStart, DateTime timeEnd)
        {
            if (timeStart.Kind == DateTimeKind.Unspecified)
            {
                TimeZoneInfo timeZone = TimeZoneInfo.FindSystemTimeZoneById("Pacific Standard Time");
                timeStart = TimeZoneInfo.ConvertTime(timeStart, timeZone, TimeZoneInfo.Local);
            }

            Trace.WriteLine($"{transactionName} : timeStart = {timeStart}; timeEnd = {timeEnd}; Duration = {timeEnd - timeStart}");

            if (TestContext.Properties.Contains("$LoadTestUserContext"))
            {
                var completedTimers = (List<TimerResult>)TestContext.GetType().GetField("m_completedTimers",
                    BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance).GetValue(TestContext);
                completedTimers.Add(new TimerResult(transactionName)
                {
                    StartTime = timeStart,
                    Duration = timeEnd - timeStart
                });
            }
            else
            {
                TestContext.WriteLine($"[RecordTransactionTime] timeStart = {timeStart}; timeEnd = {timeEnd}");
            }
        }

        private static T PickRandom<T>(IList<T> list) => list[StaticRandom.GetInt(0, list.Count)];
        private static T PickRandom<T>(IReadOnlyList<T> list) => list[StaticRandom.GetInt(0, list.Count)];

        private class TestData
        {
            private const int COMPANYID = 664651;
            private const int PASTOFFERINGPERIODID = 551465;
            private const int ACTIVEOFFERINGPERIODID = 561524;

            private bool isInitialized = false;

            private List<string> participantsEnrolledInPastOfferingPeriod;
            private List<string> participantsEnrolledInActiveOfferingPeriod;

            public IReadOnlyList<string> ParticipantsEnrolledInPastOfferingPeriod => participantsEnrolledInPastOfferingPeriod.AsReadOnly();
            public IReadOnlyList<string> ParticipantsEnrolledInActiveOfferingPeriod => participantsEnrolledInActiveOfferingPeriod.AsReadOnly();

            public void Initialize()
            {
                lock (this)
                {
                    if (!isInitialized)
                    {
                        var esppApiClient = WebApiClient.Login(EnvironmentManager.Instance.MultipleRolesRW.Name, EnvironmentManager.Instance.MultipleRolesRW.Password, (int)LoginRole.ESPPPlanAdmin, COMPANYID);
                        participantsEnrolledInPastOfferingPeriod = esppApiClient.GetOfferingPeriodEnrollmentsList(PASTOFFERINGPERIODID).Select(x => x.EquityholderCode).ToList();
                        participantsEnrolledInActiveOfferingPeriod = esppApiClient.GetOfferingPeriodEnrollmentsList(ACTIVEOFFERINGPERIODID).Where(x => x.Status == "Enrolled" && x.ContributionStatus == "Active").Select(x => x.EquityholderCode).ToList();
                        isInitialized = true;
                    }
                }
            }
        }
    }
}

