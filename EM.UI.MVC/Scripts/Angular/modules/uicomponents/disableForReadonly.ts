namespace uic {
    class DisableForReadonlyDirective {
        private registered: boolean;

        static readonly $inject = ['$scope', '$localStorage'];

        constructor(
            private readonly $scope: ng.IScope,
            private readonly $localStorage: LocalStorageService
        ) {
        }

        public onLink(element: ng.IAugmentedJQuery, attr: ng.IAttributes) {
            this.$scope.$watch(() => {
                if (this.registered) return;
                this.registered = true;
                (this.$scope as any).$$postDigest(() => {
                    this.registered = false;

                    const isReadOnly = this.$localStorage.userProfileLocal.securityLevel < 2;
                    if (isReadOnly) {
                        attr.$set('disabled', true);
                        element.unbind('click');
                    } else {
                        const disabled = this.$scope.$eval(attr.ngDisabled);
                        attr.$set('disabled', disabled);
                    }
                });
            });
        }
    }

    function disableForReadonlyDirective(): ng.IDirective {
        return {
            restrict: 'A', // 'A' - only matches attribute name
            controller: DisableForReadonlyDirective,

            link: (scope: ng.IScope, element: ng.IAugmentedJQuery, attr: ng.IAttributes, ctrl: DisableForReadonlyDirective) => {
                ctrl.onLink(element, attr);
            }
        };
    }

    angular.module('uic').directive('disableForReadonly', disableForReadonlyDirective);
}
