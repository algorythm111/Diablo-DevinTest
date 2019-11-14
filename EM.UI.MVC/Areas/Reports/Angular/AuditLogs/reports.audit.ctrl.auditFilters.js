
(function () {
    'use strict';

    angular.module('reports.audit').controller('auditFiltersController', dirFn);

    dirFn.$inject = ["$state", "auditSvc", "$localStorage", "$scope"];

    function dirFn($state, auditSvc, $localStorage, $scope) {
        var vm = this;
        vm.service = auditSvc;
        vm.service.currentState = $state;
        vm.isSupport = $localStorage["userProfileLocal"].certentSupport;
        vm.nodeItem = null;
        vm.filters = []; 
        vm.service.isInitialized = false;
        vm.oldVal = -1;

        // Load audit types promise
        vm.service.loadAuditTypes().then(function (results) {
            results.data.forEach(function(item) {
                // @TODO Data manipulation
            });
        }).catch(function(err) {
            
        }).finally(function(){
            vm.service.isInitialized = true;
        });

        vm.nextPage = function () {
            vm.service.nextStep();
        }

        vm.updateTreeType = function () {
            vm.service.isInitialized = false;
            vm.treePlugin.setData(vm.service.selectedTreeType).initialize();
            vm.treePlugin.getZoomListener().scaleTo(vm.treePlugin.getSvg(), 1.20);
            vm.expandNodes();
            vm.service.currentNode = null;
            vm.service.isInitialized = true;
        }

        vm.expandNodes = function () {
            // Expand out the tree stucture
            vm.treePlugin.getNodes().forEach(function(node) {
                vm.treePlugin.expand(node);
            });
            vm.treePlugin.update(vm.treePlugin.getRoot());
        }

        vm.buildFilters = function () {
            vm.filters = [];
            if(vm.service.currentNode != null) {
                var current = vm.service.currentNode.nodeDataItem;
                while (current != null) {
                    var node = current.data;
                    if (!vm.isSupport) {
                        node.keys = node.keys.filter(function(value) {
                            if (value.toUpperCase().includes("ID")) {
                                return false;
                            } else {
                                return true;
                            }
                        });
                    }
                    if (node.keys.length !== 0) {
                        vm.filters.push(node);
                    }
                    vm.service.tableTypes[current.data.name] = current.data.audit_table; 
                    vm.service.tableSelected = vm.service.tableTypes[current.data.name];
                    current = current.parent;
                }
                vm.filters.reverse();
                $scope.$apply();
            }
        }

        vm.init = function () {
            // Node tree is set up 
            vm.treePlugin = new d3.mitchTree.boxedTree()
            //.setIsFlatData(true)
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
            .setParentIdAccessor(function (data) {
                return data.parentId;
            })
            .setBodyDisplayTextAccessor(function (data) {
                return data.description;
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
                
                vm.buildFilters();
				// event.continue = false;
            })
            .initialize();
            
            // Set tree scale 
            vm.treePlugin.getZoomListener().scaleTo(vm.treePlugin.getSvg(), 1.20);
            
            vm.expandNodes();
            vm.buildFilters();
        }

        vm.init();
    }
})();