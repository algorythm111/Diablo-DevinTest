(function () {
    angular.module('reports.audit').controller('auditLogsCtrl', ctrlFn);

    ctrlFn.$inject = ["$scope", "$localStorage"];

    function ctrlFn($scope, $localStorage) {
        var me = this;
        var treePlugin = new d3.mitchTree.boxedTree()
            .setData({
				"id": 1,
                "name": "ParentTest1",
				"type": "Root",
				"description": "Test Description 1",
                "children": [
                    {
						"id": 2,
						"name": "Child1Level1",
						"type": "Type",
						"description": "Test child 1",
						"children": [
							{
								"id": 3,
								"name": "ChildLevel2",
								"type": "Family",
								"description": "Test child 3"
                            }
                        ]
                    },
                    {
						"id": 4,
                        "name": "Child2Level1",
						"type": "Type",
						"description": "Test child 2",
                        "children": []
					}
                ]
            })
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
            .initialize();
        treePlugin.getZoomListener().scaleTo(treePlugin.getSvg(), 0.5);


		// @todo we may switch to the API I have partially set up. For now this will be used 
        var tempHierarchy = {
            name: "ParentTest1",
            table: "",
            children: [
                {
                    name: "ChildTest1",
                    table: "",
					children: []
                },
                {
                    name: "ChildTest2",
                    table: "",
					children: []
                }
            ]
        }
    }

})();