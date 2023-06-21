(function () {
    'use strict';
    angular.module('reports').directive('searchAndAdd', dirFn);

    dirFn.$inject = ["$uibModal"];
    function dirFn($uibModal) {

        var TemplateUrl = "/em/Areas/Reports/Angular/reports.tmpl.searchAndAdd.html";

        var Controller = ["$scope", "$sessionStorage", "reportSvc", function ($scope, $sessionStorage, $reportSvc) {

            this.$onInit = (): void => {

                var vm = this;
                vm.storage = $sessionStorage;
                if ($reportSvc.reportCode == "futureClosingStatement") {
                    if (vm.storage["fromParticipantRecord"]) {
                        var eqhid = vm.storage["equityHolderId"];
                        var eqhcode = vm.storage["equityHolderCode"];
                        vm.itemList.push({ id: eqhid, value: eqhcode, isSelected: true });
                        vm.preselectedItems.push({ id: eqhid, value: eqhcode, isSelected: true });

                    }
                }
                else {
                    if (vm.storage["fromParticipantRecord"]) {
                        $sessionStorage["equityHolderId"] = null;
                        $sessionStorage["equityHolderCode"] = null;
                        $sessionStorage["fromParticipantRecord"] = null;
                        $sessionStorage.$apply();
                    }
                }
                vm.selectedItemNumber = vm.preselectedItems.length;

                vm.openModal = function () {
                    var modalInstance = $uibModal.open({
                        templateUrl: "/em/Areas/Reports/Angular/reports.modal.searchAndAdd.html",
                        controller: 'reportsSearchAndAddController',
                        controllerAs: 'ctrl',
                        size: 'sm',
                        resolve: {
                            modalName: function () {
                                return vm.modalName;
                            },
                            itemList: function () {
                                return vm.itemList;
                            },
                            preselectedItems: function () {
                                return vm.preselectedItems;
                            },
                            gridHeader: function () {
                                return vm.gridHeader;
                            }
                        }
                    });

                    modalInstance.result.then(function (result) {

                        vm.itemList = result.filterItems;
                        vm.preselectedItems = result.selectedItems;
                        vm.selectedItemNumber = vm.preselectedItems.length;
                    });
                }

                $scope.$watch(function () {
                    return vm.preselectedItems;
                },
                    function (newVal) {
                        vm.selectedItemNumber = newVal.length;
                    });
            };
        }];
        return {
            restrict: 'E',
            scope: {
                itemList: "=", // items selected, for input value
                preselectedItems: "=",
                inputId: "@?",
                inputName: "@?",
                modalName: "@",
                gridHeader: "@"
            },
            controller: Controller,
            controllerAs: 'vm',
            bindToController: true,
            templateUrl: TemplateUrl
        }
    }
})();