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
    }

    const enum ParticipationCapBasis {
        FixedPricePerShare = "Fixed Price Per Share",
        PercentageOfOriginalPrice = "Percentage of Original Price",
    }
}
