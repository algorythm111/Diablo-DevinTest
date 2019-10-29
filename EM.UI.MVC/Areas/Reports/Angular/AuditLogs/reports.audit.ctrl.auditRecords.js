
(function () {
    'use strict';

    angular.module('reports.audit').controller('auditRecordsController', dirFn);

    dirFn.$inject = [];

    function dirFn() {
        var vm = this;

        var promiseTwo = vm.service.loadAuditRecords();
        promiseTwo.then(function (results) {
            console.log(results.data);
        });
    }

})();