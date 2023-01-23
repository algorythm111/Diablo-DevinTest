namespace settings.utilities.lookups.services {

    @Inject("settings.utilities.lookups.services.lookupGateway")
    export class LookupService {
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