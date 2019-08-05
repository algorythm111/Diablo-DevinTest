(function () {
    angular.module("settings.dashboardEditor")
        .controller("settingsMessagesListController", ctrlFn);

    //Injection notation needed for proper minification
    ctrlFn.$inject = ["dashboardEditorSvc", "$confirm", "uiAlertsService", "$scope", "$q"];
    function ctrlFn(dashboardEditorSvc, $confirm, uiAlertsService, $scope, $q) {
        var me = this;
        me.editorService = dashboardEditorSvc;
        me.showErrorMsg = false;
        me.spinnerStatus = { active: true };
        me.refreshAfterDelDirFn = null;
        me.selectedMessages = [];
 
        setTimeout(function () { currentContext.set("SETTINGS.DASHBOARDEDITOR") }, 10);

        // data to be passed into the list page directive
        me.datasource = { data: [] };

        // name of the page to be passed into the list page directive
        me.pageName = "Messages Editor";

        // column definitions to be passed into the list page directive
        me.columnDefs = [
           // { field: 'roleId', displayName: 'ROLE ID', type: 'number', visible: true },
            //{ field: 'messageTitle', displayName: 'MESSAGE TITLE', visible: true },
            //{ field: 'message', displayName: 'MESSAGE', visible: true },
           // { field: 'widget', displayName: 'WIDGET', visible: true },
            //{ field: 'firstDisplayDate', cellFilter: 'date:"MM/dd/yyyy"', type: 'date', displayName: 'FIRST DISPLAY DATE', visible: true, filterCellFiltered: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            //{ field: 'lastDisplayDate', cellFilter: 'date:"MM/dd/yyyy"', type: 'date', displayName: 'LAST DISPLAY DATE', visible: true, filterCellFiltered: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' }
        ];

        me.setRefreshAfterDelFn = function (directiveFn) {
            me.refreshAfterDelDirFn = directiveFn;
        };

        me.newMessage = function () {
            // redirect to the MVC controller
            //window.location.href = '/em/Settings/DashboardEditor/Detail';
        }

        me.deleteMessage = function () {
           
        }

        // action list to be passed into the list page directive
        me.actionList = [
            {
                displayName: 'NEW MESSAGE',
                action: me.newMessage,
                safeForReadOnly: false
            },
            {
                displayName: 'DELETE SELECTED',
                action: me.deleteMessage,
                disabled: true,
                safeForReadOnly: false
            }
        ];

        /*$scope.$watch("ctrl.selectedPlans", function () {
            me.actionList.forEach(function (item) {
                if (item.displayName === 'DELETE SELECTED') {
                    item.disabled = me.selectedPlans.length === 0;
                }
            });
        });*/

        // Data load
        var dataPromise = me.editorService.getMessageList();
        me.datasourcePromise = dataPromise;
    }
})();