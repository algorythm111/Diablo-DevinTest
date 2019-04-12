(function () {
    angular.module('reports').controller('interactiveViewCtrl', interactiveViewCtrlFn);

    interactiveViewCtrlFn.$inject = ["$uibModalInstance", "reportSvc", "$q", "$scope", "reportInfo", "profileData", "$timeout", "$interval"];
    function interactiveViewCtrlFn($uibModalInstance, reportSvc, $q, $scope, reportInfo, profileData, $timeout, $interval) {
        var me = this;
        me.reportSvc = reportSvc;
        me.reportInfo = reportInfo;
        me.profileData = profileData;
        me.data = reportInfo.interactiveData;
        //me.data.dataSource = "engspl4";
        //me.actuateJsApiUrl = $sce.trustAsResourceUrl(me.data.actuateJsApiUrl);
        me.retryCount = 0;
        me.alerts = [];
        me.canSave = true;

        (function initAct() {
            $("<script>").attr({ src: reportInfo.interactiveData.actuateJsApiUrl }).appendTo("body");
        })();

        // inputs
        var hashinputvar = me.profileData.companyId + me.profileData.userId + me.reportSvc.report.title + String(Math.random());
        var hashnumber = Math.abs(hashvalue(hashinputvar)) + Math.round(Math.random() * 1000);
        me.reportCode = me.reportSvc.reportCode;
        me.reportUserCode = "USER" + String(hashnumber);
        me.reportTitle = me.reportSvc.report.title;
        me.reportCategory = me.reportSvc.report.category;
        me.reportSubcategory = "";

        var viewer = [];
        
        function myInit() {
            
            var myOptions = new actuate.viewer.UIOptions();
            myOptions.enableLaunchViewer(true);
            myOptions.enablePrint(true);
            myOptions.enableSaveDesign(false);
            myOptions.enableSaveDocument(false);
            myOptions.enableParameterPage(false);
            myOptions.enableTOC(false);
            myOptions.enableHideShowItems(false);
            myOptions.enableLinkToThisPage(false);
            myOptions.enableLaunchViewer(false);
            myOptions.enableToolbarHelp(false);
            myOptions.enableToolBar(true);

            // panel
            var myPanel = new actuate.viewer.BrowserPanel();
            var myUIConfig = new actuate.viewer.UIConfig();
            myUIConfig.setContentPanel(myPanel);
            viewer = new actuate.Viewer("actuate-container", myUIConfig);

            // viewer config
            viewer.setUIOptions(myOptions);
            viewer.registerEventHandler(actuate.viewer.EventConstants.ON_EXCEPTION, onErr);
            viewer.registerEventHandler(actuate.viewer.EventConstants.ON_SESSION_TIMEOUT, refreshLogin);

            if (!me.data.isStandard) {
                viewer.setReportDesign("/" + me.data.dataSource + "/ReportCode.rptdesign;1");
                viewer.setParameters({
                    "session": me.profileData.suid,
                    'ReportCode': me.reportSvc.reportCode,
                    'isStandard': true,
                    'Environment': me.data.dataSource
                });
            } else {
                viewer.setReportDesign(GenerateCustomRptPath(me.data.dataSource, me.reportSvc.reportCode, me.profileData.companyId));
                viewer.setParameters({
                    "session": me.profileData.suid,
                    'ReportCode': me.reportSvc.reportCode,
                    'isStandard': false,
                    'Environment': me.data.dataSource
                });
            }

            viewer.setSize($(".modal-bulk-edit").width() - 35, $(".modal-bulk-edit").height() - 100);
            viewer.submit(function (v) {
                v.disableIV();
            });

            // url 
            //var url = requestURL;
            //url = url + "&type=ajaxcall&reason=errorcheck";
            //xmlHttp = GetXmlHttpObject(ChangeHandlerError);
            //xmlHttp_Get(xmlHttp, url);
        }
        window.onresize = function () { resize(); };
        
        me.close = function () {
            $uibModalInstance.dismiss('close');
        };

        function saveCustomReportAgain() {
            if (!viewer.isInteractive()) {
                alert('Interactivity is currently disabled. Please enable interactivity to save custom report..');
                return false;
            }
            viewer.saveReportDesign(GenerateCustomRptPath(me.data.dataSource, me.reportCode, me.profileData.companyId));
            document.getElementById('datagrid').innerHTML = 'The report definition was saved.';
        }

        function xmlHttp_Get(xmlhttp, url) {
            xmlhttp.open("GET", url, true);
            xmlhttp.send(null);
        }

        function GetXmlHttpObject(handler) {
            var objXmlHttp = null; //Create the local xmlHTTP object instance 

            //Create the xmlHttp object depending on the browser 
            if (is_ie) {
                //if not IE default to Msxml2 
                var strObjName = (is_ie5) ? "Microsoft.XMLHTTP" :
                                                    "Msxml2.XMLHTTP";

                //Create the object 
                try {
                    objXmlHttp = new ActiveXObject(strObjName);
                    objXmlHttp.onreadystatechange = handler;
                }
                catch (e) {
                    //Object creation error 
                    alert("Error attempting save.  Please close and open in a new page.");
                    return;
                }
            }

            else {
                // other browsers eg mozilla , netscape and safari 
                objXmlHttp = new XMLHttpRequest();
                objXmlHttp.onload = handler;
                objXmlHttp.onerror = handler;
            }

            //Return the instantiated object 
            return objXmlHttp;
        }


        function show_params() {
            var behavior = $find('MPE');
            var undefined;
            behavior.show();
        }

        function hide_params() {
            var behavior = $find('MPE');
            var undefined;
            if (behavior == undefined)
                alert("not found");
            behavior.hide();
        }

        function resize() {
            viewer.setSize($(".modal-bulk-edit").width() - 50, $(".modal-bulk-edit").height() - 100);
        }

        // INTERACTIVE REPORTS METHODS!!
        var xmlHttp;
        var requestURL = window.location.href;
        var is_ie = (navigator.userAgent.indexOf("MSIE") >= 0) ? 1 : 0;
        var is_ie5 = (navigator.appVersion.indexOf("MSIE 5.5") != -1) ? 1 : 0;
        var nextnumber;
        var saveCount = 0;
        var path;

        function onErr(viewerObject, errorObject) {
            var err = "An unexpected error occurred when generating the report.  Please go back to the launch page to regenerate the report";
            me.hasErrors = true;
            me.errorMsg = err;

            //document.getElementById("unexpectedErr").innerHTML = err;
            //document.getElementById("BtnSaveAs").disabled = true;
            //if (document.getElementById("btnSave") != null)
            //{ document.getElementById("btnSave").disabled = true; }
        }

        function refreshLogin(viewerObject) {

            var err = " The session timed out.  Please go back to the launch page to regenerate the report.";
            //populate the innerHTML of the div with the results 
            document.getElementById("unexpectedErr").innerHTML = err;
            document.getElementById("BtnSaveAs").disabled = true;
            if (document.getElementById("btnSave") != null)
            { document.getElementById("btnSave").disabled = true; }
        }
                        
        function hashvalue(s) {
            var hash = 0,
            strlen = s.length,
            i,
            c;
            if (strlen === 0) {
                return hash;
            }
            for (i = 0; i < strlen; i++) {
                c = s.charCodeAt(i);
                hash = ((hash << 5) - hash) + c;
            }
            return hash;
        }
        
        function GenerateCustomRptPath() {
            var path = "/" + me.data.dataSource + "/EASI/" + me.profileData.companyId + "/" + me.reportSvc.reportCode + ".rptdesign";
            return path;
        }

        // -------------- SAVING REPORT ------------------ //
        me.saveReport = function () {
            me.alerts = [];
            var alert = {};
            alert.type = "info";
            alert.message = "Saving...";
            me.alerts.push(alert);

            if (!viewer.isInteractive()) {
                me.alerts = [];
                alert.type = "danger";
                alert.message = "Interactivity is currently disabled. Please enable interactivity to save custom report.";
                me.alerts.push(alert);
                return false;
            }
            if (me.reportTitle == null || me.reportTitle == "") {
                me.alerts = [];
                alert.type = "danger";
                alert.message = "Please enter a report title";
                me.alerts.push(alert);
                return false;
            }

            saveReportOnBIRTandDB();
        }

        function saveReportOnBIRTandDB() {
            me.fname = "/" + me.data.dataSource + "/EASI/" + me.profileData.companyId + "/"; 
            me.rname = me.reportUserCode + ".rptdesign";
            path = me.fname + me.rname;
            me.saveCount = me.saveCount + 1;
            viewer.saveReportDesign(path, findReport);
        }

        function findReport() {
            if (me.fname != null) {
                var homeFolder = me.fname;
                var rptName = me.rname;
                var explorer = new actuate.ReportExplorer();
                var resultDef = "Name|FileType|Version|VersionName|Description|Timestamp";
                explorer.setResultDef(resultDef.split("|"));
                var fSearch = new actuate.reportexplorer.FileSearch();
                var fCondition = new actuate.reportexplorer.FileCondition();
                fCondition.setField("Name");
                fCondition.setMatch(rptName);
                fSearch.setCondition(fCondition);
                explorer.setSearch(fSearch);
                explorer.registerEventHandler(actuate.reportexplorer.EventConstants.ON_EXCEPTION, onErr);
                explorer.getFolderItems(homeFolder, listReportDetails);
            }
        }
        
        function listReportDetails(folderItems, folder) {
            if (folderItems == null) {
                if (saveCount < 2) {
                    saveCount = saveCount + 1;
                    viewer.saveReportDesign(path, findReport);
                }
                else {
                    me.alerts = [];
                    var alert = {};
                    alert.type = "danger";
                    alert.message = "There was an error in saving the custom report.  Please try saving again";
                    me.alerts.push(alert);
                }
            }
            else {
                saveReportToDB();
            }
        }

        function saveReportToDB() {
            //var url = requestURL;
            //url = url + "&type=ajaxcall&txtReportTitle=" + encodeURIComponent(document.getElementById("txtRptTitle").value);
            //url = url + "&txtUserCode=" + encodeURIComponent(document.getElementById("ReportUserCode").innerHTML);
            //url = url + "&lblReportCategory=" + encodeURIComponent(document.getElementById("hdnCategoryId").value);
            //url = url + "&ddlReportSubcategory=" + encodeURIComponent(document.getElementById("ddlReportSubcategory").value);
            //xmlHttp = GetXmlHttpObject(ChangeHandler);
            //xmlHttp_Get(xmlHttp, url);
            //hide_params();
            //document.getElementById("datagrid").innerHTML = "<table><tr><td " +
            //           "valign=\"middle\"><b>Definition being saved. Please wait..." +
            //           " </b></td><td width=''28''><img " +
            //           "src=\"./clock.gif\" ></td></tr></table>";
            var customInteractiveReport = {
                reportTitle         : me.reportTitle,
                userCode            : me.reportUserCode,
                reportCategory      : me.reportCategory,
                reportSubcategory   : me.reportSubcategory,
                reportCode          : me.reportCode 
            };

            var promise = me.reportSvc.saveCustomReport(customInteractiveReport);
            promise.then(function (response) {
                me.alerts = [];
                var alert = {};
                if (response.successful) {
                    alert.type = "success";
                    alert.message = "Report saved successfully.";
                }
                else {
                    alert.type = "danger";
                    alert.message = "There was an error saving the custom report.  Please try saving again";
                }
                me.alerts.push(alert);
            })
        }

        me.getIconClass = function () {
            switch (type) {
                case "warning":
                case "danger":
                    return "exclamation-triangle";
                case "success":
                    return check;
                case "info":
                    return "spinner fa-spin";
            }
        }

        var timeIntervalPromise;
        // MODAL CLOSE
        me.close = function () {
            $uibModalInstance.dismiss('close');
        };
        me.reportSvc.isInitialized.initialized = true;
        
        me.init = function () {
            if (me.retryCount === 1000) {
                me.runned = false;
                return;
            }

            me.runned = true;
            if (me.profileData.roleId === 22 || me.profileData.roleId === 201)
                me.canSave = false;

            try {
                actuate.load('viewer');
            }
            catch (err) {
                me.retryCount += 1;
                console.log('viewer not found: ' + me.retryCount, err);
                me.runned = false;
                return;
            }
            $interval.cancel(timeIntervalPromise);
            actuate.load('reportexplorer');
            actuate.initialize(me.data.actuateInitializeUrl, null, me.data.dataSource, me.data.encryptedSession, myInit);
        }

        //$timeout(me.init, 2500);
        timeIntervalPromise = $interval(me.init, 2500);

    }
})();

//******************************** DEPRECATED CODE *************************//

//function ChangeHandler() {
//    if (xmlHttp.readyState == 4 ||
//                xmlHttp.readyState == "complete") {
//        var str = " Report definition named <b>" + document.getElementById("txtRptTitle").value + "</b> was saved. You will need to click on the Report menu for the new report to be available in the report list."; //xmlHttp.responseText; 

//        //populate the innerHTML of the div with the results 
//        document.getElementById("datagrid").innerHTML = str;
//    }
//    else {
//        document.getElementById("datagrid ").innerHTML = "<table><tr><td " +
//                   "valign=\"middle\"><b>Definition being saved. Please wait..." +
//                   " </b></td><td width=''28''><img " +
//                   "src=\"./clock.gif\" ></td></tr></table>";
//    }
//};

//function ChangeHandlerError() {
//    if (xmlHttp.readyState == 4 || xmlHttp.readyState == "complete") {
//        //  create the link to download errors
//        var str = xmlHttp.responseText;
//        str = str.substring(0, 1);
//        if (str == "E") {
//            document.getElementById("lblError").style.display = "";
//            document.getElementById("ErrorsLink").style.display = "";
//        }
//    }
//}
//function downloadError() {
//    var callurl = self.location + "&reporttype=errors";
//    easiExecute(callurl, false);
//    return false;
//}

//function generateRandomReportCode() {
//    if (!viewer.isInteractive()) {
//        alert("Interactivity is currently disabled.  Please enable interactivity to save custom report.");
//        return false;
//    }
//    document.getElementById("datagrid").innerHTML = "";
//    document.getElementById("BirtSave").disabled = false;
//    var hashinputvar = document.getElementById("hdnCompanyID").value + document.getElementById("hdnUserID").value + document.getElementById("txtRptTitle").value + String(Math.random());
//    var hashnumber = Math.abs(hashvalue(hashinputvar)) + Math.round(Math.random() * 1000);
//    document.getElementById("ReportUserCode").innerHTML = "USER" + String(hashnumber);
//    $find('MPE').show();
//}