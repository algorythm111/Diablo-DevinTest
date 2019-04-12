(function () {
    angular.module('util').factory('hotKeysService', function() {
        $scope.ctrlDown = false;
        $scope.ctrlKey = 17, $scope.vKey = 86, $scope.cKey = 67;

        $scope.keyDownFunc = function ($event) {
            if ($scope.ctrlDown && ($event.keyCode == $scope.cKey)) {
                alert('Ctrl + C pressed');
            } else if ($scope.ctrlDown && ($event.keyCode == $scope.vKey)) {
                alert('Ctrl + V pressed');
            } else if ($scope.ctrlDown && String.fromCharCode($event.which).toLowerCase() == 's') {
                $event.preventDefault();
                alert('Ctrl + S pressed');
            }
        };         

        return {
            registerHotKeys: function ($scope, $event, $window) {
                angular.element($window).bind("keyup", function ($event) {
                    if ($event.keyCode == $scope.ctrlKey)
                        $scope.ctrlDown = false;
                    $scope.$apply();
                });

                angular.element($window).bind("keydown", function ($event) {
                    if ($event.keyCode == $scope.ctrlKey)
                        $scope.ctrlDown = true;
                    $scope.$apply();
                });
            }
        };
    });
})();