(function () {
    angular.module('nav').service('searchSvc', svcFn);

    svcFn.$inject = ["searchGatewaySvc", "$q", "$localStorage", "profileState"];
    function svcFn(searchGatewaySvc, $q, $localStorage, profileState) {
        var vm = this;
        vm.gateway = searchGatewaySvc;
        vm.currentResults = [];
        vm.isLoading = false;
        vm.noResultsFound = false;
        vm.profileState = profileState;

        vm.search = function (text, roleId) {
            if (roleId == undefined) {
                roleId = vm.profileState.storage.roleId;
            }
            text = text.replace(/\s+/g, ' ').trim();

            vm.isLoading = true;
            vm.currentResults = [];
            var promises = [];

            var equityholdersPromise = vm.gateway.getSearchEquityholderPromise(text);
            var reportsPromise = vm.gateway.getSearchReportPromise(text);
            promises.push(equityholdersPromise);
            promises.push(reportsPromise);

            if (roleId !== 23) {
                var rsPromise = vm.gateway.getSearchRSPromise(text);
                var optionsPromise = vm.gateway.getSearchOptionPromise(text);
                promises.push(rsPromise);
                promises.push(optionsPromise);

                if ($localStorage.userProfileLocal.capTableAnalyticsEnabled) {
                    var analyticsReportsPromise = vm.gateway.getSearchAnalyticsReportPromise(text);
                    promises.push(analyticsReportsPromise);
                }
            }


            var deferredValue = $q.defer();
            var maxResults = 80;
            var actualResults = 0;
            $q.all(promises)
                .then(function (results) {
                    var searchResults = [];
                    results[1].data.forEach(function (item) {
                        if (actualResults < maxResults) {
                            if (item.id === "FORM3921" || item.id === "FORM3922") 
                                item.destUrl = "/em/Reports/LaunchFormReport/" + item.id;
                             else
                                item.destUrl = "/em/Reports/LaunchReport/" + item.id;
                            searchResults.push(item);
                            actualResults = actualResults + 1;
                        }
                    });
                    results[0].data.forEach(function (item) {
                        if (actualResults < maxResults) {
                            item.destUrl = '/em/Administration/Participants/Detail/' + item.id;
                            searchResults.push(item);
                            actualResults = actualResults + 1;
                        }
                    });
                    if (roleId !== 23) {
                        results[2].data.forEach(function (item) {
                            if (actualResults < maxResults) {
                                item.destUrl = '/em/Administration/Grants/Detail/' + item.typeInfo + '/' + item.id;
                                searchResults.push(item);
                                actualResults = actualResults + 1;
                            }
                        });
                        results[3].data.forEach(function (item) {
                            if (actualResults < maxResults) {
                                item.destUrl = '/em/Administration/Grants/Detail/' + item.typeInfo + '/' + item.id;
                                searchResults.push(item);
                                actualResults = actualResults + 1;
                            }
                        });
                        if ($localStorage.userProfileLocal.capTableAnalyticsEnabled) {
                            results[4].data.forEach(function (item) {
                                if (actualResults < maxResults) {
                                    item.destUrl = '/em/Administration/Analytics/OutcomeScenario#/Reports';
                                    searchResults.push(item);
                                    actualResults = actualResults + 1;
                                }
                            });
                        }
                    }

                    deferredValue.resolve(searchResults);
                });

            return deferredValue.promise;
        }

    }
})();