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
        id: string;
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
        filters?: ReportFilterDTO[];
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

    const enum FilterType {
        Text = "Text",
        DropDown = "DropDown",
        DateRange = "DateRange",
        Checkbox = "Checkbox",
        CheckboxDropDown = "CheckboxDropDown",
        RadioList = "RadioList",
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
        selectedFilterItems?: ReportFilterItemDTO | ReportFilterItemDTO[];
        dateSpan?: Date[];
    }

    export interface ReportFilterGraphDTO {
        isSummary?: boolean;
        reportCode: string;
        isBirtReport?: boolean;
        isCustomBirt?: boolean;
        useLegacyReport?: boolean;
        includeCSV?: boolean;
        includeCCSV?: boolean;
        includeHTML?: boolean;
        includeXLSX?: boolean;
        includeTXT?: boolean;
        emailOnComplete?: boolean;
        emailAddress?: string;
        isHideFormulasInExcel?: boolean;
        isCapTableAnalytics?: boolean;
        filters: ReportFilterDTO[];
        removeParametersOnReport?: boolean;
        showParametersOnReports?: boolean;
    }

    export interface WaterfallAnalysisReportParams {
        exitDate: Date,
        enterpriseValueFrom: number,
        enterpriseValueTo: number,
        showGrossProceeds: boolean,
        securities: ReportFilterItemDTO[],
        participants: ReportFilterItemDTO[],
        outcomeScenarios: ReportFilterItemDTO,
        reportType: string;
        includeProfitInterestUnits: ReportFilterItemDTO;
    }

    const enum OutcomeScenarioType {
        Standard,
        PIU
    }
}
