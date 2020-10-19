namespace admin.analytics {
  (function () {
    angular.module('admin.analytics',
      ['tokenmgmt'
        , 'gateway'
        , 'ngResource'
        , 'ngAnimate'
        , 'treasure-overlay-spinner'
        , 'ui.router'
        , 'ui.bootstrap'
        , 'ngStorage'
        , 'account'
        , 'ngAria'
        , 'util'
        , 'checklist-model'
        , 'jcs-autoValidate'
        , 'uic'
        , 'userprofile'
        , 'ui.grid.edit'
        , 'ui.grid.validate'
        , 'angular-confirm'
        , 'ui.utils.masks'
      ]);
    angular.element(document).ready(function () {
      angular.bootstrap(document.getElementById('admin.analytics'), ['admin.analytics']);
    });
  })();
}
