namespace admin.documentManagement.documentEnvelopes {
    export const enum EnvelopeStatus {
        Invalid = "Invalid",
        Pending = "Pending",
        Processing = "Processing",
        Released = "Released",
        WaitingForOthers = "WaitingForOthers",
        Completed = "Completed",
        Declined = "Declined",
        Error = "Error",
        Voided = "Voided"
    }

    export interface IEnumProvider {
        envelopeStatus: {
            [key: string]: IEnumDetail<EnvelopeStatus>
        }
    }
}