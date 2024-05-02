class StatusBrokerIntConfigModalController {

    initialized = false;
    public hasOptionalFiles = false;

    enableLookahead: boolean;
    useDates: ('defaultDates' | 'specificDates');
    newFilter = {
        name: '',
        filterType: 'Exclude',
        isEnabled: true,
        filterCategory: 'ParticipantBranch',
        selectedValues: [],
        startDate: null,
        endDate: null,
    };
    optionsParticipantBranch = [];
    optionsParticipantCompensationSource = [];
    optionsParticipantDepartment = [];
    optionsParticipantSection = [];
    optionsParticipantSecurityHolderCategory = [];
    optionsParticipantSubsidiary = [];
    optionsParticipantUserCode1 = [];
    optionsParticipantUserCode2 = [];
    optionsParticipantUserCode3 = [];
    optionsParticipantUserCode4 = [];
    optionsParticipantUserCode5 = [];
    optionsParticipantUserCode6 = [];
    optionsParticipantUserCode7 = [];
    optionsParticipantUserCode8 = [];
    optionsParticipantUserCode9 = [];
    optionsParticipantUserCode10 = [];
    optionsStockOptionPlan = [];

    optionsGrantAwardType = [
        'ISO-Incentive Stock Options',
        'NQSO-Nonqualified Stock Options',
        'CSAR-Cash-Settled Stock Appreciation Rights',
        'SSAR-Stock-Settled Stock Appreciation Rights',
        'RSA-Restricted Award Shares',
        'RSP-Restricted Stock Purchase',
        'RSU-Restricted Stock Units',
        'PSU-Performance Stock Units',
        'PSS-Performance Award Shares',
        'PNQ-Performance Nonqualified Stock Options',
        'CRSU-Cash-Settled Restricted Stock Units',
        'CPSU-Cash-Settled Performance Stock Units'
    ];

    optionsGrantStatus = [
        admin.grants.GrantStatus.Active,
        admin.grants.GrantStatus.Inactive,
        admin.grants.GrantStatus.Repriced
    ];

    optionsGrantField1 = [];

    filterCategoryOptions = [
        { id: 'ParticipantBranch', value: 'Participant - Branch' },
        { id: 'ParticipantCompensationSource', value: 'Participant - Compensation Source' },
        { id: 'ParticipantDepartment', value: 'Participant - Department' },
        { id: 'ParticipantSection', value: 'Participant - Section' },
        { id: 'ParticipantSecurityHolderCategory', value: 'Participant - Security Holder Category' },
        { id: 'ParticipantSubsidiary', value: 'Participant - Subsidiary' },
        { id: 'ParticipantUserCode1', value: 'Participant - User Code 1' },
        { id: 'ParticipantUserCode2', value: 'Participant - User Code 2' },
        { id: 'ParticipantUserCode3', value: 'Participant - User Code 3' },
        { id: 'ParticipantUserCode4', value: 'Participant - User Code 4' },
        { id: 'ParticipantUserCode5', value: 'Participant - User Code 5' },
        { id: 'ParticipantUserCode6', value: 'Participant - User Code 6' },
        { id: 'ParticipantUserCode7', value: 'Participant - User Code 7' },
        { id: 'ParticipantUserCode8', value: 'Participant - User Code 8' },
        { id: 'ParticipantUserCode9', value: 'Participant - User Code 9' },
        { id: 'ParticipantUserCode10', value: 'Participant - User Code 10' },
        { id: 'StockOptionPlan', value: 'Stock Option Plan' },
        { id: 'GrantAwardType', value: 'Grant - Award Type' },
        { id: 'GrantAwardLabel', value: 'Grant - Award Label' },
        { id: 'GrantDateRange', value: 'Grant - Date Range' },
        { id: 'GrantStatus', value: 'Grant - Status' },
        { id: 'GrantField1', value: 'Grant - Field 1' }
    ];

    optionsGrantAwardLabel = [];

    static readonly $inject = [
        "statusGateway",
        "$q",
        "$scope",
        "$uibModalInstance",
        "gatewaySvc",
        "brokerProfile",
        "modalAlertService"
    ];

    constructor(
        private readonly statusGateway,
        private readonly $q: IQService,
        private readonly $scope: ng.IScope,
        private readonly $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
        private readonly gatewaySvc: GatewayService,
        private readonly brokerProfile: ConnectorCompanyBrokerProfile,
        private readonly modalAlertService
    ) {
        modalAlertService.clearAlerts();
        this.enableLookahead = brokerProfile.enableRsReleaseLookbackAheadConfiguration;
        this.hasOptionalFiles = brokerProfile.exportFileDefinitions.some(x => x.isOptional);

        this.useDates = this.brokerProfile.releaseLookbackDays > 0 || this.brokerProfile.releaseLookForwardDays > 0
            ? 'specificDates'
            : 'defaultDates';

        var promises = [
            this.statusGateway.getParticipantLookupOptions(),
            this.statusGateway.getPlans(),
            this.statusGateway.getAwardOptions(),
        ];

        this.$q.all(promises).then((results) => {

            var branches = gatewaySvc.propToArray(results[0].branches);
            branches.forEach((item) => this.optionsParticipantBranch.push(item.value));

            var compensationSources = gatewaySvc.propToArray(results[0].compensationSources);
            compensationSources.forEach((item) => this.optionsParticipantCompensationSource.push(item.value));

            var departments = gatewaySvc.propToArray(results[0].departments);
            departments.forEach((item) => this.optionsParticipantDepartment.push(item.value));

            var sections = gatewaySvc.propToArray(results[0].sections);
            sections.forEach((item) => this.optionsParticipantSection.push(item.value));

            var securityHolderCategories = gatewaySvc.propToArray(results[0].securityHolderCategories);
            securityHolderCategories.forEach((item) => this.optionsParticipantSecurityHolderCategory.push(item.value));

            var subsidiaries = gatewaySvc.propToArray(results[0].subsidiaries);
            subsidiaries.forEach((item) => this.optionsParticipantSubsidiary.push(item.value));

            var userCodes = gatewaySvc.propToArray(results[0].userCodes);

            var userCode1 = userCodes[0].value.split(',');
            for (var i = 0; i < userCode1.length; i++)
                this.optionsParticipantUserCode1.push(userCode1[i]);

            var userCode2 = userCodes[1].value.split(',');
            for (var i = 0; i < userCode2.length; i++)
                this.optionsParticipantUserCode2.push(userCode2[i]);

            var userCode3 = userCodes[2].value.split(',');
            for (var i = 0; i < userCode3.length; i++)
                this.optionsParticipantUserCode3.push(userCode3[i]);

            var userCode4 = userCodes[3].value.split(',');
            for (var i = 0; i < userCode4.length; i++)
                this.optionsParticipantUserCode4.push(userCode4[i]);

            var userCode5 = userCodes[4].value.split(',');
            for (var i = 0; i < userCode5.length; i++)
                this.optionsParticipantUserCode5.push(userCode5[i]);

            var userCode6 = userCodes[5].value.split(',');
            for (var i = 0; i < userCode6.length; i++)
                this.optionsParticipantUserCode6.push(userCode6[i]);

            var userCode7 = userCodes[6].value.split(',');
            for (var i = 0; i < userCode7.length; i++)
                this.optionsParticipantUserCode7.push(userCode7[i]);

            var userCode8 = userCodes[7].value.split(',');
            for (var i = 0; i < userCode8.length; i++)
                this.optionsParticipantUserCode8.push(userCode8[i]);

            var userCode9 = userCodes[8].value.split(',');
            for (var i = 0; i < userCode9.length; i++)
                this.optionsParticipantUserCode9.push(userCode9[i]);

            var userCode10 = userCodes[9].value.split(',');
            for (var i = 0; i < userCode10.length; i++)
                this.optionsParticipantUserCode10.push(userCode10[i]);

            results[1].data.forEach((item) => this.optionsStockOptionPlan.push(item));

            var labels = gatewaySvc.propToArray(results[2].awardLabels);
            labels.forEach((item) => this.optionsGrantAwardLabel.push(item.value));

            var grantFields = gatewaySvc.propToArray(results[2].grantFields);
            this.optionsGrantField1 = grantFields[0].value;

            this.initialized = true;
        }).catch(e => {
            this.modalAlertService.clearAlerts();
            this.modalAlertService.createErrorAlert(e);
        });
    }

    public get showCustomFileNameCompanyIdentifier() {
        return this.brokerProfile.exportFileDefinitions
            .some(x => x.fileName.toUpperCase().indexOf('%FILENAMECOMPANYID%') != -1);
    }

    public getOptionsSet(category) {
        if (category === 'ParticipantBranch') {
            return this.optionsParticipantBranch;
        }
        if (category === 'ParticipantCompensationSource') {
            return this.optionsParticipantCompensationSource;
        }
        if (category === 'ParticipantDepartment') {
            return this.optionsParticipantDepartment;
        }
        if (category === 'ParticipantSection') {
            return this.optionsParticipantSection;
        }
        if (category === 'ParticipantSecurityHolderCategory') {
            return this.optionsParticipantSecurityHolderCategory;
        }
        if (category === 'ParticipantSubsidiary') {
            return this.optionsParticipantSubsidiary;
        }
        if (category === 'ParticipantUserCode1') {
            return this.optionsParticipantUserCode1;
        }
        if (category === 'ParticipantUserCode2') {
            return this.optionsParticipantUserCode2;
        }
        if (category === 'ParticipantUserCode3') {
            return this.optionsParticipantUserCode3;
        }
        if (category === 'ParticipantUserCode4') {
            return this.optionsParticipantUserCode4;
        }
        if (category === 'ParticipantUserCode5') {
            return this.optionsParticipantUserCode5;
        }
        if (category === 'ParticipantUserCode6') {
            return this.optionsParticipantUserCode6;
        }
        if (category === 'ParticipantUserCode7') {
            return this.optionsParticipantUserCode7;
        }
        if (category === 'ParticipantUserCode8') {
            return this.optionsParticipantUserCode8;
        }
        if (category === 'ParticipantUserCode9') {
            return this.optionsParticipantUserCode9;
        }
        if (category === 'ParticipantUserCode10') {
            return this.optionsParticipantUserCode10;
        }
        if (category === 'StockOptionPlan') {
            return this.optionsStockOptionPlan;
        }
        if (category === 'GrantAwardType') {
            return this.optionsGrantAwardType;
        }
        if (category === 'GrantAwardLabel') {
            return this.optionsGrantAwardLabel;
        }

        if (category === 'GrantStatus') {
            return this.optionsGrantStatus;
        }

        if (category === 'GrantField1') {
            return this.optionsGrantField1;
        }
    }

    public deleteFilter(index: number) {
        this.modalAlertService.clearAlerts();
        this.brokerProfile.connectorDataFilters.splice(index, 1);
        this.modalAlertService.addNewAlert({
            type: "success",
            message: "Filter removed from Current list.  Click Save to complete."
        });
    }

    public addFilter() {
        this.modalAlertService.clearAlerts();
        var filt = {
            name: this.newFilter.name,
            filterType: this.newFilter.filterType,
            isEnabled: this.newFilter.isEnabled,
            filterCategory: this.newFilter.filterCategory,
            selectedValues: this.newFilter.selectedValues,
            startDate: this.newFilter.startDate,
            endDate: this.newFilter.endDate,
        };

        this.brokerProfile.connectorDataFilters.unshift(filt);

        this.newFilter.name = '';
        this.newFilter.filterType = 'Exclude';
        this.newFilter.isEnabled = true;
        this.newFilter.filterCategory = "ParticipantBranch";
        this.newFilter.selectedValues = [];

        this.modalAlertService.addNewAlert({
            type: "success",
            message: "New Filter added to Current list.  Click Save to complete."
        });
    }

    public changeFilterType() {
        this.newFilter.selectedValues = [];
    }

    public ok() {
        if (this.useDates === 'defaultDates') {
            this.brokerProfile.releaseLookbackDays = 0;
            this.brokerProfile.releaseLookForwardDays = 0;
        }

        // @ts-ignore
        if (typeof (this.brokerProfile.importScheduleStart.toZonelessString) === typeof (Function))
            // @ts-ignore
            this.brokerProfile.importScheduleStart = this.brokerProfile.importScheduleStart.toZonelessString();
        // @ts-ignore
        if (typeof (this.brokerProfile.exportScheduleStart.toZonelessString) === typeof (Function))
            // @ts-ignore
            this.brokerProfile.exportScheduleStart = this.brokerProfile.exportScheduleStart.toZonelessString();
        this.$uibModalInstance.close({ profile: this.brokerProfile });
    }

    public cancel() {
        this.$uibModalInstance.dismiss();
    }
}

angular.module("admin.status")
    .controller("statusBrokerIntConfigModalController", StatusBrokerIntConfigModalController);
