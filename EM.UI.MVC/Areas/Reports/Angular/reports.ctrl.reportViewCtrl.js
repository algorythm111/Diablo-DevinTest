(function () {
    angular.module("reports").controller("reportViewCtrl", reportViewCtrlFn);

    reportViewCtrlFn.$inject = ["$uibModalInstance", "reportSvc", "$q", "$scope", "headerData", "reportData", "reportInfo", "columnData", "profileData"];

    function reportViewCtrlFn($uibModalInstance, reportSvc, $q, $scope, headerData, reportData, reportInfo, columnData, profileData) {
        var me = this;
        me.today = new Date();
        me.reportSvc = reportSvc;
        me.headerData = headerData;
        me.reportData = reportData;
        me.reportInfo = reportInfo;
        me.profileData = profileData;

        me.emptyTable = me.reportData == undefined || me.reportData === null || me.reportData.length < 1 ;

        me.columnData = _.sortBy(columnData, "columnOrder");
        me.columnsIncluded = getIncludedColumns();
        me.columnNames = getIncludedColumnNames(me.columnsIncluded);
        me.decimalColumns = getDecimalColumnNames(me.columnsIncluded);
        me.subtotalColumns = getSubtotalColumns();

        me.groupedTables = me.reportData;

        if (requiresAccum()) {
            me.groupedTables["Grand Totals"] = getTotalsTable();
        }
        // Table totals
        function getTotalsTable() {
            var table = [];
            var totalRow = _.mapObject(_.first(me.groupedTables[Object.keys(me.groupedTables)[0]]), function (val) { return null });
            
            _.each(me.groupedTables, function (table) {
                _.each(me.subtotalColumns, function (col) {
                    var sum = _.reduce(_.pluck(_.filter(table, function (row) { return row.isSummary === true; }), col), function (memo, num) { return (memo) + (num*1) }, 0);
                    totalRow[col] = totalRow[col] === null ? sum : ((totalRow[col]*1)+sum);
                });
            });

            table.push(totalRow);
            return table;
        }

        // TABLE GROUPINGS
        function getPageBreak() {
            var pageBreakText = _.map(_.filter(me.columnData,
                    function (item) {
                        return item.pageBreak === "Y" && item.controlBreakLevel > 0;
                    }),
                function (item) {
                    return item.sqlColumnName.toLowerCase();
                });
            return _.first(pageBreakText);
        }

        function getSubtotalColumns() {
            //update me.subtotalColumns
            var subtotals = _.map(_.filter(me.columnData, function (col) {
                return col.subTotalFlag === "Y";
            }), function (col) {
                return col.sqlColumnName.toLowerCase();
            });
            return subtotals;
        }

        function requiresAccum() {
            return me.subtotalColumns.length > 0;
        }

        // COLUMN INFORMATION
        function getIncludedColumns() {
            var inclusions = _.filter(me.columnData, function (item) {
                return item.showOnReport === true && item.displayInHeader !== true;
            });
            return inclusions;
        }

        function getIncludedColumnNames(filteredColumns) {
            var namesIncluded = _.map(filteredColumns, function (item) {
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

        // CSV EXPORT DATA
        me.getExportData = function () {
            var exportData = [];

            _.each(_.flatten(_.toArray(me.reportData)), function (item) {
                var exportItem = {};
                _.each(me.columnNames, function (column) {
                    if (item[column] != undefined) {
                        exportItem[column] = (typeof item[column] === "string") ? 
                            item[column].replace(/&nbsp;/g, "").replace(/<\/?[^>]+(>|$)/g, "") 
                            : item[column];
                    } else {
                        exportItem[column] = "";
                    }
                });
                exportData.push(exportItem);
            });
            return exportData;
        }

        me.getExportHeader = function () {
            var header = [];
            me.columnData.forEach(function (item) {
                header.push(item.columnHeading.replace(/<\/?[^>]+(>|$)/g, ""));
            });
            return header;
        };

        // MODAL CLOSE
        me.close = function () {
            $uibModalInstance.dismiss("close");
        };
        me.reportSvc.isInitialized.initialized = true;
    }
})();