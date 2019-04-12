(function() {
    angular.module("settings.util").controller("settingsUtilitiesCreateDividend", ctrlFn);

    ctrlFn.$inject = ["$state"];

    function ctrlFn($state) {
        var vm = this;
        vm.previewDividend = function() {
            
        }

        vm.exit = function() {
            $state.go("Dividends", {}, { reload: true });
        }
        vm.actionsList = [
            {
                displayName: "Preview Dividend/DEU Creation",
                action: vm.previewDividend
            },
            {
                displayName: "Exit without Saving",
                action: vm.exit
            }
        ]
    }
})()