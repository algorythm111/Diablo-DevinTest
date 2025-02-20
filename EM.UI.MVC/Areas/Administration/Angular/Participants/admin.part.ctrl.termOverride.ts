namespace admin.participants {
    class ParticipantTermOverrideController implements ng.IController {

        public readonly spinner = { active: false };
        public readonly selectedRows = [];
        public readonly dataSourcePromise = this.participantSvc.getAllGrantsList(this.equityHolder.id);
        public readonly dataTransformer: (origData: any) => any;

        public readonly columnDefs = [
            {
                name: "planName",
                displayName: "Plan",
                field: "planName",
                type: 'text',
                visible: true,
                cellTooltip: true,
            }, {
                name: "awardNumber",
                displayName: "Grant Number",
                field: "awardNumber",
                type: "string",
                visible: true,
                cellTooltip: true,
            }, {
                name: "awardType",
                displayName: "Grant Type",
                field: "awardType",
                type: "string",
                visible: true,
                filter: { type: 'select' },
            }, {
                name: "grantDate",
                displayName: "Grant Date",
                field: "grantDate",
                cellFilter: "companyDate",
                visible: true,
                type: "date",
                cellClass: 'grid-align-center',
                headerCellClass: 'grid-align-center'
            }, {
                name: "grantPrice",
                displayName: "Grant Price",
                field: "grantPrice",
                cellClass: 'grid-align-number-right',
                headerCellClass: 'grid-align-number-right-header',
                cellFilter: "customCurrency | suffix:(row.entity.stockExchangeCurrency || entity.stockExchangeCurrency)",
                visible: true,
            }, {
                name: "shareBalance",
                displayName: "Outstanding",
                field: "shareBalance",
                cellFilter: "companyShare",
                type: "number",
                visible: true,
                cellClass: 'grid-align-number-right',
                headerCellClass: 'grid-align-number-right-header',
            }, {
                name: "sharesToCancel",
                displayName: "Cancel",
                field: "sharesToCancel",
                type: "number",
                visible: true,
                cellTemplate: `
<div class="ui-grid-cell-contents">
    <input type="number" ng-model="MODEL_COL_FIELD" min="0" max="{{row.entity.shareBalance}}" id="{{row.entity.awardType}}-{{row.entity.id}}-stc" integer/>
</div>`,
            }, {
                name: "accelerateVesting",
                displayName: "Accel Vest",
                field: "accelerateVesting",
                type: "boolean",
                cellClass: "text-center",
                headerCellClass: "text-center",
                visible: true,
                filteringDisabled: true,
                cellTemplate: `
<div class="ui-grid-cell-contents">
    <div class="checkbox checkbox-primary">
        <input type="checkbox" ng-model="MODEL_COL_FIELD" id="{{row.entity.awardType}}-{{row.entity.id}}-av" ng-checked="{{COL_FIELD}}"/>
        <label for="{{row.entity.awardType}}-{{row.entity.id}}-av"></label>
    </div>
</div>`,
            }, {
                name: "optionExpirationDate",
                displayName: "Expiration Date",
                field: "optionExpirationDate",
                visible: true,
                type: "date",
                enableCellEdit: true,
                cellTemplate: `
<div class="ui-grid-cell-contents" ng-if="['ISO', 'NQSO', 'PNG', 'SSAR', 'CSAR'].indexOf(row.entity.awardType) > -1">
    <form name="inputForm">
        <date-picker-inline-edit input-id="{{row.entity.awardType}}-{{row.entity.id}}-ed" input-name="{{row.entity.awardType}}-{{row.entity.id}}-ed" date-model="MODEL_COL_FIELD"></date-picker-inline-edit>
    </form>
</div>`,
            },
        ] as uiGrid.IColumnDef[];


        static readonly $inject = [
            "$uibModalInstance",
            "participantSvc",
            "equityHolder",
        ];

        constructor(
            private readonly $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
            private readonly participantSvc,
            private readonly equityHolder: IEquityHolder,
        ) {
            this.dataTransformer = (origData: any[]) => {
                return origData.map((item/*: admin.grants.IGrant*/) => {
                    if (item.optionExpirationDate) {
                        item.optionExpirationDate = new Date(item.optionExpirationDate); // TODO timezone issues?
                    }

                    // if user repoened this modal, let's load their previous values
                    var termOverrideItem = this.equityHolder.terminationOverrides?.find(
                        (to) => to.id === item.id && to.awardType === item.awardType);

                    if (termOverrideItem) {
                        item.sharesToCancel = termOverrideItem.sharesToCancel;
                        item.accelerateVesting = termOverrideItem.accelerateVesting;
                        item.optionExpirationDate = termOverrideItem.optionExpirationDate;
                    }

                    return item;
                });
            };
        }

        cancel = () => {
            this.$uibModalInstance.dismiss();
        };

        save = () => {
            const result = this.selectedRows.map((row) => ({
                id: row.id,
                awardType: row.awardType,
                sharesToCancel: row.sharesToCancel,
                accelerateVesting: row.accelerateVesting,
                optionExpirationDate: row.optionExpirationDate,
            } as ITerminationOverrideItem));
            this.$uibModalInstance.close(result);
        };
    }

    angular.module("admin.participants")
        .controller("participantTermOverrideController", ParticipantTermOverrideController);
}