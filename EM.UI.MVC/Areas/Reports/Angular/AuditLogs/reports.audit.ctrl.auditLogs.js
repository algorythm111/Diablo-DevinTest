(function () {
    angular.module('reports.audit').controller('auditLogsCtrl', ctrlFn);

    ctrlFn.$inject = ["$scope", "$localStorage", "$uibModal"];

    function ctrlFn($scope, $localStorage, $uibModal) {
        var me = this;
        me.awardTree = {
            "id": 1,
            "name": "Audit",
            "type": "Root",
            "description": "Audit User Info",
            "tags": "Audit",
            "table": "ah_user",
            "audit_table": "ah_user",
            "primary_keys": ["userid", "roleid", "company"],
            "children": [
                {
                    "id": 2,
                    "name": "Participant",
                    "type": "Participant",
                    "description": "Participant",
                    "tags": "equityholder, participant",
                    "table": "ems_equityholder",
                    "audit_table": "ah_equityholder",
                    "primary_keys": ["equityholderid"],
                    "children": [
                        {
                            "id": 3,
                            "name": "Restricted Award",
                            "type": "Grant",
                            "description": "Restricted Award",
                            "tags": "grants, awards",
                            "table": "ems_rs_award",
                            "audit_table": "ah_rs_award",
                            "primary_keys": ["rsawardid"],
                            "children": [
                                {
                                    "id": 4,
                                    "name": "Vesting Schedule",
                                    "type": "Vesting Schedule",
                                    "description": "Vesting Schedule",
                                    "tags": "grants, awards, vesting schedule",
                                    "table": "bs__ems_vesting_schedule",
                                    "audit_table": "ah_bs_vesting_schedule",
                                    "primary_keys": ["vestingscheduleid", "asofdate"],
                                    "children": [
                                        {
                                            "id": 5,
                                            "name": "Vesting Schedule Segment",
                                            "type": "Vesting Schedule Segment",
                                            "description": "Vesting Schedule Segment",
                                            "tags": "grants, awards, vesting schedule Segment",
                                            "table": "bs__ems_vesting_sched_segment",
                                            "audit_table": "ah_bs_vesting_sched_seg",
                                            "primary_keys": ["trancheid"],
                                            "children": []
                                        }
                                    ]
                                },
                                {
                                    "id": 6,
                                    "name": "Award Cancellations",
                                    "type": "Award Cancellations",
                                    "description": "Award Cancellations",
                                    "tags": "grants, awards, cancellations",
                                    "table": "ems_rs_award_cancellation",
                                    "audit_table": "ah_rs_award_cancellation",
                                    "primary_keys": ["rscancellationid"],
                                    "children": []
                                },
                                {
                                    "id": 7,
                                    "name": "Dividend Equivalent",
                                    "type": "Dividend Equivalent",
                                    "description": "Dividend Equivalent",
                                    "tags": "grants, awards, dividend, equivaluent, deu",
                                    "table": "bs__ems_dividend",
                                    "audit_table": "ah_dividend",
                                    "primary_keys": ["securityid", "dividenddate"],
                                    "children": []
                                },
                                {
                                    "id": 8,
                                    "name": "Taxable Events",
                                    "type": "Taxable Events",
                                    "description": "Taxable Events",
                                    "tags": "grants, awards, taxable, events",
                                    "table": "ems_rs_taxable_event",
                                    "audit_table": "ah_rs_taxable_event",
                                    "primary_keys": ["rstaxableeventid"],
                                    "children": []
                                }
                            ]
                        },
                        {
                            "id": 9,
                            "name": "Options",
                            "type": "Grant",
                            "description": "Options",
                            "tags": "grants, options",
                            "table": "bs__ems_option_grant",
                            "audit_table": "ah_option_grant",
                            "primary_keys": ["grantid"],
                            "children": [
                                {
                                    "id": 10,
                                    "name": "Vesting Schedule",
                                    "type": "Vesting Schedule",
                                    "description": "Vesting Schedule",
                                    "tags": "grants, options, vesting schedule",
                                    "table": "bs__ems_vesting_schedule",
                                    "audit_table": "ah_bs_vesting_schedule",
                                    "primary_keys": ["vestingscheduleid", "asofdate"],
                                    "children": [
                                        {
                                            "id": 11,
                                            "name": "Vesting Schedule Segment",
                                            "type": "Vesting Schedule Segment",
                                            "description": "Vesting Schedule Segment",
                                            "tags": "grants, options, vesting schedule Segment",
                                            "table": "bs__ems_vesting_sched_segment",
                                            "audit_table": "ah_bs_vesting_sched_seg",
                                            "primary_keys": ["trancheid"],
                                            "children": []
                                        }
                                    ]
                                },
                                {
                                    "id": 12,
                                    "name": "Options Cancellations",
                                    "type": "Options Cancellations",
                                    "description": "Options Cancellations",
                                    "tags": "grants, options, cancellations",
                                    "table": "ems_option_cancellation",
                                    "audit_table": "ah_option_cancellation",
                                    "primary_keys": ["transactionid"],
                                    "children": []
                                },
                                {
                                    "id": 13,
                                    "name": "Excercise",
                                    "type": "Excercise",
                                    "description": "Excercise",
                                    "tags": "grants, options, exercise",
                                    "table": "bs__ems_stock_option_exercise",
                                    "audit_table": "ah_stk_opt_exercise",
                                    "primary_keys": ["exerciseid"],
                                    "children": []
                                }
                            ]
                        }
                    ]
                }
            ]
        };
        me.settingTree = {
            "id": 1,
            "name": "Audit",
            "type": "Root",
            "description": "Audit User Info",
            "tags": "Audit",
            "table": "ah_user",
            "audit_table": "ah_user",
            "primary_keys": ["userid", "roleid", "company"],
            "children": [
                {
                    "id": 2,
                    "name": "Setting",
                    "type": "Setting",
                    "description": "Setting",
                    "tags": "",
                    "table": "",
                    "audit_table": "",
                    "primary_keys": [""],
                    "children": []
                }
            ]
        };
        me.treeTypes = {
            "Award": me.awardTree,
            "Setting": me.settingTree
        };
        me.oldVal = -1;
        me.currentNode = null;
        me.selectedTreeType = me.treeTypes["Award"];

        me.treePlugin = new d3.mitchTree.boxedTree()
            .setData(me.awardTree)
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
                if (event.nodeDataItem.data.id === me.oldVal) {
                    $("#audit-Container").find('.node.selected').off("dblclick")
                        .on("dblclick", function () {
                            me.filterBuildModal(event);
                        });
                } else {
                    me.oldVal = event.nodeDataItem.data.id;
                }
                me.currentNode = event;
            })
            .initialize();

        me.treePlugin.getZoomListener().scaleTo(me.treePlugin.getSvg(), 1.20);

        me.filterBuildModal = function () {
            var modalInstance = $uibModal.open({
                templateUrl: '/em/Areas/Reports/Angular/AuditLogs/reports.audit.modal.auditFilters.html',
                controller: 'auditFiltersController',
                controllerAs: 'ctrl',
                size: "lg",
                scope: $scope,
                resolve: {
                    event: me.currentNode
                }
            });
            modalInstance.result.then(function (result) {
                return;
            });
        }

        me.updateTreeType = function () {
            me.treePlugin.setData(me.selectedTreeType).initialize();
            me.treePlugin.getZoomListener().scaleTo(me.treePlugin.getSvg(), 1.20);
        }
    }

})();