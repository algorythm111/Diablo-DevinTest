(() => {

    angular.module('uic').directive('dropHandler', dirFn);

    /**
     * The 'drop-handler' directive allows to handle the `ondrop` event in angular way.
     * 
     * @example
     * <div drop-handler="ctrl.dropHandler(event)">
     */
    function dirFn() {
        return {
            restrict: 'A',
            scope: {
                dropHandler: '&',
            },
            link: (scope: any/*ng.IScope*/, elm: ng.IAugmentedJQuery, attr: ng.IAttributes, ctrl: ng.INgModelController) => {
                const el = elm[0];

                el.addEventListener('dragover', (e) => {
                    e.dataTransfer.dropEffect = 'copy';
                    e.preventDefault();
                    el.classList.add('dragover');
                });

                el.addEventListener('dragenter', (e) => {
                    el.classList.add('dragover');
                });

                el.addEventListener('dragleave', (e) => {
                    el.classList.remove('dragover');
                });

                el.addEventListener('drop', (e) => {
                    e.stopPropagation();
                    e.preventDefault();
                    el.classList.remove('dragover');

                    // call the controller's function here
                    scope.dropHandler({ event: e });
                });
            }
        };
    }

})();