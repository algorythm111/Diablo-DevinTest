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
        StraightLine = "Straight-Line",
        Graded = "Graded",
    }

    /** Interface for Grant Information */
    export interface IGrantInfo {
        accountingMethod: string;          
        expenseStartType: string;         
        accountingCreateDate: Date | null;  
        reEligibilityDate: Date | null;         
        amortizationMethod: string;      
        awardIds: [];
        optionIds: [];
    }
}
