namespace admin.participants {
    (function() {
        angular.module("admin.participants").controller("admin.part.ctrl.piuTaxDistribution", [
            "$scope",
            "$confirm",
            "participantSvc",
            "validationService",
            "uiGridConstants",
            "uiAlertsService",
            ($scope, $confirm, participantSvc, validationService, uiGridConstants, uiAlertsService) => new PiuTaxDistributionController($scope, $confirm, participantSvc, validationService, uiGridConstants, uiAlertsService)]);

        // This method works similarly to nameof(...) in C#
        // RESOLVE: this should really be a global helper method
        const nameof = <T>(name: keyof T) => name;

        interface IPiuTaxDistributionControllerScope extends ng.IScope {
            piuTaxDistributionsForm: ng.IFormController;
        }

        class PiuTaxDistributionController implements ng.IController {

            newTaxDistribution: ITaxDistributionEntryDTO;
            taxDistGridOptions: uiGrid.IGridOptionsOf<ITaxDistributionEntryDTO>;
            selectedTaxDistributions: ITaxDistributionEntryDTO[];

            constructor(
                $scope: IPiuTaxDistributionControllerScope,
                private $confirm: IConfirmFactory,
                private participantSvc: IParticipantService,
                validationService: any,
                uiGridConstants: uiGrid.IUiGridConstants,
                private uiAlertsService: IUiAlertsService) {

                // Validation
                $scope.$watch((scope: IPiuTaxDistributionControllerScope) => scope.piuTaxDistributionsForm.$valid, value => {
                    if (!angular.isUndefined(value)) {
                        this.participantSvc.validationContext.piuTaxDistributionsForm = value;
                    }

                    // Force the field validation
                    if (this.participantSvc.validationContext.persistTabErrors) {
                        validationService.setFormDirty($scope.piuTaxDistributionsForm)
                    }
                });

                $scope.$on("manualValidation", (event, data) => {
                    validationService.setFormDirty($scope.piuTaxDistributionsForm);
                })

                this.initNewTaxDistribution();

                this.taxDistGridOptions = {
                    columnDefs: [
                        {
                            field: nameof<ITaxDistributionEntryDTO>("distributionDate"),
                            displayName: "Distribution Date",
                            sort: {
                                direction: uiGridConstants.ASC
                            },
                            type: "date",
                            cellFilter: "date:'MM/dd/yyyy'",
                            enableColumnMenu: false
                        },
                        {
                            field: nameof<ITaxDistributionEntryDTO>("distributionAmount"),
                            displayName: "Distribution Amount",
                            type: "number",
                            enableColumnMenu: false
                        }
                    ]
                };

                // Get Data
                if (angular.isDefined(this.participantSvc.equityHolder.taxDistributions) && this.participantSvc.equityHolder.taxDistributions.length > 0) {
                    this.taxDistGridOptions.data = this.participantSvc.equityHolder.taxDistributions
                } else {
                    this.participantSvc.getTaxDistributions(this.participantSvc.equityHolderId)
                        .then(response => this.taxDistGridOptions.data = response.data);
                }

            }

            private initNewTaxDistribution(): void {
                let now = new Date();
                let date = new Date(now.getFullYear(), now.getMonth(), now.getDate());

                this.newTaxDistribution = {
                    id: 0,
                    distributionAmount: 0,
                    distributionDate: date
                }
            }

            // This method is called after UI grid commits edits to a record property
            public onTaxDistributionSave = (updatedDist: ITaxDistributionEntryDTO, oldValue?: any, column?: uiGrid.IColumnDefOf<ITaxDistributionEntryDTO>): void => {
                this.uiAlertsService.clearAlerts();
                let errors = this.validateDistributionEntry(updatedDist);

                if (errors.length > 0) {
                    errors.forEach(err => this.uiAlertsService.createErrorAlert(err));

                    // Reset the edited value
                    updatedDist[column.name] = oldValue;
                } else {
                    // Update the tax distribution
                    this.participantSvc.updateTaxDistribution(updatedDist)
                        .then(_ => this.uiAlertsService.createSavedAlert())
                        .catch(err => {
                            // Show errors
                            err.data.errors.forEach(e => this.uiAlertsService.createErrorAlert(e));
                            // Reset the edited value
                            updatedDist[column.name] = oldValue;
                        });
                }
            }

            public addNewTaxDistribution = (): void => {
                this.uiAlertsService.clearAlerts();
                let errors = this.validateDistributionEntry(this.newTaxDistribution);

                if (errors.length > 0) {
                    errors.forEach(err => this.uiAlertsService.createErrorAlert(err));
                } else {
                    // Create the new distribution
                    this.participantSvc.createTaxDistribution(this.newTaxDistribution)
                        .then(response => {
                            if (response.successful) {
                                this.uiAlertsService.createSavedAlert();
                                this.newTaxDistribution.id = response.createdIds[0];
                                this.participantSvc.equityHolder.taxDistributions.push(this.newTaxDistribution);
                                this.taxDistGridOptions.data = this.participantSvc.equityHolder.taxDistributions;
                                this.initNewTaxDistribution();
                            }
                        })
                        .catch((response: ng.IHttpResponse<ISaveResult>) => {
                            response.data.errors.forEach(e => this.uiAlertsService.createErrorAlert(e));
                        });
                }
            }

            public deleteSelectedTaxDistributions = (): void => {
                if (this.selectedTaxDistributions.length === 0) {
                    return;
                }

                this.$confirm(
                    { text: "Deleting a Tax Distribution is permanent and cannot be undone. Do you want to proceed?" },
                    { size: "sm" }
                ).then(() => {
                    this.participantSvc.deleteTaxDistributions(this.selectedTaxDistributions)
                        .then(deleteResult => {
                            this.participantSvc.getTaxDistributions(this.participantSvc.equityHolderId)
                                .then(getTaxDists => {
                                    this.uiAlertsService.addNewAlert({
                                        type: "success",
                                        message: `Deleted ${deleteResult.recordsChanged} tax distribution(s).`
                                    });
                                    this.participantSvc.equityHolder.taxDistributions = getTaxDists.data;
                                    this.taxDistGridOptions.data = getTaxDists.data;
                                    this.selectedTaxDistributions = [];
                                });
                        });
                });
            }

            private validateDistributionEntry = (dist: ITaxDistributionEntryDTO): string[] => {
                let errors: string[] = [];

                if (dist.distributionDate < this.participantSvc.equityHolder.equityHolderCompanyInfo.hireDate) {
                    errors.push("Distribution date must be on or after hire date");
                }

                if (dist.distributionAmount <= 0) {
                    errors.push("Distribution amount must be greater than 0");
                }

                let duplicateDistribution = this.participantSvc.equityHolder.taxDistributions
                    .some(td =>
                        td.id !== dist.id &&
                        td.distributionDate.getTime() === dist.distributionDate.getTime() &&
                        td.distributionAmount === dist.distributionAmount);

                if (duplicateDistribution) {
                    errors.push("A distribution with this date and amount already exists");
                }

                return errors;
            }
        }
    })();
}