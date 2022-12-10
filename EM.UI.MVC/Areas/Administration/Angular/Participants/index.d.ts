interface EquityHolderBeneficiary {
    firstName: string;
    middleInitial: string;
    lastName: string;
    DateOfBirth: Date;
    lookupId: number;
    companyContactId: number;
    lookupValue: string;
    authType: admin.documentManagement.recipients.AuthenticationType;
}