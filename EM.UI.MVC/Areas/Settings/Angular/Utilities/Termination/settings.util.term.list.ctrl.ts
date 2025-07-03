(() => {
    class SettingsUtilTermListController {

        protected selectedItems = [];
        protected spinnerStatus = { active: false };
        public refreshAfterDelDirFn = angular.noop;
        protected dataSource: IPromise<ITerminationListItem[]>;

        protected actionList: Readonly<uic.types.ICallbackAction[]> = [
            {
                displayName: 'Create New',
                action: () => this.$state.go('Termination.Details'),
                safeForReadOnly: false,
            }, {
                displayName: 'Delete Selected',
                action: () => this.deleteSelected(),
                safeForReadOnly: false,
                disabled: () => !this.selectedItems.length || this.spinnerStatus.active,
            },
        ];

        protected columnDefs: uiGrid.IColumnDef[] = [
            {
                field: 'terminationReason',
                displayName: 'Termination Reason',
                visible: true,
                cellFilter: "lookup",
                cellTooltip: true,
                filterCellFiltered: true,
            },
            {
                field: 'plans',
                displayName: 'Plans',
                visible: true,
                cellFilter: "pluck:'value' | join", // ui-grid does not like double quotes here
                filterCellFiltered: true,
                cellTooltip: true,
            },
            {
                field: 'awardTypes',
                displayName: 'Grant Types',
                visible: true,
                cellFilter: "join",
                filterCellFiltered: true,
                cellTooltip: true,
            },
            {
                field: 'qualificationNumber',
                displayName: 'Qualification #',
                visible: true,
                width: 140,
                cellClass: 'grid-align-number-right',
                headerCellClass: 'grid-align-number-right-header',
            },
            {
                field: 'flipTerminationReason',
                displayName: 'Applied Status',
                visible: true,
                cellFilter: "lookup",
                cellTooltip: true,
                filterCellFiltered: true,
            },
            {
                field: 'terminationAction',
                displayName: 'Action',
                visible: true,
                cellTooltip: true,
            }
        ];

        private options = {} as ITerminationRuleOptions & IStaticTerminationRuleOptions;
        private callingDataSourcePromiseFunction: (newPromise: IPromise<any>) => void;

        static readonly $inject = [
            '$confirm',
            '$q',
            '$state',
            'companyDateFilter',
            'companyShareFilter',
            'comparisonOperatorFilter',
            'settingsUtilTermService',
            'uiAlertsService',
            'utilitiesMainSvc',
        ];

        constructor(
            private readonly $confirm: IConfirmFactory,
            private readonly $q: ng.IQService,
            private readonly $state: ng.ui.IStateService,
            private readonly companyDateFilter: IFilterCompanyDate,
            private readonly companyShareFilter: IFilterCompanyShare,
            private readonly comparisonOperatorFilter: IFilterComparisonOperator,
            private readonly settingsUtilTermService: SettingsUtilTermService,
            private readonly uiAlertsService: uic.UiAlertsService,
            private readonly utilitiesMainSvc: settings.utilities.MainUtilitiesService,
        ) {
            this.uiAlertsService.clearAlerts();
            this.spinnerStatus.active = true;
            this.settingsUtilTermService.getTerminaionRuleOptions().then(options => {
                angular.extend(this.options, this.settingsUtilTermService.getOptions(), options);

                options.criteriaMetadata.forEach(c => this.columnDefs.push({
                    field: `conditions.${c.criteriaKey}`,
                    displayName: c.displayValue,
                    visible: false,
                    cellFilter: "join",
                    enableFiltering: true,
                    enableSorting: false,
                    cellTooltip: true,
                }));

                this.dataSource = this.getDataSourcePromise();

            }).catch(err => {
                this.uiAlertsService.clearAlerts();
                this.uiAlertsService.createErrorAlert(err);
            }).finally(() => {
                this.spinnerStatus.active = false;
            });
        }

        setCallingDataSourcePromiseFunction(directiveFn: (newPromise: IPromise<any>) => void) {
            this.callingDataSourcePromiseFunction = directiveFn;
        }

        setRefreshAfterDelFn = (directiveFn) => {
            this.refreshAfterDelDirFn = directiveFn;
        };

        public onClickRow = (row: ITerminationListItem) => {
            const targetId = row.id.split('/')[0];
            window.location.href = '/em/Settings/Utilities/Index#/Termination/' + targetId;
        };

        private getDataSourcePromise = () => {
            return this.settingsUtilTermService.getTerminationRulesList().then(x => {
                const listItems = x.data.flatMap((rule) => {
                    const list = rule.qualifications.map((qlf, idx) => {
                        const item = {
                            id: rule.id + '/' + idx,
                            awardTypes: rule.awardTypes,
                            plans: rule.plans,
                            terminationReason: rule.terminationReason,
                            terminationAction: this.options.terminationActions.find(t => t.id === qlf.action.terminationAction)?.value,
                            qualificationNumber: idx + 1,
                            flipTerminationReason: qlf.action.flipTerminationReason || rule.terminationReason,
                            conditions: {},
                        } as ITerminationListItem;

                        qlf.conditions.forEach((cond) => {
                            const content = this.getConditionColumnContent(cond);
                            if (!angular.isArray(item.conditions[cond.criteria.criteriaKey])) {
                                item.conditions[cond.criteria.criteriaKey] = [];
                            }
                            item.conditions[cond.criteria.criteriaKey].push(content);
                        });

                        return item;
                    });

                    return list;
                });

                x.data.forEach((rule) => {
                    listItems.push({
                        awardTypes: rule.awardTypes,
                        id: rule.id.toString(10),
                        plans: rule.plans,
                        terminationReason: rule.terminationReason,
                        terminationAction: this.options.terminationActions.find(t => t.id === rule.action.terminationAction)?.value,
                    } as ITerminationListItem);
                });

                listItems.sort((a, b) => {
                    const aTermReason = a.terminationReason?.value || '';
                    const bTermReason = b.terminationReason?.value || '';

                    // Primary sort by terminationReason.value (ascending)
                    const termReasonComparison = aTermReason.localeCompare(bTermReason);
                    if (termReasonComparison !== 0) {
                        return termReasonComparison;
                    }

                    // Secondary sort by qualificationNumber (ascending)
                    if (a.qualificationNumber < b.qualificationNumber) {
                        return -1;
                    }
                    if (a.qualificationNumber > b.qualificationNumber) {
                        return 1;
                    }

                    // Tertiary sort by id (ascending)
                    return a.id.localeCompare(b.id);
                });

                return listItems;
            });
        };

        private getConditionColumnContent = (condition: QualificationCondition) => {
            switch (condition.criteria.dataType) {
                case 'number':
                    return this.companyShareFilter(condition.numberValue);
                case 'dateRange':
                    return [condition.dateAValue, condition.dateBValue].filter(Boolean).map(this.companyDateFilter).join(' - ');
                case 'participant':
                    const label1 = this.options.equityHolderAttributes
                        .find(f => f.id === condition.equityHolderAttributeId)?.name || condition.equityHolderAttributeId;
                    return `${label1}: ${condition.textValue}`;
                case 'grant':
                    const label2 = this.options.grantAttributes
                        .find(f => f.id === condition.grantAttributeId)?.name || condition.grantAttributeId;
                    return `${label2}: ${condition.textValue}`;
                case 'country':
                    return `${condition.textValue}`;
                case 'dateDiff':
                    const labelA = this.getCriteriaDisplayValue(condition.funcArguments[0].criteriaKey);
                    const labelB = this.getCriteriaDisplayValue(condition.funcArguments[1].criteriaKey);
                    const operator = this.comparisonOperatorFilter(condition.operator);
                    return `Difference between ${labelA} and ${labelB} is ${operator} ${condition.numberValue} ${condition.numberValueUnit}`;
                default:
                    console.warn(`invalid dataType: ${condition.criteria.dataType}.`);
                    break;
            }
        };

        private getCriteriaDisplayValue = (criteriaKey: string) => {
            return this.options.criteriaMetadata?.find(f => f.criteriaKey === criteriaKey)?.displayValue || criteriaKey;
        };

        private deleteSelected = () => {
            if (!this.selectedItems.length) return;

            this.$confirm({
                text: 'Are you sure you want to delete the selected termination rules?',
                ok: 'Delete Selected'
            }, { size: 'sm' }).then(() => {
                this.spinnerStatus.active = true;
                this.uiAlertsService.info('Deleting termination rules\u2026');
                const promises = this.selectedItems.map(x => {
                    const [termRuleId, qualificationId] = x.id.split('/');
                    return this.settingsUtilTermService.deleteTerminationRule(termRuleId, qualificationId);
                });
                this.$q.all(promises).then(saveResults => {
                    this.uiAlertsService.success(`Successfully deleted ${saveResults.length} termination rule(s).`);
                    this.callingDataSourcePromiseFunction(
                        this.getDataSourcePromise().finally(() => {
                            this.spinnerStatus.active = false;
                        })
                    );
                }).catch(e => {
                    this.spinnerStatus.active = false;
                    this.uiAlertsService.danger('Failed to delete some termination rules.');
                });
            });
        };
    }

    angular.module('settings.util').controller('settingsUtilTermListController', SettingsUtilTermListController);
})();