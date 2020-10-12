namespace admin.analytics {

  class AdminAnalyticsHeaderController implements ng.IController {

    localStorage: UserProfileLocalStorage;
    accessibleMenus: string[];
    hasCarveOut: boolean;

    //Injection notation needed for proper minification
    static readonly $inject = [
      'analyticsSvc',
      'analyticsGatewaySvc',
      '$scope',
      '$localStorage',
      'uiAlertsService',
      '$q'
    ];

    constructor(
      private analyticsSvc: AdminAnalyticsService,
      private analyticsGatewaySvc: AnalyticsGatewayService,
      private $scope: ng.IScope,
      private $localStorage: LocalStorageService,
      private uiAlertsService,
      private $q: ng.IQService
    ) {
      uiAlertsService.clearAlerts();

      this.localStorage = $localStorage['userProfileLocal'];
      this.accessibleMenus = this.localStorage['accessibleMenus'];
      this.loadHasCarveOut();
    }

    loadHasCarveOut() {
      this.analyticsGatewaySvc.hasCarveOut()
        .then(res => {
          this.hasCarveOut = res.data.hasCarveOut
        });
    }
  }

  (function () {
    angular.module('admin.analytics')
      .controller('adminAnalyticsHeaderController', AdminAnalyticsHeaderController);

  })();

}
