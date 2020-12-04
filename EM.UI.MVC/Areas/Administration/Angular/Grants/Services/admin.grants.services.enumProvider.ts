namespace admin.grants.services {
    angular.module("admin.grants.services").value("admin.grants.services.enumDetailLookup", <IEnumDetailProvider>{
        grantActionSetup: {
            [GrantActionSetup.AcceptanceRequested]: {
                description: "Acceptance Requested",
                enum: GrantActionSetup.AcceptanceRequested
            },
            [GrantActionSetup.AcceptanceRequired]: {
                description: "Acceptance Required",
                enum: GrantActionSetup.AcceptanceRequired
            },
            [GrantActionSetup.Acknowledgement]: {
                description: "Acknowledgement",
                enum: GrantActionSetup.Acknowledgement
            },
            [GrantActionSetup.None]: {
                description: "None",
                enum: GrantActionSetup.None
            },
        }
    });
}