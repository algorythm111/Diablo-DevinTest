declare namespace admin.comms {

    /** EM.BusinessLogic.Merge.MergeTagInfo */
    export interface MergeTagInfo {
        group: string;
        indexed: boolean;
        keys: string[];
        name: string;
    }

    /** EM.BusinessLogic.Communications.NotificationTemplate */
    export interface NotificationTemplate {
        body: string;
        templateCode: string;
        description: boolean;
        groups: NotificationGroup[];
        id: number;
        isEnabled: boolean;
        isSystem: boolean;
        name: string;
        subject: string;
    }

    /** EM.BusinessLogic.Notifications.Enums.NotificationGroupCode */
    const enum NotificationGroup {
        Ungrouped = "Ungrouped",
        Transactions = "Transactions",
        Expirations = "Expirations",
        OnBoarding = "OnBoarding",
        OnBoardingFeature = "OnBoardingFeature",
        DocumentManagementFeature = "Document Management",
        PreClearanceFeature = "Preclearance",
    }

    /** EM.BusinessLogic.Merge.TagGroup */
    const enum TagGroup {
        Award = "Grant",
        DocumentManagement = "Document Management",
        Company = "Company",
        EquityHolder = "Participant",
        Miscellaneous = "Miscellaneous",
        OptionExercise = "Stock Option Exercise",
        Partner = "Partner",
        SeedCapital = "Seed Capital",
        SecurityTransaction = "Security Transaction",
    }
}
