(function () {
    angular.module('reports.audit').controller('auditTreesController', ctrlFn);

    ctrlFn.$inject = ["$scope", "$state", "auditSvc"];

    function ctrlFn($scope, $state, auditSvc) {
        var vm = this;
        vm.service = auditSvc;
        vm.service.currentState = $state;
        vm.oldVal = -1;
        vm.service.isInitialized = false;

        vm.dataSourcePromise = vm.service.loadAuditTypes();
        vm.dataSourcePromise.then(function (results) {
            foreach(item in results.data)
            {
                if (item.visibile === "Y") {

                }
            }
            vm.service.isInitialized = true;
        });
        vm.dataSourcePromise.catch(function(err) {
            vm.service.isInitialized = true;
        });

        vm.treePlugin = new d3.mitchTree.boxedTree()
            .setData(vm.service.selectedTreeType)
            .setAllowFocus(true)
            .setAllowZoom(false)
            .setAllowPan(true)
            .setAllowNodeCentering(true)
            .setElement(document.getElementById("audit-Container"))
            .setIdAccessor(function (data) {
                return data.id;
            })
            .setChildrenAccessor(function (data) {
                return data.children;
            })
            .setBodyDisplayTextAccessor(function (data) {
                return data.description;
            })
            .setTitleDisplayTextAccessor(function (data) {
                return data.name;
            })
            .setMinScale(0)
            .on("nodeClick", function (event) {
                if (event.nodeDataItem.data.id === vm.oldVal) {
                    $("#audit-Container").find('.node.selected').off("dblclick")
                        .on("dblclick", function () {
                            vm.nextPageFilters(event);
                        });
                } else {
                    vm.oldVal = event.nodeDataItem.data.id;
                }
                vm.service.currentNode = event;
            })
            .initialize();

        vm.treePlugin.getZoomListener().scaleTo(vm.treePlugin.getSvg(), 1.20);

        if (vm.service.currentNode) {
            var nodeMatchingText = vm.treePlugin.getNodes().find(function (node) {
                return node.data.name == vm.service.currentNode.nodeDataItem.data.name;
            });

            if (nodeMatchingText) {
                vm.treePlugin.focusToNode(nodeMatchingText);
            }
        }

        vm.nextPageFilters = function () {
            vm.service.nextStep();
        }

        vm.updateTreeType = function () {
            vm.treePlugin.setData(vm.service.selectedTreeType).initialize();
            vm.treePlugin.getZoomListener().scaleTo(vm.treePlugin.getSvg(), 1.20);
        }
    }

})();