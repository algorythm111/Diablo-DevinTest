(function () {

    angular.module("reports").controller("logiDataDiscoveryController", dataDiscoveryCtrlFn);

    dataDiscoveryCtrlFn.$inject = ["reportSvc"];

    function dataDiscoveryCtrlFn(reportSvc) {

        let ctrl = this;
        let url = null;
        let src = null;

        ctrl.reportService = reportSvc;

        // Set initialization flag to false
        reportSvc.isInitialized.initialized = false;

        // Initialize a chain of promises to ensure sequence
        reportSvc.getInfoForLogiReport()
            .then(function (response) {
                // Step 1: Get the base URL
                url = response.logiBaseUrl + "/discovery/admin.html?access_token=";

                // Step 2: Use the base URL and then fetch the token
                return reportSvc.getLogiDataDiscoveryToken();
            })
            .then(function (result) {
                // Step 3: Combine the URL with the token
                src = url + result.data;

                // Step 4: Create and append the iframe once we have the full URL
                const sourceContainer = document.getElementById('CustomizeBIReport');
                if (sourceContainer) {
                    var iframe = document.createElement('iframe');
                    iframe.setAttribute("style", "height:100%;width:100%;");
                    iframe.src = src;
                    sourceContainer.appendChild(iframe);
                }
            })
            .catch(function (error) {
                // Handle any errors from the promises
                console.error("Error loading Logi Data Discovery:", error);
            });
    }
})();
