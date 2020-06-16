declare namespace admin.grants {
    interface IGrant {
        id: number,
        awardNumber: string,
        awardType: string,
        grantDate: string | Date,
        grantStatus: string,
        planName: string,
        equityHolder: IGrantEquityHolder
    }

    interface IGrantEquityHolder {
        displayName: string,
        equityHolderCode: string,
    }
}