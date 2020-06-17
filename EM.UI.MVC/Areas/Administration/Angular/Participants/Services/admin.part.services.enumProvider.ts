namespace admin.part.services {
    (function () {
        let enumProvider: IEnumProvider = {
            equityHolderRelationship: {
                [EquityHolderRelationship.Employee]: {
                    description: "Employee",
                    enum: EquityHolderRelationship.Employee
                },
                [EquityHolderRelationship.NonEmployee]: {
                    description: "Non-Employee",
                    enum: EquityHolderRelationship.NonEmployee
                },
                [EquityHolderRelationship.Shareholder]: {
                    description: "Shareholder",
                    enum: EquityHolderRelationship.Shareholder
                },
                [EquityHolderRelationship.Unknown]: {
                    description: "Unknown",
                    enum: EquityHolderRelationship.Unknown
                }
            },
            equityHolderStatus: {
                [EquityHolderStatus.Active]: {
                    description: "Active",
                    enum: EquityHolderStatus.Active
                },
                [EquityHolderStatus.LeaveOfAbsence]: {
                    description: "Leave Of Absence",
                    enum: EquityHolderStatus.LeaveOfAbsence
                },
                [EquityHolderStatus.Terminated]: {
                    description: "Terminated",
                    enum: EquityHolderStatus.Terminated
                },
                [EquityHolderStatus.Transferred]: {
                    description: "Transferred",
                    enum: EquityHolderStatus.Transferred
                }
            }
        }

        angular.module("admin.part.services")
            .value("admin.part.services.enumProvider", enumProvider);
    })();
}