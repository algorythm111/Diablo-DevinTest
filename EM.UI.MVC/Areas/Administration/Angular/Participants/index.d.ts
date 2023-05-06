interface EquityHolderBeneficiary {
    lookup: settings.utilities.lookups.services.ILookupValueDto;
    contact: settings.company.contacts.ICompanyContact;
}

interface SaveEquityHolderResult extends ISaveResult {
    createdEquityHolderId: number;
    beneficiaries: Array<{ item1: number, item2: number }>;
}