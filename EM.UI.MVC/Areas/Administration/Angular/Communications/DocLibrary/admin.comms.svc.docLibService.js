(function () {
    'use strict';

    angular.module('admin.comms').service('docLibSvc', docLibSvcFn);

    docLibSvcFn.$inject = ["docLibGatewaySvc", "profileState", "$q", "downloadFileSvc"];
    function docLibSvcFn(docLibGatewaySvc, profileState, $q, downloadFileSvc) {
        var me = this;
        me.gateway = docLibGatewaySvc;
        me.profile = profileState;
        me.downloadFileSvc = downloadFileSvc;
        me.document = {};
        me.documents = [];
        me.options = {};
        me.isPostSave = false;

        me.initializeNewDocument = function () {
            me.document = {
                id: 0,
                type: "",
                companyId: me.profile.companyId,
                documentName: "",
                documentCode: "",
                documentDescription: "",
                fileName: "",
                acceptanceRequired: false,
                mergeTypeDocument: false,
                restrictDocument: false,
                isSecurityCertificate: false,
                isSecurityIssueCertificate:false,
                effectiveDate: new Date(),
                lastModified:null,
                category: {
                    category: "",
                    prefix: ""
                },
                links: [],
                file: null
            };
        };

        me.initializeDocument = function (docId) {
            var deferred = $q.defer();
            var promises = [];

            if (docId == 0)
                me.initializeNewDocument();
            else {
                //find in me.documentList 
                //var document = _.find(me.documents, function (doc) {
                //    return doc.id == docId;
                //});
                //if (document != undefined || document != null)
                //{
                //    me.document = document;
                //}
                //else {
                    // always get it via api call to avoid UI problems
                    promises.push(me.getDocumentDetails(docId));
                //}
            }

            promises.push(me.getDocumentOptionDefaults());
            promises.push(me.getParticipantFilterOptions());

            $q.all(promises).then(function (results) {
                deferred.resolve();
            });

            return deferred.promise;
        };
        // DOC LIST
        me.getDocList = function () {
            var promise = me.gateway.getDocList();
            promise.then(function(response){
                me.documents = response.data;
            });
            return promise;
        };

        me.searchDocList = function (linkedTo, linkDescription, documentName) {
            return me.gateway.searchDocList(linkedto, linkDescription, documentName);
        };

        // ----------------


        // DOCUMENT
        me.getDocumentDetails = function (docId) {
            var promise = me.gateway.getDocumentDetails(docId);
            promise.then(function (response) {
                me.document = response.data;
                me.document.effectiveDate = new Date(me.document.effectiveDate);
                var grantPackageCode = _.filter(me.document.links, function (link) { return link.type == "grantpackage"; });
                if (grantPackageCode.length > 0) {
                    me.document.grantPackageCode = grantPackageCode[0].id;
                }
                var exercisePackageCode = _.filter(me.document.links, function (link) { return link.type == "exercisepackage"; });
                if (exercisePackageCode.length > 0) {
                    me.document.exercisePackageCode = exercisePackageCode[0].id;
                }
                var plans = _.filter(me.document.links, function (link) { return link.type == "plan"; });
                if (plans.length > 0) {
                    if (me.document.plans === undefined)
                        me.document.plans = {};

                    me.document.plans.selectedFilterItems = _.each(plans, function (plan) {
                        return {
                            id: plan.id,
                            value: plan.name
                        };
                    });
                }
                
            });
            return promise;
        };

        me.getDocumentOptionDefaults = function () {
            var optionsPromise = me.gateway.getDocumentOptionDefaults();
            optionsPromise.then(function (response) {
                me.options = response.data;

                if (me.options.plans !== undefined)
                    me.options.plans = me.gateway.propToArray(me.options.plans);
              });
            return optionsPromise;
        };

        me.deleteDocument = function (docId) {
            return me.gateway.deleteDocument(docId);
        };

        me.updateDocument = function (docId) {
            return me.gateway.updateDocument(docId, me.document);
        };
        
        me.showDocument = function (documentId) {
            // can we convert the string to byte[] and then to array buffer? this step seems broken.
            //if (me.document.documentData !== undefined) {
            //    var str = me.document.documentData;
            //    var fileName = me.document.fileName;
            //    var contentType = (me.document.contentType !== "" || me.document.contentType !== null) ? me.document.contentType : "application/octet-stream";
            //    var strlen = str.length;
            //    var buf = new ArrayBuffer(strlen * 2);
            //    var bv = new Uint16Array(buf);
            //    for(var i = 0; i < strlen; i++ ) {
            //        bv[i] = str[i].charCodeAt(i);
            //    }
            //    me.downloadFileSvc.downloadFile(buf, fileName, contentType);
            //};
            
            var promise = me.gateway.showDocument(documentId);
            promise.then(function (data) {
                var headers = data.headers;
                var fileName = headers["content-disposition"].split("=").splice(-1)[0];
                var contentType = headers["content-type"];
                
                me.downloadFileSvc.downloadFile(data.data, fileName, contentType);
            });
            return promise;
        };

        // SEARCHES
        me.getParticipantFilterOptions = function () {
            var promise = me.gateway.getParticipantFilterOptions();
            promise.then(function (response) {
                me.options.participantOptions = response;
            });
            return promise;
        };

        me.searchParticipants = function (pageSize, pageNum, asOfDate, filters, sort) {
            var promise = me.gateway.getParticipantListPromise(pageSize, pageNum, asOfDate, filters, sort);
            return promise;
        };

        me.runSearch = function (selection, searchText) {
            var promise = me.gateway.runSearch(selection, searchText);
            return promise;
        };
    }

})();