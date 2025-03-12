namespace admin.participants {
    class ParticipantTermOverrideController implements ng.IController {

        public readonly spinner = { active: false };
        public readonly selectedRows = [];
        public readonly dataSourcePromise = this.participantSvc.getAllGrantsWithOutstandingSharesList(this.equityHolder.id);
        public readonly dataTransformer: (origData: any) => any;

        public readonly columnDefs = [
            {
                displayName: "Plan",
                field: "planName",
                visible: true,
                cellTooltip: true,
            }, {
                displayName: "Grant Number",
                field: "awardNumber",
                visible: true,
                cellTooltip: true,
            }, {
                displayName: "Grant Type",
                field: "awardType",
                visible: true,
                filter: { type: 'select' },
            }, {
                displayName: "Grant Date",
                field: "grantDate",
                cellFilter: "companyDate",
                visible: true,
                type: "date",
                cellClass: 'grid-align-center',
                headerCellClass: 'grid-align-center'
            }, {
                displayName: "Grant Price",
                field: "grantPrice",
                cellClass: 'grid-align-number-right',
                headerCellClass: 'grid-align-number-right-header',
                cellFilter: "customCurrency | suffix:(row.entity.stockExchangeCurrency || entity.stockExchangeCurrency)",
                visible: true,
            }, {
                displayName: "Outstanding",
                field: "shareBalance",
                cellFilter: "companyShare",
                type: "number",
                visible: true,
                cellClass: 'grid-align-number-right',
                headerCellClass: 'grid-align-number-right-header',
            }, {
                displayName: "Cancel",
                field: "_sharesToCancel",
                type: "number",
                visible: true,
                cellTemplate: `
<div class="ui-grid-cell-contents">
  <div name="inputForm" class="form-group" ng-if="['Continue Vest', 'Forfeit'].indexOf(row.entity._terminationAction) === -1">
    <input type="number" ng-model="MODEL_COL_FIELD" min="0" max="{{row.entity.shareBalance}}" id="{{row.entity.awardType}}-{{row.entity.id}}-stc" integer/>
  </div>
</div>`,
            }, {
                displayName: "Termination Action",
                field: "_terminationAction",
                visible: true,
                filter: {
                    type: this.uiGridConstants.filter.SELECT,
                    selectOptions: [
                        { value: '', label: '-- default --' },
                        { value: 'Forfeit', label: 'Forfeit' },
                        { value: 'Accelerate', label: 'Accelerate' },
                        { value: 'Continue Vest', label: 'Continue Vest' },
                    ],
                },
                cellTemplate: `
<div class="ui-grid-cell-contents">
  <div name="inputForm" class="form-group" ng-if="row.entity.shareBalance > (row.entity._sharesToCancel || 0)">
    <select ui-grid-edit-dropdown class="no-border" ng-class="'colt' + col.uid" ng-model="MODEL_COL_FIELD">
      <option value="">-- default --</option>
      <option value="Forfeit">Forfeit</option>
      <option value="Accelerate">Accelerate</option>
      <option value="Continue Vest">Continue Vest</option>
    </select>
  </div>
</div>`,
            }, {
                displayName: "Expiration Date",
                field: "_expirationDateOverride",
                visible: true,
                type: "date",
                cellTemplate: `
<div class="ui-grid-cell-contents" ng-if="['ISO', 'NQSO', 'PNQ', 'SSAR', 'CSAR'].indexOf(row.entity.awardType) > -1">
  <div name="inputForm" class="form-group">
    <date-picker-inline-edit input-id="{{row.entity.awardType}}-{{row.entity.id}}-ed" input-name="{{row.entity.awardType}}-{{row.entity.id}}-ed" date-model="MODEL_COL_FIELD"></date-picker-inline-edit>
  </div>
</div>`,
            },
        ] as uiGrid.IColumnDef[];


        // Injection notation needed for proper minification
        static readonly $inject = [
            "$uibModalInstance",
            "participantSvc",
            "equityHolder",
            "uiGridConstants",
        ];

        constructor(
            private readonly $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
            private readonly participantSvc,
            private readonly equityHolder: IEquityHolder,
            private readonly uiGridConstants: uiGrid.IUiGridConstants,
        ) {
            this.dataTransformer = (grants: any[]) => {
                return grants.map((grant: admin.grants.IGrant & admin.grants.GrantOverrideExtention) => {
                    if (grant.optionExpirationDate) {
                        grant._expirationDateOverride = new Date(grant.expirationDate); // TODO timezone issues?
                    }

                    // if user repoened this modal, let's load their previous values
                    var termOverrideItem = this.equityHolder.terminationOverrides?.find(
                        x => x.id === grant.id && x.awardType === grant.awardType);

                    if (termOverrideItem) {
                        grant._sharesToCancel = termOverrideItem.sharesToCancel;
                        grant._terminationAction = termOverrideItem.terminationAction;
                        grant._expirationDateOverride = termOverrideItem.optionExpirationDate;
                    }

                    return grant;
                });
            };
        }

        cancel = () => {
            this.$uibModalInstance.dismiss();
        };

        save = () => {
            const result = this.selectedRows.map((row: admin.grants.IGrant & admin.grants.GrantOverrideExtention) => ({
                id: row.id,
                awardType: row.awardType,
                sharesToCancel: ['Continue Vest', 'Forfeit'].indexOf(row._terminationAction) === -1 ? row._sharesToCancel : null,
                terminationAction: row._terminationAction,
                optionExpirationDate: row._expirationDateOverride,
            } as ITerminationOverrideItem));
            this.$uibModalInstance.close(result);
        };
    }

    angular.module("admin.participants")
        .controller("participantTermOverrideController", ParticipantTermOverrideController);
}