class EnvelopeReleasesController implements ng.IController {

    static readonly $inject = ["DevOpsService"];

    constructor(private readonly devOpsService: DevOpsService) {
    }

    dataSourcePromise = this.devOpsService.getActiveReleases();

    columnDefs: uiGrid.IColumnDef[] = [
        {
            displayName: 'Rank',
            field: 'rank',
            visible: true,
            width: 80,
        }, {
            displayName: 'Company Name',
            field: 'companyName',
            visible: true,
        }, {
            displayName: 'Package Name',
            field: 'packageName',
            visible: true,
        }, {
            cellFilter: 'packageType',
            displayName: 'Package Type',
            field: 'packageType',
            filter: { type: "select" },
            visible: true,
            width: 230,
        }, {
            cellFilter: 'recipientLinkType',
            displayName: 'Link Type',
            field: 'linkType',
            filter: { type: "select" },
            visible: true,
        }, {
            cellFilter: 'recipientDynamicType',
            displayName: 'Recipient Type',
            field: 'recipientDynamicType',
            filter: { type: "select" },
            visible: true,
        }, {
            cellFilter: 'queueStatus',
            displayName: 'Status',
            field: 'status',
            filter: { type: "select" },
            visible: true,
            width: 140,
        }, {
            cellFilter: "companyDateTime",
            displayName: 'Status Date',
            field: 'statusDateTime',
            filter: { type: 'date' },
            type: "date",
            visible: true,
            width: 190,
        }, {
            cellFilter: "companyDateTime",
            displayName: 'Created',
            field: 'createDateTime',
            filter: { type: 'date' },
            type: "date",
            visible: true,
            width: 190,
        },
    ];
}

(function () {
    angular.module("devops.tools")
        .controller("envelopeReleasesController", EnvelopeReleasesController)
        .filter("packageType", () => {
            return (input) => {
                switch (input) {
                    case 'Distribution': return 'Distribution';
                    case 'ExerciseAgreement': return 'Exercise Agreement';
                    case 'GrantAcceptance': return 'Grant Acceptance';
                    case 'CertificateRepresentation': return 'Certificate Representation';
                    case 'SeedCapitalAcceptance': return 'Seed Capital Acceptance';
                    case 'Signature': return 'Signature';
                    case 'StandAlone': return 'Stand-Alone';
                    default: input;
                }
            };
        })
        .filter("queueStatus", () => {
            return (input) => {
                switch (input) {
                    case 'Queued': return 'Queued';
                    case 'InProgress': return 'Releasing';
                    case 'Error': return 'Error';
                    default: input;
                }
            };
        })
        .filter("recipientLinkType", () => {
            return (input) => {
                switch (input) {
                    case 'CompanyContact': return 'Company Contact';
                    case 'DistributionGroup': return 'Distribution Group';
                    case 'EquityHolder': return 'Participant';
                    case 'Exercise': return 'Exercise';
                    case 'GrantPackageCode': return 'Grant Package Code';
                    case 'Plan': return 'Plan';
                    case 'RsAward': return 'RS Award';
                    case 'Security': return 'Security';
                    case 'SecurityIssue': return 'Security Transaction';
                    case 'SeedCapitalIssue': return 'Seed Capital Issue';
                    case 'StockOption': return 'Stock Option';
                    case 'RsEvent': return 'RS Event';
                    case 'PIURepurchase': return 'PIU Repurchase';
                    default: input;
                }
            };
        })
        .filter("recipientDynamicType", () => {
            return (input) => {
                switch (input) {
                    case 'LinkedCompanyContacts': return 'Company Contacts';
                    case 'LinkedDistributionGroups': return 'Distribution Groups';
                    case 'LinkedEquityHolders': return 'Participants';
                    case 'LinkedGrantPackageCodes': return 'Grant Package Codes';
                    case 'LinkedGrants': return 'Grants';
                    case 'LinkedPlans': return 'Plans';
                    case 'LinkedSecurities': return 'Securities';
                    case 'LinkedSecurityIssues': return 'Security Issues';
                    case 'LinkedSeedCapitalIssues': return 'Seed Capital Issues';
                    case 'LinkedTransactions': return 'Transactions';
                    case 'LinkedNone': return 'None';
                    default: input;
                }
            };
        });
})();
