using System.ComponentModel;

namespace EM.Tests.Core.Enums
{
    public enum LoginRole
    {
        [Description("Accounting Anonymous")]
        AccountingAnonymous = 205,

        [Description("Accounting Setup")]
        AccountingSetup = 481,

        Advisor = 6,

        [Description("BAML ESPP API")]
        BamlEsppApi = 540721,

        [Description("Batch Reporting Only")]
        BatchReportingOnly = 521,

        Broker = 561,

        [Description("Broker Integrator")]
        BrokerIntegrator = 562,

        [Description("Customer Service Rep")]
        CustomerServiceRep = 230,

        [Description("Dashboard Editor")]
        DashboardEditor = 30765,

        [Description("Developer Operations")]
        DeveloperOperations = 30722,

        [Description("EM Test Drive")]
        EmTestDrive = 30701,

        [Description("ESPP Plan Admin")]
        ESPPPlanAdmin = 23,

        [Description("ESPP Plan Admin AS")]
        ESPPPlanAdminAS = 30741,

        [Description("ESPP Reports Only")]
        ESPPReportsOnly = 550792,

        [Description("ESPP Accounting Admin")]
        ESPPAccountingAdmin = 550794,

        [Description("ESPP Accounting Anonymous")]
        ESPPAccountingAnonymous = 550793,

        [Description("ESPP Integrator")]
        ESPPIntegrator = 30762,

        [Description("HR Admin")]
        HrAdmin = 321,

        [Description("HR with Exercises")]
        HrWithExercises = 322,

        [Description("Implementation Admin")]
        ImplementationAdmin = 4,

        [Description("Modeling")]
        Modeling = 250,

        [Description("Reports Only")]
        ReportsOnly = 201,

        [Description("Report Builder")]
        ReportBuilder = 30721,

        [Description("SA For User Management")]
        SAForUserManagement = 30761,

        [Description("SOA - PPT R/O")]
        SoaPptRo = 31,

        [Description("SOA - Transactions R/O")]
        SoaTransactionsRo = 32,

        [Description("Stock Option Admin")]
        StockOptionAdmin = 22,

        [Description("System Administrator")]
        SystemAdministrator = 1,

        [Description("Section 16 Admin")]
        Section16Admin = 16,

        [Description("Security Admin")]
        SecurityAdmin = 9,

        [Description("Employee")]
        Employee = 2,
    }
}
