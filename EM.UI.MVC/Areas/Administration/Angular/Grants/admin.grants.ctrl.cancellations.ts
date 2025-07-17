namespace admin.grants {
    (function () {
        angular.module('admin.grants').controller('adminGrantsCancellationsController', ctrlFn);

        ctrlFn.$inject = ["grantService", "grantValidationService", "$uibModal", "uiAlertsService", "$scope", "$localStorage", "$state", "$q", "$confirm", 'grantConstants'];
        function ctrlFn(
            grantService,
            grantValidationService,
            $uibModal: ng.ui.bootstrap.IModalService,
            uiAlertsService: uic.UiAlertsService,
            $scope: ng.IScope,
            $localStorage,
            $state: ng.ui.IStateService,
            $q: ng.IQService,
            $confirm: IConfirmFactory,
            grantConstants: IGrantConstants) {

            let vm = this;
            vm.grantService = grantService;
            vm.constants = grantConstants;
            vm.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2 && (!grantService.isTabReadOnly(AccessRestrictionGroupComponents.GrantCancellation));

            vm.baseType = () => {
                let optionTypes = [
                    grantConstants.awardOrSecurityType.iso,
                    grantConstants.awardOrSecurityType.nqso,
                    grantConstants.awardOrSecurityType.ssar,
                    grantConstants.awardOrSecurityType.csar,
                    grantConstants.awardOrSecurityType.pnq
                ];

                let awardTypes = [
                    grantConstants.awardOrSecurityType.rsa,
                    grantConstants.awardOrSecurityType.rsp,
                    grantConstants.awardOrSecurityType.rsu,
                    grantConstants.awardOrSecurityType.crsu
                ];

                let perfAwardTypes = [
                    grantConstants.awardOrSecurityType.pssb,
                    grantConstants.awardOrSecurityType.psub,
                    grantConstants.awardOrSecurityType.cpsub,
                    grantConstants.awardOrSecurityType.pssm,
                    grantConstants.awardOrSecurityType.psum,
                    grantConstants.awardOrSecurityType.cpsum
                ];

                const isTimeBasedPiu = (grant: any): boolean => {
                    return grant.awardType === "PIU" && grant.piuVestingType === "Time Based";
                }

                const isPerformanceBasedPiu = (grant: any): boolean => {
                    return grant.awardType === "PIU" && grant.piuVestingType === "Performance Based";
                }

                if (optionTypes.indexOf(this.grantService.grant.awardType) >= 0) {
                    return this.constants.baseGrantType.option;
                } else if (awardTypes.indexOf(this.grantService.grant.awardType) >= 0 || isTimeBasedPiu(this.grantService.grant)) {
                    return this.constants.baseGrantType.award;
                } else if (perfAwardTypes.indexOf(this.grantService.grant.awardType) >= 0 || isPerformanceBasedPiu(this.grantService.grant)) {
                    return this.constants.baseGrantType.perfAward;
                } else {
                    return 'unknown';
                }
            };
            vm.selectedCancellations = [];

            vm.gridOptions = {
                columnDefs: [],
                allowCheckboxRemoval: true,
                allowRowClick: vm.safeForReadOnly
            };


            const optionsColDef: uiGrid.IColumnDef[] = [
                {
                    field: "vestDateForCancelledShares", displayName: "Vest Date", enableColumnMenu: false, cellFilter: "companyDate", filterCellFiltered: true, enableCellEdit: false, cellClass: 'grid-align-center', type: "date", width: '*'
                },
                {
                    field: "transanctionNumber", displayName: "Transaction Number", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', width: '*'
                },
                {
                    field: "clientSequenceNumber", displayName: "Client Seq. Number", enableColumnMenu: false, enableCellEdit: false, type: "text", cellClass: 'grid-align-number-right', width: '*'
                },
                {
                    field: "displayCancellationDate", displayName: "Cancellation Date", enableColumnMenu: false, cellFilter: "companyDate", filterCellFiltered: true, enableCellEdit: false, cellClass: 'grid-align-center', type: "date", width: '*'
                },
                {
                    field: "sharesCancelled", displayName: "Shares Cancelled", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', width: '*', cellFilter: vm.grantService.formatShareNumber()
                },
                {
                    field: "cancellationReason", displayName: "Reason", enableColumnMenu: false, enableCellEdit: false, type: "text", width: '*'
                },
                {
                    field: "expenseTreatment", displayName: "Expense Treatment", enableColumnMenu: false, enableCellEdit: false, type: "text", width: '*'
                },
                {
                    field: "displayEffectiveDate", displayName: "Effective Date", enableColumnMenu: false, cellFilter: "companyDate", filterCellFiltered: true, enableCellEdit: false, cellClass: 'grid-align-center', type: "date", width: '*'
                }
            ];

            let awardsColDef: uiGrid.IColumnDef[] = [
                {
                    field: "vestDateForCancelledShares", displayName: "Vest Date", enableColumnMenu: false, cellFilter: "companyDate", filterCellFiltered: true, enableCellEdit: false, cellClass: 'grid-align-center', type: "date", width: '*'
                },
                {
                    field: "transanctionNumber", displayName: "Transaction Number", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', width: '*'
                },
                {
                    field: "clientSequenceNumber", displayName: "Client Seq. Number", enableColumnMenu: false, enableCellEdit: false, type: "text", cellClass: 'grid-align-number-right', width: '*'
                },
                {
                    field: "displayCancellationDate", displayName: "Cancellation Date", enableColumnMenu: false, cellFilter: "companyDate", filterCellFiltered: true, enableCellEdit: false, cellClass: 'grid-align-center', type: "date", width: '*'
                },
                {
                    field: "sharesCancelled", displayName: "Shares Cancelled", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', width: '*', cellFilter: vm.grantService.formatShareNumber()
                },
                {
                    field: "deUsCancelled", displayName: "DE Shares Cancelled", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', width: '*', cellFilter: vm.grantService.formatShareNumber()
                },
                {
                    field: "cancellationReason", displayName: "Reason", enableColumnMenu: false, enableCellEdit: false, type: "text", width: '*'
                },
                {
                    field: "expenseTreatment", displayName: "Expense Treatment", enableColumnMenu: false, enableCellEdit: false, type: "text", width: '*'
                },
                {
                    field: "displayEffectiveDate", displayName: "Effective Date", enableColumnMenu: false, cellFilter: "companyDate", filterCellFiltered: true, enableCellEdit: false, cellClass: 'grid-align-center', type: "date", width: '*'
                }
            ];

            vm.precision = $localStorage.userProfileLocal.deuPrecision;
            vm.deuCashPrecision = 2;

            // accordion contorls
            vm.infoSection = { open: true };
            vm.detailSection = { open: true };

            vm.toggleAllText = "Collapse All";

            vm.toggleAll = () => {
                if (this.toggleAllText === "Collapse All") {
                    this.infoSection.open = this.detailSection.open = false;
                    this.toggleAllText = "Expand All";
                } else {
                    this.infoSection.open = this.detailSection.open = true;
                    this.toggleAllText = "Collapse All";
                }
            };

            vm.onClickOfCancellationRow = rowEntity => {
                uiAlertsService.clearAlerts();

                if (this.grantService.grant.grantHasTerminationWithProration) {

                    return;
                }

                let cancellationDetail = window.angular.copy(rowEntity);
                cancellationDetail.vestDate = new Date(cancellationDetail.vestDateForCancelledShares);
                let modalPromise = $uibModal.open({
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
            };

            // update peer group profile
            vm.saveCancellationDetailChanges = simpleCancellationDto => {
                uiAlertsService.clearAlerts();
                uiAlertsService.createSavingAlert();

                let savePromise;
                if (this.constants.baseGrantType.award === this.baseType()) {
                    savePromise = this.grantService.updateAwardCancellationDetails(this.grantService.grant.id, simpleCancellationDto);
                } else if (this.constants.baseGrantType.perfAward === this.baseType()) {
                    savePromise = this.grantService.updatePerformanceRsCancellationDetails(this.grantService.grant.id, simpleCancellationDto);
                } else {
                    savePromise = this.grantService.updateOptionCancellationDetails(this.grantService.grant.id, simpleCancellationDto);
                }

                savePromise.then(result => {
                    if (result.successful) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createSavedAlert();
                        $scope.$emit('finishUpdatingInGrantsIndependentTab', true);
                    }
                });
                savePromise.catch(err => {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(err);
                    this.grantService.isInitialized.initialized = true;
                });
            };

            vm.deleteCancellations = () => {
                let confirmMessage;
                const taxEventType = vm.grantService.grant.taxableEvents?.[0]?.taxEventType;

                if ([
                    'RSU Retirement Eligibility Date',
                    'RSU Vest w/Release after Retirement Eligibility Date',
                    'RSU Vest w/Deferral after Retirement Eligibility Date',
                    'RSA Retirement Eligibility Date',
                    'RSA Vest w/Release after Retirement Eligibility Date'
                ].includes(taxEventType)) {
                    confirmMessage = 'Selected ' + this.selectedCancellations.length + ' Cancellation(s) will be deleted. This cannot be reversed.' + ' User needs to re-process RE Date Event manually after deleting the cancellation.';
                } else {
                    confirmMessage = 'Selected ' + this.selectedCancellations.length + ' Cancellation(s) will be deleted. This cannot be reversed.';
                }

                $confirm({ text: confirmMessage }, { size: 'sm' })
                    .then(() => {
                        this.grantService.isInitialized.initialized = false;
                        uiAlertsService.clearAlerts();
                        uiAlertsService.addNewAlert({
                            type: 'info',
                            message: 'Deleting ' + this.selectedCancellations.length + ' cancellations records.'
                        });

                        let promises = [];
                        this.selectedCancellations.forEach(cancellation => {
                            if (this.constants.baseGrantType.award === this.baseType()) {
                                promises.push(this.grantService.deleteAwardCancellations(this.grantService.grant.id, cancellation.id));
                            } else if (this.constants.baseGrantType.perfAward === this.baseType()) {
                                promises.push(this.grantService.deletePerformanceAwardCancellations(this.grantService.grant.id, cancellation.id));
                            } else {
                                promises.push(this.grantService.deleteOptionCancellations(this.grantService.grant.id, cancellation.id));
                            }
                        });

                        $q.all(promises).then(results => {
                            let successfulCount = 0;
                            let warnings = [];
                            results.forEach(result => {
                                if (result.successfulWithWarnings) {
                                    warnings = warnings.concat(result.warnings);
                                } else if (result.successful) {
                                    successfulCount += 1;
                                }
                            });

                            uiAlertsService.clearAlerts();
                            if (successfulCount === this.selectedCancellations.length) {
                                uiAlertsService.addNewAlert({
                                    type: 'success',
                                    message: 'Deleted ' + successfulCount + ' cancellation(s).'
                                });
                            } else if (warnings.length > 0) {

                                uiAlertsService.addNewAlert({
                                    type: 'danger',
                                    message: 'Error deleting some or all the cancellation(s). Please see the warnings below.'
                                });

                                warnings.forEach(warning => {
                                    uiAlertsService.addNewAlert({
                                        type: 'warning',
                                        message: warning
                                    });
                                });

                            } else {
                                uiAlertsService.addNewAlert({
                                    type: 'danger',
                                    message: 'Error deleting cancellation(s).'
                                });
                            }


                            $scope.$emit('finishUpdatingInGrantsIndependentTab', true);
                        },
                            err => {
                                uiAlertsService.clearAlerts();
                                uiAlertsService.createErrorAlert(err);
                                this.grantService.isInitialized.initialized = true;
                            });
                    });
            };


            const openCancellationInput = () => {
                uiAlertsService.clearAlerts();

                if (['unknown'].indexOf(vm.baseType()) > -1) {
                    const modalInstance = $uibModal.open({
                        templateUrl:
                            "/em/Areas/Administration/Angular/Grants/admin.grants.tmpl.createGrantCancellation.html",
                        controller: "adminCreateGrantsCancellationsController",
                        controllerAs: 'ctrl',
                        size: 'sm',
                        resolve: {
                            cancellationInfo: () => ({
                                id: vm.grantService.grant.id,
                                baseType: vm.baseType()
                            })
                        }
                    });

                    modalInstance.result.then(cancellation => {
                        vm.grantService.isInitialized.initialized = false;
                        let alert: IAlert = {
                            type: "info",
                            message: "Cancelling grant..."
                        };
                        uiAlertsService.addNewAlert(alert);

                        let cancelPromise: ng.IPromise<ISaveResult>;
                        if (['ISO', 'NQSO', 'SSAR', 'CSAR'].indexOf(vm.grantService.grant.awardType) >= 0) {
                            cancelPromise = vm.grantService.cancelOptions(grantService.grant.id, cancellation.cancellationDate);
                        } else if (['RSU', 'RSA', 'RSP', 'CRSU'].indexOf(vm.grantService.grant.awardType) >= 0) {
                            cancelPromise = vm.grantService.cancelRestrictedAwards(vm.grantService.grant.id, cancellation.sharesCancelled, cancellation.cancellationDate);
                        } else if (['PSUM', 'PSUB', 'PSSB', 'PSSM', 'CPSUB', 'CPSUM'].indexOf(vm.grantService.grant.awardType) >= 0) {
                            cancelPromise = vm.grantService.cancelPerformanceAwards(vm.grantService.grant.id, cancellation.sharesCancelled, cancellation.cancellationDate);
                        } else if (['PNQ'].indexOf(vm.grantService.grant.awardType) >= 0) {
                            cancelPromise = vm.grantService.cancelPerformanceOptions(vm.grantService.grant.id, cancellation.cancellationDate);
                        }

                        cancelPromise.then(resp => {
                            uiAlertsService.clearAlerts();
                            if (!resp.successful) {
                                uiAlertsService.createErrorAlert(resp.errors[0]);
                                return;
                            }

                            alert = {
                                type: "success",
                                message: "Grant cancellation successful ..."
                            };
                            uiAlertsService.addNewAlert(alert);

                            $scope.$emit('finishUpdatingInGrantsIndependentTab', true);
                        });

                        cancelPromise.catch(err => {
                            uiAlertsService.clearAlerts();
                            uiAlertsService.createErrorAlert(err);
                            vm.grantService.isInitialized.initialized = true;
                        });
                    });
                } else {
                    $state.go("Cancellations.NewCancellation");
                }
            };

            vm.createNewCancellation = () => {
                if (this.baseType() === 'option' && this.grantService.grant.awardType === 'ISO') {
                    this.grantService.isInitialized.initialized = false;
                    const isValidPromise = this.grantService.validateIso422d(this.grantService.grant.id);
                    isValidPromise.then(result => {
                        uiAlertsService.clearAlerts();
                        if (result) {
                            if (result.value) {
                                this.showWarningForIso422NonCompliance();
                            } else {
                                this.grantService.isInitialized.initialized = true;
                                openCancellationInput();
                            }
                        }
                    });
                    isValidPromise.catch(err => {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createErrorAlert(err);
                    });
                    isValidPromise.finally(() => {
                        this.grantService.isInitialized.initialized = true;
                    });
                } else {
                    openCancellationInput();
                }
            };

            vm.showWarningForIso422NonCompliance = () => {
                if (this.baseType() === 'option' && this.grantService.grant.awardType === 'ISO') {
                    $uibModal.open({
                        templateUrl:
                            '/em/Areas/Administration/Angular/Grants/admin.grants.modal.warningForIso422Cancellation.html',
                        controller: 'adminGrantsIso4ddValidationCancellationWarningCtrl',
                        controllerAs: 'ctrl',
                        size: 'sm'
                    });
                }
            };

            const initializeCancellationDetails = () => {
                if (!angular.isUndefined(this.grantService.grant.cancellations) && this.grantService.grant.cancellations.length > 0) {

                    const isRepurchase = (this.grantService.grant.repurchases && this.grantService.grant.repurchases.length > 0) || false;
                    const maxRepurchaseDate = isRepurchase ? new Date(Math.max(...this.grantService.grant.repurchases.map(repurchase => new Date(repurchase.repurchasedate)))) : null;

                    if (this.baseType() === this.constants.baseGrantType.award) {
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
                    } else if (this.baseType() === this.constants.baseGrantType.perfAward || (this.baseType() === this.constants.baseGrantType.option && this.grantService.grant.awardType === 'PNQ')) {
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
                    if ([this.constants.baseGrantType.option].indexOf(this.baseType()) >= 0) {
                        this.gridOptions.columnDefs = optionsColDef;
                    } else if ([this.constants.baseGrantType.award, this.constants.baseGrantType.perfAward].indexOf(this.baseType()) >= 0) {

                        const isStockDeu = this.grantService.grant.dividendEquivalents.some(item => item.payoutType === 'Stock');

                        this.grantService.grant.dividenEquivalentIsStockDeuAvailable = this.grantService.grant.dividendEquivalents.length === 0 || isStockDeu;

                        if (!this.grantService.grant.dividenEquivalentIsStockDeuAvailable) {
                            awardsColDef.splice(3, 1, { field: "deUsCashCancelled", displayName: "DE Cash Cancelled", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', width: '*', cellFilter: 'customCurrency' });
                        }
                        this.gridOptions.columnDefs = awardsColDef;
                    } else {
                        return;
                    }
                    const cancellations = angular.copy(this.grantService.grant.cancellations).filter(item => item.cancellationReason !== "Transfer");

                    this.gridOptions.data = cancellations;
                }
                this.grantService.isInitialized.initialized = true;
            };

            initializeCancellationDetails();

            $scope.$on('grantDataReady', () => {
                this.grantService.isInitialized.initialized = false;
                initializeCancellationDetails();
            });
        }
    })();
}