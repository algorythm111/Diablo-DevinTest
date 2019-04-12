(function () {
    angular.module("settings.esppforfeiturepercentage").service("settingsEsppForfeiturePercentageService", svcFn);

    svcFn.$inject = ["settingsEsppForfeiturePercentageGateway", "$q"];

    function svcFn(settingsEsppForfeiturePercentageGateway, $q) {
        var me = this;
        me.forfeitureExpPctId = 0;
        me.isInitialized = { intialized: false };
        me.esppForfeiturePercentageList = {};
        me.validationContext = {};

        me.gateway = settingsEsppForfeiturePercentageGateway;

        me.isLoading = true; // spinner

        me.massageOptionsData = function (data) {
            Object.keys(data).forEach(function (typeOfOption) {
                var optionsArr = data[typeOfOption];
                var optionValues = [];
                optionsArr.forEach(function (option) {
                    var key = Object.keys(option)[0];
                    var value = option[key];
                    optionValues.push({
                        id: key,
                        value: value
                    });
                });
                data[typeOfOption] = optionValues;
            });
            return data;
        }
        //api calls
        me.deleteEsppForfeiturePercentage = function (forfeitureExpPctId) {
            return me.gateway.deleteEsppForfeiturePercentagePromise(forfeitureExpPctId);
        }

        me.getEsppForfeiturePercentageList = function () {
            return me.gateway.getEsppForfeiturePercentageListPromise();
        }

        me.updateEsppForfeiturePercentage = function (forfeiturePercent) {
            return me.gateway.updateEsppForfeiturePercentagePromise(forfeiturePercent);
        }

        me.createEsppForfeiturePercentage = function(forfeiturePercent) {
            return me.gateway.createEsppForfeiturePercentagePromise(forfeiturePercent);
        }

        me.getForfeitureOptions = function() {
            return me.gateway.getForfeitureOptionsPromise();
        }
        me.getEsppForfeiturePercentage = function (forfeitureExpPctId) {
            return me.gateway.getEsppForfeiturePercentagePromise(forfeitureExpPctId);
        }
    }
})();