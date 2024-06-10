(function () {
    'use strict';

    angular.module('settings.securities').controller('settingsSecuritiesGeneralController', controllerFn);

    controllerFn.$inject = ["securitySvc", "validationService", "$scope", "$localStorage", "$confirm"];
    var constants = {
        convertibleTypeRegex: /^.*\bconvertible$/i,
        neitherDividendsPaidRegex: /^\s*neither\s*$/i
    };

    var conversionPriceDescription = "Conversion Price";

    function controllerFn(securitySvc, validationService, $scope, $localStorage, $confirm) {
        var vm = this;
        vm.securitySvc = securitySvc;
        vm.securitySvc.validationContext.activeForm = "General";
        vm.valSvc = validationService;
        vm.securitySvc.securityDetail.minConversionPrice = 0.000001;
        $scope.$on('$viewContentLoaded', function(){
            $('[only-numbers]').on('input', (e: any) => {
                if (e && e.target) e.target.value = e.target.value?.replace(/[^\d,.]+/g, '');
            });
        });
        vm.printstuff = function (stuff) {
            console.log(stuff);
        };

        vm.isCapTableAnalyticsCompany = $localStorage["userProfileLocal"].isCapTableAnalyticsCompany;
        vm.isLongSharesEnabled = typeof ($localStorage.userProfileLocal.enableLongShares) === "boolean" &&
            $localStorage.userProfileLocal.enableLongShares;

        vm.capAnalyticsParametersDisabled = function () {
            return angular.isDefined(vm.securitySvc.securityDetail.securityType) &&
                vm.securitySvc.securityDetail.securityType !== null &&
                constants.convertibleTypeRegex.test(vm.securitySvc.securityDetail.securityType) &&
                angular.isDefined(vm.securitySvc.securityDetail.dividendsPaidConvertible) &&
                vm.securitySvc.securityDetail.dividendsPaidConvertible !== null &&
                constants.neitherDividendsPaidRegex.test(vm.securitySvc.securityDetail.dividendsPaidConvertible);
        };
        vm.changeSecurityType = function (newTypeSelected, oldTypeSelected) {
            vm.securitySvc.changeSecurityType(newTypeSelected, oldTypeSelected);
            vm.securitySvc.securityDetail.minConversionPrice = newTypeSelected === settings.securities.SecurityType.PreferredStockConvertible ? 0.000001 : 0;
            if (newTypeSelected === settings.securities.SecurityType.PreferredStockConvertible || vm.securitySvc.securityDetail.conversionPrice !== undefined) {
                $scope.generalForm.conversionPrice.$setValidity('min', vm.securitySvc.securityDetail.conversionPrice >= vm.securitySvc.securityDetail.minConversionPrice);
            }
            else {
                $scope.generalForm.conversionPrice.$setValidity('min', true);
            }
        }

        vm.computeShares = function () {
            var originalPrice = vm.securitySvc.securityDetail.originalPrice;
            var conversionPrice = vm.securitySvc.securityDetail.conversionPrice;

            if (conversionPrice > 0) {
                var shares = (originalPrice / conversionPrice) * 1000000;
                shares = Math.round(shares);
                vm.securitySvc.securityDetail.conversionShares = shares / 1000000;
            }
        };

        vm.dividendPaidUponChanged = function (selection) {
            if (vm.capAnalyticsParametersDisabled()) {
                restoreCapAnalyticsParameterDefaults();
            } else {
                setCapAnalyticsParameterDefaults();
            }

            if (vm.securitySvc.securityDetail.securityType === 'Preferred Stock - Nonconvertible') {
                if (vm.securitySvc.securityDetail.dividendsPaidNonConvertible === true) {
                    vm.yieldMinimum = .0001;
                } else {
                    vm.yieldMinimum = 0;
                }
            } else if (vm.securitySvc.securityDetail.securityType === 'Preferred Stock - Convertible') {
                if (vm.securitySvc.securityDetail.dividendsPaidConvertible.capitalize() === "Neither") {
                    vm.yieldMinimum = 0;
                } else {
                    vm.yieldMinimum = .0001;
                }
            }

            // if select other than neither remove NA as a choice and set Annually as default
            if (selection !== 'Neither') {
                for (var i = 0; i < vm.securitySvc.securityOptions.dividendsAccrualFrequencyTypes.length; i++) {
                    if (vm.securitySvc.securityOptions.dividendsAccrualFrequencyTypes[i].value === 'NA') {
                        vm.securitySvc.securityOptions.dividendsAccrualFrequencyTypes.splice(i, 1);
                    }
                }
                securitySvc.securityDetail.dividendsAccrualFrequency = 'Annually';
                // if select neither, add it back to the list and set NA as the default
            } else {
                vm.securitySvc.securityOptions.dividendsAccrualFrequencyTypes.push({ id: "N/A", value: "NA" });
                securitySvc.securityDetail.dividendsAccrualFrequency = 'NA';
            }
            vm.valSvc.setFormDirty($scope.generalForm);
        };

        vm.initYield = function () {
            if (!vm.securitySvc.securityDetail.dividendYield) {
                vm.securitySvc.securityDetail.dividendYield = 0;
            }
        };

        vm.initPartCapMultiple = function () {
            if (!vm.securitySvc.securityDetail.participationCapMultiple) {
                vm.securitySvc.securityDetail.participationCapMultiple = 1;
            }
        };

        vm.showConfirmation = function (newValue, oldValue) {
            if (!vm.securitySvc.isCreatingNewSecurity && newValue && oldValue) {
                $confirm({ text: 'Change in Security Currency will not apply/update exchange rate to existing grants, however selected currency sign will be updated to all underlying grants.' }, { size: 'sm' })
                    .catch(() => {
                        vm.securitySvc.securityDetail.stockExchangeCurrency = oldValue;
                    });
            }
        }

        vm.initDividendsAccrualFrequency = function () {
            if (!vm.securitySvc.securityDetail.dividendsAccrualFrequency) {
                vm.securitySvc.securityDetail.dividendsAccrualFrequency = 'NA';
            }
        };

        vm.initSeniority = function () {
            if (!vm.securitySvc.securityDetail.seniority) {
                vm.securitySvc.securityDetail.seniority = 1;
            }
        };

        vm.initDividendsPaidConvertible = function () {
            if (!vm.securitySvc.securityDetail.dividendsPaidConvertible) {
                vm.securitySvc.securityDetail.dividendsPaidConvertible = 'Neither';
            }
        };

        vm.initLiquidationPrefMultiple = function () {
            if (!vm.securitySvc.securityDetail.liquidationPrefMultiple) {
                vm.securitySvc.securityDetail.liquidationPrefMultiple = 1;
            }
        };

        vm.keypressOnlyNumbers = function (event) {
            return (event.charCode == 8 || event.charCode == 0) ? null : event.charCode >= 48 && event.charCode <= 57;
        };

        function setCapAnalyticsParameterDefaults() {
            vm.capAnalyticsParameterDefaults = {
                closedDate: null,
                dividendCompounding: false,
                dividendsAccrualFrequency: "NA",
                dividendYield: 0,
                liquidationPrefMultiple: 1,
                participation: false,
                participationCapMultiple: 1,
                seniority: 1
            };
        }

        function restoreCapAnalyticsParameterDefaults() {
            vm.securitySvc.securityDetail.closedDate = vm.capAnalyticsParameterDefaults.closedDate;
            vm.securitySvc.securityDetail.dividendCompounding = vm.capAnalyticsParameterDefaults.dividendCompounding;
            vm.securitySvc.securityDetail.dividendsAccrualFrequency = vm.capAnalyticsParameterDefaults.dividendsAccrualFrequency;
            vm.securitySvc.securityDetail.dividendYield = vm.capAnalyticsParameterDefaults.dividendYield;
            vm.securitySvc.securityDetail.liquidationPrefMultiple = vm.capAnalyticsParameterDefaults.liquidationPrefMultiple;
            vm.securitySvc.securityDetail.participation = vm.capAnalyticsParameterDefaults.participation;
            vm.securitySvc.securityDetail.participationCapMultiple = vm.capAnalyticsParameterDefaults.participationCapMultiple;
            vm.securitySvc.securityDetail.seniority = vm.capAnalyticsParameterDefaults.seniority;
        }

        // validation
        $scope.$watch('generalForm.$valid', function (value) {
            if (angular.isDefined(value)) {
                vm.securitySvc.validationContext.generalForm = value;

                if (vm.securitySvc.securityDetail.securityType === settings.securities.SecurityType.PreferredStockConvertible) {
                    $scope.generalForm.conversionPrice.$setValidity('min', vm.securitySvc.securityDetail.conversionPrice >= vm.securitySvc.securityDetail.minConversionPrice);
                }

                //Force the field validation
                if (vm.securitySvc.validationContext.persistTabErrors) {
                    vm.valSvc.setFormDirty($scope.generalForm);
                }
            }
        });

        $scope.$on("manualValidation", function (event, data) {
            vm.valSvc.setFormDirty($scope.generalForm);
        });
    }

})();