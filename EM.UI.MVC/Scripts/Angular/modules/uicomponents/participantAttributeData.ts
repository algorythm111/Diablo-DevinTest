module uic {
    import IModalService = ng.ui.bootstrap.IModalService;

    const ParticipantAttributeDataDirective = function ($scope: IListPageScope,$uibModal: IModalService): void {       

        this.participantAttribute = (data) => {

            const modalInstance = $uibModal.open({
                controller: "settingsUtilParticpantAttributeControllerDir",
                controllerAs: "ctrl",
                resolve: {
                    filterPopupTitle: () => this.filterPopupTitle,
                    attributeslist: () => this.attributeslist,
                    participantAttrPopUpEditMode: () => data === "edit",
                    categories: () => this.categories,
                    isCreatingNew: () => this.isnewrule,
                    participantAttributesCopy: () => this.attributeslistcopy,
                    getselectedcategoryvalues: () => this.getselectedcategoryvalues
                },
                scope: $scope,
                size: "lg",
                templateUrl: "/em/Scripts/Angular/modules/uicomponents/participantAttributePopUp.html"
            });

            modalInstance.result.then((result) => {
                this.attributeslist = result.participantAttributes;
                this.attributesjsonpayload = result.participantAttributeDetails;                
            });
        };

    }

    uicModule.directive("participantAttributedata",
        (): ng.IDirective => {
            const directive = {
                controller: [
                    "$scope",
                    "$uibModal",
                    ParticipantAttributeDataDirective
                ],
                controllerAs: "vm",
                bindToController: true,
                restrict: "E",
                scope: {
                    filterPopupTitle: "=?filterPopupTitle",
                    attributeslist: "=attributeslist",
                    enablepopupeditview: "=enablepopupeditview",
                    categories: "=?categories",
                    isnewrule: "=?isnewrule",
                    attributeslistcopy: "=?attributeslistcopy",
                    attributesjsonpayload: "=?attributesjsonpayload",
                    textboxrows: "=textboxrows",
                    toresize: "=toresize",
                    getselectedcategoryvalues: "&?getselectedcategoryvalues",
                    ruleuid: "=?ruleuid",
                    performanceresize: "=?performanceresize",
                    showpreview: "=?showpreview"
                },
                templateUrl: "/em/Scripts/Angular/modules/uicomponents/participantAttributeData.html"
            };

            return directive;
        }
    );
}
