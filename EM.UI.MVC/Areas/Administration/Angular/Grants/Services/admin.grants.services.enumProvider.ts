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
        },
        awardType: {
            [AwardType.ALL]: {
                description: "ALL",
                enum: AwardType.ALL
            },
            [AwardType.CPSU]: {
                description: "CPSU",
                enum: AwardType.CPSU
            },
            [AwardType.CPSUB]: {
                description: "CPSUB",
                enum: AwardType.CPSUB
            },
            [AwardType.CPSUM]: {
                description: "CPSUM",
                enum: AwardType.CPSUM
            },
            [AwardType.CRSU]: {
                description: "CRSU",
                enum: AwardType.CRSU
            },
            [AwardType.CSAR]: {
                description: "CSAR",
                enum: AwardType.CSAR
            },
            [AwardType.DSU]: {
                description: "DSU",
                enum: AwardType.DSU
            },
            [AwardType.ISO]: {
                description: "ISO",
                enum: AwardType.ISO
            },
            [AwardType.ISONQSO]: {
                description: "ISONQSO",
                enum: AwardType.ISONQSO
            },
            [AwardType.NQSO]: {
                description: "NQSO",
                enum: AwardType.NQSO
            },
            [AwardType.OPTIONSARONLY]: {
                description: "OPTIONSARONLY",
                enum: AwardType.OPTIONSARONLY
            },
            [AwardType.PIU]: {
                description: "PIU",
                enum: AwardType.PIU
            },
            [AwardType.PNQ]: {
                description: "PNQ",
                enum: AwardType.PNQ
            },
            [AwardType.PSA]: {
                description: "PSA",
                enum: AwardType.PSA
            },
            [AwardType.PSS]: {
                description: "PSS",
                enum: AwardType.PSS
            },
            [AwardType.PSSB]: {
                description: "PSSB",
                enum: AwardType.PSSB
            },
            [AwardType.PSSM]: {
                description: "PSSM",
                enum: AwardType.PSSM
            },
            [AwardType.PSU]: {
                description: "PSU",
                enum: AwardType.PSU
            },
            [AwardType.PSUB]: {
                description: "PSUB",
                enum: AwardType.PSUB
            },
            [AwardType.PSUM]: {
                description: "PSUM",
                enum: AwardType.PSUM
            },
            [AwardType.RS]: {
                description: "RS",
                enum: AwardType.RS
            },
            [AwardType.RSA]: {
                description: "RSA",
                enum: AwardType.RSA
            },
            [AwardType.RSP]: {
                description: "RSP",
                enum: AwardType.RSP
            },
            [AwardType.RSU]: {
                description: "RSU",
                enum: AwardType.RSU
            },
            [AwardType.SAR]: {
                description: "SAR",
                enum: AwardType.SAR
            },
            [AwardType.SEC]: {
                description: "SEC",
                enum: AwardType.SEC
            },
            [AwardType.SSAR]: {
                description: "SSAR",
                enum: AwardType.SSAR
            },
            [AwardType.UKA]: {
                description: "UKA",
                enum: AwardType.UKA
            },
            [AwardType.UKU]: {
                description: "UKU",
                enum: AwardType.UKU
            },
        },
        cancellationExpenseTreatment: {
            [CancellationExpenseTreatment.Accelerate]: {
                description: "Accelerate",
                enum: CancellationExpenseTreatment.Accelerate
            },
            [CancellationExpenseTreatment.Reverse]: {
                description: "Reverse",
                enum: CancellationExpenseTreatment.Reverse
            },
            [CancellationExpenseTreatment.ContinuetoExpense]: {
                description: "ContinueToExpense",
                enum: CancellationExpenseTreatment.ContinuetoExpense
            }
        }
    });
}