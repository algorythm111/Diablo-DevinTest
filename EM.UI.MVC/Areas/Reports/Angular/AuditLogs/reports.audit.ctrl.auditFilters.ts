
(function () {
    'use strict';

    angular.module('reports.audit').controller('auditFiltersController', dirFn);

    dirFn.$inject = ["$state", "auditSvc", "$localStorage", "$scope"];

    function dirFn($state, auditSvc, $localStorage, $scope) {
        var vm = this;
        vm.service = auditSvc;
        vm.service.isInitialized = false;
        vm.service.currentState = $state;
        vm.isSupport = $localStorage["userProfileLocal"].certentSupport;
        vm.service.filters = []; 
        vm.oldVal = -1;

        vm.updateTreeType = function() {
            vm.service.isInitialized = false;
            vm.service.treePlugin.setData(vm.service.treeSelected).initialize();
            vm.service.treePlugin.getZoomListener().scaleTo(vm.service.treePlugin.getSvg(), 1.20);
            vm.service.nodeSelected = null;
            vm.expandNodes();
            vm.service.isInitialized = true;
        };

        vm.expandNodes = function() {
            var selectRootEvent = null;

            // Expand out the tree structure
            vm.service.treePlugin.getNodes().forEach(function (node) {
                vm.service.treePlugin.expand(node);
                
                // if there was no node already selected, select the root by default
                if (vm.service.nodeSelected && node.data.name === vm.service.nodeSelected.nodeDataItem.data.name) {
                    node.selected = true;
                } else if (!vm.service.nodeSelected && node.data.id === 0){
                    selectRootEvent = {
                        type: 'collapse',
                        doNotCenter: true,
                        continue: false,
                        nodeDataItem: node,
                        nodeDataItemIndex: 0,
                        nodeDataItems: vm.service.treePlugin.getNodes(),
                        preventDefault: function preventDefault() {
                            (event as any).continue = false;
                        }
                    };
                } 
            });

            vm.service.treePlugin.update(vm.service.treePlugin.getRoot());

            if (selectRootEvent) {
                vm.service.treePlugin.emit('nodeClick', selectRootEvent);
            }
        };

        vm.clearFilters = function() {
            // Reset filter values if new node is seleted 
            Object.entries(vm.service.filterValues).forEach(function(keyVal) {
                if (keyVal[0] && keyVal[1]) {
                    if (!vm.service.filterDefaults.includes(keyVal[0])) {
                        vm.service.filterValues[keyVal[0]] = null;
                    }
                }
            });
        };

        vm.buildFilters = function() {
            vm.service.filters = [];
            if (vm.service.nodeSelected !== null) {                
                var current = vm.service.nodeSelected.nodeDataItem;
                var queue = [];
                queue.push(current);
                while (queue.length !== 0) {
                    var node = queue.shift();

                    node.data.filters.forEach(function(filter) {
                        if (!vm.service.filters.includes(filter) &&
                            (vm.isSupport || (!vm.isSupport && !filter.toUpperCase().includes("ID")))) {
                            vm.service.filters.push(filter);
                        }
                    });

                    if (node.children) {
                        node.children.forEach(function (child) {
                            queue.push(child);
                        });
                    }
                }
                if (!$scope.$$phase) {
                    $scope.$apply();
                }
            }
        };

        vm.clearNameFilters = function() {
            delete vm.service.filterValues['ahfirstname'];
            delete vm.service.filterValues['ahlastname'];
        };

        vm.clearLoginFilter = function () {
            delete vm.service.filterValues['ahloginid'];
        };

        vm.buildTree = function() {
            // Node tree is set up
            // mitchTree is not part of original d3 but part of d3-mitch-tree and absent in types for d3
            // and types for d3-mitch-tree could't be found
            vm.service.treePlugin = new (d3 as any).mitchTree.boxedTree()
                .setIsFlatData(true)
                .setData(vm.service.treeSelected)
                .setAllowFocus(false)
                .setAllowZoom(false)
                .setAllowPan(true)
                .setAllowNodeCentering(true)
                .setElement(document.getElementById("audit-Container"))
                .setIdAccessor(function(data) {
                    return data.nodeId;
                })
                .setParentIdAccessor(function(data) {
                    return data.parentId;
                })
                .setBodyDisplayTextAccessor(function(data) {
                    return data.name;
                })
                .setMinScale(0)
                .on("nodeClick", function (event) {
                    this.removeSelection(this.getRoot());
                    event.nodeDataItem.selected = true;
                    if (!event.doNotCenter) {
                        this.centerNode(event.nodeDataItem);
                    }
                    this.update();
                    if (event.nodeDataItem.data.id === vm.oldVal) {
                        $("#audit-Container").find('.node.selected').off("dblclick")
                            .on("dblclick", function() {
                                    vm.service.nextStep(event);
                                });
                    } else {
                        vm.oldVal = event.nodeDataItem.data.id;
                    }
                    vm.service.nodeSelected = event;
                    vm.service.rootNodeId = vm.service.nodeSelected.nodeDataItem.data.nodeId;
                    vm.buildFilters();
                    if (event.type === 'collapse') {
                        event.continue = false;
                    }
                })
                .initialize();
            // Set tree scale 
            vm.service.treePlugin.getZoomListener().scaleTo(vm.service.treePlugin.getSvg(), 1.20);
            vm.expandNodes();
            vm.buildFilters();
            vm.service.isInitialized = true;
        };

        vm.init = function() {
            // Load audit types promise
            if (vm.service.nodeSelected === null) {
                vm.service.loadAuditTypes().then(function(results) {
                    results.data.forEach(function(item, iIndex) {
                        var sortedNodes = item.nodeList.sort(function(a, b) {
                            return a.nodeId - b.nodeId;
                        });

                        vm.service.treeTypes[item.type.typeName] = [];
                        sortedNodes.forEach(function(node, nIndex) {
                            vm.service.treeTypes[item.type.typeName].push(
                                {
                                    id: nIndex,
                                    name: node.name,
                                    nodeId: node.nodeId,
                                    tableName: node.tableName,
                                    auditTableName: node.auditTableName,
                                    parentId: node.parentNodeId,
                                    keys: node.keys.replace(/\s+/g, '').split(','),
                                    filters: node.filters.replace(/\s+/g, '').split(',')
                                });
                        });

                        if (iIndex === 0) {
                            vm.service.treeSelected = vm.service.treeTypes[item.type.typeName];
                        }
                    });
                    vm.buildTree();
                }).catch(function(err) {}
                ).finally(function() {
                });
            } else {
                vm.buildTree();
            }
        };
        vm.init();
    }
})();