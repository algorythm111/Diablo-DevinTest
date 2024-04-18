module uic {

    const directiveController = function (): void {

        this.toggleAccordion = (item) => {
            item.isOpen = !item.isOpen;
        }

        this.itemSelected = (event) => {
            event.stopPropagation();
        }
    }

    uicModule.directive("treeView",
        (): ng.IDirective => {
            const directive = {
                controller: [
                    directiveController
                ],
                controllerAs: "vm",
                bindToController: true,
                restrict: "E",
                scope: {
                    treeSource: "="
                },
                templateUrl: "/em/Scripts/Angular/modules/uicomponents/treeView.template.html"
            };

            return directive;
        }
    );
}