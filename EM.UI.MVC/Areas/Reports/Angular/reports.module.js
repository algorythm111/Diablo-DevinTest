(function() {
    angular.module("reports", [
      "tokenmgmt",
      "gateway",
      "ngResource",
      "ngAnimate",
      "treasure-overlay-spinner",
      "ui.router",
      "ui.bootstrap",
      "ngStorage",
      "account",
      "ngAria",
      "util",
      "checklist-model",
      "jcs-autoValidate",
      "uic",
      "ui.grid",
      "userprofile",
      "angular-confirm",
      "ngSanitize",
      "ngCsv"
    ]);
    angular.element(document).ready(function () {
        angular.bootstrap(document.getElementById("reports"), ["reports"]);
    });
})();
