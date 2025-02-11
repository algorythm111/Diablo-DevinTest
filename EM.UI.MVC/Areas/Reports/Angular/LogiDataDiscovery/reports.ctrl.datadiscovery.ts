(() => {
    class LogiDataDiscoveryController implements ng.IController {

        public reportService: any;
        private url: string | null = null;
        private src: string | null = null;

        // Injecting dependencies
        static readonly $inject = ['reportSvc'];

        constructor(private readonly reportSvc: any) {
            // Initialize the report service and set initialization flag to false
            this.reportService = reportSvc;
            this.reportService.isInitialized.initialized = false;

            // Initialize the promises to ensure proper sequence of actions
            this.initLogiDataDiscovery();
        }

        private initLogiDataDiscovery = (): void => {
            this.reportSvc.getInfoForLogiReport()
                .then((response: any) => {
                    // Step 1: Get the base URL
                    this.url = response.logiBaseUrl + "/discovery/visualization/library?access_token=";

                    // Step 2: Fetch the token 
                    return this.reportSvc.getLogiDataDiscoveryToken();
                })
                .then((result: any) => {
                    // Step 3: Combine the URL with the token
                    this.src = this.url + result.data;

                    // Step 4: Create and append the iframe once we have the full URL
                    this.createIframe();
                })
                .catch((error: any) => {
                    // Handle any errors from the promises
                    console.error("Error loading Logi Data Discovery:", error);
                });
        };

        private createIframe = (): void => {
            if (this.src && this.src !== null) {
                const sourceContainer = document.getElementById('DataDiscoveryEmbed');
                if (sourceContainer) {
                    const iframe = document.createElement('iframe');
                    iframe.setAttribute("style", "height:100%;width:100%;");
                    iframe.src = this.src;
                    sourceContainer.appendChild(iframe);
                }
            }
        };
    }

    // Register the controller with the AngularJS module
    angular.module('reports').controller('logiDataDiscoveryController', LogiDataDiscoveryController);
})();
