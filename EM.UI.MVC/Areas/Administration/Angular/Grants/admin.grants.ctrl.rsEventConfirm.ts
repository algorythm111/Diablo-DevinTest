namespace admin.grants {
    (function () {

        class GrantsRsEventConfirmController implements ng.IController {

            constructor(private eventType: string, private processedType: string, private eventsProcessed: number, private rsuDeferralsProcessed: number, private securityIssuesProcessed: number, private showingExtraInfo: boolean, private isPiu: boolean) {
            }

            okAndRedirect = () => { 
                window.location.href = '/em/Administration/Transactions/Index#/Transactions';
               }
        }

        angular.module("admin.grants")
            .controller('adminGrantsRSEventConfirmController', ["eventType", "processedType", "eventsProcessed", "rsuDeferralsProcessed", "securityIssuesProcessed", "showingExtraInfo", "isPiu",
                (eventType, processedType, eventsProcessed, rsuDeferralsProcessed, securityIssuesProcessed, showingExtraInfo, isPiu) => new GrantsRsEventConfirmController(eventType, processedType, eventsProcessed, rsuDeferralsProcessed, securityIssuesProcessed, showingExtraInfo, isPiu)]);
         
    })();
}