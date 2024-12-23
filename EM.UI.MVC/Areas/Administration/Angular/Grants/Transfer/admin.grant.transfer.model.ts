namespace admin.grants {
    export interface ITransferPopupMessage {
        transactionId: string;
        status: 'success' | 'error'; // Restrict to specific string values
        transferrer: string;
        grantNumber: string;
        transferTo: string[]; // Array of strings
    }

}