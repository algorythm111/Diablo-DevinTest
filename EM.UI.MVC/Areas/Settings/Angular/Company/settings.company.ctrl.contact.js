(function () {
    'use strict';

    angular.module("settings.company").controller("settingsCompanyContactsController", contactControlFunction);

    contactControlFunction.$inject = ["contactService", "$state"];
    function contactControlFunction(contactService, $state) {
        var me = this;

        me.isLoaded = true;
        me.spinnerStatus = {
            active: false
        };
        me.selectedContacts = [];
        me.actionList = [
            {
                displayName: "NEW CONTACT",
                action: createContact,
                disabled: false
            }
        ];
        me.serverFilters = contactService.getDistributionGroups()
            .then(function (results) {
                let distGroups = results.data.lookupValues;
                let filterOptions = [{ id: "distributionGroups", value: distGroups }];
            return filterOptions;
        });
        me.columnDefs = [
            { field: "name", displayName: "Name", visible: true },
            { field: "participantId", displayName: "Participant Id", visible: true },
            { field: "title", displayName: "Title", visible: true },
            { field: "distributionGroups", displayName: "Distribution Group", visible: true, filter: { type: "select" } },
            { field: "email", displayName: "Email", visible: true },
            { field: "phone", displayName: "Phone", visible: true },
            { field: "lastModifiedDate", displayName: "Last Modified Date", visible: true, type: 'date', cellFilter: 'date:"MM/dd/yyyy"', filterCellFiltered: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' }
        ];

        me.dataPager = DataPager;
        me.onclickfunc = OnClick;
        me.setRefreshAfterDelFn = SetRefreshAfterDelFn;

        function DataPager(pageSize, pageNum, asOfDate, filters, sort) {
            // Get page of data
            return contactService.getContacts(pageSize, pageNum, filters, sort);
        }

        function OnClick(rowEntity) {
            alert(rowEntity); // Row in table was clicked
        }

        function SetRefreshAfterDelFn(directiveFn) {
            me.callingDataPagerDirFn = directiveFn; // Method to call after deleting data to cause UI to refresh
        }

        function createContact() {
            window.location.href = '/em/Settings/Company/CompanyContactDetails';
        }
    }
})();
