(function() {
	'use strict';

	angular.module('settings.util').service('utilitiesMainSvc', companySvcFunction);

	companySvcFunction.$inject = ["utilitiesGatewaySvc"];
	function companySvcFunction(utilitiesGatewaySvc) {
	    var me = this;
        me.isInitialized = { intialized: false };
	}

})();