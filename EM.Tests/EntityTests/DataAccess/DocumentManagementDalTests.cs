using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Common;
using EM.BusinessLogic.Interfaces.Translators;
using EM.DTO.Documents.Enums;
using EM.Entities;
using EM.Entities.Awards;
using EM.Entities.CompanyContacts;
using EM.Entities.DataAccess;
using EM.Entities.Equityholders;
using EM.Entities.Exercises;
using EM.Entities.Helpers;
using EM.Entities.Securities;
using EM.Entities.Taxes;
using EM.Entities.Users;
using FluentAssertions;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.EntityTests.DataAccess
{
    [Trait("TestCategory", "UnitTest")]
    public class DocumentManagementDalTests
    {
        public static IEnumerable<object[]> AttachedAttributeSelector_Should_SelectData_Datas()
        {
            return datas().Select(x => new object[] { x.recipientLinkType, x.companyContact, x.equityHolder, x.stockOptionExercise, x.rsAward, x.securityIssue, x.seedCapitalSecurityIssue, x.optionGrant, x.rsTaxableEvent, x.piuRepurchase, x.expectedAttachmentId, x.expectedSubCode });

            IEnumerable<(RecipientLinkType recipientLinkType,
            COMPANY_CONTACT companyContact,
            EMS_EQUITYHOLDER equityHolder,
            BS__EMS_STOCK_OPTION_EXERCISE stockOptionExercise,
            EMS_RS_AWARD rsAward,
            BS__EMS_SECURITY_ISSUE securityIssue,
            EMS_SEEDCAPITAL_SECURITY_ISSUE seedCapitalSecurityIssue,
            BS__EMS_OPTION_GRANT optionGrant,
            EMS_RS_TAXABLE_EVENT rsTaxableEvent,
            EMS_STOCK_REPURCHASE piuRepurchase,
            string expectedAttachmentId,
            string expectedSubCode)> datas()
            {
                yield return (
                    RecipientLinkType.CompanyContact,
                    new COMPANY_CONTACT() { EquityHolder = new EMS_EQUITYHOLDER() { FIRSTNAME = "fname", LASTNAME = "lname" } },
                    new EMS_EQUITYHOLDER() { },
                    new BS__EMS_STOCK_OPTION_EXERCISE() { },
                    new EMS_RS_AWARD() { },
                    new BS__EMS_SECURITY_ISSUE() { },
                    new EMS_SEEDCAPITAL_SECURITY_ISSUE() { },
                    new BS__EMS_OPTION_GRANT() { },
                    new EMS_RS_TAXABLE_EVENT() { },
                    new EMS_STOCK_REPURCHASE() { },
                    "lname, fname", null);
                yield return (
                    RecipientLinkType.CompanyContact,
                    new COMPANY_CONTACT() { ContactInfo = new BS__EMS_CONTACT_INFO() { FIRSTNAME = "fname", LASTNAME = "lname" } },
                    new EMS_EQUITYHOLDER() { },
                    new BS__EMS_STOCK_OPTION_EXERCISE() { },
                    new EMS_RS_AWARD() { },
                    new BS__EMS_SECURITY_ISSUE() { },
                    new EMS_SEEDCAPITAL_SECURITY_ISSUE() { },
                    new BS__EMS_OPTION_GRANT() { },
                    new EMS_RS_TAXABLE_EVENT() { },
                    new EMS_STOCK_REPURCHASE() { },
                    "lname, fname", null);
                yield return (
                    RecipientLinkType.EquityHolder,
                    new COMPANY_CONTACT() { },
                    new EMS_EQUITYHOLDER() { FIRSTNAME = "fname", LASTNAME = "lname" },
                    new BS__EMS_STOCK_OPTION_EXERCISE() { },
                    new EMS_RS_AWARD() { },
                    new BS__EMS_SECURITY_ISSUE() { },
                    new EMS_SEEDCAPITAL_SECURITY_ISSUE() { },
                    new BS__EMS_OPTION_GRANT() { },
                    new EMS_RS_TAXABLE_EVENT() { },
                    new EMS_STOCK_REPURCHASE() { },
                    "lname, fname", null);
                yield return (
                    RecipientLinkType.Exercise,
                    new COMPANY_CONTACT() { },
                    new EMS_EQUITYHOLDER() { },
                    new BS__EMS_STOCK_OPTION_EXERCISE() { EXERCISESEQUENCENO = 8, TRANSACTIONREFERENCEID = 3 },
                    new EMS_RS_AWARD() { },
                    new BS__EMS_SECURITY_ISSUE() { },
                    new EMS_SEEDCAPITAL_SECURITY_ISSUE() { },
                    new BS__EMS_OPTION_GRANT() { },
                    new EMS_RS_TAXABLE_EVENT() { },
                    new EMS_STOCK_REPURCHASE() { },
                    "3", null);
                yield return (
                    RecipientLinkType.RsAward,
                    new COMPANY_CONTACT() { },
                    new EMS_EQUITYHOLDER() { },
                    new BS__EMS_STOCK_OPTION_EXERCISE() { },
                    new EMS_RS_AWARD() { AWARDNUMBER = "award num", RESTRICTEDSTOCKTYPECODE = "SSAR" },
                    new BS__EMS_SECURITY_ISSUE() { },
                    new EMS_SEEDCAPITAL_SECURITY_ISSUE() { },
                    new BS__EMS_OPTION_GRANT() { },
                    new EMS_RS_TAXABLE_EVENT() { },
                    new EMS_STOCK_REPURCHASE() { },
                    "award num", AwardType.SSAR.ToString());
                yield return (
                    RecipientLinkType.RsAward,
                    new COMPANY_CONTACT() { },
                    new EMS_EQUITYHOLDER() { },
                    new BS__EMS_STOCK_OPTION_EXERCISE() { },
                    new EMS_RS_AWARD() { AWARDNUMBER = "award num", RESTRICTEDSTOCKTYPECODE = "CSAR" },
                    new BS__EMS_SECURITY_ISSUE() { },
                    new EMS_SEEDCAPITAL_SECURITY_ISSUE() { },
                    new BS__EMS_OPTION_GRANT() { },
                    new EMS_RS_TAXABLE_EVENT() { },
                    new EMS_STOCK_REPURCHASE() { },
                    "award num", AwardType.CSAR.ToString());
                yield return (
                    RecipientLinkType.RsAward,
                    new COMPANY_CONTACT() { },
                    new EMS_EQUITYHOLDER() { },
                    new BS__EMS_STOCK_OPTION_EXERCISE() { },
                    new EMS_RS_AWARD() { AWARDNUMBER = "award num", RESTRICTEDSTOCKTYPECODE = "PNQ" },
                    new BS__EMS_SECURITY_ISSUE() { },
                    new EMS_SEEDCAPITAL_SECURITY_ISSUE() { },
                    new BS__EMS_OPTION_GRANT() { },
                    new EMS_RS_TAXABLE_EVENT() { },
                    new EMS_STOCK_REPURCHASE() { },
                    "award num", AwardType.PNQ.ToString());
                yield return (
                    RecipientLinkType.RsAward,
                    new COMPANY_CONTACT() { },
                    new EMS_EQUITYHOLDER() { },
                    new BS__EMS_STOCK_OPTION_EXERCISE() { },
                    new EMS_RS_AWARD() { AWARDNUMBER = "award num", RESTRICTEDSTOCKTYPECODE = "A" },
                    new BS__EMS_SECURITY_ISSUE() { },
                    new EMS_SEEDCAPITAL_SECURITY_ISSUE() { },
                    new BS__EMS_OPTION_GRANT() { },
                    new EMS_RS_TAXABLE_EVENT() { },
                    new EMS_STOCK_REPURCHASE() { },
                    "award num", AwardType.RSA.ToString());
                yield return (
                    RecipientLinkType.RsAward,
                    new COMPANY_CONTACT() { },
                    new EMS_EQUITYHOLDER() { },
                    new BS__EMS_STOCK_OPTION_EXERCISE() { },
                    new EMS_RS_AWARD() { AWARDNUMBER = "award num", RESTRICTEDSTOCKTYPECODE = "RSA" },
                    new BS__EMS_SECURITY_ISSUE() { },
                    new EMS_SEEDCAPITAL_SECURITY_ISSUE() { },
                    new BS__EMS_OPTION_GRANT() { },
                    new EMS_RS_TAXABLE_EVENT() { },
                    new EMS_STOCK_REPURCHASE() { },
                    "award num", AwardType.RSA.ToString());
                yield return (
                    RecipientLinkType.RsAward,
                    new COMPANY_CONTACT() { },
                    new EMS_EQUITYHOLDER() { },
                    new BS__EMS_STOCK_OPTION_EXERCISE() { },
                    new EMS_RS_AWARD() { AWARDNUMBER = "award num", RESTRICTEDSTOCKTYPECODE = "P" },
                    new BS__EMS_SECURITY_ISSUE() { },
                    new EMS_SEEDCAPITAL_SECURITY_ISSUE() { },
                    new BS__EMS_OPTION_GRANT() { },
                    new EMS_RS_TAXABLE_EVENT() { },
                    new EMS_STOCK_REPURCHASE() { },
                    "award num", AwardType.RSP.ToString());
                yield return (
                    RecipientLinkType.RsAward,
                    new COMPANY_CONTACT() { },
                    new EMS_EQUITYHOLDER() { },
                    new BS__EMS_STOCK_OPTION_EXERCISE() { },
                    new EMS_RS_AWARD() { AWARDNUMBER = "award num", RESTRICTEDSTOCKTYPECODE = "RSP" },
                    new BS__EMS_SECURITY_ISSUE() { },
                    new EMS_SEEDCAPITAL_SECURITY_ISSUE() { },
                    new BS__EMS_OPTION_GRANT() { },
                    new EMS_RS_TAXABLE_EVENT() { },
                    new EMS_STOCK_REPURCHASE() { },
                    "award num", AwardType.RSP.ToString());
                yield return (
                    RecipientLinkType.RsAward,
                    new COMPANY_CONTACT() { },
                    new EMS_EQUITYHOLDER() { },
                    new BS__EMS_STOCK_OPTION_EXERCISE() { },
                    new EMS_RS_AWARD() { AWARDNUMBER = "award num", RESTRICTEDSTOCKTYPECODE = "U" },
                    new BS__EMS_SECURITY_ISSUE() { },
                    new EMS_SEEDCAPITAL_SECURITY_ISSUE() { },
                    new BS__EMS_OPTION_GRANT() { },
                    new EMS_RS_TAXABLE_EVENT() { },
                    new EMS_STOCK_REPURCHASE() { },
                    "award num", AwardType.RSU.ToString());
                yield return (
                    RecipientLinkType.RsAward,
                    new COMPANY_CONTACT() { },
                    new EMS_EQUITYHOLDER() { },
                    new BS__EMS_STOCK_OPTION_EXERCISE() { },
                    new EMS_RS_AWARD() { AWARDNUMBER = "award num", RESTRICTEDSTOCKTYPECODE = "RSU" },
                    new BS__EMS_SECURITY_ISSUE() { },
                    new EMS_SEEDCAPITAL_SECURITY_ISSUE() { },
                    new BS__EMS_OPTION_GRANT() { },
                    new EMS_RS_TAXABLE_EVENT() { },
                    new EMS_STOCK_REPURCHASE() { },
                    "award num", AwardType.RSU.ToString());
                yield return (
                    RecipientLinkType.RsAward,
                    new COMPANY_CONTACT() { },
                    new EMS_EQUITYHOLDER() { },
                    new BS__EMS_STOCK_OPTION_EXERCISE() { },
                    new EMS_RS_AWARD() { AWARDNUMBER = "award num", RESTRICTEDSTOCKTYPECODE = "PSS" },
                    new BS__EMS_SECURITY_ISSUE() { },
                    new EMS_SEEDCAPITAL_SECURITY_ISSUE() { },
                    new BS__EMS_OPTION_GRANT() { },
                    new EMS_RS_TAXABLE_EVENT() { },
                    new EMS_STOCK_REPURCHASE() { },
                    "award num", AwardType.PSS.ToString());
                yield return (
                    RecipientLinkType.RsAward,
                    new COMPANY_CONTACT() { },
                    new EMS_EQUITYHOLDER() { },
                    new BS__EMS_STOCK_OPTION_EXERCISE() { },
                    new EMS_RS_AWARD() { AWARDNUMBER = "award num", RESTRICTEDSTOCKTYPECODE = "CRSU" },
                    new BS__EMS_SECURITY_ISSUE() { },
                    new EMS_SEEDCAPITAL_SECURITY_ISSUE() { },
                    new BS__EMS_OPTION_GRANT() { },
                    new EMS_RS_TAXABLE_EVENT() { },
                    new EMS_STOCK_REPURCHASE() { },
                    "award num", AwardType.CRSU.ToString());
                yield return (
                    RecipientLinkType.RsAward,
                    new COMPANY_CONTACT() { },
                    new EMS_EQUITYHOLDER() { },
                    new BS__EMS_STOCK_OPTION_EXERCISE() { },
                    new EMS_RS_AWARD() { AWARDNUMBER = "award num", RESTRICTEDSTOCKTYPECODE = "PSU" },
                    new BS__EMS_SECURITY_ISSUE() { },
                    new EMS_SEEDCAPITAL_SECURITY_ISSUE() { },
                    new BS__EMS_OPTION_GRANT() { },
                    new EMS_RS_TAXABLE_EVENT() { },
                    new EMS_STOCK_REPURCHASE() { },
                    "award num", AwardType.PSU.ToString());
                yield return (
                    RecipientLinkType.RsAward,
                    new COMPANY_CONTACT() { },
                    new EMS_EQUITYHOLDER() { },
                    new BS__EMS_STOCK_OPTION_EXERCISE() { },
                    new EMS_RS_AWARD() { AWARDNUMBER = "award num", RESTRICTEDSTOCKTYPECODE = "CPSU" },
                    new BS__EMS_SECURITY_ISSUE() { },
                    new EMS_SEEDCAPITAL_SECURITY_ISSUE() { },
                    new BS__EMS_OPTION_GRANT() { },
                    new EMS_RS_TAXABLE_EVENT() { },
                    new EMS_STOCK_REPURCHASE() { },
                    "award num", AwardType.CPSU.ToString());
                yield return (
                    RecipientLinkType.RsAward,
                    new COMPANY_CONTACT() { },
                    new EMS_EQUITYHOLDER() { },
                    new BS__EMS_STOCK_OPTION_EXERCISE() { },
                    new EMS_RS_AWARD() { AWARDNUMBER = "award num", RESTRICTEDSTOCKTYPECODE = "DSU" },
                    new BS__EMS_SECURITY_ISSUE() { },
                    new EMS_SEEDCAPITAL_SECURITY_ISSUE() { },
                    new BS__EMS_OPTION_GRANT() { },
                    new EMS_RS_TAXABLE_EVENT() { },
                    new EMS_STOCK_REPURCHASE() { },
                    "award num", AwardType.DSU.ToString());
                yield return (
                    RecipientLinkType.RsAward,
                    new COMPANY_CONTACT() { },
                    new EMS_EQUITYHOLDER() { },
                    new BS__EMS_STOCK_OPTION_EXERCISE() { },
                    new EMS_RS_AWARD() { AWARDNUMBER = "award num", RESTRICTEDSTOCKTYPECODE = "PSA" },
                    new BS__EMS_SECURITY_ISSUE() { },
                    new EMS_SEEDCAPITAL_SECURITY_ISSUE() { },
                    new BS__EMS_OPTION_GRANT() { },
                    new EMS_RS_TAXABLE_EVENT() { },
                    new EMS_STOCK_REPURCHASE() { },
                    "award num", AwardType.PSA.ToString());
                yield return (
                    RecipientLinkType.RsAward,
                    new COMPANY_CONTACT() { },
                    new EMS_EQUITYHOLDER() { },
                    new BS__EMS_STOCK_OPTION_EXERCISE() { },
                    new EMS_RS_AWARD() { AWARDNUMBER = "award num", RESTRICTEDSTOCKTYPECODE = "UKU" },
                    new BS__EMS_SECURITY_ISSUE() { },
                    new EMS_SEEDCAPITAL_SECURITY_ISSUE() { },
                    new BS__EMS_OPTION_GRANT() { },
                    new EMS_RS_TAXABLE_EVENT() { },
                    new EMS_STOCK_REPURCHASE() { },
                    "award num", AwardType.UKU.ToString());
                yield return (
                    RecipientLinkType.RsAward,
                    new COMPANY_CONTACT() { },
                    new EMS_EQUITYHOLDER() { },
                    new BS__EMS_STOCK_OPTION_EXERCISE() { },
                    new EMS_RS_AWARD() { AWARDNUMBER = "award num", RESTRICTEDSTOCKTYPECODE = "UKA" },
                    new BS__EMS_SECURITY_ISSUE() { },
                    new EMS_SEEDCAPITAL_SECURITY_ISSUE() { },
                    new BS__EMS_OPTION_GRANT() { },
                    new EMS_RS_TAXABLE_EVENT() { },
                    new EMS_STOCK_REPURCHASE() { },
                    "award num", AwardType.UKA.ToString());
                yield return (
                    RecipientLinkType.RsAward,
                    new COMPANY_CONTACT() { },
                    new EMS_EQUITYHOLDER() { },
                    new BS__EMS_STOCK_OPTION_EXERCISE() { },
                    new EMS_RS_AWARD() { AWARDNUMBER = "award num", RESTRICTEDSTOCKTYPECODE = "PSS-B" },
                    new BS__EMS_SECURITY_ISSUE() { },
                    new EMS_SEEDCAPITAL_SECURITY_ISSUE() { },
                    new BS__EMS_OPTION_GRANT() { },
                    new EMS_RS_TAXABLE_EVENT() { },
                    new EMS_STOCK_REPURCHASE() { },
                    "award num", AwardType.PSSB.ToString());
                yield return (
                    RecipientLinkType.RsAward,
                    new COMPANY_CONTACT() { },
                    new EMS_EQUITYHOLDER() { },
                    new BS__EMS_STOCK_OPTION_EXERCISE() { },
                    new EMS_RS_AWARD() { AWARDNUMBER = "award num", RESTRICTEDSTOCKTYPECODE = "PSS-M" },
                    new BS__EMS_SECURITY_ISSUE() { },
                    new EMS_SEEDCAPITAL_SECURITY_ISSUE() { },
                    new BS__EMS_OPTION_GRANT() { },
                    new EMS_RS_TAXABLE_EVENT() { },
                    new EMS_STOCK_REPURCHASE() { },
                    "award num", AwardType.PSSM.ToString());
                yield return (
                    RecipientLinkType.RsAward,
                    new COMPANY_CONTACT() { },
                    new EMS_EQUITYHOLDER() { },
                    new BS__EMS_STOCK_OPTION_EXERCISE() { },
                    new EMS_RS_AWARD() { AWARDNUMBER = "award num", RESTRICTEDSTOCKTYPECODE = "PSU-B" },
                    new BS__EMS_SECURITY_ISSUE() { },
                    new EMS_SEEDCAPITAL_SECURITY_ISSUE() { },
                    new BS__EMS_OPTION_GRANT() { },
                    new EMS_RS_TAXABLE_EVENT() { },
                    new EMS_STOCK_REPURCHASE() { },
                    "award num", AwardType.PSUB.ToString());
                yield return (
                    RecipientLinkType.RsAward,
                    new COMPANY_CONTACT() { },
                    new EMS_EQUITYHOLDER() { },
                    new BS__EMS_STOCK_OPTION_EXERCISE() { },
                    new EMS_RS_AWARD() { AWARDNUMBER = "award num", RESTRICTEDSTOCKTYPECODE = "PSU-M" },
                    new BS__EMS_SECURITY_ISSUE() { },
                    new EMS_SEEDCAPITAL_SECURITY_ISSUE() { },
                    new BS__EMS_OPTION_GRANT() { },
                    new EMS_RS_TAXABLE_EVENT() { },
                    new EMS_STOCK_REPURCHASE() { },
                    "award num", AwardType.PSUM.ToString());
                yield return (
                    RecipientLinkType.RsAward,
                    new COMPANY_CONTACT() { },
                    new EMS_EQUITYHOLDER() { },
                    new BS__EMS_STOCK_OPTION_EXERCISE() { },
                    new EMS_RS_AWARD() { AWARDNUMBER = "award num", RESTRICTEDSTOCKTYPECODE = "CPSU-B" },
                    new BS__EMS_SECURITY_ISSUE() { },
                    new EMS_SEEDCAPITAL_SECURITY_ISSUE() { },
                    new BS__EMS_OPTION_GRANT() { },
                    new EMS_RS_TAXABLE_EVENT() { },
                    new EMS_STOCK_REPURCHASE() { },
                    "award num", AwardType.CPSUB.ToString());
                yield return (
                    RecipientLinkType.RsAward,
                    new COMPANY_CONTACT() { },
                    new EMS_EQUITYHOLDER() { },
                    new BS__EMS_STOCK_OPTION_EXERCISE() { },
                    new EMS_RS_AWARD() { AWARDNUMBER = "award num", RESTRICTEDSTOCKTYPECODE = "CPSU-M" },
                    new BS__EMS_SECURITY_ISSUE() { },
                    new EMS_SEEDCAPITAL_SECURITY_ISSUE() { },
                    new BS__EMS_OPTION_GRANT() { },
                    new EMS_RS_TAXABLE_EVENT() { },
                    new EMS_STOCK_REPURCHASE() { },
                    "award num", AwardType.CPSUM.ToString());
                yield return (
                    RecipientLinkType.RsAward,
                    new COMPANY_CONTACT() { },
                    new EMS_EQUITYHOLDER() { },
                    new BS__EMS_STOCK_OPTION_EXERCISE() { },
                    new EMS_RS_AWARD() { AWARDNUMBER = "award num", RESTRICTEDSTOCKTYPECODE = "PIU" },
                    new BS__EMS_SECURITY_ISSUE() { },
                    new EMS_SEEDCAPITAL_SECURITY_ISSUE() { },
                    new BS__EMS_OPTION_GRANT() { },
                    new EMS_RS_TAXABLE_EVENT() { },
                    new EMS_STOCK_REPURCHASE() { },
                    "award num", AwardType.PIU.ToString());
                yield return (
                    RecipientLinkType.SecurityIssue,
                    new COMPANY_CONTACT() { },
                    new EMS_EQUITYHOLDER() { },
                    new BS__EMS_STOCK_OPTION_EXERCISE() { },
                    new EMS_RS_AWARD() { },
                    new BS__EMS_SECURITY_ISSUE() { CERTIFICATENUMBER = 81 },
                    new EMS_SEEDCAPITAL_SECURITY_ISSUE() { },
                    new BS__EMS_OPTION_GRANT() { },
                    new EMS_RS_TAXABLE_EVENT() { },
                    new EMS_STOCK_REPURCHASE() { },
                    "81", null);
                yield return (
                    RecipientLinkType.SeedCapitalIssue,
                    new COMPANY_CONTACT() { },
                    new EMS_EQUITYHOLDER() { },
                    new BS__EMS_STOCK_OPTION_EXERCISE() { },
                    new EMS_RS_AWARD() { },
                    new BS__EMS_SECURITY_ISSUE() { },
                    new EMS_SEEDCAPITAL_SECURITY_ISSUE() { DEBTIDNUMBER = "81" },
                    new BS__EMS_OPTION_GRANT() { },
                    new EMS_RS_TAXABLE_EVENT() { },
                    new EMS_STOCK_REPURCHASE() { },
                    "81", null);
                yield return (
                    RecipientLinkType.StockOption,
                    new COMPANY_CONTACT() { },
                    new EMS_EQUITYHOLDER() { },
                    new BS__EMS_STOCK_OPTION_EXERCISE() { },
                    new EMS_RS_AWARD() { },
                    new BS__EMS_SECURITY_ISSUE() { },
                    new EMS_SEEDCAPITAL_SECURITY_ISSUE() { },
                    new BS__EMS_OPTION_GRANT() { GRANTNUMBER = "grant num", OPTIONTYPECODE = "I" },
                    new EMS_RS_TAXABLE_EVENT() { },
                    new EMS_STOCK_REPURCHASE() { },
                    "grant num", AwardType.ISO.ToString());
                yield return (
                    RecipientLinkType.StockOption,
                    new COMPANY_CONTACT() { },
                    new EMS_EQUITYHOLDER() { },
                    new BS__EMS_STOCK_OPTION_EXERCISE() { },
                    new EMS_RS_AWARD() { },
                    new BS__EMS_SECURITY_ISSUE() { },
                    new EMS_SEEDCAPITAL_SECURITY_ISSUE() { },
                    new BS__EMS_OPTION_GRANT() { GRANTNUMBER = "grant num", OPTIONTYPECODE = "ISO" },
                    new EMS_RS_TAXABLE_EVENT() { },
                    new EMS_STOCK_REPURCHASE() { },
                    "grant num", AwardType.ISO.ToString());
                yield return (
                    RecipientLinkType.StockOption,
                    new COMPANY_CONTACT() { },
                    new EMS_EQUITYHOLDER() { },
                    new BS__EMS_STOCK_OPTION_EXERCISE() { },
                    new EMS_RS_AWARD() { },
                    new BS__EMS_SECURITY_ISSUE() { },
                    new EMS_SEEDCAPITAL_SECURITY_ISSUE() { },
                    new BS__EMS_OPTION_GRANT() { GRANTNUMBER = "grant num", OPTIONTYPECODE = "N" },
                    new EMS_RS_TAXABLE_EVENT() { },
                    new EMS_STOCK_REPURCHASE() { },
                    "grant num", AwardType.NQSO.ToString());
                yield return (
                    RecipientLinkType.StockOption,
                    new COMPANY_CONTACT() { },
                    new EMS_EQUITYHOLDER() { },
                    new BS__EMS_STOCK_OPTION_EXERCISE() { },
                    new EMS_RS_AWARD() { },
                    new BS__EMS_SECURITY_ISSUE() { },
                    new EMS_SEEDCAPITAL_SECURITY_ISSUE() { },
                    new BS__EMS_OPTION_GRANT() { GRANTNUMBER = "grant num", OPTIONTYPECODE = "NQSO" },
                    new EMS_RS_TAXABLE_EVENT() { },
                    new EMS_STOCK_REPURCHASE() { },
                    "grant num", AwardType.NQSO.ToString());
                yield return (
                    RecipientLinkType.RsEvent,
                    new COMPANY_CONTACT() { },
                    new EMS_EQUITYHOLDER() { },
                    new BS__EMS_STOCK_OPTION_EXERCISE() { },
                    new EMS_RS_AWARD() { },
                    new BS__EMS_SECURITY_ISSUE() { },
                    new EMS_SEEDCAPITAL_SECURITY_ISSUE() { },
                    new BS__EMS_OPTION_GRANT() { },
                    new EMS_RS_TAXABLE_EVENT() { TRANSACTIONREFERENCEID = 7 },
                    new EMS_STOCK_REPURCHASE() { },
                    "7", null);
                yield return (
                    RecipientLinkType.PIURepurchase,
                    new COMPANY_CONTACT() { },
                    new EMS_EQUITYHOLDER() { },
                    new BS__EMS_STOCK_OPTION_EXERCISE() { },
                    new EMS_RS_AWARD() { },
                    new BS__EMS_SECURITY_ISSUE() { },
                    new EMS_SEEDCAPITAL_SECURITY_ISSUE() { },
                    new BS__EMS_OPTION_GRANT() { },
                    new EMS_RS_TAXABLE_EVENT() { },
                    new EMS_STOCK_REPURCHASE() { ID = 8 },
                    "8", null);
            }
        }

        [Theory]
        [MemberData(nameof(AttachedAttributeSelector_Should_SelectData_Datas))]
        public void AttachedAttributeSelector_Should_SelectData(RecipientLinkType recipientLinkType,
            COMPANY_CONTACT companyContact,
            EMS_EQUITYHOLDER equityHolder,
            BS__EMS_STOCK_OPTION_EXERCISE stockOptionExercise,
            EMS_RS_AWARD rsAward,
            BS__EMS_SECURITY_ISSUE securityIssue,
            EMS_SEEDCAPITAL_SECURITY_ISSUE seedCapitalSecurityIssue,
            BS__EMS_OPTION_GRANT optionGrant,
            EMS_RS_TAXABLE_EVENT rsTaxableEvent,
            EMS_STOCK_REPURCHASE piuRepurchase,
            string expectedAttachmentId,
            string expectedSubCode)
        {
            // Arrange
            IOracleFunctions oracleFunctions = Substitute.For<IOracleFunctions>();
            IAwardEnumTranslator awardEnumTranslator = new AwardEnumTranslator();

            oracleFunctions.F_CONCAT.Returns((x1, x2) => x1 + x2);
            oracleFunctions.F_TO_CHAR.Returns((x1, x2) => x1.ToString(x2));

            // Act
            var uut = CreateUUT(oracleFunctions: oracleFunctions, awardEnumTranslator: awardEnumTranslator);
            var attachmentIdResult = uut.AttachedAttributeSelector().Compile()(recipientLinkType, companyContact, equityHolder, stockOptionExercise, rsAward,
                securityIssue, seedCapitalSecurityIssue, optionGrant, rsTaxableEvent, piuRepurchase);
            var subCodeResult = uut.SubCodeSelector().Compile()(recipientLinkType, companyContact, equityHolder, stockOptionExercise, rsAward,
                securityIssue, seedCapitalSecurityIssue, optionGrant, rsTaxableEvent, piuRepurchase);

            // Assert
            attachmentIdResult.Should().Be(expectedAttachmentId);
            try
            {
                subCodeResult.Should().Be(expectedSubCode);
            }
            catch
            {
                throw;
            }
        }

        private DocumentManagementDal CreateUUT(IOracleContext oracleContext = null,
            IOracleFunctions oracleFunctions = null,
            IAwardEnumTranslator awardEnumTranslator = null)
        {
            return new DocumentManagementDal(oracleContext, oracleFunctions, awardEnumTranslator);
        }
    }
}
