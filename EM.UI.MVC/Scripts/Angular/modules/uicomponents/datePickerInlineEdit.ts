module uic {
    interface DatePickerOptions {
        showWeeks?: boolean;
    }

    interface IDatePickerInlineEditScope extends ng.IScope {
        dateModel: Date;
        inputId?: string;
        inputName?: string;
        isDisabled?: boolean;
        isReadonly?: boolean;
        isRequired?: boolean;
        restrictYearFormat?: boolean;
    }

    interface IDatePickerInlineEditController extends IDatePickerInlineEditScope {
        readonly columnDef: UiGridColumnDef | null;
        readonly dateOptions: DatePickerOptions | null;
        isOpen: boolean;
        onDateChange: () => void;
        onFocusOut: ($event: JQueryInputEventObject) => void;
        readonly row: UiGridRow;
        toggleOpen: () => void;
        readonly uiGridEditConstants: UiGridEditConstants;
    }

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

    class DatePickerInlineEditDirectiveController {
        private readonly _columnDef: UiGridColumnDef | null;
        private readonly _row: UiGridRow | null;

        public readonly dateOptions: DatePickerOptions;

        public dateModel: Date | undefined;
        public inputId: string | undefined;
        public inputName: string | undefined;
        public isDisabled: boolean;
        public isOpen = false;
        public isReadonly: boolean;
        public isRequired: boolean;
        public restrictYearFormat: boolean;
        public userDateFormat: string;

        /** 
         * The function that handles the change event raised when the 
         * date picker model value is changed. 
         */
        public onDateChange: () => void;

        /**
         * The functoin that handles the blur event of the wrapped
         * HTML input element.
         */
        public onFocusOut:  ($event: JQueryInputEventObject) => void;

        constructor(private readonly $scope: IDatePickerInlineEditScope,
            private readonly $localStorage: ngStorage.StorageService,
            public readonly uiGridEditConstants: UiGridEditConstants) {
            this.dateOptions = { showWeeks: false };
            this.isOpen = false;
            this.userDateFormat = "MM/dd/yyyy";
            this._columnDef = getDatePickerColumnDefinition($scope);
            this._row = (this.$scope.$parent as any)?.row as UiGridRow;
        }

        public $onInit(): void {
            this.dateModel = this.$scope.dateModel;
            this.inputId = this.$scope.inputId;
            this.inputName = this.$scope.inputName;
            this.isDisabled = angular.isDefined(this.$scope.isDisabled) && this.$scope.isDisabled;
            this.isReadonly = angular.isDefined(this.$scope.isReadonly) && this.$scope.isReadonly;
            this.isRequired = angular.isDefined(this.$scope.isRequired) && this.$scope.isRequired;
            this.restrictYearFormat = angular.isDefined(this.$scope.restrictYearFormat) && this.$scope.restrictYearFormat;

            if (angular.isDefined(this.$localStorage.companyDateFormat)) {
                this.userDateFormat = this.$localStorage.companyDateFormat.toLowerCase().replace("mm", "MM");
            }
        }

        public get columnDef(): UiGridColumnDef | null {
            return this._columnDef;
        }

        public get row(): UiGridRow | null {
            return this._row;
        }

        public toggleOpen(): void {
            if (this.isDisabled || this.isReadonly) { 
                return;
            }

            this.isOpen = !this.isOpen;
        }
    }

    function controllerFactory($scope: IDatePickerInlineEditScope, $localStorage: ngStorage.StorageService, uiGridEditConstants: UiGridEditConstants): DatePickerInlineEditDirectiveController {
        return new DatePickerInlineEditDirectiveController($scope, $localStorage, uiGridEditConstants);
    }

    const directiveLinkFunction = ($scope: IDatePickerInlineEditScope, element: JQLite, _: ng.IAttributes, controller: IDatePickerInlineEditController): void => {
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
        const fieldName = controller.columnDef.field;
        let tempDateValue: string;  // store temporary dates-as-strings received from user's input

        //controller.onDateChange = (): void => {
        //    tempDateValue = inputElement.val().toString() ?? null;
        //};

        controller.onFocusOut = (_: JQueryInputEventObject): void => {
            if (angular.isUndefined(controller.row) || controller.row === null ) {
                $scope.$emit(controller.uiGridEditConstants.events.END_CELL_EDIT);
                return;
            }

            tempDateValue = inputElement.val().toString() ?? null;
            const newDate = new Date(tempDateValue);
            const isValidDate = moment(tempDateValue, ['MM/DD/YYYY', 'M/D/YY', 'M/DD/YYYY'], true).format();
            if (isValidDate === 'Invalid date') {
                return;
            }
            // end cell edit event must be raised first before update the cell's value
            $scope.$emit(controller.uiGridEditConstants.events.END_CELL_EDIT);

            if (newDate.valueOf() !== (controller.row.entity[fieldName] as Date).valueOf()) {
                $scope.$emit(controller.uiGridEditConstants.events.END_CELL_EDIT);
                controller.row.entity[fieldName] = newDate;
            }

            tempDateValue = null;
        };
    };

    uicModule.directive("datePickerInlineEdit", 
        (): ng.IDirective<IDatePickerInlineEditScope> => {
            return {
                controller: [
                    "$scope",
                    "$localStorage",
                    "uiGridEditConstants",
                    controllerFactory
                ],
                controllerAs: "ctrl",
                link: directiveLinkFunction,
                restrict: "E",
                scope: {
                    dateModel: "=",
                    inputId: "@?",
                    inputName: "@?",
                    restrictYearFormat: "=?"
                },
                templateUrl: "/em/Scripts/Angular/modules/uicomponents/datePickerInlineEdit.tmpl.html"
            };
        });
}
