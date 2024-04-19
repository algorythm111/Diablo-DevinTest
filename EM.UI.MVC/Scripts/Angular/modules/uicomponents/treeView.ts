module uic {

    const directiveController = function (): void {

        this.toggleAccordion = (item) => {
            item.isOpen = !item.isOpen;
        }

        this.itemSelected = (event, data) => {
            event.stopPropagation();
            this.nodeSelect({ node: data });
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
                    treeSource: "=",
                    nodeSelect: "&?"
                },
                templateUrl: "/em/Scripts/Angular/modules/uicomponents/treeView.template.html"
            };

            return directive;
        }
    );
}