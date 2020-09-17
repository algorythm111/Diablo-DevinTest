(function () {
    'use strict';
    angular.module("admin.status").controller("statusOrderModalController", modalCtrl);

    modalCtrl.$inject = ["statusGateway", "$q", "$uibModalInstance", "profileState", "order", "$location", "$http"];
    function modalCtrl(statusGateway, $q, $uibModalInstance, profileState, order, $location, $http) {
        var me = this;
        me.statusGateway = statusGateway;
        me.initialized = false;
        me.profileState = profileState;
        me.profileState.reload();
        me.order = order;
        me.broker = {};
        me.grant = {};
        me.exercise = {};
        me.advisor = {};
        me.reportRunning = false;
        me.hardCodedProceeds = "FROM ACCOUNT";
        me.spinnerstatus = { active: false };

        // column definitions to be passed into the list page directive
        me.columnDefs = [
            { field: 'id', displayName: 'FIX ORDER ID', width: 120, enableColumnMoving: false },
            { field: 'transactionDate', displayName: 'TRANSACTION DATE', cellFilter: 'date:"MM/dd/yyyy hh:mm:ss"', type: 'date', filterCellFiltered: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', width: 200, enableColumnMoving: false},
            { field: 'orderType', displayName: 'ORDER TYPE', filter: { type: 'select' }, width: 200, enableColumnMoving: false},
            { field: 'price', displayName: 'PRICE', width: 140, enableColumnMoving: false},
            { field: 'brokerStatus', displayName: 'BROKER STATUS', width: 200, enableColumnMoving: false},
            { field: 'statusMessage', displayName: 'STATUS MESSAGE', cellTooltip: true, enableColumnMoving: false},
        ];

        // data cleanup for display
        if (me.order.form144Filed) {
            me.order.form144Filed = "Yes";
        } else {
            me.order.form144Filed = "No";
        }
        if (me.order.form10B51Filed) {
            me.order.form10B51Filed = "Yes";
        } else {
            me.order.form10B51Filed = "No";
        }
        if (me.order.orderActionType === 'Market') {
            me.order.orderActionType = null; // hide this guy for market orders
            me.order.requestedLimitPrice = null;
        }

        var dataPromises = [];

        // do we have a broker id?
        if (me.order.brokerId) {
            var brokerPromise = me.statusGateway.getBroker(me.order.brokerId);
            dataPromises.push(brokerPromise);
            brokerPromise.then(function (result) {
                me.broker = result;
            });
        }

        // get the exercise detail
        if (me.order.exerciseId) {
            var exerPromise = me.statusGateway.getExerciseForOrder(me.order.exerciseId);
            dataPromises.push(exerPromise);
            exerPromise.then(function (result) {
                me.exercise = result;
            });
        }

        // get the advisor info
        if (me.order.advisorId) {
            var advPromise = me.statusGateway.getAdvisor(me.order.advisorId);
            dataPromises.push(advPromise);
            advPromise.then(function (result) {
                me.advisor = result;
            });
        }

        // load grants if linked
        if (me.order.associatedAwardId || me.order.associatedGrantId) {
            if (me.order.associatedAwardId) {
                var awardPromise = me.statusGateway.loadAssociatedAward(me.order.associatedAwardId);
                dataPromises.push(awardPromise);
                awardPromise.then(function (result) {
                    me.grant = result;
                });
            }
            if (me.order.associatedGrantId) {
                var grantPromise = me.statusGateway.loadAssociatedGrant(me.order.associatedGrantId);
                dataPromises.push(grantPromise);
                grantPromise.then(function (result) {
                    me.grant = result;
                });
            }
        }

        if (dataPromises.length === 0) {
            me.initialized = true;
        } else {
            $q.all(dataPromises)
                .then(function () {
                    me.initialized = true;
                });
        }

        me.ok = function () {
            $uibModalInstance.close(null);
        }

        me.runOrderActivityReport = function () {
            me.reportRunning = true;
            var filters = {
                "reportCode": "ORDER_LOG",
                "filters": [
                    {
                        "filterType": "DateRange",
                        "filterCode": "ReportDateRange",
                        "filterName": "Report Date Range:",
                        "reportFilterItems": [{ "value": "Mon Jan 01 1900" }, { "value": new Date() }]
                    }
                ]
            };
            var protocol = $location.protocol();
            var host = $location.host();
            var standardReportURL = protocol + "://" + host + "/em/Reports/StandardV1";
            $http.post(standardReportURL, filters)
                .success(function (data, textStatus, jqXhr) {
                    me.reportRunning = false;
                    me.createPopupWindow(data);
                });
        }
        me.createPopupWindow = function (data) {
            //var ua = window.navigator.userAgent;
            //var msie = ua.indexOf("MSIE");
            //var target = msie > 0 ? "windowOpenTab" : "_blank";
            var target = "_blank";
            var w = window.open("", target, "fullscreen=no,location=no,status=no,resizable=yes,scrollbars=yes,titlebar=no,top=10,toolbar=no");

            $(w.document.body).html(data);
            var script = document.createElement("script");
            script.setAttribute("type", "text/javascript");
            script.text = "var textFile = null; " +
                "var createTextFile = function(text){ " +
                "    var textData = text.replace(/\\n/g, '\\r\\n');" +
                "    var data = new Blob([textData], { type: 'text/plain' } ); " +
                "    if(textFile !== null){ " +
                "       window.URL.revokeObjectURL(textFile); " +
                "    } " +
                "    textFile = window.URL.createObjectURL(data); " +
                "    return textFile; " +
                "}; " +
                "var msgLink = document.getElementById('viewErrors'); " +
                "var errors = document.getElementById('errorMsgs');" +
                "msgLink.href = createTextFile(errors.innerText); " +
                "msgLink.style.display = 'block'; ";

            w.document.body.appendChild(script);

            w.focus();
        }

    }

})();