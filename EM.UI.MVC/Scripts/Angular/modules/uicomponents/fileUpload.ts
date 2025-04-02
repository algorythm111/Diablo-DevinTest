(function () {

    'use strict';

    angular.module("uic").directive('fileUpload', directiveFunction);

    directiveFunction.$inject = [];

    function directiveFunction() {
        var directiveTemplateUrl = "/em/Scripts/Angular/modules/uicomponents/fileUpload.template.html";

        var Controller = function ($scope) {

            this.$onInit = () => {};

            var currentFileExtension;
            var mostRecentValidFile;

            var vm = this;
            vm.fileBuffer = null;
            vm.fileMessage = "No file chosen";

            vm.getAcceptString = function () {
                if (vm.acceptedTypes && vm.acceptedTypes.length > 0) {
                    return vm.acceptedTypes.map(function (type) {
                        return '.' + type;
                    }).join(',');
                }
                return '';
            };

            $scope.$on('fileLoaded', function (event, args) {

                currentFileExtension = args.extension.toLowerCase();

                // null, undefined, [] will fail
                if (vm.acceptedTypes && vm.acceptedTypes.length > 0 && vm.acceptedTypes.indexOf(currentFileExtension) === -1) {

                    var fileMessage = "Only accept ";
                    vm.acceptedTypes.forEach(function(type) {
                        fileMessage += "." + type + " ";
                    });
                    vm.loadedFile = null;
                    vm.fileMessage = fileMessage;

                } else if (angular.isDefined(vm.asElement) && vm.asElement) {

                    vm.loadedFile = { theFile: args.elementFile };

                } else {

                    vm.loadedFile = args.file;
                }
                mostRecentValidFile = vm.loadedFile;
                $scope.$apply();
            });

            $scope.$watch(function () {
                return vm.acceptedTypes;
            }, function (newAcceptedTypes, oldAcceptedTypes) {

                if (newAcceptedTypes &&
                    newAcceptedTypes.length > 0 &&
                    newAcceptedTypes.indexOf(currentFileExtension) === -1) {

                    var fileMessage = "Only accept ";
                    newAcceptedTypes.forEach(function(type) {
                        fileMessage += "." + type + " ";
                    });

                    vm.loadedFile = null;
                    vm.fileMessage = fileMessage;
                } else {
                    vm.loadedFile = mostRecentValidFile;
                }

            });

        }

        return {
            restrict: 'E',
            controller: ["$scope", Controller],
            scope: {
                loadedFile: '=', //required null object. Please pass in a variable/model with null. When a file is loaded successfully, the variable will hold the file in 8 bit unsigned integers.
                acceptedTypes: '=?', //optional array. When nothing or empty array is passed to this option, it accepts all file types.
                asElement: '=?', //optional boolean. Should the file be returned as an html element representation. 
                customClass: '@?' //optional string. Should be a class name.
            },
            controllerAs: 'vm',
            bindToController: true,
            templateUrl: directiveTemplateUrl
        }
    }

    angular.module("uic").directive('bindFile', function () {
        return {
            require: "ngModel",
            restrict: 'A',
            link: function ($scope, el, attrs, ngModel) {
                el.bind('change', function (event) {
                    var file = (event.target as unknown as HTMLInputElement).files[0];
                    var reader = new FileReader();
                    reader.onload = function () {

                        var extension = file.name.split('.').pop();
                        var arrayBuffer = this.result as ArrayBuffer

                        var array = new Uint8Array(arrayBuffer);

                        $scope.$emit('fileLoaded', { file: array, extension: extension, elementFile: event.target });

                    }
                    reader.readAsArrayBuffer((this as unknown as HTMLInputElement).files[0]);

                    ngModel.$setViewValue(file);
                    $scope.$apply();
                });
            }
        };
    });

})();