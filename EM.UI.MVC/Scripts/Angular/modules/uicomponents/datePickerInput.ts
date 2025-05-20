module uic {
    /**
     * Date picker input (<date-picker-input>) directive.
     */
    const directiveController = function($localStorage: ngStorage.StorageService): void {
        this.altInputFormats = ["M/d/yyyy", "M/dd/yyyy", "MM/d/yyyy", "MM/dd/yyyy"];
        this.dateOptions = { showWeeks: false };
        this.isOpened = false;
        this.userDateFormat = "";

        this.$onInit = (): void => {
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
                    "$localStorage",
                    directiveController
                ],
                controllerAs: "vm",
                bindToController: true,
                restrict: "E",
                scope: {
                    customClass: "=?",
                    dateChange: "&?",
                    dateModel: "=",
                    focusOut: "&?",
                    inputId: "@?",
                    inputName: "@?",
                    inputPlaceholder: "@?",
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
        /** placeholder attribute **/
        inputPlaceholder?: string;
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
