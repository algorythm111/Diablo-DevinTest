namespace admin.participants {
    export class MaskingParticipantListColumns {
        public static readonly $inject = ["$localStorage"];
        columnDefs: uiGrid.IColumnDef[];
        constructor(private readonly localStorage: LocalStorageService) {
        }
        //Filter Masked Participant List
        private filterFromParticipantList(field: string) {
            this.columnDefs = this.columnDefs.filter(item => item.field !== field);

        }
        // Masking Restrictions
        private maskingRestrictions() {
            return this.localStorage.userProfileLocal.maskingRestrictions;
        }

        private filterMaskingField(restrictionField: string, uiField: string) {
            let maskingRestrictionFromStorage = this.maskingRestrictions();
            //Perform Remove Masking Fields
            if (maskingRestrictionFromStorage.includes('f_OWNER NAME') || maskingRestrictionFromStorage.includes('f_FIRST NAME') || maskingRestrictionFromStorage.includes('f_MIDDLE NAME') || maskingRestrictionFromStorage.includes('f_LAST NAME')) {
                this.filterFromParticipantList('displayName');
            }
            if (maskingRestrictionFromStorage.includes(restrictionField))
                this.filterFromParticipantList(uiField);
        }

        //Apply Masking
        public applyMaskingOnParticipantList(columnDefs) {
            this.columnDefs = columnDefs;
            this.filterMaskingField('f_PARTICIPANT ID', 'equityHolderCode');//for PARTICIPANT ID
            this.filterMaskingField('f_BIRTH DATE', 'dateOfBirth');//for BIRTH DATE
            this.filterMaskingField('f_RETIREMENT ELIGIBILITY DATE', 'retirementEligibilityDate'); // for RETIREMENT ELIGIBILITY DATE
            this.filterMaskingField('f_RELATIONSHIP', 'equityHolderCompanyInfo.relationship'); // for RELATIONSHIP
            this.filterMaskingField('f_STATUS', 'equityHolderCompanyInfo.status'); //for STATUS
            this.filterMaskingField('g_Employment', 'equityHolderCompanyInfo.department');// For DEPARTMENT
            this.filterMaskingField('g_Employment', 'equityHolderCompanyInfo.isSection16Insider');//for SECTION 16 INSIDER'
            this.filterMaskingField('g_Contact', 'emailAddress');//for EMAIL
            this.filterMaskingField('f_FIRST NAME', 'firstName'); //for FIRST NAME
            this.filterMaskingField('f_MIDDLE NAME', 'middleName');// for MIDDLE NAME
            this.filterMaskingField('f_LAST NAME', 'lastName');// for LAST NAME
            this.filterMaskingField('f_OWNER NAME', 'ownerName');// for OWNER NAME
            this.filterMaskingField('f_NICKNAME', 'nickName');// for NICKNAME
            this.filterMaskingField('f_REFERENCE FIELD', 'referenceField');//for REFERENCE FIELD
            this.filterMaskingField('f_TRANSFER AGENT ACCOUNT #', 'transferAgentAccountNumber');//for TRANSFER AGENT ACCOUNT
            this.filterMaskingField('f_COMMENTS', 'comments');//for COMMENTS
            this.filterMaskingField('f_SECURITY OWNER GROUP', 'equityHolderInfo.securityHolderGroup');//for SECURITY OWNER GROUP
            this.filterMaskingField('f_SECURITY OWNER CATEGORY', 'equityHolderInfo.securityHolderCategory');//for SECURITY OWNER CATEGORY
            this.filterMaskingField('f_ANNUAL SALARY', 'equityHolderInfo.annualSalary');//for ANNUAL SALARY
            this.filterMaskingField('f_COMPENSATION SOURCE', 'equityHolderInfo.compensationSource');//for COMPENSATION SOURCE
            this.filterMaskingField('f_CITIZENSHIP', 'equityHolderInfo.citizenship');//for CITIZENSHIP
            this.filterMaskingField('f_EXERCISE TAX TREATMENT', 'equityHolderInfo.exerciseTaxTreatment');//for EXERCISE TAX TREATMENT
            this.filterMaskingField('f_EXPATRIATE TAX STATUS', 'equityHolderInfo.expatriateTaxStatus');//for EXERCISE TAX STATUS
            this.filterMaskingField('f_HOME COUNTRY', 'equityHolderInfo.homeCountry');//for HOME COUNTRY
            this.filterMaskingField('f_HOST COUNTRY', 'equityHolderInfo.hostCountry');//for HOST COUNTRY
            this.filterMaskingField('g_Employment', 'equityHolderCompanyInfo.title');//for TITLE
            this.filterMaskingField('g_Employment', 'equityHolderCompanyInfo.branch');//for BRANCH
            this.filterMaskingField('g_Employment', 'equityHolderCompanyInfo.section');//for SECTION
            this.filterMaskingField('g_Employment', 'equityHolderCompanyInfo.subsidiary');//for SUBSIDIARY
            this.filterMaskingField('g_Employment', 'equityHolderCompanyInfo.taxEntityID');//for TAX ENITY CODE
            this.filterMaskingField('g_Employment', 'equityHolderCompanyInfo.experienceGroup');//for EXPERIENCE GROUP
            this.filterMaskingField('g_Employment', 'equityHolderCompanyInfo.isBlackoutInsider');//for BLACKOUT INSIDER
            this.filterMaskingField('g_Employment', 'equityHolderCompanyInfo.isOfficer');//for OFFICER
            this.filterMaskingField('g_Employment', 'equityHolderCompanyInfo.isNamedExecutive');//for NAMED EXECUTIVE
            this.filterMaskingField('g_Employment', 'equityHolderCompanyInfo.isOver10PercentOwner');//for OVER 10% OWNER'
            this.filterMaskingField('g_Employment', 'equityHolderCompanyInfo.isDirector');//for DIRECTOR
            this.filterMaskingField('g_Employment', 'equityHolderCompanyInfo.suspendAwardVestUponTerm');//for SUSPEND VESTING ON TERM
            this.filterMaskingField('g_Employment', 'equityHolderCompanyInfo.ownershipPercent')//for ownership Percent
            this.filterMaskingField('f_10b5-1', 'equityHolderInfo.is10b51');//for 10b5-1
            return this.columnDefs;
        }
    }

    angular.module('admin.participants').service('maskingParticipantListColumnsSvc', MaskingParticipantListColumns);
}