namespace admin.Transactions {

    export interface IUibAccordionGroupOpenStatusObject {
        open: boolean;
    }

    export interface ISecurityIssue {
        id: number;
        registeredOwner: IRegisteredOwner;
        security: ISecurity;
        certificateNumber: string;
        issueType: string;
        issueDate: Date;
        sharePrice: number;
        sharesIssued: number;
        issueStatus: string;
        certificateLocation: string;
    }

    export interface IRegisteredOwner {
        displayName: string;
        equityHolderCode: string;
    }

    export interface ISecurity {
        displaySecurityName: string;
    }

}