declare namespace admin.participants {
    interface IEquityHolder {
        id: number,
        firstName: string,
        lastName: string,
        displayName: string,
        emailAddress: string,
        equityHolderCode: string,
        equityHolderCompanyInfo: IEquityHolderCompanyInfo
    }

    interface IEquityHolderCompanyInfo {
        relationship: string,
        status: string,
        hireDate: string | Date,
        terminationDate: string | Date,
    }
}