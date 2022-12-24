@Inject(
    "DevOpsService",
    "$scope",
    "DevOpsService",
)
class EnvelopeReleasesController implements ng.IController {
    constructor(
        private readonly devOpsService: DevOpsService,
        private readonly $scope: any,
    ) {
        this.$scope.datatransformer = this.datatransformer.bind(this);
    }

    columnDefs: uiGrid.IColumnDef[] = [
        {
            field: 'rank',
            displayName: 'Rank',
            visible: true,
            width: 80,
        }, {
            field: 'companyName',
            displayName: 'Company Name',
            visible: true,
        }, {
            field: 'packageName',
            displayName: 'Package Name',
            visible: true,
        }, {
            field: 'packageType',
            displayName: 'Package Type',
            visible: true,
            width: 230,
            filter: { type: "select" },
            cellFilter: 'packageType'
        }, {
            field: 'status',
            displayName: 'Status',
            visible: true,
            width: 130,
            cellFilter: 'queueStatus'
        }, {
            field: 'createDateTime',
            displayName: 'Created',
            visible: true,
            cellFilter: "companyDateTime",
            type: "date",
            filter: { type: 'date' },
            width: 190
        }, {
            field: 'linkType',
            displayName: 'Link Type',
            visible: true,
            cellFilter: 'recipientLinkType'
        }, {
            field: 'recipientDynamicType',
            displayName: 'Recipient Type',
            visible: true,
            cellFilter: 'recipientDynamicType'
        }, {
            field: 'statusDateTime',
            displayName: 'Status Date',
            visible: true,
            cellFilter: "companyDateTime",
            type: "date",
            filter: { type: 'date' },
            width: 190
        },
    ];

    dataSourcePromise = this.devOpsService.getActiveReleases();

    private datatransformer(array: IReleaseQueueItem[]) {
        angular.forEach(array, value => {
            value.createDateTime = new Date(value.createDateTime);
            value.statusDateTime = new Date(value.statusDateTime);
        });
        return array;
    }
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
