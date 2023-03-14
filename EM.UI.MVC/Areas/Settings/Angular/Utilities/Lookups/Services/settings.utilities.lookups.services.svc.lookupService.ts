namespace settings.utilities.lookups.services {

    export class LookupService {

        static readonly $inject = ["settings.utilities.lookups.services.lookupGateway"];

        constructor(private gateway: LookupGateway) { }

        // Duplication logic so that it can be injected into other modules safely.
        getlookupListByCategoryId(lookupCategory: LookupCategories): angular.IHttpPromise<ILookupCategory> {
            return this.gateway.getlookupListByCategoryId(lookupCategory)
        }

        saveLookupChanges(lookupCategoryValueDto: ILookupCategoryValueDto): angular.IPromise<ISaveResult> {
            return this.gateway.saveLookupChanges(lookupCategoryValueDto)
        }
    }

    (function () {
        angular.module("settings.utilities.lookups.services")
            .service("settings.utilities.lookups.services.lookupService", LookupService);
    })();
}