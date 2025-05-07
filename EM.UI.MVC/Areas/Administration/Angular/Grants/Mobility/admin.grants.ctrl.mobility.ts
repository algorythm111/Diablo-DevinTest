(() => {
    
    class GrantsMobilityController implements ng.IController {
        static $inject: string[] = [
            'GrantService'
        ];
        
        public readonly controllerName: string = 'adminGrantsMobilityController';
        
        constructor(private readonly grantService: GrantService) { }        
        
        $onInit = (): void  => {
            
        };
    }
    
    angular.module('admin.grants').controller('adminGrantsMobilityController', GrantsMobilityController);
})();
