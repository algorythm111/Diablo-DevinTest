(function () {
    'use strict';
    angular.module('uic').run(runFunc);

    runFunc.$inject = ["$templateCache", "$sessionStorage","$http"];
    function runFunc($templateCache, $sessionStorage,$http) {

        // setup session (NOT Local) storage for the templates. Local storage will require versioning!
        if ($sessionStorage['templateSessionStorage'] == null) {
            $sessionStorage['templateSessionStorage'] = {};
        }
        var storage = $sessionStorage['templateSessionStorage'];

        //Commented out becuase preloading was causing these html pages to get flagged by the Qualys scan with clickjacking risk. 
        //preloadTemplate('listpage.template.html', './../Scripts/Angular/modules/uicomponents/listpage.template.html', storage, $http, $templateCache);
        //preloadTemplate('customcolumns.template.html', './../Scripts/Angular/modules/uicomponents/customcolumns.template.html', storage, $http, $templateCache);
        //preloadTemplate('datePickerInput.template.html', './../Scripts/Angular/modules/uicomponents/datePickerInput.template.html', storage, $http, $templateCache);
        //preloadTemplate('actionsdropdown.template.html', './../Scripts/Angular/modules/uicomponents/actionsdropdown.template.html', storage, $http, $templateCache);
    };

    function preloadTemplate(templateKey, templateUrl, storage, $http, $templateCache) {
        var template = storage[templateKey];
        if (!template) {
            $http.get(templateUrl).then(function (response) {
                template = response.data;
                storage[templateKey] = template;
                $templateCache.put(templateKey, template);
            });
        } else {
            $templateCache.put(templateKey, template);
        }
    }

})();