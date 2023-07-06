module uic {

    const inputDirectiveLinkFn = ($scope: ng.IScope, element: JQLite, attributes: ng.IAttributes, controller: ng.IController) => {
        if (attributes.type === "number" && !!controller) {
            delete controller.$validators.step;
        }
    };

    uicModule.directive("input",
        (): ng.IDirective => {
            return {
                link: inputDirectiveLinkFn,
                require: "?ngModel",
                restrict: "E"
            }
        });
}
