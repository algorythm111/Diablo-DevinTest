declare namespace admin.participants {
    interface IEquityHolder {
        id: number,
        firstName: string,
        lastName: string,
        displayName: string,
        emailAddress: string,
        equityHolderCode: string,
        equityHolderCompanyInfo: IEquityHolderCompanyInfo,
        beneficiaries?: EquityHolderBeneficiary[],
        terminationOverride?: any[],
    }

    interface IEquityHolderCompanyInfo {
        relationship: string,
        status: string,
        statusAsOf?: string | Date,
        hireDate: string | Date,
        terminationDate: string | Date,
        terminationTypeId?: number,
    }
}