(function () {
    angular.module("settings.esppSalaries").service("settingsEsppSalariesService", svcFn);

    svcFn.$inject = ["settingsEsppSalariesGateway", "$q"];

    function svcFn(settingsEsppSalariesGateway, $q) {

        var me = this;
        me.isInitialized = { intialized: false };
        me.esppSalaryList = {};
        me.validationContext = {};

        me.gateway = settingsEsppSalariesGateway;

        me.isLoading = true; // spinner
        //api calls
        me.deleteEsppSalary = function (payrollDataId) {
            return me.gateway.deleteEsppSalaryPromise(payrollDataId);
        }

        //me.getEsppSalariesList = function () {
        //    return me.gateway.getEsppSalariesListPromise();
        //}
        
        me.getEsppSalariesList = function (pageSize, pageNum,  filters, sort) {
            return me.gateway.getEsppSalariesListPromise(pageSize, pageNum,  filters, sort);
        }

        me.updateEsppSalary = function (salary, payrollDataId) {
            return me.gateway.updateEsppSalaryPromise(salary, payrollDataId);
        }

        me.createEsppSalary = function (salary) {
            return me.gateway.createEsppSalaryPromise(salary);
        }

        me.getparticipants = function (searchTerm) {
            if (searchTerm === undefined) {
                searchTerm = "";
            }
            var participantListPromise = me.gateway.getparticipantsPromise(searchTerm);
            return participantListPromise;
        }

        me.getEsppSalary = function (payrollDataId) {
            return me.gateway.getEsppSalaryPromise(payrollDataId);
        }
    }
})();