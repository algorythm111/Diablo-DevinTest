(() => {
    class SettingsUtilTermListController {

        public selectedItems = [];
        public spinnerStatus = { active: false };
        public refreshAfterDelDirFn = angular.noop;
        public dataSource: IPromise<DataResponse<ITerminationListItem[]>>;

        private options = {} as ITerminationRuleOptions & IStaticTerminationRuleOptions;
        private callingDataSourcePromiseFunction: (newPromise: IPromise<any>) => void;

        columnDefs: uiGrid.IColumnDef[] = [
            {
                field: 'terminationReason',
                displayName: 'Termination Reason',
                visible: true,
                cellTooltip: true,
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
                cellTooltip: true,
                width: 140,
            },
            {
                field: 'terminationAction',
                displayName: 'Action',
                visible: true,
                cellTooltip: true,
            }
        ];

        actionList: Readonly<uic.types.ICallbackAction[]> = [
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

        public static readonly $inject = [
            'utilitiesMainSvc',
            '$state',
            '$q',
            '$confirm',
            'uiAlertsService',
            'settingsUtilTermService',
            'suffixFilter',
            'companyDateFilter',
            'comparisonOperatorFilter',
        ];

        constructor(
            private readonly utilitiesMainSvc: settings.utilities.MainUtilitiesService,
            private readonly $state: ng.ui.IStateService,
            private readonly $q: ng.IQService,
            private readonly $confirm: IConfirmFactory,
            private readonly uiAlertsService: uic.UiAlertsService,
            private readonly settingsUtilTermService: SettingsUtilTermService,
            private readonly suffixFilter: IFilterSuffix,
            private readonly companyDateFilter: IFilterCompanyDate,
            private readonly comparisonOperatorFilter: IFilterComparisonOperator,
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
                        let item = {
                            id: rule.id + '/' + idx,
                            awardTypes: rule.awardTypes,
                            plans: rule.plans,
                            terminationReason: this.suffixFilter(rule.terminationReason.value, rule.terminationReason.description, ' - '),
                            terminationAction: this.options.terminationActions.find(t => t.id === qlf.action.terminationAction)?.value,
                            qualificationNumber: idx + 1,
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
                        terminationReason: this.suffixFilter(rule.terminationReason.value, rule.terminationReason.description, ' - '),
                        terminationAction: this.options.terminationActions.find(t => t.id === rule.action.terminationAction)?.value,
                    } as ITerminationListItem);
                });

                listItems.sort((a, b) => a.terminationReason.localeCompare(b.terminationReason) || a.id.localeCompare(b.id));

                return { data: listItems } as DataResponse<ITerminationListItem[]>;
            });
        };

        private getConditionColumnContent = (condition: QualificationCondition) => {
            switch (condition.criteria.dataType) {
                case 'number':
                    return `${condition.numberValue}`;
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