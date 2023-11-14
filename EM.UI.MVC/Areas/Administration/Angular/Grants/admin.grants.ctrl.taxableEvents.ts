namespace admin.grants {
    (() => {


        interface IGrantsTaxEventsControllerScope extends ng.IScope {
        }

        class GrantsTaxEventsController implements ng.IController {
            gridOptions: uiGrid.IGridOptions;
            safeForReadOnly: boolean;
            isInitialized: boolean;
            selectedTaxableEvents: any[];
            constructor(
                private grantService: GrantService,
                private $scope: IGrantsTaxEventsControllerScope,
                private uiAlertsService: uic.UiAlertsService,
                private $q: ng.IQService,
                private $window: ng.IWindowService,
                private $confirm: IConfirmFactory,
                private $localStorage: Storage,
                private uiMessageProvider: util.interfaces.IUiMessageProvider
            ) {
                this.safeForReadOnly = this.$localStorage.userProfileLocal.securityLevel >= 2;
                const precision = $localStorage.userProfileLocal.deuPrecision;
                this.isInitialized = false;
                this.selectedTaxableEvents = [];

                const formatNumber = (): string => {
                    return `formatNumberLocale:${precision}`;
                };

                const setupDataForTaxEvents = (): void => {

                    if (this.grantService.grant.taxableEvents) {
                        this.grantService.grant.taxableEvents.forEach(taxableEvent => {
                            const taxGainDiff = taxableEvent.taxEventType === 'Vest with Release after 83b' ? taxableEvent.sharesTaxed * taxableEvent.fairMarketValueAtEvent
                                : taxableEvent.taxableGain - taxableEvent.taxAmount;
                            taxableEvent.netCashAmount = (taxGainDiff >= 0 ? taxGainDiff : 0).toFixed(2); //TODO netCashAmount must be of number type, otherwise the cellFilter is not able to format it as a number of currency with proper thousand delimiter: e.g. 21636.86 USD must be 21,636.86 USD
                        });
                        this.gridOptions.data = this.grantService.grant.taxableEvents;
                    }
                };

                this.gridOptions = {
                    data: [],
                    columnDefs: [
                        { field: "taxEventType", displayName: "Event Type", enableColumnMenu: false, enableCellEdit: false, type: "text", minWidth: 150 },
                        { field: "processedEventDate", displayName: "Processed Event Date", enableColumnMenu: false, cellFilter: "date: MM/dd/yyyy", cellClass: 'grid-align-center', enableCellEdit: false, type: "date", minWidth: 200 },
                        { field: "scheduledDate", displayName: "Scheduled Date", enableColumnMenu: false, cellFilter: "date: MM/dd/yyyy", cellClass: 'grid-align-center', enableCellEdit: false, type: "date", minWidth: 150 },
                        { field: "sharesTaxed", displayName: "Award Shares Taxed", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 150, cellFilter: this.grantService.formatShareNumber() },
                        { field: "deuSharesTaxed", displayName: "DE Shares Taxed", enableColumnMenu: false, enableCellEdit: false, type: "number", cellFilter: formatNumber(), cellClass: 'grid-align-number-right', minWidth: 150 },
                        { field: "fairMarketValueAtEvent", displayName: "Market Value", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', cellFilter: this.grantService.priceCellFilter, minWidth: 150 },
                        { field: "tradePrice", displayName: "Purchase Price", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', cellFilter: this.grantService.priceCellFilter, minWidth: 150 },
                        { field: "withheldSharesForTaxes", displayName: "Shares Withheld", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 150, cellFilter: this.grantService.formatShareNumber() },
                        { field: "taxableGain", displayName: "Taxable Gain", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', cellFilter: this.grantService.priceCellFilter, minWidth: 150 },
                        { field: "taxAmount", displayName: "Tax", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', cellFilter: this.grantService.priceCellFilter, minWidth: 150 },
                        { field: "netCashAmount", displayName: "Net Cash Amount", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', cellFilter: this.grantService.priceCellFilter, minWidth: 150 }
                    ]
                };

                setupDataForTaxEvents();

                this.$scope.$on("grantDataReady", () => setupDataForTaxEvents());

                this.isInitialized = true;
            }

            isLongSharesEnabled = (): boolean => {
                return typeof this.$localStorage.userProfileLocal.enableLongShares === "boolean" &&
                    this.$localStorage.userProfileLocal.enableLongShares;
            };

            deleteTaxableEvents = (): void => {
                const hasActiveLots = this.selectedTaxableEvents.filter(t => { return t.hasLongSharesLots === true; }).length > 0;

                this.uiAlertsService.clearAlerts();
                if (hasActiveLots) {
                    this.uiAlertsService.addNewAlert({
                        type: 'warning',
                        message: this.uiMessageProvider.ActiveLotsWarning
                    });
                    return;
                }

                let confirmMessage = 'Deleting taxable event(s). Continue?';
                if (this.isLongSharesEnabled()) {
                    confirmMessage =
                        'Deleting taxable event(s). Long Share lots associated with this transaction will also be deleted. Continue?';
                }

                this.$confirm({ text: confirmMessage }, { size: 'sm' }).then(() => {
                    this.isInitialized = false;
                    const alert = {} as IAlert;
                    alert.type = "info";
                    alert.message = "Deleting...";
                    this.uiAlertsService.addNewAlert(alert);

                    const deletePromises = [];
                    this.selectedTaxableEvents.forEach(taxableEvent => {
                        deletePromises.push(this.grantService.deleteTaxableEvents(taxableEvent.id));
                    });

                    this.$q.all(deletePromises).then(results => {
                        let deleteNum = 0;
                        results.forEach(result => {
                            if (result.successful) deleteNum++;
                        });

                        if (deleteNum === this.selectedTaxableEvents.length) {

                            alert.type = 'success';
                            alert.message = 'Deleted all selected taxable event(s).';
                            this.uiAlertsService.clearAlerts();
                            this.uiAlertsService.addNewAlert(alert);
                        } else {
                            alert.type = 'warning';
                            alert.message = 'Unable to delete all selected taxable event(s).';
                            this.uiAlertsService.clearAlerts();
                            this.uiAlertsService.addNewAlert(alert);
                        }
                        this.selectedTaxableEvents = [];
                        this.isInitialized = true;
                        this.grantService.isInitialized.initialized = false;
                        this.$scope.$emit('finishUpdatingInGrantsIndependentTab', true);
                    }, err => {
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.createErrorAlert(err);
                        this.isInitialized = true;
                    }).finally(() => {
                        this.isInitialized = true;
                    });
                });
            };

            onClickToDetail = rowEntity => {
                let url = "/em/Administration/Transactions/Index#/Transactions/TransactionDetails/" + rowEntity.id;
                if ((this.grantService.grant.awardType[0] === 'P' && this.grantService.grant.awardType !== 'PIU') ||
                    this.grantService.grant.awardType.substring(0, 2) === 'CP') {
                    url += "/PerformanceEvent";
                } else if (this.grantService.grant.awardType === 'PIU') {
                    url += this.grantService.grant.piuVestingType === "Performance Based" ? "/PPIUEvent" : "/PIUEvent";
                } else {
                    url += "/RSEvent";
                }
                this.$window.open(url, '_self');
            };

        }

        angular.module('admin.grants')
            .controller('adminGrantsTaxEventsController', ["grantService", "$scope", "uiAlertsService", "$q", "$window", "$confirm", "$localStorage", "uiMessageProvider",
                (grantService, $scope, uiAlertsService, $q, $windows, $confirm, $localhost, uiMessageProvider) => new GrantsTaxEventsController(grantService, $scope, uiAlertsService, $q, $windows, $confirm, $localhost, uiMessageProvider)
            ]);

    })();
}