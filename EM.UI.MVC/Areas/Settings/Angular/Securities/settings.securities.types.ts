namespace settings.securities {
    
    export interface ISecurity {
        id: number,
        sequenceNumber: number,
        displaySecurityName: string,
        securityName:string, 
        tickerSymbol: string,
        dateCreated: Date,
        currentAuthorizedShared: number,
        totalOutstandingShares: number
    }

}