namespace settings.utilities {
    export class GrantAttributeGatewayService {

        private grantAttributeUrl: string = '/em/api/grantattribute';
        private readonly LogiReportUrl: string = '/em/api/reports/logi';
        private readonly LogiSourceUrl: string = '/em/api/logi/Datasource';

        public static readonly $inject = ['gatewaySvc'];

        constructor(private gatewaySvc: GatewayService) {

        }

        //Methods: Public
        getGrantAttributes() {
            const getGrantAttributesPromise = this.gatewaySvc.createResource(this.grantAttributeUrl);
            return getGrantAttributesPromise.query().$promise;
        }
        createGrantAttribute = function (grantAttribute) {
            const createGrantAttributePromise = this.gatewaySvc.createResource(this.grantAttributeUrl);
            return createGrantAttributePromise.set(grantAttribute).$promise;
        }

        deleteGrantAttribute = function (grantAttributeId) {
            const deleteGrantAttributePromise = this.gatewaySvc.createResourceWithParams(this.grantAttributeUrl, { id: grantAttributeId });
            return deleteGrantAttributePromise.delete().$promise;
        }

        updateGrantAttributeOrder = function (grantAttributesReorderList: IGrantAttributeUpdateDisplayOrder[]): IPromise<ISaveResult>  {
            return this.gatewaySvc.createResourceWithParams(this.grantAttributeUrl + "/displayorder").update(grantAttributesReorderList).$promise
        }

        getGrantAttributeById(grantAttributeId) {
            const getParticipantAttributePromise = this.gatewaySvc.createResourceWithParams(this.grantAttributeUrl +"/id", { id: grantAttributeId });
            return getParticipantAttributePromise.query().$promise;
        }

        updateGrantAttribute(grantAttribute) {
            const updateGrantAttributePromise = this.gatewaySvc.createResourceWithParams(this.grantAttributeUrl + "/:id");
            return updateGrantAttributePromise.update(grantAttribute).$promise;
        }
        isAttributeUsedInLogi = function (attributeName) {
            const isAttributeUsedInLogiPromise = this.gatewaySvc.createResourceWithParams(this.LogiReportUrl + "/checkAttributeExist", { attributeName: attributeName });
            return isAttributeUsedInLogiPromise.query().$promise;
        }
        refreshCubeAndSource = function (attributeName, isAdded) {
            const refreshCubeAndSourcePromise = this.gatewaySvc.createResourceWithParams(this.LogiSourceUrl + "/:attributeName/refreshCube/:isAdded/:isParticipantAttribute", { attributeName: attributeName, isAdded: isAdded, isParticipantAttribute: false });
            return refreshCubeAndSourcePromise.set().$promise;
        }

    }
    angular.module('settings.util')
        .service('grantAttributeGatewaySvc', GrantAttributeGatewayService);
}