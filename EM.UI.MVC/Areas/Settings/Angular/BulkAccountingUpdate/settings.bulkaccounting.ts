namespace settings.bulkAccountingUpdate {

    /** Enum for Accounting Method */
    export enum AccountingMethod {
        Fixed = "Fixed",
        Variable = "Variable",
    }

    /** Enum for Amortization Expense From */
    export enum ExpenseStartType {
        GrantDate = "Grant Date",
        VestingDate = "Vesting Date",
    }

    /** Enum for Amortization Method */
    export enum AmortizationMethod {
        StraightLine = "Straight Line",
        Accelerated = "Accelerated",
    }

    /** Interface for Grant Information */
    export interface IGrantInfo {
        accountingMethod: string;          
        expenseStartType: string;         
        accountingCreateDate: Date | null;  
        reEligibilityDate: Date | null;         
        amortizationMethod: string;      
    }
}
