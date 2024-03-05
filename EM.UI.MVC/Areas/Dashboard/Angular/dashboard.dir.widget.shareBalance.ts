declare var dundas: any;

(function() {
    angular.module('dashboard').directive('widgetShareBalance', ['dashboardSvc', '$window', function(dashboardSvc, $window) {
        return {
            restrict: 'E',
            link: function(scope, element, attrs) {
                // Assuming the Dundas BI embedding script is loaded
                
                var dundasBIUrl = 'https://emdevfea1.certent.com/PocInstance/';
                var dashboardId = 'f8e66433-2081-470d-ada1-9f3e257943a8'; // dashboard ID
                
                document.addEventListener("DOMContentLoaded", function() {
                    var parameters = []; 
                    var embedOptions = {
                        dundasBIUrl: dundasBIUrl,
                        controllerType: dundas.embed.ControllerType.DASHBOARD,
                        fileSystemId: dashboardId,
                        viewOptions: dundas.embed.ViewOptions.VIEW_ONLY,
                        parameterValues: parameters
                    };
                    
                    var dundasDashboard = dundas.embed.create(document.getElementById('dundasBIContainer'), embedOptions);
                    dundasDashboard.load();
                });
            }
        };
    }]);
})();



