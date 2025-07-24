(function () {
    angular.module("admin.participants")
        .service("participantGatewaySvc", svcFn);

    svcFn.$inject = ["$resource", "gatewaySvc", "$q"];
    function svcFn($resource, gatewaySvc: GatewayService, $q: ng.IQService) {
        var me = this;
        const equityHolderAttributeMappingUrl: string = "/em/api/equityholderattributemapping";
        me.getParticipantListPromise = function (pageSize, pageNum, asOfDate, filters, sort) {
            var participantListResource = gatewaySvc.createResourceWithParams('/em/api/equityholders', { asOfDate: asOfDate, page: pageNum, pageSize: pageSize, filters: filters, sort: sort });
            return participantListResource.query().$promise;
        };

        me.bulkUpdate = function (dto) {
            var bulkUpdatePromise = gatewaySvc.createResource('/EM/api/equityholders');
            return bulkUpdatePromise.set(dto).$promise;
        }

        me.getOptions = function () {
            var getOptionsResource = gatewaySvc.createResource('/EM/api/equityholder/options');
            return getOptionsResource.query().$promise;
        }

        // history retrieval

        me.getCompensationSourceHistory = function (equityHolderId) {
            var getCompensationSourceResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/compensationsources', { id: equityHolderId });
            return getCompensationSourceResource.query().$promise;
        }

        me.getParticipantAttributeHistory = function (equityHolderId, attributeId) {
            const getCompensationSourceResource = gatewaySvc.createResourceWithParams(`${equityHolderAttributeMappingUrl}/:equityHolderId/histories/:attributeId`, { equityHolderId: equityHolderId, attributeId: attributeId });
            return getCompensationSourceResource.query().$promise;
        }

        me.updatePAHistory = function (historyUpdates) {
            const updateCompensationSourceResource = gatewaySvc.createResourceWithParams(equityHolderAttributeMappingUrl);
            return updateCompensationSourceResource.update(historyUpdates).$promise;
        }

        me.deletePAHistory = function (mappingId, historyIds) {
            const deleteCompensationSourceResource = gatewaySvc.createResourceWithParams(`${equityHolderAttributeMappingUrl}/:mappingId/delete`, { mappingId: mappingId });
            return deleteCompensationSourceResource.set(historyIds).$promise;
        }
        me.getParticipantAttributesForAutocomplete = function () {
            const getPAMappingPromise = gatewaySvc.createResource(equityHolderAttributeMappingUrl);
            return getPAMappingPromise.query().$promise;
        }

        me.getCitizenHistory = function (equityHolderId) {
            var getCitizenshipResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/citizenship', { id: equityHolderId });
            return getCitizenshipResource.query().$promise;
        }

        me.getParticipantAdvisor = function (equityHolderId) {
            var getParticipantAdvisorResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:equityHolderId/advisor', { equityHolderId: equityHolderId });
            return getParticipantAdvisorResource.query().$promise;
        }

        me.getExerciseTaxTreatmentHistory = function (equityHolderId) {
            var getExerciseTaxTreatmentResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/exercisetaxtreatment', { id: equityHolderId });
            return getExerciseTaxTreatmentResource.query().$promise;
        }

        me.getHomeCountryHistory = function (equityHolderId) {
            var getHomeCountryResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/homecountry', { id: equityHolderId });
            return getHomeCountryResource.query().$promise;
        }

        me.getHostCountryHistory = function (equityHolderId) {
            var getHostCountryResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/hostcountry', { id: equityHolderId });
            return getHostCountryResource.query().$promise;
        }

        me.getExpatriateTaxStatusHistory = function (equityHolderId) {
            var getExpatriateTaxStatusResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/expatriatetaxstatus', { id: equityHolderId });
            return getExpatriateTaxStatusResource.query().$promise;
        }

        me.getRelationshipHistory = function (equityHolderId) {
            var getRelationshipResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/relationship', { id: equityHolderId });
            return getRelationshipResource.query().$promise;
        }

        me.getHireDateHistory = function (equityHolderId) {
            var getHireDateResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/hiredate', { id: equityHolderId });
            return getHireDateResource.query().$promise;
        }

        me.getTerminationDateHistory = function (equityHolderId) {
            var getTerminationDateResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/terminationdate', { id: equityHolderId });
            return getTerminationDateResource.query().$promise;
        }

        me.getTerminationTypeHistory = function (equityHolderId) {
            var getTerminationTypeResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/terminationtype', { id: equityHolderId });
            return getTerminationTypeResource.query().$promise;
        }

        me.getStatusHistory = function (equityHolderId) {
            var getStatusResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/status', { id: equityHolderId });
            return getStatusResource.query().$promise;
        }

        me.getBlackoutInsiderHistory = function (equityHolderId) {
            var getBlackoutInsiderResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/blackoutinsider', { id: equityHolderId });
            return getBlackoutInsiderResource.query().$promise;
        }

        me.getIsOfficerHistory = function (equityHolderId) {
            var getIsOfficerResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/officer', { id: equityHolderId });
            return getIsOfficerResource.query().$promise;
        }

        me.getIsSection16InsiderHistory = function (equityHolderId) {
            var getIsSection16InsiderResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/section16insider', { id: equityHolderId });
            return getIsSection16InsiderResource.query().$promise;
        }

        me.getIsNamedExecutiveHistory = function (equityHolderId) {
            var getIsNamedExecutiveResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/namedexecutive', { id: equityHolderId });
            return getIsNamedExecutiveResource.query().$promise;
        }

        me.getIsOver10PercentOwnerHistory = function (equityHolderId) {
            var getIsOver10PercentOwnerResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/over10owner', { id: equityHolderId });
            return getIsOver10PercentOwnerResource.query().$promise;
        }

        me.getIsDirectorHistory = function (equityHolderId) {
            var getIsDirectorResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/director', { id: equityHolderId });
            return getIsDirectorResource.query().$promise;
        }

        me.getTitleHistory = function (equityHolderId) {
            var getTitleResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/title', { id: equityHolderId });
            return getTitleResource.query().$promise;
        }

        me.getDepartmentHistory = function (equityHolderId) {
            var getDepartmentResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/department', { id: equityHolderId });
            return getDepartmentResource.query().$promise;
        }

        me.getBranchHistory = function (equityHolderId) {
            var getBranchResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/branch', { id: equityHolderId });
            return getBranchResource.query().$promise;
        }

        me.getSectionHistory = function (equityHolderId) {
            var getSectionResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/section', { id: equityHolderId });
            return getSectionResource.query().$promise;
        }

        me.getSubsidiaryHistory = function (equityHolderId) {
            var getSubsidiaryResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/subsidiary', { id: equityHolderId });
            return getSubsidiaryResource.query().$promise;
        }

        me.getAnnualSalaryHistory = function (equityHolderId) {
            var getAnnualSalaryResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/annualsalary', { id: equityHolderId });
            return getAnnualSalaryResource.query().$promise;
        }

        me.getTaxGroupHistory = (equityHolderId: number) => {
            const resource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/taxgroup', { id: equityHolderId });
            return resource.query().$promise;
        };

        me.getTaxEntityCodeHistory = function (equityHolderId) {
            var getTaxEntityCodeResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/taxentitycode', { id: equityHolderId });
            return getTaxEntityCodeResource.query().$promise;
        }

        me.getExperienceGroupHistory = function (equityHolderId) {
            var getExperienceGroupResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/experiencegroup', { id: equityHolderId });
            return getExperienceGroupResource.query().$promise;
        }

        me.getResidenceAddressHistory = function (equityHolderId) {
            var getResidenceAddressResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/residenceaddress', { id: equityHolderId });
            return getResidenceAddressResource.query().$promise;
        }

        me.getBusinessAddressHistory = function (equityHolderId) {
            var getBusinessAddressResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/businessaddress', { id: equityHolderId });
            return getBusinessAddressResource.query().$promise;
        }
        me.getMobilityAddressHistory = function (equityHolderId) {
            var getMobilityAddressResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/mobilityaddress', { id: equityHolderId });
            return getMobilityAddressResource.query().$promise;
        }

        // history updates

        me.updateCompensationSourceHistory = function (equityHolderId, asOfDate, identifier) {
            var updateCompensationSourceResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/compensationsources', { id: equityHolderId, asOfDate: asOfDate, newIdentifier: identifier });
            return updateCompensationSourceResource.update().$promise;
        }

        me.updateCitizenHistory = function (equityHolderId, asOfDate, identifier) {
            var updateCitizenshipResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/citizenship', { id: equityHolderId, asOfDate: asOfDate, newIdentifier: identifier });
            return updateCitizenshipResource.update().$promise;
        }

        me.updateExerciseTaxTreatmentHistory = function (equityHolderId, asOfDate, identifier) {
            var updateExerciseTaxTreatmentResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/exercisetaxtreatment', { id: equityHolderId, asOfDate: asOfDate, newIdentifier: identifier });
            return updateExerciseTaxTreatmentResource.update().$promise;
        }

        me.updateHomeCountryHistory = function (equityHolderId, asOfDate, identifier) {
            var updateHomeCountryResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/homecountry', { id: equityHolderId, asOfDate: asOfDate, newIdentifier: identifier });
            return updateHomeCountryResource.update().$promise;
        }

        me.updateHostCountryHistory = function (equityHolderId, asOfDate, identifier) {
            var updateHostCountryResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/hostcountry', { id: equityHolderId, asOfDate: asOfDate, newIdentifier: identifier });
            return updateHostCountryResource.update().$promise;
        }

        me.updateExpatriateTaxStatusHistory = function (equityHolderId, asOfDate, identifier) {
            var updateExpatriateTaxStatusResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/expatriatetaxstatus', { id: equityHolderId, asOfDate: asOfDate, newIdentifier: identifier });
            return updateExpatriateTaxStatusResource.update().$promise;
        }

        me.updateRelationshipHistory = function (equityHolderId, asOfDate, identifier) {
            var updateRelationshipResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/relationship', { id: equityHolderId, asOfDate: asOfDate, newIdentifier: identifier });
            return updateRelationshipResource.update().$promise;
        }

        me.updateHireDateHistory = function (equityHolderId, asOfDate) {
            var updateHireDateResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/hiredate', { id: equityHolderId, asOfDate: asOfDate });
            return updateHireDateResource.update().$promise;
        }

        me.updateTerminationDateHistory = function (equityHolderId, asOfDate) {
            var updateTerminationDateResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/terminationdate', { id: equityHolderId, asOfDate: asOfDate });
            return updateTerminationDateResource.update().$promise;
        }

        me.updateTerminationTypeHistory = function (equityHolderId, asOfDate, identifier) {
            var updateTerminationTypeResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/terminationtype', { id: equityHolderId, asOfDate: asOfDate, newIdentifier: identifier });
            return updateTerminationTypeResource.update().$promise;
        }

        me.updateStatusHistory = function (equityHolderId, asOfDate, identifier) {
            var updateStatusResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/status', { id: equityHolderId, asOfDate: asOfDate, newIdentifier: identifier });
            return updateStatusResource.update().$promise;
        }

        me.updateBlackoutInsiderHistory = function (equityHolderId, asOfDate, identifier) {
            var updateBlackoutInsiderResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/blackoutinsider', { id: equityHolderId, asOfDate: asOfDate, newIdentifier: identifier });
            return updateBlackoutInsiderResource.update().$promise;
        }

        me.updateIsOfficerHistory = function (equityHolderId, asOfDate, identifier) {
            var updateIsOfficerResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/officer', { id: equityHolderId, asOfDate: asOfDate, newIdentifier: identifier });
            return updateIsOfficerResource.update().$promise;
        }

        me.updateIsSection16InsiderHistory = function (equityHolderId, asOfDate, identifier) {
            var updateIsSection16InsiderResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/section16insider', { id: equityHolderId, asOfDate: asOfDate, newIdentifier: identifier });
            return updateIsSection16InsiderResource.update().$promise;
        }

        me.updateIsNamedExecutiveHistory = function (equityHolderId, asOfDate, identifier) {
            var updateIsNamedExecutiveResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/namedexecutive', { id: equityHolderId, asOfDate: asOfDate, newIdentifier: identifier });
            return updateIsNamedExecutiveResource.update().$promise;
        }

        me.updateIsOver10PercentOwnerHistory = function (equityHolderId, asOfDate, identifier) {
            var updateIsOver10PercentOwnerResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/over10owner', { id: equityHolderId, asOfDate: asOfDate, newIdentifier: identifier });
            return updateIsOver10PercentOwnerResource.update().$promise;
        }

        me.updateIsDirectorHistory = function (equityHolderId, asOfDate, identifier) {
            var updateIsDirectorResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/director', { id: equityHolderId, asOfDate: asOfDate, newIdentifier: identifier });
            return updateIsDirectorResource.update().$promise;
        }

        me.updateTitleHistory = function (equityHolderId, asOfDate, identifier) {
            var updateTitleResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/title', { id: equityHolderId, asOfDate: asOfDate, newIdentifier: identifier });
            return updateTitleResource.update().$promise;
        }

        me.updateDepartmentHistory = function (equityHolderId, asOfDate, identifier) {
            var updateDepartmentResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/department', { id: equityHolderId, asOfDate: asOfDate, newIdentifier: identifier });
            return updateDepartmentResource.update().$promise;
        }

        me.updateBranchHistory = function (equityHolderId, asOfDate, identifier) {
            var updateBranchResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/branch', { id: equityHolderId, asOfDate: asOfDate, newIdentifier: identifier });
            return updateBranchResource.update().$promise;
        }

        me.updateSectionHistory = function (equityHolderId, asOfDate, identifier) {
            var updateSectionResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/section', { id: equityHolderId, asOfDate: asOfDate, newIdentifier: identifier });
            return updateSectionResource.update().$promise;
        }

        me.updateSubsidiaryHistory = function (equityHolderId, asOfDate, identifier) {
            var updateSubsidiaryResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/subsidiary', { id: equityHolderId, asOfDate: asOfDate, newIdentifier: identifier });
            return updateSubsidiaryResource.update().$promise;
        }

        me.updateAnnualSalaryHistory = function (equityHolderId, asOfDate, newSalary) {
            var updateAnnualSalaryResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/annualsalary', { id: equityHolderId, asOfDate: asOfDate, salary: newSalary });
            return updateAnnualSalaryResource.update().$promise;
        }

        me.updateTaxGroupHistory = (equityHolderId: number, asOfDate, lookupId: number) => {
            const resource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/taxgroup', { id: equityHolderId, asOfDate: asOfDate, newIdentifier: lookupId });
            return resource.update().$promise;
        };

        me.updateTaxEntityCodeHistory = function (equityHolderId, asOfDate, identifier) {
            var updateTaxEntityCodeResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/taxentitycode', { id: equityHolderId, asOfDate: asOfDate, newIdentifier: identifier });
            return updateTaxEntityCodeResource.update().$promise;
        }

        me.updateExperienceGroupHistory = function (equityHolderId, asOfDate, identifier) {
            var updateExperienceGroupResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/experiencegroup', { id: equityHolderId, asOfDate: asOfDate, newIdentifier: identifier });
            return updateExperienceGroupResource.update().$promise;
        }

        me.updateResidenceAddressHistory = function (equityHolderId, item) {
            var updateResidenceAddressResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/residenceaddress', { id: equityHolderId });
            return updateResidenceAddressResource.update(item).$promise;
        }

        me.updateBusinessAddressHistory = function (equityHolderId, item) {
            var updateBusinessAddressResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/businessaddress', { id: equityHolderId });
            return updateBusinessAddressResource.update(item).$promise;
        }

        me.updateMobilityAddressHistory = function (equityHolderId, item, oldAsOfDate) {
            var updateMobilityAddressResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/mobilityaddress', { id: equityHolderId, oldAsOfDate: oldAsOfDate });
            return updateMobilityAddressResource.update(item).$promise;
        }

        me.saveBrokerageInformation = function (equityHolderId, item) {
            const saveBrokerageInformationResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/advisor', { id: equityHolderId });
            return saveBrokerageInformationResource.update(item).$promise;
        }

        me.saveLongSharesInformation = function (equityHolderId, item) {
            const saveBrokerageInformationResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/longshares', { id: equityHolderId });
            return saveBrokerageInformationResource.update(item).$promise;
        }

        // delete history items

        me.deleteCompensationSourceHistory = function (equityHolderId, asOfDate) {
            var deleteCompensationSourceResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/compensationsources', { id: equityHolderId, asOfDate: asOfDate });
            return deleteCompensationSourceResource.delete().$promise;
        }

        me.deleteCitizenHistory = function (equityHolderId, asOfDate) {
            var deleteCitizenshipResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/citizenship', { id: equityHolderId, asOfDate: asOfDate });
            return deleteCitizenshipResource.delete().$promise;
        }

        me.deleteExerciseTaxTreatmentHistory = function (equityHolderId, asOfDate) {
            var deleteExerciseTaxTreatmentResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/exercisetaxtreatment', { id: equityHolderId, asOfDate: asOfDate });
            return deleteExerciseTaxTreatmentResource.delete().$promise;
        }

        me.deleteHomeCountryHistory = function (equityHolderId, asOfDate) {
            var deleteHomeCountryResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/homecountry', { id: equityHolderId, asOfDate: asOfDate });
            return deleteHomeCountryResource.delete().$promise;
        }

        me.deleteHostCountryHistory = function (equityHolderId, asOfDate) {
            var deleteHostCountryResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/hostcountry', { id: equityHolderId, asOfDate: asOfDate });
            return deleteHostCountryResource.delete().$promise;
        }

        me.deleteExpatriateTaxStatusHistory = function (equityHolderId, asOfDate) {
            var deleteExpatriateTaxStatusResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/expatriatetaxstatus', { id: equityHolderId, asOfDate: asOfDate });
            return deleteExpatriateTaxStatusResource.delete().$promise;
        }

        me.deleteRelationshipHistory = function (equityHolderId, asOfDate) {
            var deleteRelationshipResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/relationship', { id: equityHolderId, asOfDate: asOfDate });
            return deleteRelationshipResource.delete().$promise;
        }

        me.deleteHireDateHistory = function (equityHolderId, asOfDate) {
            var deleteHireDateResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/hiredate', { id: equityHolderId, asOfDate: asOfDate });
            return deleteHireDateResource.delete().$promise;
        }

        me.deleteTerminationDateHistory = function (equityHolderId, asOfDate) {
            var deleteTerminationDateResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/terminationdate', { id: equityHolderId, asOfDate: asOfDate });
            return deleteTerminationDateResource.delete().$promise;
        }

        me.deleteTerminationTypeHistory = function (equityHolderId, asOfDate) {
            var deleteTerminationTypeResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/terminationtype', { id: equityHolderId, asOfDate: asOfDate });
            return deleteTerminationTypeResource.delete().$promise;
        }

        me.deleteStatusHistory = function (equityHolderId, asOfDate) {
            var deleteStatusResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/status', { id: equityHolderId, asOfDate: asOfDate });
            return deleteStatusResource.delete().$promise;
        }

        me.deleteBlackoutInsiderHistory = function (equityHolderId, asOfDate) {
            var deleteBlackoutInsiderResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/blackoutinsider', { id: equityHolderId, asOfDate: asOfDate });
            return deleteBlackoutInsiderResource.delete().$promise;
        }

        me.deleteIsOfficerHistory = function (equityHolderId, asOfDate) {
            var deleteIsOfficerResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/officer', { id: equityHolderId, asOfDate: asOfDate });
            return deleteIsOfficerResource.delete().$promise;
        }

        me.deleteIsSection16InsiderHistory = function (equityHolderId, asOfDate) {
            var deleteIsSection16InsiderResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/section16insider', { id: equityHolderId, asOfDate: asOfDate });
            return deleteIsSection16InsiderResource.delete().$promise;
        }

        me.deleteIsNamedExecutiveHistory = function (equityHolderId, asOfDate) {
            var deleteIsNamedExecutiveResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/namedexecutive', { id: equityHolderId, asOfDate: asOfDate });
            return deleteIsNamedExecutiveResource.delete().$promise;
        }

        me.deleteIsOver10PercentOwnerHistory = function (equityHolderId, asOfDate) {
            var deleteIsOver10PercentOwnerResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/over10owner', { id: equityHolderId, asOfDate: asOfDate });
            return deleteIsOver10PercentOwnerResource.delete().$promise;
        }

        me.deleteIsDirectorHistory = function (equityHolderId, asOfDate) {
            var deleteIsDirectorResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/director', { id: equityHolderId, asOfDate: asOfDate });
            return deleteIsDirectorResource.delete().$promise;
        }

        me.deleteTitleHistory = function (equityHolderId, asOfDate) {
            var deleteTitleResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/title', { id: equityHolderId, asOfDate: asOfDate });
            return deleteTitleResource.delete().$promise;
        }

        me.deleteDepartmentHistory = function (equityHolderId, asOfDate) {
            var deleteDepartmentResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/department', { id: equityHolderId, asOfDate: asOfDate });
            return deleteDepartmentResource.delete().$promise;
        }

        me.deleteBranchHistory = function (equityHolderId, asOfDate) {
            var deleteBranchResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/branch', { id: equityHolderId, asOfDate: asOfDate });
            return deleteBranchResource.delete().$promise;
        }

        me.deleteSectionHistory = function (equityHolderId, asOfDate) {
            var deleteSectionResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/section', { id: equityHolderId, asOfDate: asOfDate });
            return deleteSectionResource.delete().$promise;
        }

        me.deleteSubsidiaryHistory = function (equityHolderId, asOfDate) {
            var deleteSubsidiaryResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/subsidiary', { id: equityHolderId, asOfDate: asOfDate });
            return deleteSubsidiaryResource.delete().$promise;
        }

        me.deleteAnnualSalaryHistory = function (equityHolderId, asOfDate) {
            var deleteAnnualSalaryResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/annualsalary', { id: equityHolderId, asOfDate: asOfDate });
            return deleteAnnualSalaryResource.delete().$promise;
        }

        me.deleteTaxGroupHistory = (equityHolderId: number, asOfDate) => {
            const resource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/taxgroup', { id: equityHolderId, asOfDate: asOfDate });
            return resource.delete().$promise;
        };

        me.deleteTaxEntityCodeHistory = function (equityHolderId, asOfDate) {
            var deleteTaxEntityCodeResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/taxentitycode', { id: equityHolderId, asOfDate: asOfDate });
            return deleteTaxEntityCodeResource.delete().$promise;
        }

        me.deleteExperienceGroupHistory = function (equityHolderId, asOfDate) {
            var deleteExperienceGroupResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/experiencegroup', { id: equityHolderId, asOfDate: asOfDate });
            return deleteExperienceGroupResource.delete().$promise;
        }

        me.deleteResidenceAddressHistory = function (equityHolderId, asOfDate) {
            var deleteResidenceAddressResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/residenceaddress', { id: equityHolderId, asOfDate: asOfDate });
            return deleteResidenceAddressResource.delete().$promise;
        }

        me.deleteBusinessAddressHistory = function (equityHolderId, asOfDate) {
            var deleteBusinessAddressResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/businessaddress', { id: equityHolderId, asOfDate: asOfDate });
            return deleteBusinessAddressResource.delete().$promise;
        }
        me.deleteMobilityAddressHistory = function (equityHolderId, asOfDate) {
            var deleteMobilityAddressResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/mobilityaddress', { id: equityHolderId, asOfDate: asOfDate });
            return deleteMobilityAddressResource.delete().$promise;
        }
        // regular stuff

        me.getParticipant = function (equityHolderId, asOfDate) {
            var getParticipantResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id', { id: equityHolderId, asOfDate: asOfDate }, false);
            return getParticipantResource.query().$promise;
        }

        me.updateParticipant = function (equityHolder, applyRetirementDatetoAllGrants, applyTaxRetirementDatetoAllGrants) {
            var updateParticipantResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id', { id: equityHolder.id, applyRetirementDatetoAllGrants: applyRetirementDatetoAllGrants, applyTaxRetirementDatetoAllGrants: applyTaxRetirementDatetoAllGrants }, false);
            return updateParticipantResource.update(equityHolder).$promise;
        }

        me.createParticipant = function (equityHolder) {
            var createParticipantResource = gatewaySvc.createResource('/EM/api/equityholder');
            return createParticipantResource.set(equityHolder).$promise;
        }

        me.deleteParticipant = function (equityHolderId) {
            var deleteParticipantResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id', { id: equityHolderId }, false);
            return deleteParticipantResource.delete().$promise;
        }

        me.deleteParticipants = function (equityHolderIds) {
            return gatewaySvc.createDeleteWithBody(`/EM/api/equityholder`, equityHolderIds);
        }

        me.getCompensationHistory = function (equityHolderId) {
            var getCompensationResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/compensation', { id: equityHolderId });
            return getCompensationResource.query().$promise;
        }

        me.getTaxDistributions = function (equityHolderId) {
            var getTaxDistResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/taxDistributions', { id: equityHolderId });
            return getTaxDistResource.query().$promise.then(response => {
                for (var taxDist of response.data) {
                    taxDist.distributionDate = new Date(taxDist.distributionDate);
                }

                return response;
            });
        }

        me.createTaxDistribution = function (equityHolderId, taxDistribution) {
            var createTaxDistResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/taxDistributions', { id: equityHolderId });
            return createTaxDistResource.set(taxDistribution).$promise;
        }

        me.updateTaxDistribution = function (equityHolderId, taxDistribution) {
            var updateTaxDistResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/taxDistributions');
            return updateTaxDistResource.update({ id: equityHolderId }, taxDistribution).$promise;
        }

        me.deleteTaxDistributions = function (equityHolderId, taxDistributionIds) {
            var deleteTaxDistsResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/taxDistributions/delete', { id: equityHolderId });
            return deleteTaxDistsResource.set(taxDistributionIds).$promise;
        }

        me.getTaxWithholdingHistory = function (equityHolderId) {
            var getTaxResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/taxwithholding', { id: equityHolderId });
            return getTaxResource.query().$promise;
        }

        me.getTaxItemList = function () {
            var getTaxItemsResource = gatewaySvc.createResource('/EM/api/tax/items');
            return getTaxItemsResource.query().$promise;
        }

        me.getSimpleTaxItemList = function () {
            var getTaxItemsResource = gatewaySvc.createResource('/EM/api/tax/simpleitems');
            return getTaxItemsResource.query().$promise;
        }

        me.saveTaxWithholding = function (equityHolderId, withholding, columnField, oldValue) {
            var saveResrouce = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/taxwithholding', { id: equityHolderId, columnField: columnField, oldValue: oldValue }, false);
            return saveResrouce.set(withholding).$promise;
        }

        me.deleteTaxWithholding = function (withholdingId, equityHolderId, taxYear, ytdAmount) {
            var deleteTaxWithholdingResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:withholdingId/taxwithholding', { withholdingId: withholdingId, equityHolderId: equityHolderId, taxYear: taxYear, ytdAmount: ytdAmount }, false);
            return deleteTaxWithholdingResource.delete().$promise;
        }

        me.saveCompensationEntry = function (equityHolderId, comp) {
            var saveResrouce = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/compensation', { id: equityHolderId }, false);
            return saveResrouce.set(comp).$promise;
        }

        me.getEquityholderReport = function (equityHolderId, asOfDate) {
            var saveResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/report/:id/:asofdate', { id: equityHolderId, asofdate: asOfDate }, false);
            return saveResource.query().$promise;
        }

        me.getActiveIsoCount = function (equityHolderId) {
            var getActiveIsoCountResource = gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/activeiso', { id: equityHolderId });
            return getActiveIsoCountResource.query().$promise;
        }

        me.getLookUpCategoryValues = function (categoryId: number, searchText?: string, limit?: number) {
            var getLookUpCategoryValuesPromise = gatewaySvc.createResourceWithParams('/EM/api/lookup/category/:id', { id: categoryId });
            return getLookUpCategoryValuesPromise.query({ searchText: searchText, limit: limit }).$promise;
        }

        me.getIsFeatureEnabled = function (featureCode) {
            var apiResource = gatewaySvc.createResourceWithParams(
                '/EM/api/featureflags/isfeatureenabled', { featureCode: featureCode }, false);
            var getPromise = apiResource.query().$promise;
            return getPromise;
        }

        me.getAllGrantsList = function (pageSize: number, grantsLoaded: number, awardsLoaded: number, asOfDate: Date, filters: uic.types.IFilters, sort: uic.types.ISort, loadAll: boolean) {
            const resource = gatewaySvc.createResourceWithParams('/em/api/awards', {
                pageSize: pageSize, grantsLoaded: grantsLoaded, awardsLoaded: awardsLoaded,
                asOfDate: asOfDate, filters: filters, sort: sort, loadAll: loadAll
            });
            return resource.query().$promise;
        }

        me.deleteContact = function (id: number) {
            const url = "/em/api/companycontacts/:id";
            const resourse = gatewaySvc.createResourceWithParams(url, { id: id });
            return resourse.delete().$promise;
        }
    };

})();