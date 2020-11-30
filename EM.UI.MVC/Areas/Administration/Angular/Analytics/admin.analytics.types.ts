declare namespace admin.analytics {

    export interface ScenarioAdjustment {
        adjustmentId?: number;
        adjustmentName?: string;
        adjustmentAmount?: number;
    }

    export interface OutcomeScenario {
        scenarioId?: number;
        scenarioType?: OutcomeScenarioType;
        name: string;
        exitDate: Date;
        enterpriseValue: number;
        investorBuyInValue?: number;
        scenarioAdjustmentList?: ScenarioAdjustment[];
        links: ProposedSeries[];
    }

    export interface ProposedSeries {
        id: number;
        name: string;
        proposedSeriesType: ProposedSeriesType;
    }

    export interface OutcomeScenarioOptions {
        proposedSeries: ProposedSeries[];
    }

    const enum ProposedSeriesType {
        Plan = "Plan",
        Security = "Securtiy",
        SeedCapital = "SeedCapital",
    }

    export interface IManagementCarveOut {
        id: number,
        carveOutName: string,
        carveOutBasis: CarveOutBasis,
        totalAllocated: number,
        createdBy: string,
        createDate: Date,
        issueDate: Date,
        payoutBasis: PayoutBasis,
        rateOrAmount: number,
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
        equityHolderId?: number;
        equityHolderCode?: string;
        equityHolderName?: string;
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

    export interface WaterfallAnalysOptions {
        securities: { key: number, value: string }[];
        participants: { key: number, value: string }[];
        outcomeScenarios: { key: number, value: string }[];
    }

    const enum OutcomeScenarioType {
        Standard,
        PIU
    }
}
