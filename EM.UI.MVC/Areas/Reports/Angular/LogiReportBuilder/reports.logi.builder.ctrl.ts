(function () {
    angular.module('reports').controller('logiReportBuilderController', ctrlFn);

    ctrlFn.$inject = ["validationService", "reportSvc", "$state", "$localStorage"];

    function ctrlFn(validationService, reportSvc, $state, $localStorage) {
        var me = this;
        var initialLoad = true;
        me.validationSvc = validationService;
        me.reportSvc = reportSvc;
        
        me.reportSvc.validationContext.activeForm = "CreateReport";

        $state.go('CreateReport');

        reportSvc.isInitialized.initialized = false;
        let promise = reportSvc.getInfoForLogiReport();
        promise.then(function (response) {
            $localStorage["LogiSessionTimeout"] = response.logiSessionTimeout;
            $localStorage["LogiDiscoveryURL"] = response.logiBaseUrl + "/discovery";
        });

        if (initialLoad) {
            const tooltip = document.getElementById('helpTooltip');
            const tooltipText = document.getElementById('tooltipText');


            const helpTargets = [
                {
                    selector: '#CreateSource',
                    helpText: 'Use Source Creation tab to define new source definitions, edit source definitions, and define the data entity or entities that make up your data source.',
                },
                {
                    selector: '#CreateReport',
                    helpText: 'Use the Create Report tab to effortlessly generate new reports by selecting your desired Category and Sub-Category. Once these are chosen, you\'ll be able to generate reports using the selected Data Source for tailored insights.',
                }
            ];

            helpTargets.forEach(target => {
                const element = document.querySelector(target.selector);
                if (element) {
                    element.addEventListener('mouseenter', function (event) {
                        tooltipText.innerText = target.helpText;
                        tooltip.style.display = 'block';


                        const rect = element.getBoundingClientRect();
                        tooltip.style.left = rect.left + 'px';
                        tooltip.style.top = (rect.bottom + window.scrollY + 5) + 'px';
                        tooltip.style.maxWidth = '400px';
                        tooltip.style.opacity = '1';
                    });

                    element.addEventListener('mouseleave', function () {
                        tooltip.style.display = 'none';
                        tooltip.style.opacity = '0';
                    });
                }
            });
            initialLoad = false;
        }
        
    }
})();
