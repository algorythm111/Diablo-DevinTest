namespace admin.grants.services {
    export interface IEnumDetailProvider {
        grantActionSetup: { [key: string]: IEnumDetail<admin.grants.GrantActionSetup> };
        awardType: { [key: string]: IEnumDetail<AwardType> };
        cancellationExpenseTreatment: { [key: number]: IEnumDetail<CancellationExpenseTreatment> };
    }
}