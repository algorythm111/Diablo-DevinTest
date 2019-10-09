(function() {
    "use strict";

    angular.module("admin.transactions.seedcapital").constant("seedCapitalConstants", {
        eventTypes: {
            securityConversion: "Security Conversion"
        },
        interestPaymentMethodTypes: {
            accrued: "Accrued",
            paidInCash: "Paid in Cash"
        },
        issuanceListPageColumnDefinitions: [
            {
                displayName: "NAME",
                field: "registeredName",
                name: "equityHolderName",
                visible: true
            },
            {
                displayName: "PARTICIPANT ID",
                field: "equityHolder.equityHolderCode",
                name: "equityHolderCode",
                visible: true
            },
            { displayName: "SEED CAPITAL ID", field: "debtIdNumber", name: "seedCapitalId", visible: true },
            {
                cellClass: "grid-align-number-right",
                cellFilter: "customCurrency:debtIssued || 2",
                displayName: "PRINCIPAL ISSUED",
                field: "debtIssued",
                headerCellClass: "grid-align-number-right-header",
                name: "principalIssued",
                type: "number",
                visible: true
            },
            {
                cellClass: "grid-align-center",
                cellFilter: "date:'MM/dd/yyyy'",
                displayName: "ISSUE DATE",
                field: "issueDate",
                name: "issueDate",
                sort: { direction: "desc", priority: 0 },
                type: "date",
                visible: true
            },
            {
                displayName: "ISSUE STATUS",
                field: "status",
                filter: { type: "select" },
                filterCellFiltered: true,
                name: "issueStatus",
                visible: true
            },
            {
                displayName: "SECURITY HOLDER CATEGORY",
                field: "securityHolderCategory",
                filter: { type: "select" },
                filterCellFiltered: true,
                name: "securityHolderCategory",
                visible: false
            },
            {
                cellClass: "grid-align-number-right",
                cellFilter: "customCurrency:interestAccruedToDate || 2",
                displayName: "INTEREST ACCRUED",
                field: "interestAccruedToDate",
                headerCellClass: "grid-align-number-right-header",
                name: "interestAccruedToDate",
                type: "number",
                visible: true
            },
            {
                cellClass: "grid-align-center",
                cellFilter: "date:'MM/dd/yyyy'",
                displayName: "INTEREST START DATE",
                field: "interestStartDate",
                name: "interestStartDate",
                type: "date",
                visible: true
            },
            {
                cellClass: "grid-align-number-right",
                cellFilter: "customCurrency:interestPaid || 2",
                displayName: "INTEREST PAID IN CASH",
                field: "interestPaid",
                headerCellClass: "grid-align-number-right-header",
                name: "interestPaid",
                type: "number",
                visible: false
            },
            {
                displayName: "SECURITY NAME",
                field: "securityName",
                name: "securityName",
                visible: true
            },
            {
                displayName: "CONVERSION SECURITY",
                field: "conversionSecurityName",
                name: "conversionSecurityName",
                visible: true
            },
            {
                cellClass: "grid-align-number-right",
                cellFilter: "percentage",
                displayName: "INTEREST RATE",
                field: "interestRate",
                headerCellClass: "grid-align-number-right-header",
                name: "interestRate",
                visible: true
            },
            {
                cellClass: "grid-align-number-right",
                cellFilter: "customCurrency:conversion.totalConversionAmount || 2",
                displayName: "TOTAL CONVERSION AMOUNT",
                field: "conversion.totalConversionAmount",
                headerCellClass: "grid-align-number-right-header",
                name: "totalConversionAmount",
                type: "number",
                visible: true
            },
            {
                displayName: "FRACTIONAL SHARE PAYOUT TYPE",
                field: "fractionalSharePayoutMethod",
                filter: { type: "select" },
                filterCellFiltered: true,
                name: "fractionalSharePayoutMethod",
                visible: true
            },
            {
                cellClass: "grid-align-number-right",
                cellFilter: "number",
                displayName: "ESTIMATED CONVERSION SHARES",
                field: "estimatedConversionSharesToDate",
                headerCellClass: "grid-align-number-right-header",
                name: "estimatedConversionSharesToDate",
                type: "number",
                visible: true
            },
            {
                cellClass: "grid-align-center",
                cellFilter: "friendlyBoolFilter",
                displayName: "WARRANT COVERAGE",
                field: "warrantCoverage",
                filter: { type: "select" },
                filterCellFiltered: true,
                name: "warrantCoverage",
                visible: true
            },
            {
                cellClass: "grid-align-number-right",
                cellFilter: "percentage",
                displayName: "WARRANT COVERAGE %",
                field: "warrantCoveragePercentage",
                headerCellClass: "grid-align-number-right-header",
                name: "warrantCoveragePercentage",
                visible: true
            },
            {
                cellClass: "grid-align-center",
                cellFilter: "friendlyBoolFilter",
                displayName: "EVENT INTEREST OVERRIDE",
                field: "conversion.conversionInterestOverridden",
                filter: { type: "select" },
                filterCellFiltered: true,
                name: "eventInterestOverride",
                visible: true
            },
            {
                cellClass: "grid-align-number-right",
                cellFilter: "number",
                displayName: "TOTAL SHARES CONVERTED",
                field: "conversion.conversionShares",
                headerCellClass: "grid-align-number-right-header",
                name: "conversionShares",
                type: "number",
                visible: true
            },
            {
                cellClass: "grid-align-number-right",
                cellFilter: "floorNumber",
                displayName: "CALCULATED CONVERSION SHARES",
                field: "conversion.calculatedConversionShares",
                headerCellClass: "grid-align-number-right-header",
                name: "calculatedConversionShares",
                type: "number",
                visible: true
            },
            {
                cellClass: "grid-align-number-right",
                cellFilter: "customCurrency:conversion.conversionInterest || 2",
                displayName: "INTEREST CONVERTED",
                field: "conversion.conversionInterest",
                headerCellClass: "grid-align-number-right-header",
                name: "conversionInterest",
                type: "number",
                visible: true
            },
            {
                cellClass: "grid-align-number-right",
                cellFilter: "customCurrency:conversion.conversionResidual || 2",
                displayName: "CONVERSION RESIDUAL",
                field: "conversion.conversionResidual",
                headerCellClass: "grid-align-number-right-header",
                name: "conversionResidual",
                type: "number",
                visible: true
            },
            {
                cellClass: "grid-align-center",
                cellFilter: "date:'MM/dd/yyyy'",
                displayName: "EVENT DATE",
                field: "conversion.createdDate",
                name: "eventDate",
                type: "date",
                visible: true
            },
            {
                cellClass: "grid-align-number-right",
                cellFilter: "customCurrency:conversion.discountPurchasePrice || 2",
                displayName: "PRICE PER SHARE",
                field: "conversion.discountPurchasePrice",
                headerCellClass: "grid-align-number-right-header",
                name: "discountPurchasePrice",
                type: "number",
                visible: true
            }
        ],
        issuancePaymentsListPageColumnDefinitions: [
            {
                displayName: "NAME",
                field: "registeredName",
                name: "equityHolderName",
                visible: true
            },
            {
                displayName: "PARTICIPANT ID",
                field: "equityHolderCode",
                name: "participantId",
                visible: true
            },
            {
                displayName: "SEED CAPITAL ID",
                field: "seedCapitalIdNumber",
                filter: { },
                name: "seedCapitalIdNumber",
                visible: true
            },
            {
                cellClass: "grid-align-center",
                cellFilter: "date:'MM/dd/yyyy'",
                displayName: "PAYMENT DATE",
                field: "paymentDate",
                name: "paymentDate",
                sort: { direction: "desc", priority: 0 },
                type: "date",
                visible: true
            },
            {
                cellClass: "grid-align-number-right",
                cellFilter: "customCurrency:totalAmount || 2",
                displayName: "PAYMENT AMOUNT",
                field: "totalAmount",
                headerCellClass: "grid-align-number-right-header",
                name: "totalPaymentAmount",
                type: "number",
                visible: true
            },
            {
                cellClass: "grid-align-center",
                cellFilter: "date:'MM/dd/yyyy'",
                displayName: "INTEREST START DATE",
                field: "interestStartDate",
                name: "interestStartDate",
                type: "date",
                visible: true
            },
            {
                cellClass: "grid-align-number-right",
                cellFilter: "customCurrency:totalConversionAmount || 2",
                displayName: "TOTAL CONVERSION AMOUNT",
                field: "totalConversionAmount",
                headerCellClass: "grid-align-number-right-header",
                name: "totalConversionAmount",
                type: "number",
                visible: true
            },
            {
                cellClass: "grid-align-number-right",
                cellFilter: "customCurrency:amountAppliedToInterest || 2",
                displayName: "INTEREST PAID IN CASH",
                field: "amountAppliedToInterest",
                headerCellClass: "grid-align-number-right-header",
                name: "interestPaidInCash",
                type: "number",
                visible: true
            }
        ],
        /**
         * Defines constant string values for the various Seed Capital Issuance status types.
         */
        issuanceStatuses: {
            active: "Active",
            converted: "Converted",
            pending: "Pending"
        },
        issuanceTypes: {
            convertibleDebt: "Convertible Debt Issuance",
            safe: "SAFE Issuance"
        },
        /**
         * defines the various route/state name values.
         */
        routeNames: {
            conversionConfim: "Convert.Confirm",
            conversionDetails: "Convert.Details",
            conversionIssuances: "Convert.Issuance",
            conversionRoot: "Convert",
            detailsPayments: "Details.Payments",
            detailsProfile: "Details.Profile",
            detailsRoot: "Details",
            issuanceConfirm: "Issuance.Confirm",
            issuanceDetails: "Issuance.Details",
            issuanceParticipants: "Issuance.Participants",
            issuanceRoot: "Issuance",
            newPayments: "NewPayments",
            payments: "Payments"
        },
        securityTypes: {
            convertibleDebt: "Convertible Debt",
            safe: "SAFE"
        },
        urls: {
            seedCapitalTransactionsListUrl: "/EM/Administration/Transactions/Index#/Transactions/SeedCapital"
        }
    });
})();
