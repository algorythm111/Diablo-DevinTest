(function () {
    angular.module('uic').service('validationService', validationServiceFn);

    function validationServiceFn() {
        var me = this;

        me.setFormDirty = function (form) {
            if (!angular.isUndefined(form)) {
                angular.forEach(form.$error, function (type) {
                    angular.forEach(type, function (field) {
                        field.$setDirty();
                        field.$validate();
                    });
                });
            }
            return form;
        }

        me.setFieldDirty = function (field) {
            field.$setDirty();
            field.$validate();
        }

        me.setFormPristine = function (form) {
            if (!angular.isUndefined(form)) {
                form.$setPristine();
            }
            return form;
        }
    }

})();