module uic {
    /**
     * Defines the shape of the directive's scope.
     */
    interface IDatePickerInlineEditScope extends ng.IScope {
        dateModel: Date;
        inputId?: string;
        inputName?: string;
        isDisabled?: boolean;
        isReadonly?: boolean;
        isRequired?: boolean;
        restrictYearFormat?: boolean;

        onFocusOut?: ($event: JQueryInputEventObject) => void;
    }

    /**
     * Defines the shape of the {@link DatePickerInlineEditDirectiveController} class 
     */
    interface IDatePickerInlineEditController extends IDatePickerInlineEditScope {
        readonly columnDef: UiGridColumnDef | null;
        readonly dateOptions: { showWeeks?: boolean } | null;
        isOpen: boolean;
        onFocusOut: ($event: JQueryInputEventObject) => void;
        readonly row: UiGridRow;
        toggleOpen: () => void;
        readonly uiGridEditConstants: UiGridEditConstants;
        readonly userDateFormat: string;
    }

    /**
     * Utility function used to retrieve the column definition for the associated
     * column of the ui-grid in which the current datePickerInlineEdit directive resides.
     * @param $scope The date picker directive's scope.
     * @returns { UiGridColumnDef | null } The column's definition object if found;
     * otherwise 'null'.
     */
    function getDatePickerColumnDefinition($scope: ng.IScope): UiGridColumnDef | null {
        const column = ($scope.$parent as any)?.col as UiGridColumn;
        return column?.colDef ?? null;
    }

    /**
     * Utility function used to retrieve the ui-grid row associated with the current 
     * datePickerInlineEdit directive resides.
     * @param $scope The datePickerInlineEdit directive's scope.
     * @returns { UiGridRow | null } The row instance containing the current 
     * datePickerInlineEdit directive.
     */
    function getDatePickerRow($scope: ng.IScope): UiGridRow | null {
        return ($scope.$parent as any)?.row as UiGridRow ?? null;
    }

    /**
     * Class representing the datePickerInlineEdit directive controller.
     */
    class DatePickerInlineEditDirectiveController implements ng.IController {
        public readonly dateOptions: { showWeeks?: boolean };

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
         * Handles the blur event of the wrapped HTML input element.
         * @param {JQueryInputEventObject} $event the source of the event (unused).
         * 
         * Attached to the DatePickerInlineEditDirectiveController instane if cell 
         * editing is enabled and the directive is being used within a ui-grid
         * instance to provide inline editing.
         */
        public onFocusOut: ($event: JQueryInputEventObject) => void;

        constructor(private readonly $scope: IDatePickerInlineEditScope,
            private readonly $localStorage: ngStorage.StorageService,
            public readonly uiGridEditConstants: UiGridEditConstants) {
            this.dateOptions = { showWeeks: false };
            this.isOpen = false;
            this.userDateFormat = "MM/dd/yyyy";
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

        public toggleOpen(): void {
            if (this.isDisabled || this.isReadonly) { 
                return;
            }

            this.isOpen = !this.isOpen;
        }
    }

    /**
     * The directive's link function used to access and modify the DOM.
     * 
     * AngularJS 1.5.x to 1.8.3 upgrade workaround
     * 
     * If datePickerInlineEdit directive is being used in a ui-grid instance for inline editing, the 
     * call to the getDatePickerColumnDefinition function will return the column definition of the
     * ui-grid column associated with the current datePickerInlineEdit directive. In that case, attach a
     * specific blur event handler so we can work around the fact changes to dateModel in this directive
     * do not flow upwards to parent scopes/controllers leaving the old value still in place.
     */
    const directiveLinkFunction = ($scope: IDatePickerInlineEditScope, element: JQLite, _: ng.IAttributes, controller: IDatePickerInlineEditController): void => {
        const column = getDatePickerColumnDefinition($scope);

        if (column === null || angular.isUndefined(column.enableCellEdit) || !column.enableCellEdit) {
            return;
        }

        const inputElement = element.find<HTMLInputElement>("input");
        const row = getDatePickerRow($scope);

        controller.onFocusOut = (_: JQueryInputEventObject): void => {
            if (angular.isUndefined(controller.row) || controller.row === null ) {
                setColumnValueAndEmitEvent();
                return;
            }

            const momentDateValue = moment(inputElement.val().toString() ?? null);

            if (!momentDateValue.isValid()) {
                setColumnValueAndEmitEvent("");
                return;
            }

            const newDate = momentDateValue.toDate();

            if (newDate.valueOf() !== (row.entity[column.field] as Date).valueOf()) {
                setColumnValueAndEmitEvent(newDate);
            }
        };

        function setColumnValueAndEmitEvent(value?: Date | string | undefined): void {
            if (angular.isUndefined(row) || row == null) {
                return; 
            }

            // end cell edit event must be raised first before updating the cell's value
            $scope.$emit(controller.uiGridEditConstants.events.END_CELL_EDIT);
            row.entity[column.field] = value;
        }
    };

    uicModule.directive("datePickerInlineEdit", 
        (): ng.IDirective<IDatePickerInlineEditScope> => {
            return {
                controller: [
                    "$scope",
                    "$localStorage",
                    "uiGridEditConstants",
                    ($scope: IDatePickerInlineEditScope, $localStorage: ngStorage.StorageService, uiGridEditConstants: UiGridEditConstants) =>
                        new DatePickerInlineEditDirectiveController($scope, $localStorage, uiGridEditConstants)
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
