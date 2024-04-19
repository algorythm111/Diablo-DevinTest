(function() {
    angular.module('admin.participants').service('pptChangeTrackerSvc', svcFn);

    svcFn.$inject = [];
    function svcFn() {
        const me = this;

        me.compensationSourceChanged = false;
        me.statusChanged = false;
        me.citizenshipChanged = false;
        me.relationshipChanged = false;
        me.exerciseTaxTreatmentChanged = false;
        me.terminationTypeChanged = false;
        me.homeCountryChanged = false;
        me.hostCountryChanged = false;
        me.expatriateTaxStatusChanged = false;
        me.annualSalaryChanged = false;
        me.isBlackoutInsiderChanged = false;
        me.isOfficerChanged = false;
        me.isSection16InsiderChanged = false;
        me.isNamedExecutiveChanged = false;
        me.isOver10PercentOwnerChanged = false;
        me.isDirectorChanged = false;
        me.titleChanged = false;
        me.departmentChanged = false;
        me.branchChanged = false;
        me.sectionChanged = false;
        me.subsidiaryChanged = false;
        me.taxEntityCodeChanged = false;
        me.experienceGroupChanged = false;
        me.residentialAddressChanged = false;
        me.businessAddressChanged = false;
        me.accountTypeCodeChanged = false;
        me.accountAssociationCodeChanged = false;
        me.is10b51Changed = false;

        me.compensationSourceDateChanged = false;
        me.citizenshipDateChanged = false;
        me.homeCountryDateChanged = false;
        me.hostCountryDateChanged = false;
        me.relationshipDateChanged = false;
        me.expatriateTaxStatusDateChanged = false;
        me.annualSalaryDateChanged = false;
        me.registerDate = function (fieldName) {
            if (fieldName === 'compensationSource') {
                me.compensationSourceDateChanged = true;
            }
            if (fieldName === 'citizenship') {
                me.citizenshipDateChanged = true;
            }
            if (fieldName === 'relationship') {
                me.relationshipDateChanged = true;
            }
            if (fieldName === 'homeCountry') {
                me.homeCountryDateChanged = true;
            }
            if (fieldName === 'hostCountry') {
                me.hostCountryDateChanged = true;
            }
            if (fieldName === 'expatriateTaxStatus') {
                me.expatriateTaxStatusDateChanged = true;
            }
            if (fieldName === 'annualSalary') {
                me.annualSalaryDateChanged = true;
            }
        }

        me.register = function(fieldName,fieldValue) {
            if (fieldName === 'compensationSource') {
                me.compensationSourceChanged = true;
            }
            if (fieldName === 'status') {
                me.statusChanged = true;
            }
            if (fieldName === 'citizenship') {
                me.citizenshipChanged = true;
            }
            if (fieldName === 'relationship') {
                me.relationshipChanged = true;
            }
            if (fieldName === 'exerciseTaxTreatment') {
                me.exerciseTaxTreatmentChanged = true;
            }
            if (fieldName === 'terminationType') {
                me.terminationTypeChanged = true;
            }
            if (fieldName === 'homeCountry') {
                me.homeCountryChanged = true;
            }
            if (fieldName === 'hostCountry') {
                me.hostCountryChanged = true;
            }
            if (fieldName === 'expatriateTaxStatus') {
                me.expatriateTaxStatusChanged = true;
            }
            if (fieldName === 'annualSalary') {
                me.annualSalaryChanged = true;
            }
            if (fieldName === 'isBlackoutInsider') {
                me.isBlackoutInsiderChanged = true;
            }
            if (fieldName === 'isOfficer') {
                me.isOfficerChanged = true;
            }
            if (fieldName === 'isSection16Insider') {
                me.isSection16InsiderChanged = true;
            }
            if (fieldName === 'isNamedExecutive') {
                me.isNamedExecutiveChanged = true;
            }
            if (fieldName === 'isOver10PercentOwner') {
                me.isOver10PercentOwnerChanged = true;
            }
            if (fieldName === 'isDirector') {
                me.isDirectorChanged = true;
            }
            if (fieldName === 'title') {
                me.titleChanged = true;
            }
            if (fieldName === 'department') {
                me.departmentChanged = true;
            }
            if (fieldName === 'branch') {
                me.branchChanged = true;
            }
            if (fieldName === 'section') {
                me.sectionChanged = true;
            }
            if (fieldName === 'subsidiary') {
                me.subsidiaryChanged = true;
            }
            if (fieldName === 'taxEntityCode') {
                me.taxEntityCodeChanged = true;
            }
            if (fieldName === 'experienceGroup') {
                me.experienceGroupChanged = true;
            }
            if (fieldName === 'residentialAddress') {
                me.residentialAddressChanged = true;
            }
            if (fieldName === 'businessAddress') {
                me.businessAddressChanged = true;
            }
            if (fieldName === 'accountTypeCode') {
                me.accountTypeCodeChanged = true;
            }
            if (fieldName === 'accountAssociationCode') {
                me.accountAssociationCodeChanged = true;
            }
            if (fieldName === 'is10b51') {
                me.is10b51Changed = true;
            }
        }

        me.deRegister = function (fieldName, fieldValue) {
            if (fieldName === 'compensationSource') {
                me.compensationSourceChanged = false;
            }
            if (fieldName === 'status') {
                me.statusChanged = false;
            }
            if (fieldName === 'citizenship') {
                me.citizenshipChanged = false;
            }
            if (fieldName === 'relationship') {
                me.relationshipChanged = false;
            }
            if (fieldName === 'exerciseTaxTreatment') {
                me.exerciseTaxTreatmentChanged = false;
            }
            if (fieldName === 'terminationType') {
                me.terminationTypeChanged = false;
            }
            if (fieldName === 'homeCountry') {
                me.homeCountryChanged = false;
            }
            if (fieldName === 'hostCountry') {
                me.hostCountryChanged = false;
            }
            if (fieldName === 'expatriateTaxStatus') {
                me.expatriateTaxStatusChanged = false;
            }
            if (fieldName === 'annualSalary') {
                me.annualSalaryChanged = false;
            }
            if (fieldName === 'isBlackoutInsider') {
                me.isBlackoutInsiderChanged = false;
            }
            if (fieldName === 'isOfficer') {
                me.isOfficerChanged = false;
            }
            if (fieldName === 'isSection16Insider') {
                me.isSection16InsiderChanged = false;
            }
            if (fieldName === 'isNamedExecutive') {
                me.isNamedExecutiveChanged = false;
            }
            if (fieldName === 'isOver10PercentOwner') {
                me.isOver10PercentOwnerChanged = false;
            }
            if (fieldName === 'isDirector') {
                me.isDirectorChanged = false;
            }
            if (fieldName === 'title') {
                me.titleChanged = false;
            }
            if (fieldName === 'department') {
                me.departmentChanged = false;
            }
            if (fieldName === 'branch') {
                me.branchChanged = false;
            }
            if (fieldName === 'section') {
                me.sectionChanged = false;
            }
            if (fieldName === 'subsidiary') {
                me.subsidiaryChanged = false;
            }
            if (fieldName === 'taxEntityCode') {
                me.taxEntityCodeChanged = false;
            }
            if (fieldName === 'experienceGroup') {
                me.experienceGroupChanged = false;
            }
            if (fieldName === 'residentialAddress') {
                me.residentialAddressChanged = false;
            }
            if (fieldName === 'businessAddress') {
                me.businessAddressChanged = false;
            }
            if (fieldName === 'accountTypeCode') {
                me.accountTypeCodeChanged = false;
            }
            if (fieldName === 'accountAssociationCode') {
                me.accountAssociationCodeChanged = false;
            }
            if (fieldName === 'is10b51') {
                me.is10b51Changed = false;
            }
        }
    }
})();