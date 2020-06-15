declare namespace admin.documentManagement {

    interface IDocument {
        fileName: string,
        name: string,
        categoryId: number,
        fileData: any,
        useMergeTags: boolean,
        documentIndex: number
    }

    interface IAddSignerResult {
        source: recipients.SignerSource,
        participantSigners: admin.participants.IEquityHolder[],
        contactSigners: settings.company.contacts.ICompanyContactVM[],
        distributionGroup: settings.utilities.lookups.services.ILookupValueDto,
        newContact: settings.company.contacts.IContact;
    }
}