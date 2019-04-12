(function () {
	angular.module("account")
    .service("accountSvc", svcFn);
    
    
    //Injection notation needed for proper minification
	svcFn.$inject = ["gatewaySvc", "$resource", "$q", "$sessionStorage"];
	function svcFn(gatewaySvc, $resource, $q, $sessionStorage) {
	    var acctRsc = gatewaySvc.createResource('/EM/api/account');

	    var svc = {};
	    svc.isDirty = true;
	    svc.setAccountDirty = function() {
	        svc.isDirty = true;
	    };
	    svc.SetAccountDirtyAndUpdate = function() {
	        svc.isDirty = true;
	        svc.updateAccount();
	    };
	    svc.updateAccount = function () {
	        var acctPrms = $q.defer();
	        var prms = acctRsc.query().$promise;
	        prms.then(function (resp) {
	            svc.isDirty = false;
	            svc.account = resp.data;
	            $sessionStorage.suid = svc.account.suid;
	            acctPrms.resolve(svc.account);
	        });
	        return acctPrms.promise;
	    };
	    svc.getAccountPromise = function () {
	        if (!svc.account || svc.isDirty) {
	            return svc.updateAccount();
	        } else {
	            // data is loaded and is fine... go ahead and return it
	            return $q.when(svc.account);
	        }
	    };



		return svc;
	}

})();


/* Example Object as of 2015-Nov-12 */
/*
{
  "loginId": "string",
  "suid": "string",
  "userId": 0,
  "role": {
    "id": 0,
    "name": "string",
    "parentRoleId": 0,
    "companyRequired": true,
    "proxyCompanyRequired": true,
    "standardRole": true,
    "proxyEquityHolderRequired": true
  },
  "parentRole": {
    "id": 0,
    "name": "string",
    "parentRoleId": 0,
    "companyRequired": true,
    "proxyCompanyRequired": true,
    "standardRole": true,
    "proxyEquityHolderRequired": true
  },
  "company": {
    "id": 0,
    "companyName": "string",
    "transferAgent": {},
    "dtcIdentifier": "string",
    "emailNotificationActiveFlag": true,
    "clientCompanyID": "string",
    "automaticDBIApprovalFlag": true,
    "showGrantsInPortal": true,
    "customMessages": [
      "string"
    ]
  },
  "proxyCompany": {
    "id": 0,
    "companyName": "string",
    "transferAgent": {},
    "dtcIdentifier": "string",
    "emailNotificationActiveFlag": true,
    "clientCompanyID": "string",
    "automaticDBIApprovalFlag": true,
    "showGrantsInPortal": true,
    "customMessages": [
      "string"
    ]
  },
  "proxyEquityHolder": {
    "id": 0,
    "firstName": "string",
    "lastName": "string",
    "equityHolderCode": "string"
  },
  "isEmployeeOnly": true,
  "useLegacyParticipantPortal": true,
  "isssoEnabled": true,
  "sociousReturnURL": "string",
  "userMessages": [
    {
      "emailId": 0,
      "userId": 0,
      "subject": "string",
      "companyName": "string",
      "name": "string",
      "equityHolderCode": "string",
      "orderSequenceNumber": "string",
      "exerciseSequenceNumber": "string",
      "lastUpdate": "2015-11-21T07:33:32.831Z"
    }
  ],
  "ssoUnauthorizedRedirectURL": "string"
*/