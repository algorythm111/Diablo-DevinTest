namespace util.interfaces {
    (() => {

        class UiMessageProvider implements IUiMessageProvider {

            ActiveLotsWarning = 'Some selected transaction(s) is associated with queued, pending, or active long shares lots. The lots must be deleted first to complete this action.';
            AwardsWithActiveLotsWarning = 'Some selected grant(s) are associated with queued, pending, or active long share lots. The lots must be deleted first to complete this action.';
        }

        angular.module("util").factory("uiMessageProvider", () => new UiMessageProvider());

    })();
}
