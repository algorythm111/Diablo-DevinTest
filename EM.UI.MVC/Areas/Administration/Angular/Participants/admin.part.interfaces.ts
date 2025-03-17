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
        terminationOverrides?: ITerminationOverrideItem[],
    }

    interface IEquityHolderCompanyInfo {
        relationship: string,
        status: string,
        statusAsOf?: string | Date,
        hireDate: string | Date,
        terminationDate: string | Date,
        terminationTypeId?: number,
    }

    interface ITerminationOverrideItem {
        id: number,
        awardType: string,
        sharesToCancel: number,
        terminationAction: "Forfeit" | "Accelerate" | "Continue Vest",
        optionExpirationDate: Date | string,
    }
}