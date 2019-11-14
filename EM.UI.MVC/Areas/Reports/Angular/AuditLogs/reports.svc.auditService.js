(function () {

    angular.module("reports.audit").service("auditSvc", svcFn);

    svcFn.$inject = ["auditGatewaySvc", "$state", "uiAlertsService"];
    function svcFn(auditGatewaySvc, $state, uiAlertsService) {
        var vm = this;
        vm.gateway = auditGatewaySvc;
        vm.currentNode = null;
        vm.currentState = null;
        vm.isInitialized = false;
        vm.typeSelected = null;
        vm.tableSelected = null;
        vm.filterValues = {};
        vm.tableTypes = {};
        vm.awardTree = 
        {
            "id": 1,
            "name": "Participant",
            "type": "Root",
            "description": "Participant",
            "tags": "equityholder, participant",
            "table": "ems_equityholder",
            "audit_table": "ah_equityholder",
            "keys": ["equityholderid"],
            "children": [
                {
                    "id": 2,
                    "name": "Restricted Award",
                    "type": "Grant",
                    "description": "Restricted Award",
                    "tags": "grants, awards",
                    "table": "ems_rs_award",
                    "audit_table": "ah_rs_award",
                    "keys": ["rsawardid"],
                    "children": [
                        {
                            "id": 3,
                            "name": "Vesting Schedule",
                            "type": "Vesting Schedule",
                            "description": "Vesting Schedule",
                            "tags": "grants, awards, vesting schedule",
                            "table": "bs__ems_vesting_schedule",
                            "audit_table": "ah_bs_vesting_schedule",
                            "keys": ["vestingscheduleid", "asofdate"],
                            "children": [
                                {
                                    "id": 4,
                                    "name": "Vesting Schedule Segment",
                                    "type": "Vesting Schedule Segment",
                                    "description": "Vesting Schedule Segment",
                                    "tags": "grants, awards, vesting schedule Segment",
                                    "table": "bs__ems_vesting_sched_segment",
                                    "audit_table": "ah_bs_vesting_sched_seg",
                                    "keys": ["trancheid"],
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
                            "table": "ems_rs_award_cancellation",
                            "audit_table": "ah_rs_award_cancellation",
                            "keys": ["rscancellationid"],
                            "children": []
                        },
                        {
                            "id": 6,
                            "name": "Dividend Equivalent",
                            "type": "Dividend Equivalent",
                            "description": "Dividend Equivalent",
                            "tags": "grants, awards, dividend, equivaluent, deu",
                            "table": "bs__ems_dividend",
                            "audit_table": "ah_dividend",
                            "keys": ["securityid", "dividenddate"],
                            "children": []
                        },
                        {
                            "id": 7,
                            "name": "Taxable Events",
                            "type": "Taxable Events",
                            "description": "Taxable Events",
                            "tags": "grants, awards, taxable, events",
                            "table": "ems_rs_taxable_event",
                            "audit_table": "ah_rs_taxable_event",
                            "keys": ["rstaxableeventid"],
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
                    "table": "bs__ems_option_grant",
                    "audit_table": "ah_option_grant",
                    "keys": ["grantid"],
                    "children": [
                        {
                            "id": 9,
                            "name": "Vesting Schedule",
                            "type": "Vesting Schedule",
                            "description": "Vesting Schedule",
                            "tags": "grants, options, vesting schedule",
                            "table": "bs__ems_vesting_schedule",
                            "audit_table": "ah_bs_vesting_schedule",
                            "keys": ["vestingscheduleid", "asofdate"],
                            "children": [
                                {
                                    "id": 10,
                                    "name": "Vesting Schedule Segment",
                                    "type": "Vesting Schedule Segment",
                                    "description": "Vesting Schedule Segment",
                                    "tags": "grants, options, vesting schedule Segment",
                                    "table": "bs__ems_vesting_sched_segment",
                                    "audit_table": "ah_bs_vesting_sched_seg",
                                    "keys": ["trancheid"],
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
                            "table": "ems_option_cancellation",
                            "audit_table": "ah_option_cancellation",
                            "keys": ["transactionid"],
                            "children": []
                        },
                        {
                            "id": 12,
                            "name": "Excercise",
                            "type": "Excercise",
                            "description": "Excercise",
                            "tags": "grants, options, exercise",
                            "table": "bs__ems_stock_option_exercise",
                            "audit_table": "ah_stk_opt_exercise",
                            "keys": ["exerciseid"],
                            "children": []
                        }
                    ]
                }
            ]
        };
        vm.settingTree = {
            "id": 1,
            "name": "Audit",
            "type": "Root",
            "description": "Audit User Info",
            "tags": "Audit",
            "table": "ah_audit",
            "audit_table": "ah_audit",
            "keys": ["userid", "roleid", "company"],
            "children": [
                {
                    "id": 2,
                    "name": "Setting",
                    "type": "Setting",
                    "description": "Setting",
                    "tags": "",
                    "table": "",
                    "audit_table": "",
                    "keys": ["settingid"],
                    "children": []
                }
            ]
        };
        vm.test = [
					{
						"id": 1,
						"name": "Animals",
						"type": "Root",
						"description": "A living organism that feeds on organic matter"
					},
					{
						"id": 2,
						"parentId": 1,
						"name": "Carnivores",
						"type": "Type",
						"description": "Diet consists solely of animal materials"
					},
					{
						"id": 3,
						"parentId": 2,
						"name": "Felidae",
						"type": "Family",
						"description": "Also known as cats"
					},
					{
						"id": 4,
						"parentId": 3,
						"name": "Siamese Cat",
						"type": "Organism",
						"description": "A breed of Asian cat. it has white fur"
					},
					{
						"id": 5,
						"parentId": 3,
						"name": "Javanese Cat",
						"type": "Organism",
						"description": "Domestic breed of cats, of oriental origin"
					},
					{
						"id": 6,
						"parentId": 2,
						"name": "Ursidae",
						"type": "Family",
						"description": "Also known as bears"
					},
					{
						"id": 7,
						"parentId": 6,
						"name": "Polar Bear",
						"type": "Organism",
						"description": "White bear native to the Arctic Circle"
					},
					{
						"id": 8,
						"parentId": 6,
						"name": "Panda Bear",
						"type": "Organism",
						"description": "Spotted bear native to South Central China"
					},
					{
						"id": 9,
						"parentId": 2,
						"name": "Canidae",
						"type": "Family",
						"description": "Also known as dogs"
					},
					{
						"id": 10,
						"parentId": 9,
						"name": "Labradore Retriever",
						"type": "Organism",
						"description": "One of the most popular dog breeds in Canada, UK and USA"
					},
					{
						"id": 11,
						"parentId": 9,
						"name": "Golden Retriever",
						"type": "Organism",
						"description": "Generally friendly, loyal and intelligent breed of dogs"
					},
					{
						"id": 12,
						"parentId": 1,
						"name": "Herbivores",
						"type": "Type",
						"description": "Diet consists solely of plant matter"
					},
					{
						"id": 13,
						"parentId": 12,
						"name": "Bovidae",
						"type": "Family",
						"description": "Also known as cattle or cows",
					},
					{
						"id": 14,
						"parentId": 13,
						"name": "Angus Cattle",
						"type": "Organism",
						"description": "Scottish breed of black cattle"
					},
					{
						"id": 15,
						"parentId": 13,
						"name": "Holstein Friesian Cattle",
						"type": "Organism",
						"description": "Known as the highest-production dairy animals"
					},
					{
						"id": 16,
						"parentId": 12,
						"name": "Equidae",
						"type": "Family",
						"description": "Also known as horses"
					},
					{
						"id": 17,
						"parentId": 16,
						"name": "Barb Horse",
						"type": "Organism",
						"description": "A breed of Northern African horses with high stamina and hardiness. Their generally hot temperament makes it harder to tame."
					},
					{
						"id": 18,
						"parentId": 16,
						"name": "Holsteiner Horse",
						"type": "Organism",
						"description": "One of the oldest of warmblood breeds, tracing back to the 13th century. Originates from Germany"
					},
					{
						"id": 19,
						"parentId": 12,
						"name": "Leporidae",
						"type": "Family",
						"description": "Also known as rabbits"
					},
					{
						"id": 20,
						"parentId": 19,
						"name": "Lionhead rabbit",
						"type": "Organism",
						"description": "Unusual rabbit with a wool mane circling it's head, similar to a lion, hence it's name."
					},
					{
						"id": 21,
						"parentId": 19,
						"name": "Silver Fox Rabbit",
						"type": "Organism",
						"description": "Bred for their meat and unique fur."
					}
				];

        vm.treeTypes = {
            "Award": vm.awardTree,
            "Setting": vm.settingTree,
            //"Test": vm.test
        };

        vm.selectedTreeType = vm.treeTypes["Award"];

        vm.nextStep = function() {
            uiAlertsService.clearAlerts();
            $state.go("Records");
        };

        vm.previousStep = function() {
            uiAlertsService.clearAlerts();
            $state.go("Filters");
        };

        vm.loadColumnDef = function() {
            return vm.gateway.getColumnDefinitions(vm.currentNode.nodeDataItem.data.audit_table);
        };

        vm.loadAuditRecords = function (pageSize, pageNum, filters) {
            return vm.gateway.getAuditRecords(pageSize, pageNum, {
                 TableName: vm.currentNode.nodeDataItem.data.audit_table,
                 JoinInfo: null,
                 Filters: null
            },
            JSON.stringify(filters));
        }

        vm.loadAuditTypes = function() {
            return vm.gateway.getAuditTypes();
        }
    }
})();