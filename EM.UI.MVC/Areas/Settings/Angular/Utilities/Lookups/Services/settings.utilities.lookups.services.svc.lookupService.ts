namespace settings.utilities.lookups.services {
    (function () {
        angular.module("settings.utilities.lookups.services")
            .service("settings.utilities.lookups.services.lookupService", [
                "settings.utilities.lookups.services.lookupGateway",
                (gateway) => new LookupService(gateway)
            ]);

        class LookupService implements ILookupGateway {
            constructor(private gateway: ILookupGateway) { }

            // Duplication logic so that it can be injected into other modules safely.
            getlookupListByCategoryId(lookupCategory: LookupCategories): angular.IHttpPromise<ILookupCategory> {
                return this.gateway.getlookupListByCategoryId(lookupCategory)
            }

            saveLookupChanges(lookupCategoryValueDto: ILookupCategoryValueDto): angular.IPromise<ISaveResult> {
                return this.gateway.saveLookupChanges(lookupCategoryValueDto)
            }
        }

    })();
}