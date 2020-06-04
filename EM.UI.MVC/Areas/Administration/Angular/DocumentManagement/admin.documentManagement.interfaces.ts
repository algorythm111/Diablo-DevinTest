declare namespace admin.documentManagement {

    interface IDocument {
        fileName: string,
        name: string,
        categoryId: number,
        fileData: any,
        useMergeTags: boolean,
        ordinal: number
    }

    interface IAddSignerResult {
        source: recipients.SignerSource,
        participantSigners: IEquityHolder[],
        contactSigners: settings.company.contacts.ICompanyContactVM[],
        distributionGroup: settings.company.dtos.ILookupValueDto,
        newContact: settings.company.contacts.IContact;
    }

    interface IEquityHolder {
        id: number,
        firstName: string,
        lastName: string,
        displayName: string,
        emailAddress: string,
        equityHolderCompanyInfo: IEquityHolderCompanyInfo
    }

    interface IEquityHolderCompanyInfo {
        relationship: string,
        status: string,
        hireDate: string | Date,
        terminationDate: string | Date,
    }
}