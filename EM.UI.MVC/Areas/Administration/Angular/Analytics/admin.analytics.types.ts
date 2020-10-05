declare namespace admin.analytics {

    export interface ScenarioAdjustment {
        adjustmentId?: number;
        adjustmentName?: string;
        adjustmentAmount?: number;
    }

    export interface OutcomeScenario {
        scenarioId?: number;
        name?: string;
        exitDate?: Date;
        enterpriseValue?: number;
        scenarioAdjustmentList?: ScenarioAdjustment[];
    }

    export interface IManagementCarveOut {
        id: number,
        carveOutName: string,
        carveOutBasis: CarveOutBasis,
        totalAllocated: number,
        createdBy: string,
        createDate: Date,
    }

    export interface IManagementCarveOutSecurity extends IManagementCarveOut {
        issueDate: Date,
        payoutBasis: PayoutBasis,
        amount: number
        equityDetails: Array<IEquityDetail>
    }

    export interface IEquityDetail {
        startEquity: number,
        endEquity: number,
        range: number,
        endLimitRequired: boolean
    }

    const enum CarveOutBasis {
        FixedAmount = "Fixed Amount ($)",
        FixedRate = "Fixed Rate (%)",
        VariableAmount = "Variable Amount ($)",
        VariableRates = "Variable Rates (%)"
    }

    const enum PayoutBasis {
        EnterpriseValue = "Enterprise Value",
        DistributableEquity = "Distributable Equity"
    }

}