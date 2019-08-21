using EM.BusinessLogic.Equityholders.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Administration.Status;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Db;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Status
{
    [Category(TestCategory.BamlAndNonBaml)]
    public class UploadStatusTests : BaseDiabloTempCompanyTest
    {
        private string UploadPath;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            var host = new Uri(EnvironmentManager.Instance.AppServerUrl).Host;
            var company = ApiClient.GetCompany(CompanyId);
            UploadPath = $"\\\\{host}\\SecureFTP\\{company.ClientCompanyId}";

            Assert.That(Db.GetActiveServices(EnvironmentManager.Instance.TestingEnvironment.DefaultSchema), Does.Contain("MOVERSERVICE"), "Mover Service is not active");
            Assert.That(Db.GetActiveServices(EnvironmentManager.Instance.TestingEnvironment.DefaultSchema), Does.Contain("IMIIMPORTER1").Or.Contain("IMIIMPORTER2").Or.Contain("IMIIMPORTER3").Or.Contain("IMIIMPORTER4"), "Importer Service is not active");

            //try
            //{
            Directory.CreateDirectory(UploadPath);
            //}
            //catch (IOException e)
            //{
            //    Assert.Inconclusive(e.Message);
            //}
            FixtureTemporaryEntities.QueueDisposal(() => Directory.Delete(UploadPath, true));
        }

        [SetUp]
        public void SetUp()
        {
            var importLogIds = ApiClient.GetImportLogs().Select(l => l.Id);
            foreach (var id in importLogIds)
            {
                ApiClient.DeleteImportLogs(id).CheckSuccess();
            }

            UploadStatus.Reload();
            Assert.That(UploadStatus.Grid.Count, Is.Zero);
        }

        [Test]
        public void UploadingNewpartsTxt()
        {
            var lastName = GetNextName();
            var equityHolderCode = "bot" + lastName;
            var hireDate = DateTime.Today.AddYears(-20);

            var lineToImport = NewpartsLine(equityHolderCode, "bot", lastName, "CA", "USA", "E", hireDate.ToString("MM'/'dd'/'yyyy"), "Payment");
            UploadAndWaitForStatus("newparts.txt", lineToImport);

            var row = UploadStatus.Grid.GetRow(0);
            Assert.Multiple(() =>
            {
                Assert.That(row[UploadStatus.Column.ErrorTypes], Is.Empty, "ErrorTypes");
                Assert.That(row[UploadStatus.Column.RecordsReadFromFile], Is.EqualTo("1"), "RecordsReadFromFile");
                Assert.That(row[UploadStatus.Column.LoadingErrors], Is.EqualTo("0"), "LoadingErrors");
                Assert.That(row[UploadStatus.Column.RecordsProcessed], Is.EqualTo("1"), "RecordsProcessed");
                Assert.That(row[UploadStatus.Column.RecordsRejected], Is.EqualTo("0"), "RecordsRejected");
                Assert.That(row[UploadStatus.Column.TotalErrors], Is.EqualTo("0"), "TotalErrors");
            });

            var equityHolder = ApiClient.GetEquityHolderByCode(equityHolderCode);
            TestTemporaryEntities.QueueDisposal(() => ApiClient.DeleteEquityHolder(equityHolder.Id));
            Assert.That(equityHolder.LastName, Is.EqualTo(lastName));
            Assert.That(equityHolder.EquityHolderCompanyInfo.HireDate, Is.EqualTo(hireDate));
        }

        [Test]
        public void UploadingNewpartsTxtWithError()
        {
            var lastName = GetNextName();
            var hireDate = DateTime.Today.AddYears(-20);

            var lineToImport = NewpartsLine("", "bot", lastName, "CA", "USA", "E", hireDate.ToString("MM'/'dd'/'yyyy"), "Payment");
            UploadAndWaitForStatus("newparts.txt", lineToImport);

            var row = UploadStatus.Grid.GetRow(0);
            Assert.Multiple(() =>
            {
                Assert.That(row[UploadStatus.Column.ErrorTypes], Is.EqualTo("M"), "ErrorTypes");
                Assert.That(row[UploadStatus.Column.RecordsReadFromFile], Is.EqualTo("1"), "RecordsReadFromFile");
                Assert.That(row[UploadStatus.Column.LoadingErrors], Is.EqualTo("0"), "LoadingErrors");
                Assert.That(row[UploadStatus.Column.RecordsProcessed], Is.EqualTo("1"), "RecordsProcessed");
                Assert.That(row[UploadStatus.Column.RecordsRejected], Is.EqualTo("1"), "RecordsRejected");
                Assert.That(row[UploadStatus.Column.TotalErrors], Is.EqualTo("1"), "TotalErrors");
            });
        }

        [Test]
        public void DeletingUploadLog()
        {
            var lastName = GetNextName();
            var equityHolderCode = "bot" + lastName;
            var hireDate = DateTime.Today.AddYears(-20);

            var lineToImport = NewpartsLine(equityHolderCode, "bot", lastName, "CA", "USA", "E", hireDate.ToString("MM'/'dd'/'yyyy"), "Payment");
            UploadAndWaitForStatus("newparts.txt", lineToImport);

            var equityHolder = ApiClient.GetEquityHolderByCode(equityHolderCode);
            TestTemporaryEntities.QueueDisposal(() => ApiClient.DeleteEquityHolder(equityHolder.Id));

            Assert.That(UploadStatus.Grid.Count, Is.EqualTo(1));
            UploadStatus.DeleteUploadLog(0);
            Assert.That(UploadStatus.Grid.Count, Is.EqualTo(0));
        }

        [Test]
        public void UploadingEqhcodesTxt_TC37737()
        {
            const int numCodes = 12;
            var codes1 = Enumerable.Range(0, numCodes).Select(x => GetNextName()).ToList();
            var codes2 = Enumerable.Range(0, numCodes).Select(x => GetNextName()).ToList();
            codes1[10] = "Y";
            codes2[10] = "N";

            var equityHolder1 = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder1.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder1);

            var equityHolder2 = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder2.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder2);

            var linesToImport = EqhcodesLine(equityHolder1.EquityHolderCode, codes1) + Environment.NewLine + EqhcodesLine(equityHolder2.EquityHolderCode, codes2);
            UploadAndWaitForStatus("eqhcodes.txt", linesToImport);

            var row = UploadStatus.Grid.GetRow(0);
            Assert.Multiple(() =>
            {
                Assert.That(row[UploadStatus.Column.ErrorTypes], Is.Empty, "ErrorTypes");
                Assert.That(row[UploadStatus.Column.RecordsReadFromFile], Is.EqualTo("2"), "RecordsReadFromFile");
                Assert.That(row[UploadStatus.Column.LoadingErrors], Is.EqualTo("0"), "LoadingErrors");
                Assert.That(row[UploadStatus.Column.RecordsProcessed], Is.EqualTo("2"), "RecordsProcessed");
                Assert.That(row[UploadStatus.Column.RecordsRejected], Is.EqualTo("0"), "RecordsRejected");
                Assert.That(row[UploadStatus.Column.TotalErrors], Is.EqualTo("0"), "TotalErrors");
            });

            var participantPage = new ParticipantDetailsProfile(Driver, equityHolder1.Id, SecuredPage).Load();
            Assert.That(participantPage.UserDefinedFields.Take(numCodes), Is.EqualTo(codes1));

            participantPage = new ParticipantDetailsProfile(Driver, equityHolder2.Id, SecuredPage).Load();
            Assert.That(participantPage.UserDefinedFields.Take(numCodes), Is.EqualTo(codes2));
        }

        [Test]
        public void UploadingGrantcodesTxt_TC37737()
        {
            const int numCodes = 10;
            var codes = Enumerable.Range(0, numCodes).Select(x => GetNextName()).ToList();

            var equityHolder = FixtureEntityBin.EquityHolder.BusinessObject;
            var plan = ApiClient.GetPlan(FixtureEntityBin.Plan.BusinessObject.Id);

            var award = AwardFactory.CreatePSSM(equityHolder.Id, plan.Id, FixtureEntityBin.VestingTemplateCliff.BusinessObject.Id, DateTime.Today.AddMonths(-2));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var lineToImport = GrantcodesLine(equityHolder.EquityHolderCode, plan.SequenceNumber.ToString(), award.AwardNumber, "PSS", award.GrantDate, codes);
            UploadAndWaitForStatus("grantcodes.txt", lineToImport);

            var row = UploadStatus.Grid.GetRow(0);
            Assert.Multiple(() =>
            {
                Assert.That(row[UploadStatus.Column.ErrorTypes], Is.Empty, "ErrorTypes");
                Assert.That(row[UploadStatus.Column.RecordsReadFromFile], Is.EqualTo("1"), "RecordsReadFromFile");
                Assert.That(row[UploadStatus.Column.LoadingErrors], Is.EqualTo("0"), "LoadingErrors");
                Assert.That(row[UploadStatus.Column.RecordsProcessed], Is.EqualTo("1"), "RecordsProcessed");
                Assert.That(row[UploadStatus.Column.RecordsRejected], Is.EqualTo("0"), "RecordsRejected");
                Assert.That(row[UploadStatus.Column.TotalErrors], Is.EqualTo("0"), "TotalErrors");
            });

            var grantPage = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage).Load();
            Assert.That(grantPage.UserDefinedFields.Take(numCodes), Is.EqualTo(codes));
        }

        [Test]
        public void UploadStatusErrorDetail()
        {
            string equityHolderCodeDuplicate = GetNextName();
            string equityHolderCodeValid = GetNextName();
            string equityHolderCodeNoCountry = GetNextName();
            string equityHolderCodeInvalidHireDate = GetNextName();
            string equityHolderCodeMultipleErrors = GetNextName();

            var linesToImport =
                NewpartsLine(equityHolderCodeValid, "bot", GetNextName(), "CA", "USA", "E", "01/01/2001", "Payment") + Environment.NewLine +
                NewpartsLine("", "bot", GetNextName(), "CA", "USA", "E", "01/01/2001", "Payment") + Environment.NewLine +
                NewpartsLine(equityHolderCodeNoCountry, "bot", GetNextName(), "CA", "", "E", "01/01/2001", "Payment") + Environment.NewLine +
                NewpartsLine(equityHolderCodeInvalidHireDate, "bot", GetNextName(), "CA", "USA", "E", "99/99/9999", "Payment") + Environment.NewLine +
                NewpartsLine(equityHolderCodeDuplicate, "bot", GetNextName(), "CA", "USA", "E", "01/01/2001", "Payment") + Environment.NewLine +
                NewpartsLine(equityHolderCodeDuplicate, "bot", GetNextName(), "CA", "USA", "E", "01/01/2001", "Payment") + Environment.NewLine +
                NewpartsLine(equityHolderCodeMultipleErrors, "", "", "", "", "", "", "");
            UploadAndWaitForStatus("newparts.txt", linesToImport);

            UploadStatus.Grid.SelectRow(0);
            var errorModal = UploadStatus.Actions.ShowErrors();
            var errors = errorModal.GetErrors();

            Assert.That(errors[equityHolderCodeDuplicate], Does.Contain(UploadStatusErrorDetailModal.Column.EqtyhldrAlreadyExists));
            Assert.That(errors, Does.Not.Contain(equityHolderCodeValid));
            Assert.That(errors[""], Does.Contain(UploadStatusErrorDetailModal.Column.MissingEquityholderCode));
            Assert.That(errors[equityHolderCodeNoCountry], Does.Contain(UploadStatusErrorDetailModal.Column.MissingCountry));
            Assert.That(errors[equityHolderCodeInvalidHireDate], Does.Contain(UploadStatusErrorDetailModal.Column.InvalidHireDate));
            Assert.That(errors[equityHolderCodeMultipleErrors], Is.SupersetOf(new[] { UploadStatusErrorDetailModal.Column.MissingFirstLastOrOwnerName, UploadStatusErrorDetailModal.Column.MissingState, UploadStatusErrorDetailModal.Column.MissingCountry, UploadStatusErrorDetailModal.Column.MissingExerciseTaxTreatmentId }));
            errorModal.Close();
        }

        [Test]
        [Priority(2)]
        public void ClickingOnFileNameOpensUploadDataDetail_TC18950()
        {
            string equityHolderCodeInvalidHireDate = GetNextName();

            var linesToImport = NewpartsLine(equityHolderCodeInvalidHireDate, "bot", GetNextName(), "CA", "USA", "E", "99/99/9999", "Payment");
            UploadAndWaitForStatus("newparts.txt", linesToImport);

            UploadStatus.Grid.ClickOnCell(UploadStatus.Column.FileName, 0);
            new UploadStatusDataDetailModal(Driver).Load();
        }

        [Test]
        [Priority(2)]
        public void ClickingOnErrorTypesOpensUploadErrorDetail_TC18950()
        {
            string equityHolderCodeInvalidHireDate = GetNextName();

            var linesToImport = NewpartsLine(equityHolderCodeInvalidHireDate, "bot", GetNextName(), "CA", "USA", "E", "99/99/9999", "Payment");
            UploadAndWaitForStatus("newparts.txt", linesToImport);

            UploadStatus.Grid.ClickOnCell(UploadStatus.Column.ErrorTypes, 0);
            new UploadStatusErrorDetailModal(Driver).Load();
        }

        [Test]
        [Priority(2)]
        public void UploadStatusDateTimeFormat_TC18949()
        {
            string equityHolderCodeInvalidHireDate = GetNextName();

            var linesToImport = NewpartsLine(equityHolderCodeInvalidHireDate, "bot", GetNextName(), "CA", "USA", "E", "99/99/9999", "Payment");
            UploadAndWaitForStatus("newparts.txt", linesToImport);

            UploadStatus.Load();
            var startTime = DiabloHelper.ParseDateTime(UploadStatus.Grid.GetColumn(UploadStatus.Column.StartTime).Single());
            var endTime = DiabloHelper.ParseDateTime(UploadStatus.Grid.GetColumn(UploadStatus.Column.EndTime).Single());
            Assert.That(startTime.Date, Is.EqualTo(DateTime.Today));
            Assert.That(endTime.Date, Is.EqualTo(DateTime.Today));
        }

        [Test]
        public void UploadStatusDataDetail()
        {
            string equityHolderCode1 = GetNextName();
            string lastName1 = GetNextName();
            string state = "CA";
            string country = "USA";
            string hireDate1 = "01/01/2001";
            string equityHolderCode2 = GetNextName();
            string hireDate2 = "99/99/9999";

            var linesToImport =
                NewpartsLine(equityHolderCode1, "bot", lastName1, state, country, "E", hireDate1, "Payment") + Environment.NewLine +
                NewpartsLine(equityHolderCode2, "bot", GetNextName(), state, country, "E", hireDate2, "Payment");
            UploadAndWaitForStatus("newparts.txt", linesToImport);

            UploadStatus.Grid.SelectRow(0);
            var uploadDataModal = UploadStatus.Actions.DisplayData();
            var rows = uploadDataModal.GetRows();
            var row1 = rows.Single(r => r[UploadStatusDataDetailModal.Column.ParticipantId] == equityHolderCode1);
            var row2 = rows.Single(r => r[UploadStatusDataDetailModal.Column.ParticipantId] == equityHolderCode2);
            Assert.That(row1[UploadStatusDataDetailModal.Column.ParticipantId], Is.EqualTo(equityHolderCode1));
            Assert.That(row1[UploadStatusDataDetailModal.Column.LastName], Is.EqualTo(lastName1));
            Assert.That(row1[UploadStatusDataDetailModal.Column.State], Is.EqualTo(state));
            Assert.That(row1[UploadStatusDataDetailModal.Column.Country], Is.EqualTo(country));
            Assert.That(row1[UploadStatusDataDetailModal.Column.HireDate], Is.EqualTo(hireDate1));
            Assert.That(row1[UploadStatusDataDetailModal.Column.Field], Is.Empty);
            Assert.That(row1[UploadStatusDataDetailModal.Column.Error], Is.Empty);
            Assert.That(row2[UploadStatusDataDetailModal.Column.ParticipantId], Is.EqualTo(equityHolderCode2));
            Assert.That(row2[UploadStatusDataDetailModal.Column.HireDate], Is.EqualTo(hireDate2));
            Assert.That(row2[UploadStatusDataDetailModal.Column.Field], Is.EqualTo(UploadStatusDataDetailModal.Column.HireDate));
            Assert.That(row2[UploadStatusDataDetailModal.Column.Error], Is.EqualTo("Invalid Datatype"));
            uploadDataModal.Close();
        }

        [Test]
        public void UploadingNewtxnsTxt()
        {
            var exerciseDate = DateTime.Today;
            var fmv = 23.4m;

            var vestingTemplate = VestingTemplateFactory.CreateOneMonth(GetNextName());
            vestingTemplate.Id = TestTemporaryEntities.CreateVestingTemplate(vestingTemplate);

            int equityHolderId = FixtureEntityBin.EquityHolder.BusinessObject.Id;
            var plan = ApiClient.GetPlan(FixtureEntityBin.Plan.BusinessObject.Id);

            var award = AwardFactory.CreateNQSO(equityHolderId, plan.Id, vestingTemplate.Id, DateTime.Today.AddMonths(-2));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var lineToImport = NewtxnsLine(plan.SequenceNumber.ToString(), award.AwardNumber, award.GrantDate, "N", exerciseDate, award.SharesGranted, "S", fmv);
            UploadAndWaitForStatus("newtxns.txt", lineToImport);

            var row = UploadStatus.Grid.GetRow(0);
            Assert.Multiple(() =>
            {
                Assert.That(row[UploadStatus.Column.ErrorTypes], Is.Empty, "ErrorTypes");
                Assert.That(row[UploadStatus.Column.RecordsReadFromFile], Is.EqualTo("1"), "RecordsReadFromFile");
                Assert.That(row[UploadStatus.Column.LoadingErrors], Is.EqualTo("0"), "LoadingErrors");
                Assert.That(row[UploadStatus.Column.RecordsProcessed], Is.EqualTo("1"), "RecordsProcessed");
                Assert.That(row[UploadStatus.Column.RecordsRejected], Is.EqualTo("0"), "RecordsRejected");
                Assert.That(row[UploadStatus.Column.TotalErrors], Is.EqualTo("0"), "TotalErrors");
            });

            var transactionPage = EquityTransactionsList.Load().OpenTransaction(award.AwardNumber);
            Assert.That(transactionPage.GrantNumber, Is.EqualTo(award.AwardNumber));
            Assert.That(transactionPage.ExerciseStatusAsEnum, Is.EqualTo(ExerciseStatus.Settled));
            Assert.That(transactionPage.ExerciseDateAsDateTime, Is.EqualTo(exerciseDate));
            Assert.That(transactionPage.FmvOnExerciseDateAsDecimal, Is.EqualTo(fmv));
        }

        [Test]
        public void ExportNewtxnsUploadErrors_TC31285()
        {
            var vestingTemplate = VestingTemplateFactory.CreateOneMonth(GetNextName());
            vestingTemplate.Id = TestTemporaryEntities.CreateVestingTemplate(vestingTemplate);

            int equityHolderId = FixtureEntityBin.EquityHolder.BusinessObject.Id;
            var plan = ApiClient.GetPlan(FixtureEntityBin.Plan.BusinessObject.Id);

            var award = AwardFactory.CreateNQSO(equityHolderId, plan.Id, vestingTemplate.Id, DateTime.Today.AddMonths(-2));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            award.PlanProvisionOverride.RequireExerciseApproval = true;
            ApiClient.UpdateAward(award);

            var lineToImport = NewtxnsLine(plan.SequenceNumber.ToString(), award.AwardNumber, award.GrantDate, "N", DateTime.Today, award.SharesGranted, "S", 23.4m);
            UploadAndWaitForStatus("newtxns.txt", lineToImport);

            UploadStatus.Grid.SelectRow(0);
            var errorModal = UploadStatus.Actions.ShowErrors();
            var exportedErrors = errorModal.Export();
            errorModal.Close();

            var errorMessages = exportedErrors.AsEnumerable().Select(r => r["Error Code"]);
            Assert.That(errorMessages, Has.Some.Contains("Approval is required before this exercise can be transacted or settled"));
        }

        [Test]
        [Priority(1)]
        public void UploadingHistoricalexTxtWithCachPaymentMethod_TC32381()
        {
            var exerciseDate = DateTime.Today;
            var fmv = 48;
            var price = 7;

            var vestingTemplate = VestingTemplateFactory.CreateOneMonth(GetNextName());
            vestingTemplate.Id = TestTemporaryEntities.CreateVestingTemplate(vestingTemplate);

            int equityHolderId = FixtureEntityBin.EquityHolder.BusinessObject.Id;
            var plan = ApiClient.GetPlan(FixtureEntityBin.Plan.BusinessObject.Id);

            var award = AwardFactory.CreateNQSO(equityHolderId, plan.Id, vestingTemplate.Id, DateTime.Today.AddMonths(-2));
            award.GrantPrice = price;
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var lineToImport = HistoricalexLine(plan.SequenceNumber.ToString(), award.AwardNumber, award.GrantDate, "N", exerciseDate, award.SharesGranted, fmv, (fmv - price) * award.SharesGranted, "S", "CASH", "CASH");
            UploadAndWaitForStatus("historicalex.txt", lineToImport);

            var row = UploadStatus.Grid.GetRow(0);
            Assert.Multiple(() =>
            {
                Assert.That(row[UploadStatus.Column.ErrorTypes], Is.Empty, "ErrorTypes");
                Assert.That(row[UploadStatus.Column.RecordsProcessed], Is.EqualTo("1"), "RecordsProcessed");
                Assert.That(row[UploadStatus.Column.TotalErrors], Is.EqualTo("0"), "TotalErrors");
            });

            var transactionPage = EquityTransactionsList.Load().OpenTransaction(award.AwardNumber);
            Assert.That(transactionPage.GrantPriceMethod, Is.Empty);
        }

        [Test]
        public void UploadingTerminationsTxt()
        {
            var terminationDate = DateTime.Today;

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var lineToImport = TerminationsLine(equityHolder.EquityHolderCode, terminationDate, "Voluntary");
            UploadAndWaitForStatus("terminations.txt", lineToImport);

            var row = UploadStatus.Grid.GetRow(0);
            Assert.That(row[UploadStatus.Column.RecordsUploaded], Is.EqualTo("1"), "RecordsUploaded");
            Assert.That(row[UploadStatus.Column.TotalErrors], Is.EqualTo("0"), "TotalErrors");

            var participantProfile = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage).Load();
            Assert.That(participantProfile.EquityHolderStatus, Is.EqualTo(EquityHolderStatus.Terminated));
            Assert.That(participantProfile.TerminationTypeAsEnum, Is.EqualTo(TermReason.Voluntary));
            Assert.That(participantProfile.HireDateAsDateTime, Is.EqualTo(terminationDate));
        }

        [Test]
        [Priority(2)]
        public void UploadingTerminationsTxtWithInvalidEquityHolderCode_TC22951()
        {
            var equityHolderCode = GetNextName();

            var lineToImport = TerminationsLine(equityHolderCode, DateTime.Today, "Voluntary");
            UploadAndWaitForStatus("terminations.txt", lineToImport);

            var row = UploadStatus.Grid.GetRow(0);
            Assert.That(row[UploadStatus.Column.RecordsProcessed], Is.EqualTo("1"), "RecordsProcessed");
            Assert.That(row[UploadStatus.Column.ErrorTypes], Is.EqualTo("F"), "ErrorTypes");

            UploadStatus.Grid.SelectRow(0);
            var errorModal = UploadStatus.Actions.ShowErrors();
            var errors = errorModal.GetErrors();
            Assert.That(errors[equityHolderCode], Is.EquivalentTo(new[] { UploadStatusErrorDetailModal.Column.MissingInvalidEquityholderCode }));
            errorModal.Close();

            var uploadDataModal = UploadStatus.Actions.DisplayData();
            var rows = uploadDataModal.GetRows();
            Assert.That(rows[0][UploadStatusDataDetailModal.Column.EquityHolderCode], Is.EqualTo(equityHolderCode));
            Assert.That(rows[0][UploadStatusDataDetailModal.Column.Key], Is.EqualTo(equityHolderCode));
            Assert.That(rows[0][UploadStatusDataDetailModal.Column.Field], Is.EqualTo("Equityholder Code"));
            Assert.That(rows[0][UploadStatusDataDetailModal.Column.Error], Is.EqualTo("Parent record not found"));
            uploadDataModal.Close();
        }

        [Test]
        [Priority(2)]
        public void RefreshUploadStatus_TC18984()
        {
            var lastName = GetNextName();
            var equityHolderCode = "bot" + lastName;

            UploadStatus.Load();
            Assert.That(UploadStatus.Grid.Count, Is.Zero);

            var lineToImport = NewpartsLine(equityHolderCode, "bot", lastName, "CA", "USA", "E", DateTime.Today.AddYears(-20).ToString("MM'/'dd'/'yyyy"), "Payment");
            Upload("newparts.txt", lineToImport);

            var wait = new WebDriverWait(Driver, TimeSpan.FromMinutes(2));
            wait.Message = "Upload record hasn't appeared in the grid";
            wait.Until(d =>
            {
                UploadStatus.Actions.Refresh();
                return UploadStatus.Grid.Count == 1;
            });
        }

        private void Upload(string templateFileName, string linesToImport)
        {
            var templateFilePath = EnvironmentManager.Instance.GetInputFile(templateFileName);
            var fileContents = File.ReadAllText(templateFilePath) + linesToImport;
            File.WriteAllText(UploadPath + "\\" + templateFileName, fileContents);
        }

        private void UploadAndWaitForStatus(string templateFileName, string linesToImport)
        {
            Upload(templateFileName, linesToImport);

            UploadStatus.Load();
            var wait = new WebDriverWait(Driver, TimeSpan.FromMinutes(2));
            wait.Message = "Upload record hasn't appeared in the grid";
            wait.Until(d =>
            {
                UploadStatus.Reload();
                return UploadStatus.Grid.Count == 1 && UploadStatus.Grid.GetRow(0)[UploadStatus.Column.EndTime] != "";
            });
        }

        private string NewpartsLine(
                string equityHolderCode,
                string firstName,
                string lastName,
                string state,
                string country,
                string employee,
                string hireDate,
                string exerciseTaxTreatment)
        {
            return $"{equityHolderCode}\t\t{firstName}\t\t{lastName}\t\t\t\t\t\t\t{state}\t\t{country}\t\t\t\t\t\t{employee}\t{hireDate}\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t{exerciseTaxTreatment}\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t";
        }

        private string NewtxnsLine(
                string planId,
                string grantNumber,
                DateTime grantDate,
                string grantType,
                DateTime exerciseDate,
                decimal sharesExercised,
                string exerciseStatus,
                decimal fmv)
        {
            return $"{planId}\t{grantNumber}\t{DiabloHelper.Date(grantDate)}\t{grantType}\t\t\t{DiabloHelper.Date(exerciseDate)}\t{sharesExercised}\t\t\t\t{exerciseStatus}\t{fmv}\t\tY\tHA\tCash\tCash\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t";
        }

        private string HistoricalexLine(
                string planId,
                string grantNumber,
                DateTime grantDate,
                string grantType,
                DateTime exerciseDate,
                decimal sharesExercised,
                decimal fmv,
                decimal ordinaryIncome,
                string exerciseStatus,
                string grantPaymentMethod,
                string taxPaymentMethod)
        {
            return $"{planId}\t{grantNumber}\t{DiabloHelper.Date(grantDate)}\t{grantType}\t\t\t\t{DiabloHelper.Date(exerciseDate)}\t{sharesExercised}\t\t\t\t{fmv}\t\t{ordinaryIncome}\t\t\t\t\t\t\t{exerciseStatus}\t\t{grantPaymentMethod}\t{grantPaymentMethod}\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t";
        }

        private string TerminationsLine(
                string equityHolderCode,
                DateTime terminationDate,
                string terminationCause)
        {
            return $"{equityHolderCode}\t{DiabloHelper.Date(terminationDate)}\t{terminationCause}";
        }

        private string EqhcodesLine(
                string equityHolderCode,
                IEnumerable<string> codes)
        {
            return equityHolderCode + "\t" + string.Join("\t", codes);
        }

        private string GrantcodesLine(
                string equityHolderCode,
                string planId,
                string grantNumber,
                string grantType,
                DateTime grantDate,
                IEnumerable<string> codes)
        {
            return $"{equityHolderCode}\t{planId}\t{grantNumber}\t{grantType}\t{DiabloHelper.Date(grantDate)}\t" + string.Join("\t", codes);
        }
    }
}
