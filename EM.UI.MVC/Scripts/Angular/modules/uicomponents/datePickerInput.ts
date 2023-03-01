module uic {

    /**
     * Utility function used to retrieve the column definition for the associated
     * column of the ui-grid in which the current datePickerInput resides.
     * @param $scope The date picker directive's scope.
     * @returns { UiGridColumnDef | null } The column's definition object if found;
     * otherwise 'null'.
     */
    function getDatePickerColumnDefinition($scope: ng.IScope): UiGridColumnDef | null {
        const column = ($scope.$parent as any)?.col as UiGridColumn;
        return column?.colDef ?? null;
    }

    /**
     * Utility function used to determine if the current datePickerInput directive is
     * being used within a ui-grid cell as an editable field.
     * @param $scope The date picker directive's scope.
     * @returns true if the current date picker is being used as an editable cell in
     * a ui-grid instance; otherwise, false.
     */
    function isDatePickerUsedInEditableCell($scope: ng.IScope): boolean {
        const columnDef = getDatePickerColumnDefinition($scope);
        return columnDef !== null && angular.isDefined(columnDef.enableCellEdit) && columnDef.enableCellEdit;
    }

    /**
     * Date picker input (<date-picker-input>) directive.
     */
    const directiveController = function($scope: IDatePickerInputScope, $localStorage: ngStorage.StorageService, uiGridEditConstants: UiGridEditConstants): void {
        this.dateOptions = { showWeeks: false };
        this.isOpened = false;
        this.uiGridEditConstants = uiGridEditConstants;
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

            this.userDateFormat = angular.isDefined($localStorage.companyDateFormat)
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
                link: ($scope: IDatePickerInputScope, element: JQLite, _: ng.IAttributes, controller: IDatePickerDirectiveController) => {
                    // 
                    // AngularJS 1.5.x to 1.8.3 upgrade workaround
                    // 
                    // if datePickerInput directive is being used in a ui-grid instance for inline editing, the 'inlineEdit'
                    // boolean value on the controller will be 'true'. In that case, and when 'dateChange'  and 'focusOut'
                    // functions are undefined (i.e. not provided by parent directives/controllers, attach specific blur
                    // and change event handlers so we can workaround the fact changes to dateModel in this directive do not
                    // flow upwards to parent scopes/controllers leaving the old value still in place.
                    //

                    if (!isDatePickerUsedInEditableCell($scope)) {
                        return;
                    }

                    const inputElement = element.find<HTMLInputElement>("input");
                    const columnDef = getDatePickerColumnDefinition($scope);
                    const fieldName = columnDef?.field;
                    // store temporary dates-as-strings received from user's input
                    let tempDateValue: string;

                    if (angular.isUndefined(controller.dateChange)) {
                        controller.dateChange = () => {
                            if (inputElement === null || inputElement.length === 0) {
                                return;
                            }

                            tempDateValue = inputElement.val().toString() ?? null;
                        };
                    }

                    if (angular.isUndefined(controller.focusOut)) {
                        controller.focusOut = () => {
                            const row = ($scope?.$parent as any)?.row as UiGridRow;

                            if (angular.isUndefined(row) || row === null || 
                                angular.isUndefined(tempDateValue) || tempDateValue == null) {
                                $scope.$emit(controller.uiGridEditConstants.events.END_CELL_EDIT);
                                return;
                            }

                            const newDate = new Date(tempDateValue);
                            // end cell edit event must be raised first before update the cell's value
                            $scope.$emit(controller.uiGridEditConstants.events.END_CELL_EDIT);
                            
                            if (newDate.valueOf() !== (row.entity[fieldName] as Date).valueOf()) {
                                row.entity[fieldName] = newDate;
                            }

                            tempDateValue = null;
                        };
                    }
                },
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
        }
    );

    interface IDatePickerInputScope extends ng.IScope {
        /** optional, default to "", use custom class by passing class name */
        customClass?: string;
        /** set the ng-change function */
        dateChange?: any;
        /** date ng-model */
        dateModel: any;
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
        dateModel: Date;
        dateOptions: { showWeeks: boolean };
        focusOut?: () => void;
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
        uiGridEditConstants: UiGridEditConstants;
        userDateFormat: string;
        validationMax?: any;
        validationMin?: any;
    }
}
