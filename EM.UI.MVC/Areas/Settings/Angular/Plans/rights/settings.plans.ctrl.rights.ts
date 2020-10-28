namespace settings.plans {

  class SettingsPlansRightsController implements ng.IController {

    public static $inject: string[] = [
      "planSvc",
      "$scope",
      "validationService"
    ];

    public readonly yesNoOptions = [
      { value: true, label: 'Yes' },
      { value: false, label: 'No' }
    ];

    get showAccelerationPercent() {
      return this.planService.planDetail.vestingAccelerates;
    }

    constructor(public planService,
                private $scope: ng.IScope,
                private validationService: ValidationService) {
      planService.validationContext.activeForm = 'Rights';

      $scope.$watch('rightsForm.$valid', function (value) {
        if (!angular.isUndefined(value)) {
          planService.validationContext.rightsForm = value;

          //Force the field validation
          if (planService.validationContext.persistTabErrors) {
            validationService.setFormDirty(($scope as any).rightsForm);
          }
        }
      });

      $scope.$on("manualValidation", function(event, data) {
        validationService.setFormDirty(($scope as any).rightsForm);
      });
    }
  }


  (function () {
    angular.module("settings.plans")
      .controller("settingsPlansRightsController", SettingsPlansRightsController);
  })();

}
