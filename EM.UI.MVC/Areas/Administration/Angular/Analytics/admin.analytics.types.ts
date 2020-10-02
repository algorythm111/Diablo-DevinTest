declare namespace admin.analytics {

    export interface IManagementCarveOut {
        id: number,
        carveOutName: string,
        carveOutBasis: CarveOutBasis,
        totalAllocated: number,
        createdBy: string,
        createDate: Date,
    }

    export interface IManagementCarveOutSecurity extends IManagementCarveOut {
        issueDate: Date,
        payoutBasis: PayoutBasis,
        amount: number
        equityDetails: Array<IEquityDetail>
    }

    export interface IEquityDetail {
        startEquity: number,
        endEquity: number,
        range: number,
        endLimitRequired: boolean
    }

    enum CarveOutBasis {
        FixedAmount,
        FixedRate,
        VariableAmount,
        VariableRates
    }

    enum PayoutBasis {
        EnterpriseValue,
        DistributableEquity
    }

}