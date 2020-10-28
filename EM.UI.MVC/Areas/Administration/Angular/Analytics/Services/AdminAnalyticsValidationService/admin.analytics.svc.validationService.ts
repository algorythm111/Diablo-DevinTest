namespace admin.analytics {

  export class AdminAnalyticsValidationService {

    public validationContext = {
      isValidPptsTab: false,
      persistTabErrors: false,
      carveOutAllocationDetailsFormValid: false,
      carveOutAllocationConfirmationFormValid: false
    }

    private get participants() {
      return this.analyticsSvc.preselectedParticipants.rows || [];
    }

    static readonly $inject = [
      'analyticsGatewaySvc',
      'analyticsSvc',
      'gatewaySvc',
      '$q',
      '$localStorage',
      'roleEnum',
      '$state'
    ];

    constructor(
      private analyticsGatewaySvc: AnalyticsGatewayService,
      private analyticsSvc: AdminAnalyticsService,
      private gatewaySvc,
      private $q: ng.IQService,
      private $localStorage: LocalStorageService,
      private roleEnum: RoleEnum,
      private $state,
    ) { }

    //#region Methods: Public
    updateIsValidPptsTab() {
      this.validationContext.isValidPptsTab = this.participants.length > 0;
    }

    updateCarveOutAllocationDetailsFormValid(valid) {
      this.validationContext.carveOutAllocationDetailsFormValid = valid;
    }

    updateCarveOutAllocationConfirmationFormValid(valid) {
      this.validationContext.carveOutAllocationConfirmationFormValid = valid;
    }
    //#endregion

    //#region Methods: Private
    //#endregion

  }

  (function () {
    angular.module('admin.analytics')
      .service('analyticsValidationService', AdminAnalyticsValidationService);
  })();

}