declare namespace settings.securities {

    export interface ISecurity {
        id: number;
        sequenceNumber: number;
        displaySecurityName: string;
        securityName: string;
        tickerSymbol: string;
        dateCreated: Date;
        currentAuthorizedShared: number;
        totalOutstandingShares: number;
        closedDate: Date;
        votingRights: boolean;
        votingMultiple: number;
        seniority: number;
        participation: boolean;
        participationCap: boolean;
        participationCapBasis: ParticipationCapBasis;
        participationCapMultiple: number;

        liquidationRightsSchedule: ISecurtiyRightsSchedule[];
        dividendRightsSchedule: ISecurtiyRightsSchedule[];
        redemptionRightsSchedule: ISecurtiyRightsSchedule[];
    }

    export interface ISecurtiyRightsSchedule {
        scheduleType: SecurtiyRightsScheduleType,
        startDate: Date;
        expirationDate: Date;
        value: number;
    }

    const enum SecurtiyRightsScheduleType {
        Liquidation,
        Dividend,
        Redemption,
    }

    const enum ParticipationCapBasis {
        FixedPricePerShare = "Fixed Price Per Share",
        PercentageOfOriginalPrice = "Percentage of Original Price",
    }

    const enum DividendPayout {
        InterestAccrues = "Interest Accrues", // default
        InterestPaid = "Interest Paid",
    }

    const enum DividendsPaidIn {
        Cash = "Cash",
        Stock = "Stock",
    }

    const enum DividendsAccrualFrequencyType {
        Annually = "Annually",  // default
        Daily = "Daily",
        Monthly = "Monthly",
        NA = "NA",
        Quarterly = "Quarterly",
        SemiAnnually = "Semiannually",
    }

    const enum SecurityType {
        CommonStock = "Common Stock",
        ConvertibleDebt = "Convertible Debt",
        Safe = "SAFE",
        PreferredStockConvertible = "Preferred Stock - Convertible",
        PreferredStockNonConvertible = "Preferred Stock - Nonconvertible",
    }
}
