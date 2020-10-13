namespace admin.analytics {

  export class AdminAnalyticsValidationService {

    public validationContext = {
      isValidAllocationTab: true,
      persistTabErrors: false
    }

    public newCarveOutAllocationDetailsForm: IFormController;
    public carveOutAllocationConfirmationForm: IFormController;

    static readonly $inject = ['analyticsGatewaySvc', 'gatewaySvc', '$q', '$localStorage', 'roleEnum', '$state'];

    constructor(
      private analyticsGatewaySvc: AnalyticsGatewayService,
      private gatewaySvc,
      private $q: ng.IQService,
      private $localStorage: LocalStorageService,
      private roleEnum: RoleEnum,
      private $state,
    ) { }

    //#region Methods: Public
    //#endregion

    //#region Methods: Private
    //#endregion

  }

  (function () {
    angular.module('admin.analytics')
      .service('analyticsValidationService', AdminAnalyticsValidationService);
  })();

}