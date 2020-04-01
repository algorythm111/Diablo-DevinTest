(function () {
    angular.module("util").factory("uiMessageProvider", uiMessageProvider);

    uiMessageProvider.$inject = [];

    function uiMessageProvider() {

        return {
            ActiveLotsWarning: 'Some selected transaction(s) is assoicated with queued, pending, or active long shares lots.  The lots must be deleted first to complete this action.',
        };
    }
})();