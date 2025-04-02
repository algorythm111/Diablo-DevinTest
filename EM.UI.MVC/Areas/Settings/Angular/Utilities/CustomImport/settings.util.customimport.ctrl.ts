namespace settings.utilities {
    class SettingsUtilitiesCustomImportController implements ng.IController {
        public selectedItems: CustomImportLayoutDescriptor[] = [];
        public spinnerStatus = { active: false };
        public dataSource: Promise<CustomImportLayoutDescriptor[]>;

        public columnDefs: Readonly<uiGrid.IColumnDef[]> = [
            {
                field: 'name',
                displayName: 'Layout Name',
                visible: true,
                filterCellFiltered: true,
                cellTooltip: true,
            },
            {
                field: 'fileTypeName',
                displayName: 'File Type Name',
                visible: true,
                filterCellFiltered: true,
                cellTooltip: true,
            },
            {
                field: 'importTypeName',
                displayName: 'Import Type',
                visible: true,
                filterCellFiltered: true,
                cellTooltip: true,
            },
            {
                field: 'fileNameTemplate',
                displayName: 'File Name Template',
                visible: true,
                filterCellFiltered: true,
                cellTooltip: true,
            }
        ];

        public actionList: Readonly<uic.types.ICallbackAction[]> = [
            {
                displayName: 'New Custom Import Layout',
                action: () => this.newCustomImportLayout(),
                safeForReadOnly: false,
            },
            {
                displayName: 'Delete Selected Custom Import Layout',
                action: () => this.deleteSelected(),
                safeForReadOnly: false,
                disabled: () => !this.selectedItems.length || this.spinnerStatus.active || this.selectedItems.some(x => !x.cImpLayoutId),
            },
            {
                displayName: 'View Change History',
                action: () => this.viewSelectedLayoutHistory(),
                safeForReadOnly: false,
                disabled: () => this.selectedItems.length !== 1 || this.spinnerStatus.active || !this.selectedItems[0].cImpLayoutId,
            },
            {
                displayName: 'Manage Automated Imports',
                action: () => this.manageAutomatedImports(),
                safeForReadOnly: false,
            },
        ];

        public static readonly $inject: string[] = [
            'utilitiesMainSvc',
            '$scope',
            '$state',
            "$uibModal",
            '$confirm',
            'uiAlertsService',
            'customImportGateway',
        ];

        constructor(
            private readonly utilitiesMainSvc: settings.utilities.MainUtilitiesService,
            private readonly $scope: ng.IScope,
            private readonly $state: ng.ui.IStateService,
            private readonly $uibModal: ng.ui.bootstrap.IModalService,
            private readonly $confirm: IConfirmFactory,
            private readonly uiAlertsService: uic.UiAlertsService,
            private readonly customImportGateway: ISettingsUtilitiesCustomImportGateway,
        ) {
            this.init();
        }

        private async init(): Promise<void> {
            try {
                this.utilitiesMainSvc.isInitialized.intialized = false;
                this.uiAlertsService.clearAlerts();
                this.dataSource = this.customImportGateway.getCustomImportLayoutsTable().then(x => {
                    x.data.forEach(d => {
                        d.importTypeName = this.getImportTypeName(d);
                    });
                    return x.data;
                }).finally(async () => {
                    await this.$scope.$applyAsync();
                });
            } catch (e) {
                this.uiAlertsService.createErrorAlert(e);
            } finally {
                this.utilitiesMainSvc.isInitialized.intialized = true;
            }
        }

        // #region Accessors: Public

        get rowOnClick() {
            return (selectedFile: CustomImportLayoutDescriptor) => {
                if (selectedFile.importType) {
                    this.editSelected(selectedFile);
                }
            }
        }

        // #endregion

        // #region actions

        private newCustomImportLayout(): void {
            this.uiAlertsService.clearAlerts();
            const modalInstance = this.$uibModal.open({
                templateUrl: '/em/Areas/Settings/Angular/Utilities/CustomImport/NewLayout/settings.util.customimport.newlayout.tmpl.html',
                controller: 'SettingsUtilitiesCustomImportNewLayoutController',
                controllerAs: 'ctrl',
                size: 'sm',
                scope: this.$scope,
                resolve: {
                }
            });

            modalInstance.result.then((params) => {
                if (params) {
                    this.$state.go('CustomImport.Mapping', params);
                }
            });
        }

        public editSelected(selectedFile): void {
            var modalInstance = this.$uibModal.open({
                templateUrl: '/em/Areas/Administration/Angular/Status/admin.status.modal.modifycimplayout.html',
                controller: 'cImpLayoutModifyModalController',
                controllerAs: 'ctrl',
                size: 'bulk-edit',
                backdrop: 'static',
                keyboard: false,
                scope: this.$scope,
                resolve: {
                    cImplog: {
                        layoutId: selectedFile.cImpLayoutId,
                        actionType: selectedFile.actionType,
                        fileType: selectedFile,
                    }
                }
            });
            modalInstance.result.then(async (result: ISaveResult) => {
                this.uiAlertsService.clearAlerts();
                if (result.successful) {
                    await this.$state.reload();
                    this.uiAlertsService.success(`Layout Modified Successfully`);
                } else {
                    this.uiAlertsService.addDanger('Error Occured while editing Custom Import Layout');
                }
            });
        }

        private viewSelectedLayoutHistory(): void {
            if (this.selectedItems.length !== 1) return;
            var modalInstance = this.$uibModal.open({
                templateUrl: '/em/Areas/Settings/Angular/Utilities/CustomImport/LayoutHistory/settings.util.customimport.layouthistory.tmpl.html',
                controller: 'SettingsUtilitiesCustomImportLayoutHistoryController',
                controllerAs: 'ctrl',
                size: 'sm',
                scope: this.$scope,
                resolve: {
                    cImpLayoutLog: {
                        connectorCompanyFileId: this.selectedItems[0].connectorCompanyFileId,
                        cImpLayoutName: this.selectedItems[0].name,
                    }
                }
            });

            modalInstance.result.then(function (result) {
                return;
            });
        }

        private deleteSelected(): void {
            if (!this.selectedItems.length) return;

            this.$confirm({
                text: 'Deleting Custom Import Layouts is permanent. Are you sure you want to proceed?',
                ok: 'OK'
            }, { size: 'sm' }).then(async () => {
                try {
                    this.spinnerStatus.active = true;
                    const promises = this.selectedItems.map(x => this.customImportGateway.deleteCustomImportLayout(x.cImpLayoutId));
                    const saveResults = await Promise.all(promises);
                    this.spinnerStatus.active = false;
                    await this.$state.reload();
                    if (saveResults.every(saveResult => saveResult.successful)) {
                        this.uiAlertsService.success(`Successfully Deleted ${saveResults.length} Custom Import Layout(s)`);
                    } else {
                        this.uiAlertsService.addDanger('Error Occured while deleting some Custom Import Layout(s)');
                    }
                } catch (e) {
                    this.uiAlertsService.createErrorAlert(e);
                    this.spinnerStatus.active = false;
                }
            });
        }

        private manageAutomatedImports(): void {
            this.uiAlertsService.clearAlerts();
            const modalInstance = this.$uibModal.open({
                templateUrl: '/em/Areas/Settings/Angular/Utilities/CustomImport/ManageAutomatedImports/settings.util.customimport.manageautomatedimports.modal.tmpl.html',
                controller: 'CustomImportManageAutomatedImportsController',
                controllerAs: 'ctrl',
                size: 'sm',
                scope: this.$scope,
                resolve: {
                }
            });

            modalInstance.result.then(async (result: ISaveResult) => {
                if (result.successful) {
                    await this.$state.reload();
                    this.uiAlertsService.success('Template name has been saved successfully');
                }
            });
        }
        
        private getImportTypeName(layout: CustomImportLayoutDescriptor): string {
            switch (layout.layoutType) {
                case LayoutType.F:
                    return 'Flex';
                case LayoutType.C:
                    {
                        switch (layout.importType) {
                            case CustomImportOperation.Insert:
                                return 'Insert';
                            case CustomImportOperation.Update:
                                return 'Update';
                            case CustomImportOperation.InsertAndUpdate:
                                return 'Insert and Update';
                            default:
                                return '';
                        }
                    }
                default:
                    return '';
            }
        }

        // #endregion
    }
    (function () {
        angular.module('settings.util')
            .controller('SettingsUtilitiesCustomImportController', SettingsUtilitiesCustomImportController);
    })();
}
