module uic {

    const inputDirectiveLinkFn = ($scope: ng.IScope, element: JQLite, attributes: ng.IAttributes, controller: ng.IController) => {
        if (attributes.type === "number" && !!controller) {
            delete controller.$validators.step;
        }
    };

    /**
     * Custom input directive that disables step attribute validation globally
     * See https://docs.angularjs.org/guide/migration#-input-type-number-
     */
    uicModule.directive("input",
        (): ng.IDirective => {
            return {
                link: inputDirectiveLinkFn,
                require: "?ngModel",
                restrict: "E"
            }
        });
}
