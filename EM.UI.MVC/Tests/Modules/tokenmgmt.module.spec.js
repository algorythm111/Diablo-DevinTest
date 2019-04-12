///<reference path="~/Scripts/ngStorage-master/ngStorage.min.js"/>
///<reference path="~/Scripts/Angular/modules/tokenmgmt/tokenmgmt.module.js"/>
///<reference path="~/Scripts/Angular/modules/tokenmgmt/tokenmgmt.svc.tokenSvc.js"/>
///<reference path="~/Areas/SessionProfile/Angular/sessionProfile.module.js"/>
///<reference path="~/Areas/SessionProfile/Angular/sessionProfile.svc.profileSvc.js"/>
///<reference path="~/Content/bower_components/jasmine-core/lib/jasmine-core/jasmine.js"/>

(function() {
    describe("TokenMgmt Module Spec", function () {
        it('Should verify tokenmgmt loads correctly', function () {
            expect(module("tokenmgmt")).not.toBeNull();
        });
    });
})();
