"use strict";
(function () {
    "use strict";
    /** constant and default values used by the {@link TransactionDetailsProfileController} */
    var constants = {
        collapseAllButtonText: "Collapse All",
        defaultCardVisibility: {
            eventDetail: true,
            issuanceDetail: true,
            onlineAcceptance: true,
            participantDetail: true,
            securityIssuances: true,
            securityOwner: true
        },
        defaultGrantActionStatusList: [
            { id: 4, value: "None" },
            { id: 0, value: "Pending" },
            { id: 1, value: "Acknowledged" },
            { id: 2, value: "Accepted" },
            { id: 3, value: "Declined" }
        ],
        defaultInterestPaymentMethods: [
            { value: "Accrued" },
            { value: "Paid in Cash" }
        ],
        defaultProfileStorage: {
            accessibleMenus: null,
            readOnlyMenusPerRole: null,
            securityLevel: null
        },
        defaultSpecialInstructionsList: [
            { id: 0, value: "None" },
            { id: 1, value: "Bypass" },
            { id: 2, value: "No Reporting" },
            { id: 3, value: "Special Process" }
        ],
        expandAllButtonText: "Expand All"
    };
    function initializeEventDetails(controller) {
        var eventDiscount, issuance = controller.service.issuance, options = controller.service.options;
        if (controller.constants.issuanceStatuses.converted.equalsIgnoreCase(issuance.status)) {
            issuance.calculatedConversionShares = angular.isNumber(issuance.conversion.calculatedConversionShares)
                ? Math.floor(issuance.conversion.calculatedConversionShares)
                : 0;
            issuance.eventDate = issuance.conversion.conversionDate;
            eventDiscount = typeof issuance.conversion.discountPercentage === "number"
                ? issuance.conversion.discountPercentage
                : Number(issuance.conversion.discountPercentage);
            if (isNaN(eventDiscount)) {
                eventDiscount = 0;
            }
            else if (eventDiscount <= 1) {
                eventDiscount *= 100;
            }
            issuance.eventDiscount = eventDiscount;
        }
        options.conversionSecuritiesList.forEach(function (security) {
            if (security.id === issuance.seedCapitalSecurity.conversionSecurityId) {
                issuance.conversionSecurity = security.value;
                return;
            }
        });
    }
    function initializeIssuanceDetails(controller) {
        var issuance = controller.service.issuance;
        if (typeof issuance.activatedDate === "string") {
            issuance.activatedDate = new Date(issuance.activatedDate);
        }
        if (typeof issuance.boardApprovalDate === "string") {
            issuance.boardApprovalDate = new Date(issuance.boardApprovalDate);
        }
        if (typeof issuance.dateIssued === "string") {
            issuance.dateIssued = new Date(issuance.dateIssued);
        }
        if (typeof issuance.deletedDate === "string") {
            issuance.deletedDate = new Date(issuance.deletedDate);
        }
        if (typeof issuance.repaymentDate === "string") {
            issuance.repaymentDate = new Date(issuance.repaymentDate);
        }
        issuance.conversionAmountToDate = Number(issuance.conversionAmountToDate).toFixed(2);
        issuance.estimatedConversionSharesToDate = Math.floor(issuance.estimatedConversionSharesToDate);
        issuance.estimatedConversionSharesToMaturityDate = Math.floor(issuance.estimatedConversionSharesToMaturityDate);
        if (!controller.constants.securityTypes.safe.equalsIgnoreCase(issuance.seedCapitalSecurity.securityType)) {
            initializeNonSafeSeedCapitalSecurityDetails(issuance);
        }
    }
    function initializeNonSafeSeedCapitalSecurityDetails(issuance) {
        issuance.interestAccruedToDate = Number(issuance.interestAccruedToDate).toFixed(2);
        if (typeof issuance.debtMaturityDate === "string") {
            issuance.debtMaturityDate = new Date(issuance.debtMaturityDate);
        }
        if (typeof issuance.interestStartDate === "string") {
            issuance.interestStartDate = new Date(issuance.interestStartDate);
        }
        // if interest varies over time we will disable the field and populate with rate based
        // on today's date and the setup otherwise the field is enabled and we will save the interest rate
        if (issuance.interestRateVariesOverTime) {
            // get date for today and the start date it falls in
            var todaysDate = Date.now();
            issuance.interestRates.forEach(function (interestRate) {
                var from = Date.parse(interestRate.from), to = Date.parse(interestRate.to);
                if (from <= todaysDate && todaysDate <= to) {
                    issuance.interestRate = interestRate.rate;
                }
            });
        }
    }
    function initializeOnlineAcceptanceDetails(controller) {
        var issuance = controller.service.issuance, defaultGrantActionStatusCode = constants.defaultGrantActionStatusList.filter(function (code) {
            return code.value.toLowerCase() === "none";
        })[0];
        issuance.grantActionAcceptByDate = typeof issuance.grantActionAcceptByDate === "string"
            ? new Date(issuance.grantActionAcceptByDate)
            : null;
        issuance.grantActionChangeDateTime = typeof issuance.grantActionChangeDateTime === "undefined" ||
            issuance.grantActionChangeDateTime === null
            ? null
            : moment(new Date(issuance.grantActionChangeDateTime)).format("MM/DD/YYYY h:mm a");
        issuance.grantActionStatusCode = typeof issuance.grantActionStatusCode === "number"
            ? issuance.grantActionStatusCode
            : defaultGrantActionStatusCode.id;
    }
    function initializeSeedCapitalOptions(controller) {
        var options = controller.service.options, convertObjectToArray = controller.service.objectConvertToArray;
        options.conversionSecuritiesList = convertObjectToArray(options.conversionSecurities);
        options.grantActionSetupList = convertObjectToArray(options.grantActionSetup);
        options.grantActionStatusList = constants.defaultGrantActionStatusList;
        options.grantPackageCodesList = convertObjectToArray(options.grantPackageCodes);
        options.interestPaymentMethods = constants.defaultInterestPaymentMethods;
        options.seedCapitalSecuritiesList = options.seedCapitalSecurities;
        options.specialInstructionsList = constants.defaultSpecialInstructionsList;
        options.seedCapitalSecuritiesList.forEach(function (security) {
            if (security.id === controller.service.issuance.seedCapitalId) {
                options.seedCapitalSecurity = security;
                return;
            }
        });
    }
    /**
     * Utility function that initializes the various view/card element fields with data
     * @param {object} controller The {@link TransactionDetailsProfileController} instance to initialize
     */
    function initializeView(controller) {
        controller.uiAlertsService.clearAlerts();
        initializeSeedCapitalOptions(controller);
        initializeIssuanceDetails(controller);
        initializeEventDetails(controller);
        initializeOnlineAcceptanceDetails(controller);
        // initialize participant details card fields
        controller.taxIdValue = typeof controller.service.issuance.equityHolder.taxID === "string"
            ? controller.service.issuance.equityHolder.taxID
            : "";
        controller.concealTaxId();
        if (controller.$stateParams.type && controller.$stateParams.type === "success") {
            controller.uiAlertsService.addNewAlert({
                message: controller.$stateParams.message,
                type: "success"
            });
        }
    }
    /**
     * @typedef TransactionDetailsProfileController
     * @constructor
     */
    function TransactionDetailsProfileController(seedCapitalService, $state, $stateParams, uiAlertsService, validationService, $scope, $localStorage, $q, $window, seedCapitalConstants) {
        this.$stateParams = $stateParams;
        this.$window = $window;
        this.cardVisibility = constants.defaultCardVisibility;
        this.collapseButtonText = constants.collapseAllButtonText;
        this.constants = seedCapitalConstants;
        this.profileStorage = typeof $localStorage.userProfileLocal === "undefined" || $localStorage.userProfileLocal === null
            ? constants.defaultProfileStorage
            : $localStorage.userProfileLocal;
        this.service = seedCapitalService;
        this.taxIdVisible = false;
        this.uiAlertsService = uiAlertsService;
        this.validationService = validationService;
        initializeView(this);
        var controller = this;
        function onManualVaidation() {
            controller.validationService.setFormDirty(controller.service.issuanceDetailsForm);
        }
        $scope.$on("manualValidation", onManualVaidation);
    }
    TransactionDetailsProfileController.prototype.concealTaxId = function () {
        this.taxIdValue = "".padEnd(this.taxIdValue.length, "*");
        this.taxIdVisible = false;
    };
    TransactionDetailsProfileController.prototype.isConvertibleDebtIssuance = function () {
        try {
            return this.constants.securityTypes.convertibleDebt
                .equalsIgnoreCase(this.service.issuance.seedCapitalSecurity.securityType);
        }
        catch (error) {
            return false;
        }
    };
    TransactionDetailsProfileController.prototype.isIssuanceConverted = function () {
        try {
            return this.constants.issuanceStatuses.converted.equalsIgnoreCase(this.service.issuance.status);
        }
        catch (error) {
            return true;
        }
    };
    TransactionDetailsProfileController.prototype.isSecurityAccessible = function () {
        return this.profileStorage.accessibleMenus !== null &&
            this.profileStorage.accessibleMenus.length > 0 &&
            this.profileStorage.accessibleMenus.indexOf("SETTINGS.SECURITIES.SECURITYDETAIL.GENERAL") > -1;
    };
    TransactionDetailsProfileController.prototype.revealTaxId = function () {
        this.taxIdValue = typeof this.service.issuance.equityHolder.taxID === "string"
            ? this.service.issuance.equityHolder.taxID
            : "";
        this.taxIdVisible = true;
    };
    TransactionDetailsProfileController.prototype.toggleCardVisibility = function () {
        if (this.collapseButtonText.equalsIgnoreCase(constants.collapseAllButtonText)) {
            this.cardVisibility.eventDetail = this.cardVisibility.issuanceDetail = this.cardVisibility.onlineAcceptance =
                this.cardVisibility.participantDetail = this.cardVisibility.securityIssuances =
                    this.cardVisibility.securityOwner = false;
            this.collapseButtonText = constants.expandAllButtonText;
        }
        else {
            this.cardVisibility.eventDetail = this.cardVisibility.issuanceDetail = this.cardVisibility.onlineAcceptance =
                this.cardVisibility.participantDetail = this.cardVisibility.securityIssuances =
                    this.cardVisibility.securityOwner = true;
            this.collapseButtonText = constants.collapseAllButtonText;
        }
    };
    TransactionDetailsProfileController.prototype.toggleTaxIdVisibility = function () {
        if (this.taxIdVisible) {
            this.concealTaxId();
        }
        else {
            this.revealTaxId();
        }
    };
    TransactionDetailsProfileController.prototype.viewSecurityDetail = function (securityId) {
        if (!this.isSecurityAccessible()) {
            return;
        }
        var url = "/em/Settings/Securities/Detail/" + securityId + "#/General";
        this.$window.open(url, "_blank");
    };
    TransactionDetailsProfileController.$inject = [
        "seedCapitalService", "$state", "$stateParams", "uiAlertsService", "validationService", "$scope",
        "$localStorage", "$q", "$window", "seedCapitalConstants"
    ];
    angular.module("admin.transactions.seedcapital")
        .controller("transactionDetailsProfileController", TransactionDetailsProfileController);
})();
//# sourceMappingURL=transaction.details.profile.ctrl.js.map