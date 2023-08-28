declare namespace reports {
   
    const enum FilterType {
        /**the below constant expects a single value */
        Text = "Text",
        /**the below constant expects a single value */
        DropDown = "DropDown",
        DateRange = "DateRange",
        /**the below constant expects a single value */
        Checkbox = "Checkbox",
        /**the below constant expects multiple values */
        CheckboxDropDown = "CheckboxDropDown",
        /**the below constant expects multiple values */
        RadioList = "RadioList",
        /**the below constant expects multiple values */
        SearchAndAdd = "SearchAndAdd"
    }
    export interface ReportFilterItemDTO {
        id: string;
        value: any;
        isSelected?: boolean
    }

    export interface ReportFilterDTO {
        id: number;
        filterType: FilterType;
        filterCode: string;
        filterName: string;
        sortOrder?: number;
        isRange: boolean;
        gridHeader?: string;
        reportFilterItems: ReportFilterItemDTO[];
        /**use this property for binding multiple report filter items values @see FilterType */
        selectedFilterItems?: ReportFilterItemDTO[];
        /**use this property for binding a single report filter item value @see FilterType */
        selectedFilterItem?: ReportFilterItemDTO;
    }
}