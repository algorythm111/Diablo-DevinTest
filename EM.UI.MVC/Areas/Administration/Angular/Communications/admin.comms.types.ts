declare namespace admin.comms {

    /** EM.BusinessLogic.Merge.MergeTagInfo */
    export interface MergeTagInfo {
        name: string;
        indexed: boolean;
        tagGroup: string;
        tagGroupDescription: string;
        keys: string[];
    }

    /** EM.BusinessLogic.Communications.NotificationTemplate */
    export interface NotificationTemplate {
        id: number;
        body: string;
        description: boolean;
        groups: NotificationGroup[];
        isEnabled: boolean;
        name: string;
        subject: string;
    }

    /** EM.BusinessLogic.Notifications.Enums.NotificationGroupCode */
    const enum NotificationGroup {
        OnBoarding = "OnBoarding",
        OnBoardingFeature = "OnBoardingFeature",
        DocumentManagementFeature = "Document Management",
        PreClearanceFeature = "Preclearance",
    }
}
