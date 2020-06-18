namespace admin.part.services {
    export interface IEnumProvider {
        equityHolderRelationship: { [key: string]: IEnumDetail<EquityHolderRelationship> }
        equityHolderStatus: { [key: string]: IEnumDetail<EquityHolderStatus> }
    }

    export const enum EquityHolderRelationship {
        Employee = "Employee",
        NonEmployee = "NonEmployee",
        Shareholder = "Shareholder",
        Unknown = "Unknown"
    }

    export const enum EquityHolderStatus {
        Active = "Active",
        LeaveOfAbsence = "LeaveOfAbsence",
        Terminated = "Terminated",
        Transferred = "Transferred"
    }
}