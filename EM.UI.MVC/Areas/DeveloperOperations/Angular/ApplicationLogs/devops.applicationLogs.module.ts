(() => {
    angular.module("devops.applicationLogs", []);

    $(() => {
        angular.bootstrap(document.getElementById("devops.applicationLogs"), ["devops.applicationLogs", "devops.auditTable"]);
    });
})();
