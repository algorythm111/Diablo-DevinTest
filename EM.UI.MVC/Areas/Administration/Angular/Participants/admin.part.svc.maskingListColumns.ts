namespace admin.participants {
    export class MaskingParticipantListColumns {
        public static readonly $inject = ["$localStorage"];
        columnDefs: uiGrid.IColumnDef[];
        constructor(private readonly localStorage: LocalStorageService) {
        }
        //Filter Participant List
        private filterParticipantList(field: string) {
            this.columnDefs = this.columnDefs.filter(item => item.field !== field);

        }
        // Masking Restrictions
        private maskingRestrictions() {
            return this.localStorage.userProfileLocal.maskingRestrictions;
        }

        //Filter masking columns
        private filterMaskingColumn(restrictionField: string, uiField: string) {
            let maskingRestrictionFromStorage = this.maskingRestrictions();
            if (maskingRestrictionFromStorage.includes('f_OWNER NAME') || maskingRestrictionFromStorage.includes('f_FIRST NAME') || maskingRestrictionFromStorage.includes('f_MIDDLE NAME') || maskingRestrictionFromStorage.includes('f_LAST NAME')) {
                this.filterParticipantList('displayName');
            }
            if (maskingRestrictionFromStorage.includes(restrictionField))
                this.filterParticipantList(uiField);
        }

        //Apply Masking
        public applyMaskingOnParticipantList(columnDefs) {
            this.columnDefs = columnDefs;
            this.filterMaskingColumn('f_PARTICIPANT ID', 'equityHolderCode');//for PARTICIPANT ID
            this.filterMaskingColumn('f_BIRTH DATE', 'dateOfBirth');//for BIRTH DATE
            this.filterMaskingColumn('f_RETIREMENT ELIGIBILITY DATE', 'retirementEligibilityDate'); // for RETIREMENT ELIGIBILITY DATE
            this.filterMaskingColumn('f_RELATIONSHIP', 'equityHolderCompanyInfo.relationship'); // for RELATIONSHIP
            this.filterMaskingColumn('f_STATUS', 'equityHolderCompanyInfo.status'); //for STATUS
            this.filterMaskingColumn('g_Employment', 'equityHolderCompanyInfo.department');// For DEPARTMENT
            this.filterMaskingColumn('g_Employment', 'equityHolderCompanyInfo.isSection16Insider');//for SECTION 16 INSIDER'
            this.filterMaskingColumn('g_Contact', 'emailAddress');//for EMAIL
            this.filterMaskingColumn('f_FIRST NAME', 'firstName'); //for FIRST NAME
            this.filterMaskingColumn('f_MIDDLE NAME', 'middleName');// for MIDDLE NAME
            this.filterMaskingColumn('f_LAST NAME', 'lastName');// for LAST NAME
            this.filterMaskingColumn('f_OWNER NAME', 'ownerName');// for OWNER NAME
            this.filterMaskingColumn('f_NICKNAME', 'nickName');// for NICKNAME
            this.filterMaskingColumn('f_REFERENCE FIELD', 'referenceField');//for REFERENCE FIELD
            this.filterMaskingColumn('f_TRANSFER AGENT ACCOUNT #', 'transferAgentAccountNumber');//for TRANSFER AGENT ACCOUNT
            this.filterMaskingColumn('f_COMMENTS', 'comments');//for COMMENTS
            this.filterMaskingColumn('f_SECURITY OWNER GROUP', 'equityHolderInfo.securityHolderGroup');//for SECURITY OWNER GROUP
            this.filterMaskingColumn('f_SECURITY OWNER CATEGORY', 'equityHolderInfo.securityHolderCategory');//for SECURITY OWNER CATEGORY
            this.filterMaskingColumn('f_ANNUAL SALARY', 'equityHolderInfo.annualSalary');//for ANNUAL SALARY
            this.filterMaskingColumn('f_COMPENSATION SOURCE', 'equityHolderInfo.compensationSource');//for COMPENSATION SOURCE
            this.filterMaskingColumn('f_CITIZENSHIP', 'equityHolderInfo.citizenship');//for CITIZENSHIP
            this.filterMaskingColumn('f_EXERCISE TAX TREATMENT', 'equityHolderInfo.exerciseTaxTreatment');//for EXERCISE TAX TREATMENT
            this.filterMaskingColumn('f_EXPATRIATE TAX STATUS', 'equityHolderInfo.expatriateTaxStatus');//for EXERCISE TAX STATUS
            this.filterMaskingColumn('f_HOME COUNTRY', 'equityHolderInfo.homeCountry');//for HOME COUNTRY
            this.filterMaskingColumn('f_HOST COUNTRY', 'equityHolderInfo.hostCountry');//for HOST COUNTRY
            this.filterMaskingColumn('g_Employment', 'equityHolderCompanyInfo.title');//for TITLE
            this.filterMaskingColumn('g_Employment', 'equityHolderCompanyInfo.branch');//for BRANCH
            this.filterMaskingColumn('g_Employment', 'equityHolderCompanyInfo.section');//for SECTION
            this.filterMaskingColumn('g_Employment', 'equityHolderCompanyInfo.subsidiary');//for SUBSIDIARY
            this.filterMaskingColumn('g_Employment', 'equityHolderCompanyInfo.taxEntityID');//for TAX ENITY CODE
            this.filterMaskingColumn('g_Employment', 'equityHolderCompanyInfo.experienceGroup');//for EXPERIENCE GROUP
            this.filterMaskingColumn('g_Employment', 'equityHolderCompanyInfo.isBlackoutInsider');//for BLACKOUT INSIDER
            this.filterMaskingColumn('g_Employment', 'equityHolderCompanyInfo.isOfficer');//for OFFICER
            this.filterMaskingColumn('g_Employment', 'equityHolderCompanyInfo.isNamedExecutive');//for NAMED EXECUTIVE
            this.filterMaskingColumn('g_Employment', 'equityHolderCompanyInfo.isOver10PercentOwner');//for OVER 10% OWNER'
            this.filterMaskingColumn('g_Employment', 'equityHolderCompanyInfo.isDirector');//for DIRECTOR
            this.filterMaskingColumn('g_Employment', 'equityHolderCompanyInfo.suspendAwardVestUponTerm');//for SUSPEND VESTING ON TERM
            this.filterMaskingColumn('g_Employment', 'equityHolderCompanyInfo.ownershipPercent')//for ownership Percent
            this.filterMaskingColumn('f_10b5-1', 'equityHolderInfo.is10b51');//for 10b5-1
            return this.columnDefs;
        }
    }

    angular.module('admin.participants').service('maskingParticipantListColumnsSvc', MaskingParticipantListColumns);
}