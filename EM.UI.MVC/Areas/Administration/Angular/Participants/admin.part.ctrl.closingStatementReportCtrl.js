(function () {
    angular.module("admin.participants")
    .controller("closingStatementReportCtrl", ctrlFn);

    ctrlFn.$inject = ["$uibModalInstance", "participantSvc", "$q", "$scope", "headerInfo", "reportData", "columnData", "isPreTermination", "profileState"];

    function ctrlFn($uibModalInstance, participantSvc, $q, $scope, headerInfo, reportData, columnData, isPreTermination, profileState) {
        var me = this;
        me.today = new Date();

        me.participantSvc = participantSvc;
        me.headerInfo = headerInfo;
        me.reportData = reportData;
        me.profileData = profileState.storage;
        me.isPreTermination = isPreTermination;
        me.emptyTable = me.reportData == undefined || me.reportData === null || me.reportData.length < 1;

        me.columnData = _.sortBy(columnData, 'columnOrder');
        me.columnNames = getColumnNames(me.columnData);
        me.decimalColumns = getDecimalColumnNames(me.columnData);
        me.subtotalColumns = getSubtotalColumns();

        function getSubtotalColumns() {
            //update me.subtotalColumns
            var subtotals = _.map(_.filter(me.columnData, function (col) {
                return col.subTotalFlag === "Y";
            }), function (col) {
                return col.sqlColumnName.toLowerCase();
            });
            return subtotals;
        }

        function getColumnNames(columns) {
            var namesIncluded = _.map(columns, function (item) {
                return item.sqlColumnName.toLowerCase();
            });
            return namesIncluded;
        }

        function getDecimalColumnNames(filteredColumns) {
            var namesIncluded = _.map(_.filter(filteredColumns,
                    function (item) {
                        return item.columnTypeCode.indexOf("dec") > -1;
                    }),
                function (item) {
                    return item.sqlColumnName.toLowerCase();
                });
            return namesIncluded;
        }

        me.print = function () {
            var divContents = $("#htmlToPrint").clone();
            //detatch DOM body
            var body = $("body").detach();
            //create new body to hold just the DIV contents
            document.body = document.createElement("body");
            //add DIV content to body
            divContents.appendTo($("body"));
            //print body
            window.print();
            //remove body with DIV content
            $("html body").remove();
            //attach original body
            body.appendTo($("html"));
        }

        me.close = function () {
            $uibModalInstance.dismiss('close');
        };
        me.participantSvc.isInitialized.initialized = true;
    };

})();