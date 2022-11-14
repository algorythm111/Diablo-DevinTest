namespace util.interfaces {
    (() => {
        class CustomModalTemplateProvider implements ICustomModalTemplateProvider {
            template = `<div class="modal-header">
                            <h3 class="modal-title">{{data.title}}</h3>
                        </div>
                        <div class="modal-body">
                            <span ng-bind-html="data.text | trustHtml"></span>
                        </div>
                        <div class="modal-footer">
                            <button class="btn btn-primary" ng-click="ok()">{{data.ok}}</button>
                            <button class="btn btn-secondary" ng-click="cancel()">{{data.cancel}}</button>
                        </div>`;
        }
        angular.module("util").factory("customModalTemplateProvider", () => new CustomModalTemplateProvider());
    })();
}
