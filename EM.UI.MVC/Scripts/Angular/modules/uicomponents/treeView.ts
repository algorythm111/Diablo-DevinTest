module uic {

    const directiveController = function ($timeout: ng.ITimeoutService, $scope: ng.IScope): void {

        this.selectedLabel = null;

        $scope.$watch(
            () => this.treeSource,
            (newVal, oldVal) => {
                if (this.treeSource.length > 0) {
                    this.initializeTree();
                }
            }
        );

        this.initializeTree = () => {
            this.initSelection.staticList = [];
            for (let n of this.treeSource) {
                this.initSelection(n);
            }
        }

        this.initSelection = (node) => {

            if (typeof this.initSelection.staticList === 'undefined') {
                this.initSelection.staticList = [];
            }

            if (node.nodes.length == 0 && !this.initSelection.staticList.some(n => n == node.parentId)) {
                this.updateParent(node, true);
                this.initSelection.staticList.push(node.parentId);
            }

            for (let n of node.nodes) {
                this.initSelection(n);
            }

            this.selectedLabel = null;

        }

        this.toggleAccordion = (item) => {
            item.isOpen = !item.isOpen;
        }

        this.selectNode = (event, data) => {
            if (this.selectNodeOverride) {
                this.selectNodeOverride(event, data);
                return;
            } 
            data.isSelected = true;
            this.itemSelected(event, data);
        }

        this.itemSelected = (event, data) => {
            event.stopPropagation();
            $timeout(() => {
                this.nodeSelect({ node: data });
                data.isDirty = true;
                this.updateChildren(data, data.isSelected);
                this.updateParent(data);
            }, 0);
        }

        this.labelSelected = (event, data) => {
            if (!data.labelSelectable) return;
            event.stopPropagation();
            if (this.selectedLabel) {
                this.selectedLabel.labelSelected = false;
            }
            this.selectedLabel = data;
            data.labelSelected = true;
            this.labelSelect({ node: data });
        }


        this.updateChildren = (node, select) => {
            node.isSelected = select;
            node.isDirty = true;
            for (let n of node.nodes) {
                this.updateChildren(n, select);
            }
        }

        this.updateParent = (node, isInit = false) => {
            let parent = null;
            if (node.parent) {
                parent = node.parent;
            }
            else if(node.parentId) {
                parent = this.findParentById(node.parentId, this.treeSource);
            }

            if (parent) {
                if (!isInit) parent.isDirty = true;

                if (parent.nodes.every(n => n.isSelected)) {
                    parent.isSelected = true;
                } else if (parent.nodes.every(n => n.isSelected == false)) {
                    parent.isSelected = false;
                } else {
                    parent.isSelected = null;
                }

                this.updateParent(parent, isInit);
            }
        }

        this.findParentById = (id, nodes) => {
            for (var i = 0; i < nodes.length; i++) {
                var obj = nodes[i];
                if (obj.id === id && obj.nodes.length > 0) {
                    return obj; 
                }
                if (obj.nodes) {
                    var result = this.findParentById(id, obj.nodes);
                    if (result) {
                        return result; 
                    }
                }
            }
            return null; 
        }
    }

    uicModule.directive("treeView",
        (): ng.IDirective => {
            const directive = {
                controller: [
                    "$timeout",
                    "$scope",
                    directiveController
                ],
                controllerAs: "vm",
                bindToController: true,
                restrict: "E",
                scope: {
                    treeSource: "=",
                    nodeSelect: "&?",
                    labelSelect: "&?",
                    selectNodeOverride: "&?"
                },
                templateUrl: "/em/Scripts/Angular/modules/uicomponents/treeView.template.html"
            };

            return directive;
        }
    );
}