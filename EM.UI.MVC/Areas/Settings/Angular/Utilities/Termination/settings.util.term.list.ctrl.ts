(() => {
    class SettingsUtilTermListController {

        public selectedItems = [];
        public spinnerStatus = { active: false };
        public refreshAfterDelDirFn = angular.noop;
        public dataSource;
        public isInitialized = false;
        private options: ITerminationRuleOptions;

        columnDefs: uiGrid.IColumnDef[] = [
            {
                field: 'terminationReasonText',
                displayName: 'Termination Reason',
                visible: true,
                filterCellFiltered: true,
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
                cellFilter: "join", // ui-grid does not like double quotes here
                filterCellFiltered: true,
                cellTooltip: true,
            },
            {
                field: 'qualification.sortOrder',
                displayName: 'Qualification #',
                visible: true,
                cellFilter: "join", // ui-grid does not like double quotes here
                filterCellFiltered: true,
                cellTooltip: true,
            },
            {
                field: 'terminationAction',
                displayName: 'Action',
                visible: true,
                cellFilter: "join", // ui-grid does not like double quotes here
                filterCellFiltered: true,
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
        ];

        constructor(
            private readonly utilitiesMainSvc: settings.utilities.MainUtilitiesService,
            private readonly $state: ng.ui.IStateService,
            private readonly $q: ng.IQService,
            private readonly $confirm: IConfirmFactory,
            private readonly uiAlertsService: uic.UiAlertsService,
            private readonly settingsUtilTermService: SettingsUtilTermService,
        ) {
            this.dataSource = this.settingsUtilTermService.getTerminationRulesList().then(this.normalizeData);
            this.utilitiesMainSvc.isInitialized.intialized = true;
            this.uiAlertsService.clearAlerts();
            this.initializeAsync();
        }

        private async initializeAsync() {
            this.options = await this.settingsUtilTermService.getOptions();
            this.addCriteriaColumns(); 
        }

        setRefreshAfterDelFn = (directiveFn) => {
            this.refreshAfterDelDirFn = directiveFn;
        };

        public onClickRow = (row) => {
            var targetId = row.id.split('/')[0];
            window.location.href = '/em/Settings/Utilities/Index#/Termination/' + targetId;
        }

        private addCriteriaColumns = () => {
            this.options.criterias.forEach(c => this.columnDefs.push({
                field: `qualification.criteriaColumns.${c.key}`,
                displayName: c.value,
                visible: false,
                cellFilter: "join",
                enableFiltering: true,
                enableSorting: false,
                cellTooltip: true,
            }));
        }

        // Show use one qualification per line, if not qualifications, show only the term rule
        private normalizeData = (res): IPromise<DataResponse<ITerminationRule[]>> => {
            const data: ITerminationListItem[] = res.data.flatMap(({ qualifications, ...rest }) =>
                qualifications.length ? qualifications.map(q => ({ ...rest, qualification: q })) : [{ ...rest }]
            );

            data.forEach(r => {
                r.terminationReasonText = `${r.terminationReason.value} - ${r.terminationReason.description}`;
                r.qualification = this.normalizeQualification(r);
                r.terminationAction = this.normalizeAction(r);
                r.id = `${r.id}/${r.qualification?.id || 0}`;
            });

            return { ...res, data };
        };

        private getDateRangeText = (criteria: Criteria) => {
            return [criteria.fromDate, criteria.toDate]
                .filter(Boolean)
                .map(date => moment.utc(new Date(date)).format('MM/DD/YYYY'))
                .join(' - ');
        }

        private normalizeAction = (termRule: ITerminationListItem): string => {
            const actionId = termRule.qualification?.terminationAction || termRule.terminationAction;
            return this.options.terminationActions.find(t => t.id === actionId)?.value;
        }

        private normalizeQualification = (termRule: ITerminationListItem): ITerminationListItem["qualification"] => {
            if (!termRule.qualification) {
                return null;
            }

            const qualification: Qualification = {
                ...termRule.qualification,
                criteriaColumns: {},
                sortOrder: (termRule.qualification.sortOrder || 0) + 1,
                criterias: JSON.parse(termRule.qualification.expression),
            };

            qualification.criterias?.forEach(criteria => {
                let columnContent = '';
                const columnKey =  this.options.criterias.find(c => c.id === criteria.criteria.id)?.key;
                if (!qualification.criteriaColumns[columnKey]) qualification.criteriaColumns[columnKey] = [];

                switch (columnKey) {
                    case 'participantsAge':
                    case 'timeOfService':
                    case 'quantityOutstandingVested':
                        columnContent = `${criteria.valueNumber}`;
                        break;
                    case 'grantDate':
                    case 'lastVestDate':
                    case 'terminationDate':
                    case 'hireDate':
                    case 'birthDate':
                    case 'performanceStartDate':
                    case 'performanceEndDate':  
                        columnContent = this.getDateRangeText(criteria);
                        break;
                    case 'customParticipantField':
                    case 'customGrantField':
                        columnContent = `${criteria.selectedItem.description}: ${criteria.valueText}`;
                        break;
                    case 'countryOfResidence':
                        columnContent = `${criteria.selectedItem?.description || ''}`;
                        break;
                    case 'awardsGranted':
                        columnContent = `${criteria.valueText}`;
                        break;
                    default:
                        console.warn(`invalid criteria id: ${criteria.criteria.id}.`);
                        break;
                }

                qualification.criteriaColumns[columnKey].push(columnContent);
            });

            return qualification;
        }

        private deleteSelected = () => {
            if (!this.selectedItems.length) return;

            this.$confirm({
                text: 'Are you sure you want to delete the selected termination rules?',
                ok: 'Delete Selected'
            }, { size: 'sm' }).then(() => {
                this.spinnerStatus.active = true;
                const promises = this.selectedItems.map(x => {
                    const [termRuleId, qualificationId] = x.id.split('/');
                    return this.settingsUtilTermService.deleteTerminationRule(termRuleId, qualificationId);
                });
                this.$q.all(promises).then(saveResults => {
                    this.uiAlertsService.success(`Successfully deleted ${saveResults.length} termination rule(s).`);
                    this.refreshDataSource();//hard reaload
                }).catch(e => {
                    this.uiAlertsService.danger('Failed to delete some termination rules.');
                }).finally(() => {
                    this.spinnerStatus.active = false;
                });
            });
        };
        private refreshDataSource = () => {
            this.spinnerStatus.active = true;

            // Fetch the latest data
            this.dataSource = this.settingsUtilTermService.getTerminationRulesList()
                .then(this.normalizeData)
                .catch(error => {
                    console.error("Failed to refresh data source:", error);
                })
                .finally(() => {
                    this.spinnerStatus.active = false;
                   // this.refreshAfterDelDirFn?.(); // Optional UI logic
                });
        };
    }

angular.module('settings.util').controller('settingsUtilTermListController', SettingsUtilTermListController);
})();