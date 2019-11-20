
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
        vm.filters = []; 
        vm.oldVal = -1;

        vm.updateTreeType = function () {
            vm.service.isInitialized = false;
            vm.treePlugin.setData(vm.service.treeSelected).initialize();
            vm.treePlugin.getZoomListener().scaleTo(vm.treePlugin.getSvg(), 1.20);
            vm.expandNodes();
            vm.service.nodeSelected = null;
            vm.service.isInitialized = true;
        }

        vm.buildFilters = function () {
            vm.filters = [];
            if(vm.service.nodeSelected !== null) {
                vm.service.tableTypes = [];
                var current = vm.service.nodeSelected.nodeDataItem.data;
                vm.filters.push(current);
                vm.service.tableTypes[current.name] = current.table;
                vm.service.tableSelected = vm.service.tableTypes[current.name]; 
                if(!$scope.$$phase) {
                    $scope.$apply();
                }
            }
        }

        vm.init = function () {
            // Load audit types promise
            vm.service.loadAuditTypes().then(function (results) {
                results.data.forEach(function(item, iIndex) {
                    var sortedNodes = item.nodeList.sort(function (a, b) {
                        return a.nodeId - b.nodeId;
                    });

                    vm.service.treeTypes[item.type.typeName] = []; 
                    sortedNodes.forEach(function(node, nIndex) {
                        vm.service.treeTypes[item.type.typeName].push(
                        {
                            id: nIndex,
                            name: node.name,
                            nodeId: node.nodeId,
                            table: node.tableName,
                            parentId: node.parentNodeId,
                            keys: node.filters.split(',')
                        });
                    });
                    if (iIndex === 0) {
                        vm.service.treeSelected = vm.service.treeTypes[item.type.typeName];
                    }
                });

                // Node tree is set up 
                vm.treePlugin = new d3.mitchTree.boxedTree()
                .setIsFlatData(true)
                .setData(vm.service.treeSelected)
                .setAllowFocus(false)
                .setAllowZoom(false)
                .setAllowPan(true)
                .setAllowNodeCentering(true)
                .setElement(document.getElementById("audit-Container"))
                .setIdAccessor(function (data) {
                    return data.nodeId;
                })
                .setParentIdAccessor(function (data) {
                    return data.parentId;
                })
                .setBodyDisplayTextAccessor(function (data) {
                    return data.name;
                })
                .setMinScale(0)
                .on("nodeClick", function (event) {
                    this.removeSelection(this.getRoot());
                    event.nodeDataItem.selected = true;
                    this.centerNode(event.nodeDataItem);
                    this.update();
                    if (event.nodeDataItem.data.id === vm.oldVal) {
                        $("#audit-Container").find('.node.selected').off("dblclick")
                            .on("dblclick", function () {
                                vm.service.nextStep(event);
                            });
                    } else {
                        vm.oldVal = event.nodeDataItem.data.id;
                    }
                    vm.service.nodeSelected = event;
                    vm.buildFilters();
                    if(event.type === 'collapse') {
                        event.continue = false;
                    }
                })
                .initialize();
                
                // Set tree scale 
                vm.treePlugin.getZoomListener().scaleTo(vm.treePlugin.getSvg(), 1.20);
            
                 // Expand out the tree stucture
                vm.treePlugin.getNodes().forEach(function(node) {
                    vm.treePlugin.expand(node);
                    vm.service.tableTypes[node.data.name] = node.data.table ;
                    vm.service.tableSelected = vm.service.tableTypes[node.data.name];
                });
                vm.treePlugin.update(vm.treePlugin.getRoot());

                if (vm.service.nodeSelected) {
                    var nodeMatchingText = vm.treePlugin.getNodes().find(function (node) {
                        return node.data.name == vm.service.nodeSelected.nodeDataItem.data.name;
                    });

                    if (nodeMatchingText) {
                        vm.treePlugin.focusToNode(nodeMatchingText);
                    }
                }

                vm.buildFilters();
            }).catch(function(err) {}
            ).finally(function(){
                vm.service.isInitialized = true;
            });
        }
        vm.init();
    }
})();