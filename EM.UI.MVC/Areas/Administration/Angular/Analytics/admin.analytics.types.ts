declare namespace admin.analytics {

    export interface ScenarioAdjustment {
        adjustmentId?: number;
        adjustmentName?: string;
        adjustmentAmount?: number;
    }

    export interface OutcomeScenario {
        scenarioId?: number;
        name: string;
        exitDate: Date;
        enterpriseValue: number;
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

    export interface IManagementCarveOutSecurity {
        carveOutName: string,
        issueDate: Date,
        payoutBasis: PayoutBasis,
        carveOutBasis: CarveOutBasis,
        amount: number,
        details: Array<ICarveOutValueDetail>,
    }

    export interface ICarveOutValueDetail {
        startValue: number,
        endValue: number,
        range: number,
    }
    
    
    export interface IAnalyticsReportModal {
        title: string;
        reportCode: string;
        filterCodes: string[];
        isInteractive: boolean;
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

    export interface CarveOutAllocation {
        allocationId?: number;
        companyId?: number;
        carveOutId?: number;
        carveOutName?: string;
        allocation?: number;
        allocationDate?: Date;
        allocationName?: string;
        equityHolderId?: string;
        relationShip?: string;
        percentAllocated?: number;
        comment?: string;
        createdByUserId?: number;
        createdByUser?: string;
        createDateTime?: Date;
        lastModeUserId?: number;
        lastModeUser?: string;
        lastModDateTime?: Date;
    }
}
