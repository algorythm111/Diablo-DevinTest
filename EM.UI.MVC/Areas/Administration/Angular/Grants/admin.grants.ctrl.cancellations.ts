namespace admin.grants {
    (() => {
        class AdminGrantsCancellationsController implements ng.IController {
            public safeForReadOnly: boolean;
            public selectedCancellations: any[];
            public gridOptions: any;
            public precision: number;
            public deuCashPrecision: number;
            public infoSection: any;
            public detailSection: any;
            public toggleAllText: string;
    
            static readonly $inject = ["grantService", "grantValidationService", "$uibModal", "uiAlertsService", "$scope", "$localStorage", "$state", "$q", "$confirm", 'grantConstants'];
    
            constructor(
                private readonly grantService: any,
                private readonly grantValidationService: any,
                private readonly $uibModal: ng.ui.bootstrap.IModalService,
                private readonly uiAlertsService: uic.UiAlertsService,
                private readonly $scope: ng.IScope,
                private readonly $localStorage: any,
                private readonly $state: ng.ui.IStateService,
                private readonly $q: ng.IQService,
                private readonly $confirm: IConfirmFactory,
                private readonly grantConstants: IGrantConstants
            ) {
                this.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;
                this.selectedCancellations = [];
                this.gridOptions = {
                    columnDefs: [],
                    allowCheckboxRemoval: true,
                    allowRowClick: this.safeForReadOnly
                };
                this.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;
                this.precision = $localStorage.userProfileLocal.deuPrecision;
                this.deuCashPrecision = 2;
                this.infoSection = { open: true };
                this.detailSection = { open: true };
                this.toggleAllText = "Collapse All";
    
                this.initializeCancellationDetails();
                $scope.$on('grantDataReady', () => {
                    this.grantService.isInitialized.initialized = false;
                    this.initializeCancellationDetails();
                });
            }
     
            optionsColDef: uiGrid.IColumnDef[] = [
                {
                    field: "vestDateForCancelledShares", displayName: "Vest Date", enableColumnMenu: false, cellFilter: "date: MM/dd/yyyy", filterCellFiltered: true, enableCellEdit: false, cellClass: 'grid-align-center', type: "date", width: '*'
                },
                {
                    field: "transanctionNumber", displayName: "Transaction Number", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', width: '*'
                },
                {
                    field: "clientSequenceNumber", displayName: "Client Seq. Number", enableColumnMenu: false, enableCellEdit: false, type: "text", cellClass: 'grid-align-number-right', width: '*'
                },
                {
                    field: "displayCancellationDate", displayName: "Cancellation Date", enableColumnMenu: false, cellFilter: "date: MM/dd/yyyy", filterCellFiltered: true, enableCellEdit: false, cellClass: 'grid-align-center', type: "date", width: '*'
                },
                {
                    field: "sharesCancelled", displayName: "Shares Cancelled", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', width: '*', cellFilter: this.grantService.formatShareNumber()
                },
                {
                    field: "cancellationReason", displayName: "Reason", enableColumnMenu: false, enableCellEdit: false, type: "text", width: '*'
                },
                {
                    field: "expenseTreatment", displayName: "Expense Treatment", enableColumnMenu: false, enableCellEdit: false, type: "text", width: '*'
                },
                {
                    field: "displayEffectiveDate", displayName: "Effective Date", enableColumnMenu: false, cellFilter: "date: MM/dd/yyyy", filterCellFiltered: true, enableCellEdit: false, cellClass: 'grid-align-center', type: "date", width: '*'
                }
            ];
    
            awardsColDef: uiGrid.IColumnDef[] = [
                {
                    field: "vestDateForCancelledShares", displayName: "Vest Date", enableColumnMenu: false, cellFilter: "date: MM/dd/yyyy", filterCellFiltered: true, enableCellEdit: false, cellClass: 'grid-align-center', type: "date", width: '*'
                },
                {
                    field: "displayCancellationDate", displayName: "Cancellation Date", enableColumnMenu: false, cellFilter: "date: MM/dd/yyyy", filterCellFiltered: true, enableCellEdit: false, cellClass: 'grid-align-center', type: "date", width: '*'
                },
                {
                    field: "sharesCancelled", displayName: "Shares Cancelled", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', width: '*', cellFilter: this.grantService.formatShareNumber()
                },
                {
                    field: "deUsCancelled", displayName: "DE Shares Cancelled", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', width: '*', cellFilter: this.grantService.formatShareNumber()
                },
                {
                    field: "cancellationReason", displayName: "Reason", enableColumnMenu: false, enableCellEdit: false, type: "text", width: '*'
                },
                {
                    field: "expenseTreatment", displayName: "Expense Treatment", enableColumnMenu: false, enableCellEdit: false, type: "text", width: '*'
                },
                {
                    field: "displayEffectiveDate", displayName: "Effective Date", enableColumnMenu: false, cellFilter: "date: MM/dd/yyyy", filterCellFiltered: true, enableCellEdit: false, cellClass: 'grid-align-center', type: "date", width: '*'
                }
            ];
    
            baseType() {
                let optionTypes = [
                    this.grantConstants.awardOrSecurityType.iso,
                    this.grantConstants.awardOrSecurityType.nqso,
                    this.grantConstants.awardOrSecurityType.ssar,
                    this.grantConstants.awardOrSecurityType.csar,
                    this.grantConstants.awardOrSecurityType.pnq
                ];
    
                let awardTypes = [
                    this.grantConstants.awardOrSecurityType.rsa,
                    this.grantConstants.awardOrSecurityType.rsp,
                    this.grantConstants.awardOrSecurityType.rsu,
                    this.grantConstants.awardOrSecurityType.crsu
                ];
    
                let perfAwardTypes = [
                    this.grantConstants.awardOrSecurityType.pssb,
                    this.grantConstants.awardOrSecurityType.psub,
                    this.grantConstants.awardOrSecurityType.cpsub,
                    this.grantConstants.awardOrSecurityType.pssm,
                    this.grantConstants.awardOrSecurityType.psum,
                    this.grantConstants.awardOrSecurityType.cpsum
                ];
    
                const isTimeBasedPiu = (grant: any): boolean => {
                    return grant.awardType === "PIU" && grant.piuVestingType === "Time Based";
                }
    
                const isPerformanceBasedPiu = (grant: any): boolean => {
                    return grant.awardType === "PIU" && grant.piuVestingType === "Performance Based";
                }
    
                if (optionTypes.indexOf(this.grantService.grant.awardType) >= 0) {
                    return this.grantConstants.baseGrantType.option;
                } else if (awardTypes.indexOf(this.grantService.grant.awardType) >= 0 || isTimeBasedPiu(this.grantService.grant)) {
                    return this.grantConstants.baseGrantType.award;
                } else if (perfAwardTypes.indexOf(this.grantService.grant.awardType) >= 0 || isPerformanceBasedPiu(this.grantService.grant)) {
                    return this.grantConstants.baseGrantType.perfAward;
                } else {
                    return 'unknown';
                }
            }
    
            toggleAll() {
                if (this.toggleAllText === "Collapse All") {
                    this.infoSection.open = this.detailSection.open = false;
                    this.toggleAllText = "Expand All";
                } else {
                    this.infoSection.open = this.detailSection.open = true;
                    this.toggleAllText = "Collapse All";
                }
            }
    
            onClickOfCancellationRow(rowEntity: any) {
                this.uiAlertsService.clearAlerts();
    
                let cancellationDetail = window.angular.copy(rowEntity);
                cancellationDetail.vestDate = new Date(cancellationDetail.vestDateForCancelledShares);
                let modalPromise = this.$uibModal.open({
                    templateUrl:
                        "/em/Areas/Administration/Angular/Grants/admin.grants.modal.edit.cancellation.detail.html",
                    controller: "adminGrantsUpdateCancellationDetailsController",
                    controllerAs: 'ctrl',
                    size: 'sm',
                    resolve: {
                        cancellationInfo: () => {
                            return {
                                id: this.grantService.grant.id,
                                baseType: this.baseType(),
                                cancellationDetail: cancellationDetail
                            };
                        }
                    }
                });
    
                modalPromise.result.then(cancellationInfo => {
                    this.grantService.isInitialized.initialized = false;
                    const simpleCancellationDto = {
                        id: cancellationInfo.cancellationDetail.id,
                        cancellationDate: cancellationInfo.cancellationDetail.cancellationDate,
                        clientSequenceNumber: cancellationInfo.cancellationDetail.clientSequenceNumber,
                        effectiveDate: cancellationInfo.cancellationDetail.effectiveDate
                    };
                    this.saveCancellationDetailChanges(simpleCancellationDto);
                });
            }
    
            saveCancellationDetailChanges(simpleCancellationDto: any) {
                this.uiAlertsService.clearAlerts();
                this.uiAlertsService.createSavingAlert();
    
                let savePromise;
                if (this.grantConstants.baseGrantType.award === this.baseType()) {
                    savePromise = this.grantService.updateAwardCancellationDetails(this.grantService.grant.id, simpleCancellationDto);
                } else if (this.grantConstants.baseGrantType.perfAward === this.baseType()) {
                    savePromise = this.grantService.updatePerformanceRsCancellationDetails(this.grantService.grant.id, simpleCancellationDto);
                } else {
                    savePromise = this.grantService.updateOptionCancellationDetails(this.grantService.grant.id, simpleCancellationDto);
                }
    
                savePromise.then(result => {
                    if (result.successful) {
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.createSavedAlert();
                        this.$scope.$emit('finishUpdatingInGrantsIndependentTab', true);
                    }
                });
                savePromise.catch(err => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(err);
                    this.grantService.isInitialized.initialized = true;
                });
            }
    
            deleteCancellations() {
                this.$confirm({ text: 'Selected ' + this.selectedCancellations.length + ' Cancellation(s) will be deleted. This cannot be reversed.' }, { size: 'sm' })
                    .then(() => {
                        this.grantService.isInitialized.initialized = false;
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.addNewAlert({
                            type: 'info',
                            message: 'Deleting ' + this.selectedCancellations.length + ' cancellations records.'
                        });
    
                        let promises = [];
                        this.selectedCancellations.forEach(cancellation => {
                            if (this.grantConstants.baseGrantType.award === this.baseType()) {
                                promises.push(this.grantService.deleteAwardCancellations(this.grantService.grant.id, cancellation.id));
                            } else if (this.grantConstants.baseGrantType.perfAward === this.baseType()) {
                                promises.push(this.grantService.deletePerformanceAwardCancellations(this.grantService.grant.id, cancellation.id));
                            } else {
                                promises.push(this.grantService.deleteOptionCancellations(this.grantService.grant.id, cancellation.id));
                            }
                        });
    
                        this.$q.all(promises).then(results => {
                                let successfulCount = 0;
                                let warnings = [];
                                results.forEach(result => {
                                    if (result.successfulWithWarnings) {
                                        warnings = warnings.concat(result.warnings);
                                    } else if (result.successful) {
                                        successfulCount += 1;
                                    }
                                });
    
                                this.uiAlertsService.clearAlerts();
                                if (successfulCount === this.selectedCancellations.length) {
                                    this.uiAlertsService.addNewAlert({
                                        type: 'success',
                                        message: 'Deleted ' + successfulCount + ' cancellation(s).'
                                    });
                                } else if (warnings.length > 0) {
    
                                    this.uiAlertsService.addNewAlert({
                                        type: 'danger',
                                        message: 'Error deleting some or all the cancellation(s). Please see the warnings below.'
                                    });
    
                                    warnings.forEach(warning => {
                                        this.uiAlertsService.addNewAlert({
                                            type: 'warning',
                                            message: warning
                                        });
                                    });
    
                                } else {
                                    this.uiAlertsService.addNewAlert({
                                        type: 'danger',
                                        message: 'Error deleting cancellation(s).'
                                    });
                                }
    
    
                                this.$scope.$emit('finishUpdatingInGrantsIndependentTab', true);
                            },
                            err => {
                                this.uiAlertsService.clearAlerts();
                                this.uiAlertsService.createErrorAlert(err);
                                this.grantService.isInitialized.initialized = true;
                            });
                    });
            }
    
            createNewCancellation() {
                if (this.baseType() === 'option' && this.grantService.grant.awardType === 'ISO') {
                    this.grantService.isInitialized.initialized = false;
                    const isValidPromise = this.grantService.validateIso422d(this.grantService.grant.id);
                    isValidPromise.then(result => {
                        this.uiAlertsService.clearAlerts();
                        if (result) {
                            if (result.value) {
                                this.showWarningForIso422NonCompliance();
                            } else {
                                this.grantService.isInitialized.initialized = true;
                                this.openCancellationInput();
                            }
                        }
                    });
                    isValidPromise.catch(err => {
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.createErrorAlert(err);
                    });
                    isValidPromise.finally(() => {
                        this.grantService.isInitialized.initialized = true;
                    });
                } else {
                    this.openCancellationInput();
                }
            }
    
            showWarningForIso422NonCompliance() {
                if (this.baseType() === 'option' && this.grantService.grant.awardType === 'ISO') {
                    this.$uibModal.open({
                        templateUrl:
                            '/em/Areas/Administration/Angular/Grants/admin.grants.modal.warningForIso422Cancellation.html',
                        controller: 'adminGrantsIso4ddValidationCancellationWarningCtrl',
                        controllerAs: 'ctrl',
                        size: 'sm'
                    });
                }
            }
    
            openCancellationInput() {
                this.uiAlertsService.clearAlerts();
    
                if (['unknown'].indexOf(this.baseType()) > -1) {
                    const modalInstance = this.$uibModal.open({
                        templateUrl:
                            "/em/Areas/Administration/Angular/Grants/admin.grants.tmpl.createGrantCancellation.html",
                        controller: "adminCreateGrantsCancellationsController",
                        controllerAs: 'ctrl',
                        size: 'sm',
                        resolve: {
                            cancellationInfo: () => ({
                                id: this.grantService.grant.id,
                                baseType: this.baseType()
                            })
                        }
                    });
    
                    modalInstance.result.then(cancellation => {
                        this.grantService.isInitialized.initialized = false;
                        let alert: IAlert = {
                            type: "info",
                            message: "Cancelling grant..."
                        };
                        this.uiAlertsService.addNewAlert(alert);
    
                        let cancelPromise: ng.IPromise<ISaveResult>;
                        if (['ISO', 'NQSO', 'SSAR', 'CSAR'].indexOf(this.grantService.grant.awardType) >= 0) {
                            cancelPromise = this.grantService.cancelOptions(this.grantService.grant.id, cancellation.cancellationDate);
                        } else if (['RSU', 'RSA', 'RSP', 'CRSU'].indexOf(this.grantService.grant.awardType) >= 0) {
                            cancelPromise = this.grantService.cancelRestrictedAwards(this.grantService.grant.id, cancellation.sharesCancelled, cancellation.cancellationDate);
                        } else if (['PSUM', 'PSUB', 'PSSB', 'PSSM', 'CPSUB', 'CPSUM'].indexOf(this.grantService.grant.awardType) >= 0) {
                            cancelPromise = this.grantService.cancelPerformanceAwards(this.grantService.grant.id, cancellation.sharesCancelled, cancellation.cancellationDate);
                        } else if (['PNQ'].indexOf(this.grantService.grant.awardType) >= 0) {
                            cancelPromise = this.grantService.cancelPerformanceOptions(this.grantService.grant.id, cancellation.cancellationDate);
                        }
    
                        cancelPromise.then(resp => {
                            this.uiAlertsService.clearAlerts();
                            if (!resp.successful) {
                                this.uiAlertsService.createErrorAlert(resp.errors[0]);
                                return;
                            }
    
                            alert = {
                                type: "success",
                                message: "Grant cancellation successful ..."
                            };
                            this.uiAlertsService.addNewAlert(alert);
    
                            this.$scope.$emit('finishUpdatingInGrantsIndependentTab', true);
                        });
    
                        cancelPromise.catch(err => {
                            this.uiAlertsService.clearAlerts();
                            this.uiAlertsService.createErrorAlert(err);
                            this.grantService.isInitialized.initialized = true;
                        });
                    });
                } else {
                    this.$state.go("Cancellations.NewCancellation");
                }
            }
    
            initializeCancellationDetails() {
                if (!angular.isUndefined(this.grantService.grant.cancellations) && this.grantService.grant.cancellations.length > 0) {
    
                    const isRepurchase = (this.grantService.grant.repurchases && this.grantService.grant.repurchases.length > 0) || false;
                    const maxRepurchaseDate = isRepurchase ? new Date(Math.max(...this.grantService.grant.repurchases.map(repurchase => new Date(repurchase.repurchasedate)))) : null;
    
                    if (this.baseType() === this.grantConstants.baseGrantType.award) {
                        this.grantService.grant.cancellations.forEach(item => {
                            let segments = [];
    
                            this.grantService.grant.vestingSchedules.forEach(schedule => {
                                schedule.vestingSegments.forEach(segment => {
                                    segments.push(segment);
                                });
                            });
                            item.isEventTrue = segments.filter(segment => segment.processed && segment.vestDate === item.vestDateForCancelledShares).length > 0;
                            
                            if (!item.isEventTrue && isRepurchase) {
                                const vestDateToCompare = new Date(item.vestDateForCancelledShares);
                                item.isEventTrue = vestDateToCompare <= maxRepurchaseDate;
                            }
                        });
                    } else if (this.baseType() === this.grantConstants.baseGrantType.perfAward || (this.baseType() === this.grantConstants.baseGrantType.option && this.grantService.grant.awardType === 'PNQ')) {
                        let cycles;
                        if (['PSSB', 'PSUB', 'CPSUB', 'PNQ'].indexOf(this.grantService.grant.awardType) >= 0 ||
                            (this.grantService.grant.awardType === 'PIU' && this.grantService.grant.performanceAwardType === 'Banking')) {
                            cycles = [];
                            this.grantService.grant.performanceCycleSegments.forEach(cycle => {
                                const segments = cycle.performanceMetricSegments.filter(seg => seg.processedDate && seg.processedDate !== null && seg.metricCancelledShares && seg.metricCancelledShares > 0);
    
                                if (segments && segments.length > 0) {
                                    segments.forEach(seg => {
                                        cycles.push({
                                            cycleNumber: cycle.cycleNumber,
                                            metricNumber: seg.metricNumber,
                                            systemEntryDate: new Date(seg.processedDate).toTimeString(),
                                            processed: false
                                        });
                                    });
                                }
                            });
    
                            this.grantService.grant.cancellations.forEach(item => {
                                item.isEventTrue = false;
                                cycles.forEach(cycle => {
                                    if (!item.isEventTrue) {
                                        if (cycle.systemEntryDate === item.systemEntryDate.toTimeString() && !cycle.processed) {
                                            cycle.processed = true;
                                            item.isEventTrue = true;
                                        }
                                    }
                                });
    
                                if (!item.isEventTrue && isRepurchase) {
                                    const vestDateToCompare = new Date(item.vestDateForCancelledShares);
                                    item.isEventTrue = vestDateToCompare <= maxRepurchaseDate;
                                }
                            });
                        } else {
                            this.grantService.grant.cancellations.forEach(item => {
                                cycles = [];
                                this.grantService.grant.performanceCycleSegments.filter(cycle => {
                                    cycles.push({
                                        vestDate: cycle.vestDate,
                                        processed: cycle.performanceMetricSegments.filter(seg => seg.processedDate && seg.processedDate !== null).length > 0
                                    });
                                });
    
                                item.isEventTrue = cycles.filter(cycle => cycle.processed && cycle.vestDate === item.vestDateForCancelledShares).length > 0;
    
                                if (!item.isEventTrue && isRepurchase) {
                                    const vestDateToCompare = new Date(item.vestDateForCancelledShares);
                                    item.isEventTrue = vestDateToCompare <= maxRepurchaseDate;
                                }
                            });
                        }
                    }
                    if ([this.grantConstants.baseGrantType.option].indexOf(this.baseType()) >= 0) {
                        this.gridOptions.columnDefs = this.optionsColDef;
                    } else if ([this.grantConstants.baseGrantType.award, this.grantConstants.baseGrantType.perfAward].indexOf(this.baseType()) >= 0) {
    
                        const isStockDeu = this.grantService.grant.dividendEquivalents.some(item => item.payoutType === 'Stock');
    
                        this.grantService.grant.dividenEquivalentIsStockDeuAvailable = this.grantService.grant.dividendEquivalents.length === 0 || isStockDeu;
    
                        if (!this.grantService.grant.dividenEquivalentIsStockDeuAvailable) {
                            this.awardsColDef.splice(3, 1, { field: "deUsCashCancelled", displayName: "DE Cash Cancelled", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', width: '*', cellFilter: 'customCurrency' });
                        }
                        this.gridOptions.columnDefs = this.awardsColDef;
                    } else {
                        return;
                    }
                    const cancellations = angular.copy(this.grantService.grant.cancellations);
                    cancellations.forEach(item => {
                        item.isCheckboxRemoved = item.isEventTrue;
                    });
                    // Hide Transfer Cancellations Data
                    const nonTransferCancellations = cancellations.filter(c => c.cancellationReason !== 5);

                    this.gridOptions.data = nonTransferCancellations;
                }
                this.grantService.isInitialized.initialized = true;
            }
        }
        angular.module('admin.grants').controller('adminGrantsCancellationsController', AdminGrantsCancellationsController);
    })();
}