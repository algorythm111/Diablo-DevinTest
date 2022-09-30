declare namespace admin.comms {

    /* EM.DTO.Communications.NotificationStatusDTO */
    export interface NotificationStatus {
        queueid: number;
        equityholderid: number;
        equityholdercode: string;
        firstName: string;
        lastName: string;
        emailaddress: string;
        isManualEmail: string;
        templateName: string;
        notificationType: string;
        status: string;
        sendAfter: Date | null;
        queueTimeStamp: Date | null;
        lastModifiedDate: Date | null;
    }

    /** EM.BusinessLogic.Merge.MergeTagInfo */
    export interface MergeTagInfo {
        group: string;
        keys: string[];
    }

    /** EM.BusinessLogic.Communications.NotificationTemplate */
    export interface NotificationTemplate {
        id: number;
        isDisableable: boolean;
        isEditable: boolean;
        isEnabled: boolean;
        isSystem: boolean;
        body: string;
        description: boolean;
        name: string;
        subject: string;
        templateCode: string;
        typeCode: string;
        groups: NotificationGroup[];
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
        CompanyContact = "Company Contact",
        EquityHolder = "Participant",
        Miscellaneous = "Miscellaneous",
        OptionExercise = "Stock Option Exercise",
        Partner = "Partner",
        SeedCapital = "Seed Capital",
        SecurityTransaction = "Security Transaction",
    }
}
