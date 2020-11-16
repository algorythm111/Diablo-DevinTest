namespace admin.grants.services {
    export interface IEnumDetailProvider {
        grantActionSetup: { [key: string]: IEnumDetail<admin.grants.GrantActionSetup> }
    }
}