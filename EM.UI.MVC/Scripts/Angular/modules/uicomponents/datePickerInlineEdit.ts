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
        readonly dateOptions: DatePickerOptions;
        readonly grid: UiGrid;
        isOpen: boolean;
        onDateChange: () => void;
        onFocusOut: ($event: any) => void;
        readonly row: UiGridRow;
        toggleOpen: () => void;
        uiGridEditConstants: UiGridEditConstants;
    }

    class DatePickerInlineEditDirectiveController {
        private readonly _row: UiGridRow;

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

        public get grid(): UiGrid {
            return this.row.grid as UiGrid;
        }

        public get row(): UiGridRow {
            return this._row;
        }

        public toggleOpen(): void {
            this.isOpen = !this.isOpen;
        }
    }

    function controllerFactory($scope: IDatePickerInlineEditScope, $localStorage: ngStorage.StorageService, uiGridEditConstants: UiGridEditConstants): DatePickerInlineEditDirectiveController {
        return new DatePickerInlineEditDirectiveController($scope, $localStorage, uiGridEditConstants);
    }

    const linkFunction = ($scope: IDatePickerInlineEditScope, element: JQLite, attributes: ng.IAttributes, controller: IDatePickerInlineEditController): void => {
        // inputElement should have its id attribute value set to "grantDate"
        const inputElement = element.find<HTMLInputElement>("input");
        // used to store temporary string dates received from user's input
        let tempGrantDate: string;

        if (inputElement === null || inputElement.length === 0) {
            return;
        }

        controller.onDateChange = (): void => {
            tempGrantDate = inputElement.val().toString() ?? null;
        };

        controller.onFocusOut = (_: JQueryInputEventObject): void => {
            if (angular.isUndefined(tempGrantDate) || tempGrantDate == null || angular.isUndefined(controller.row) || controller.row === null) {
                $scope.$emit(controller.uiGridEditConstants.events.END_CELL_EDIT);
                return;
            }

            const newDate = new Date(tempGrantDate);

            if (newDate.valueOf() !== (controller.row.entity.grantDate as Date).valueOf()) {
                $scope.$emit(controller.uiGridEditConstants.events.END_CELL_EDIT);
                controller.row.entity.grantDate = newDate;
                tempGrantDate = null;
            }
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
                link: linkFunction,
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
