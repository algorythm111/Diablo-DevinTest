module uic {
    /**
     * Date picker input (<date-picker-input>) directive.
     */
    const directiveController = function($scope: IDatePickerInputScope, $localStorage: ngStorage.StorageService, uiGridEditConstants: any): void {
        // datePickerInput directive controller ctor is called first

        this.dateOptions = { showWeeks: false };
        this.isOpened = false;
        this.uiGridEditConstants = uiGridEditConstants;
        this.userDateFormat = "";

        this.$onInit = (): void => {
            // $onInit is called second
            this.customClass = $scope.customClass;
            this.dateChange = $scope.dateChange;
            this.dateModel = $scope.dateModel;
            this.focusOut = $scope.focusOut;
            this.inputId = $scope.inputId;
            this.inputName = $scope.inputName;
            this.inputTabindex = $scope.inputTabindex;
            this.isDisabled = angular.isDefined($scope.isDisabled) && $scope.isDisabled;
            this.inlineEdit = angular.isDefined($scope.inlineEdit) && $scope.inlineEdit;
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
            return {
                controller: [
                    "$scope",
                    "$localStorage",
                    "uiGridEditConstants",
                    directiveController
                ],
                controllerAs: "vm",
                link: ($scope: IDatePickerInputScope, element: JQLite, attributes: ng.IAttributes, controller: IDatePickerDirectiveController) => {
                    // the link function is called third after controller ctor and $onInit

                    // inputElement should have its id attribute value set to "grantDate"
                    const inputElement = element.find<HTMLInputElement>("input");
                    // used to store temporary string dates received from user's input
                    let tempGrantDate: string;

                    // if a dateChange function is not bound to the directive define a default
                    if ($scope.inlineEdit && angular.isUndefined(controller.dateChange)) {
                        controller.dateChange = () => {
                            if (inputElement === null || inputElement.length === 0) {
                                return;
                            }

                            tempGrantDate = inputElement.val().toString() ?? null;
                        };
                    }

                    // if a focusOut function is not bound to the directive define a default
                    if ($scope.inlineEdit && angular.isUndefined(controller.focusOut)) {
                        controller.focusOut = () => {
                            if (angular.isUndefined(tempGrantDate) || tempGrantDate == null) {
                                $scope.$emit(controller.uiGridEditConstants.events.END_CELL_EDIT);
                                return;
                            }

                            const row = ($scope?.$parent?.$parent?.$parent?.$parent as any)?.row as UiGridRow;

                            if (angular.isUndefined(row) || row === null) {
                                $scope.$emit(controller.uiGridEditConstants.events.END_CELL_EDIT);
                                return;
                            }

                            const newDate = new Date(tempGrantDate);

                            if (newDate.valueOf() !== (row.entity.grantDate as Date).valueOf()) {
                                //$scope.dateModel = newDate;
                                
                                $scope.$emit(controller.uiGridEditConstants.events.END_CELL_EDIT);
                                row.entity.grantDate = newDate;
                            }
                        };
                    }
                },
                restrict: "E",
                scope: {
                    customClass: "=?",
                    dateChange: "&?",
                    dateModel: "=",
                    focusOut: "&?",
                    inlineEdit: "=?",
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
        }
    );

    interface IDatePickerInputScope extends ng.IScope {
        /** optional, default to "", use custom class by passing class name */
        customClass?: string;
        /** set the ng-change function */
        dateChange?: any;
        /** date ng-model */
        dateModel?: any;
        /**
         * The default function that handles the wrapped input element's date change event. 
         * This function is only used if one is not provided by the client of the directive.
         */
        defaultOnDateChange: () => void;
        /**
         * The default function that handles the wrapped input element's blur event. 
         * This function is only used if one is not provided by the client of the directive.
         */
        defaultOnFocusOut: () => void;
        focusOut?: any;
        /** 
         * Whether or not the datepicker input is used in a grid for doing inline edits.
         * Set this to 'true' */
        inlineEdit?: boolean;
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

    interface IDatePickerDirectiveController extends ng.IController {
        customClass?: string;
        dateChange?: () => void;
        /** date ng-model */
        dateModel?: Date;
        dateOptions: { showWeeks: boolean };
        focusOut?: () => void;
        inlineEdit?: boolean;
        inputId?: string;
        inputName?: string;
        inputTabindex?: number;
        isDisabled?: boolean;
        isOpened: boolean;
        isReadonly?: boolean;
        isRequired?: boolean;
        maxDate?: string;
        minDate?: string;
        noButton?: boolean;
        restrictYearFormat?: boolean;
        toggleOpen: () => void;
        uiGridEditConstants: any;
        userDateFormat: string;
        validationMax?: any;
        validationMin?: any;
    }
}
