"use strict";
(function () {
    'use strict';
    angular.module("admin.transactions").controller("adminTransactionsPrintSummaryController", ctrlFn);
    ctrlFn.$inject = ["transactionSvc", "$uibModalInstance"];
    function ctrlFn(transactionSvc, $uibModalInstance) {
        var vm = this;
        vm.printMode = true;
        vm.transactionSvc = transactionSvc;
        vm.participantDetail = { open: true };
        vm.grantDetail = { open: true };
        vm.exerciseDetail = { open: true };
        vm.taxes = { open: true };
        vm.exerciseSettlementDetails = { open: true };
        vm.securityIssuances = { open: true };
        vm.rsEventDetailSection = { open: true };
        vm.toggleAllText = "Collapse All";
        vm.brokerageFirmInformation = { open: true };
        vm.saleInformation = { open: true };
        vm.participantTransactionCosts = { open: true };
        vm.distributedMethod = { open: true };
        vm.generalInformation = { open: true };
        vm.otherInformation = { open: true };
        vm.toggleAll = function () {
            if (vm.toggleAllText === "Collapse All") {
                vm.participantDetail.open = vm.grantDetail.open =
                    vm.exerciseDetail.open = vm.taxes.open =
                        vm.exerciseSettlementDetails.open = vm.securityIssuances.open = vm.rsEventDetailSection.open = false;
                vm.toggleAllText = "Expand All";
                vm.brokerageFirmInformation.open = vm.saleInformation.open =
                    vm.participantTransactionCosts.open = vm.distributedMethod.open =
                        vm.generalInformation.open = vm.otherInformation.open = false;
            }
            else {
                vm.participantDetail.open = vm.grantDetail.open =
                    vm.exerciseDetail.open = vm.taxes.open =
                        vm.exerciseSettlementDetails.open = vm.securityIssuances.open = vm.rsEventDetailSection.open = true;
                vm.brokerageFirmInformation.open = vm.saleInformation.open =
                    vm.participantTransactionCosts.open = vm.distributedMethod.open =
                        vm.generalInformation.open = vm.otherInformation.open = true;
                vm.toggleAllText = "Collapse All";
            }
        };
        vm.print = function () {
            var divContents = $("#htmlToPrint").clone();
            //detatch DOM body
            var body = $("body").detach();
            //create new body to hold just the DIV contents
            document.body = document.createElement("body");
            //add DIV content to body
            divContents.appendTo($("body"));
            //print body
            window.print();
            //remove body with DIV content
            $("html body").remove();
            //attach original body
            body.appendTo($("html"));
        };
        vm.close = function () {
            $uibModalInstance.close("cancel");
        };
        function printElement(elem, append, delimiter) {
            var domClone = elem.cloneNode(true);
            var printSection = document.getElementById("htmlToPrint");
            if (!printSection) {
                var $printSection = document.createElement("div");
                $printSection.id = "printSection";
                document.body.appendChild(printSection);
            }
            if (append !== true) {
                printSection.innerHTML = "";
            }
            else if (append === true) {
                if (typeof (delimiter) === "string") {
                    printSection.innerHTML += delimiter;
                }
                else if (typeof (delimiter) === "object") {
                    printSection.appendChild(delimiter);
                }
            }
            printSection.appendChild(domClone);
        }
    }
})();
//# sourceMappingURL=admin.transactions.ctrl.printTransactionSummary.js.map