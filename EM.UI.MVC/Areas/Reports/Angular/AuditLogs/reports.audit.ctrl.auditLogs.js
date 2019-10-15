(function () {
    angular.module('reports.audit').controller('auditLogsCtrl', ctrlFn);

    ctrlFn.$inject = ["$scope", "$localStorage"];

    var tempHierarchy = {
        "id": 1,
        "name": "Participant",
        "type": "Root",
        "description": "Participant",
        "tags": "equityholder, participant",
        "children": [
            {
                "id": 2,
                "name": "Restricted Award",
                "type": "Grant",
                "description": "Restricted Award",
                "tags": "grants, awards",
                "children": [
                    {
                        "id": 3,
                        "name": "Vesting Schedule",
                        "type": "Vesting Schedule",
                        "description": "Vesting Schedule",
                        "tags": "grants, awards, vesting schedule",
                        "children": [
                            {
                                "id": 4,
                                "name": "Vesting Schedule Segment",
                                "type": "Vesting Schedule Segment",
                                "description": "Vesting Schedule Segment",
                                "tags": "grants, awards, vesting schedule Segment",
                                "children": []
                            }
                        ]
                    },
                    {
                        "id": 5,
                        "name": "Award Cancellations",
                        "type": "Award Cancellations",
                        "description": "Award Cancellations",
                        "tags": "grants, awards, cancellations",
                        "children": []
                    },
                    {
                        "id": 6,
                        "name": "Dividend Equivalent",
                        "type": "Dividend Equivalent",
                        "description": "Dividend Equivalent",
                        "tags": "grants, awards, dividend, equivaluent, deu",
                        "children": []
                    },
                    {
                        "id": 7,
                        "name": "Taxable Events",
                        "type": "Taxable Events",
                        "description": "Taxable Events",
                        "tags": "grants, awards, taxable, events",
                        "children": []
                    }
                ]
            },
            {
                "id": 8,
                "name": "Options",
                "type": "Grant",
                "description": "Options",
                "tags": "grants, options",
                "children": [
                    {
                        "id": 9,
                        "name": "Vesting Schedule",
                        "type": "Vesting Schedule",
                        "description": "Vesting Schedule",
                        "tags": "grants, options, vesting schedule",
                        "children": [
                            {
                                "id": 10,
                                "name": "Vesting Schedule Segment",
                                "type": "Vesting Schedule Segment",
                                "description": "Vesting Schedule Segment",
                                "tags": "grants, options, vesting schedule Segment",
                                "children": []
                            }
                        ]
                    },
                    {
                        "id": 11,
                        "name": "Options Cancellations",
                        "type": "Options Cancellations",
                        "description": "Options Cancellations",
                        "tags": "grants, options, cancellations",
                        "children": []
                    },
                    {
                        "id": 12,
                        "name": "Excercise",
                        "type": "Excercise",
                        "description": "Excercise",
                        "tags": "grants, options, exercise",
                        "children": []
                    }
                ]
            }
        ]
    };

    function ctrlFn($scope, $localStorage) {
        var me = this;
        var treePlugin = new d3.mitchTree.boxedTree()
            .setData(tempHierarchy)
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
    }

})();