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

    /** Enum for Forfeiture Method */
    export enum ForfeitureMethod {
        Hyperbolic = "Hyperbolic (Grant level)",
        HyperbolicByTranche = "Hyperbolic by Tranche",
        StaticCompounded = "Static Compounded",
        FlatEstimated = "Flat Estimated",
        Actual = "Actual"
    }

    /** Interface for Grant Information */
    export interface IGrantInfo {
        accountingMethod: AccountingMethod;
        expenseStartType: ExpenseStartType;
        accountingCreateDate: Date | null;
        reEligibilityDate: Date | null;
        amortizationMethod: AmortizationMethod;
        forfeitureMethod: ForfeitureMethod;
        awardIds: number[];
        optionIds: number[];
    }

    /** Interface for Cancellation Expense Override */
    export interface ICancellationExpenseTreatment {
        expenseTreatment: settings.plans.CancellationExpenseTreatment;
        cancellationIds: number[];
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

    /** Interface for the service period add and update*/
    export interface IServicePeriod {
        asOfDate: Date | null;
        recognizeUnamortizedExpenseStraightline: boolean;
        servicePeriodBeginDate: Date | null;
        servicePeriodEndDate: Date | null;
        vestingDate?: Date | null;
    }

    /** Interface for the add/update forfeiture rate override */
    export interface IForfeitureRateOverride{
        asOfDate?: Date;
        forFeiturePercentage?: number;
        vestingDate?: Date;
        awardId?: number;
        optionId?: number;
        awardType?: string;
    }

    /** Interface for the add/update Fair value override*/
    export interface IFairValueOverride {
        asOfDate?: Date;
        fairValue?: number;
        vestingDate?: Date;
        marketPrice?: number;
        purchasePrice?: number;
        volatilityRate?: number;
        expectedTerm?: number;
        dividendYield?: number;
        riskFreeInterestRate?: number;
        accountingStandard?: AccountingStandard;
    }

    /** Enum for Accounting Standard */
    export enum AccountingStandard {
        FAS = "FAS",
        IFRS = "IFRS",
    }

    export interface IUpdateForfeitureRateOverride extends IForfeitureRateOverride {
        forfeitureRateId?: number;
    }

}
