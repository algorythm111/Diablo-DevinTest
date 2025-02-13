namespace settings.bulkAccountingUpdate {

    /** Enum for Accounting Method */
    export enum AccountingMethod {
        Fixed = "Fixed",
        Variable = "Variable",
    }

    /** Enum for Amortization Expense From */
    export enum ExpenseStartType {
        GrantDate = "Grant Date",
        VestingStartDate = "Vesting Start Date",
    }

    /** Enum for Amortization Method */
    export enum AmortizationMethod {
        StraightLine = "Straight Line",
        Graded = "Graded",
    }

    /** Enum for ExpenseTreatment */
    export enum ExpenseTreatment {
        Accelerate = 0,
        Reverse = 1
    }

    /** Interface for Grant Information */
    export interface IGrantInfo {
        accountingMethod: AccountingMethod;          
        expenseStartType: ExpenseStartType;         
        accountingCreateDate: Date | null;  
        reEligibilityDate: Date | null;         
        amortizationMethod: AmortizationMethod;      
        awardIds: number[];
        optionIds: number[];
    }

    /** Interface for Cancellation Expense Override */
    export interface ICancellationExpenseTreatment {
        expenseTreatment: ExpenseTreatment;
        awardIds: number[];
        optionIds: number[];
    }

    /** Interface for Participant Attribute Information */
    export interface IParticipantAttributes {
        participantAttributeName: string,
        participantAttributeValues: IParticipantAttributeValueDetails[],
        participantAttributeDropdownValues?: IParticipantAttributeValueDetails[];
        participantAttributeId: number,
        categoryDetails?: ICategoryDetails[];
    }

    /** Interface for Grant Attribute Information */
    export interface IGrantAttributes {
        grantAttributeName: string,
        grantAttributeValues: IGrantAttributeValueDetails[],
        grantAttributeDropdownValues?: IGrantAttributeValueDetails[];
        grantAttributeId: number,
        grantCategoryDetails?: ICategoryDetails[];
    }

    /** Interface for Participant Attribute Category Details */
    export interface ICategoryDetails {
        id: number;
        name: string;
    }
    /** Interface for Participant Attribute value details */
    export interface IParticipantAttributeValueDetails {
        disabled: boolean;
        equityHolderAttributeValue: string;
    }
    /** Interface for Grant Attribute value details */
    export interface IGrantAttributeValueDetails {
        disabled: boolean;
        grantAttributeValue: string;
    }

    /** Interface for the selected Participant Attribute filter details */
    export interface IAttributeFilters {
        [key: string]: string[];
    }

}
