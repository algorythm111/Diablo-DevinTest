module uic {
    /**
     * Date picker input (<date-picker-input>) directive.
     */
    const directiveController = function($scope: IDatePickerInputScope, $localStorage: ngStorage.StorageService): void {
        this.dateOptions = { showWeeks: false };
        this.isOpened = false;
        this.userDateFormat = "";

        this.$onInit = (): void => {
            this.customClass = $scope.customClass;
            this.dateChange = $scope.dateChange;
            this.dateModel = $scope.dateModel;
            this.focusOut = $scope.focusOut;
            this.inputId = $scope.inputId;
            this.inputName = $scope.inputName;
            this.inputTabindex = $scope.inputTabindex;
            this.isDisabled = angular.isDefined($scope.isDisabled) && $scope.isDisabled;
            this.isReadonly = angular.isDefined($scope.isReadonly) && $scope.isReadonly;
            this.isRequired = angular.isDefined($scope.isRequired) && $scope.isRequired;
            this.maxDate = $scope.maxDate;
            this.minDate = $scope.minDate;
            this.noButton = angular.isDefined($scope.noButton) && $scope.noButton;
            this.restrictYearFormat = $scope.restrictYearFormat;
            this.validationMax = $scope.validationMax;
            this.validationMin = $scope.validationMin;

            this.userDateFormat = angular.isDefined($localStorage?.companyDateFormat)
                ? $localStorage.companyDateFormat.toLowerCase().replace("mm", "MM")
                : "MM/dd/yyyy";
        };

        this.toggleOpen = () => {
            if (!this.isDisabled && !this.isReadonly) {
                this.isOpened = !this.isOpened;
            }
        };
    };

    uicModule.directive("datePickerInput",
        (): ng.IDirective<IDatePickerInputScope> => {
            const directive = {
                controller: [
                    "$scope",
                    "$localStorage",
                    directiveController
                ],
                controllerAs: "vm",
                restrict: "E",
                scope: {
                    customClass: "=?",
                    dateChange: "&?",
                    dateModel: "=",
                    focusOut: "&?",
                    inputId: "@?",
                    inputName: "@?",
                    inputTabindex: "@?",
                    isDisabled: "=?",
                    isReadonly: "=?",
                    isRequired: "=?",
                    maxDate: "=?",
                    minDate: "=?",
                    noButton: "=?", // 
                    restrictYearFormat: "=?",
                    validationMax: "=?",
                    validationMin: "=?"
                },
                templateUrl: "/em/Scripts/Angular/modules/uicomponents/datePickerInput.template.html"
            };

            return directive;
        }
    );

    interface IDatePickerInputScope extends ng.IScope {
        /** optional, default to "", use custom class by passing class name */
        customClass?: string;
        /** set the ng-change function */
        dateChange?: any;
        /** date ng-model */
        dateModel?: any;
        focusOut?: any;
        /** input id for label 'for' attribute */
        inputId?: string;
        /** input name if form validation is needed */
        inputName?: string;
        inputTabindex?: number;
        /** set the input disabled or not. */
        isDisabled?: boolean;
        isReadonly?: boolean;
        /**
         * Set the input required or not.
         * This could be a boolean value or an expression for ng-required.
         */
        isRequired?: boolean;
        maxDate?: string;
        minDate?: string;
        /**
         * optional, default to false, to hide the dropdown button, suggested using
         * this for disabled/readonly field.
         */
        noButton?: boolean;
        restrictYearFormat?: boolean;
        validationMax?: any;
        validationMin?: any;
    }
}
