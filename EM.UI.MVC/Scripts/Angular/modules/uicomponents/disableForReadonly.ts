namespace uic {
    class DisableForReadonlyDirective {
        private registered: boolean;

        static readonly $inject = ['$scope', 'profileState'];

        constructor(
            private readonly $scope: ng.IScope,
            private readonly profileState: ProfileState
        ) {
        }

        public onLink(element: ng.IAugmentedJQuery, attr: ng.IAttributes) {
            this.$scope.$watch(() => {
                if (this.registered) return;
                this.registered = true;
                (this.$scope as any).$$postDigest(() => {
                    this.registered = false;
                    const isReadOnly = this.profileState.securityLevel < 2;
                    attr.$set('disabled', isReadOnly);
                    if (isReadOnly) {
                        element.unbind('click');
                    }
                });
            });
        }
    }

    function disableForReadonlyDirective(): ng.IDirective {
        return {
            restrict: 'A', // 'A' - only matches attribute name

            controller: DisableForReadonlyDirective,
            controllerAs: 'vm',

            link: (scope: ng.IScope, element: ng.IAugmentedJQuery, attr: ng.IAttributes, ctrl: DisableForReadonlyDirective) => {
                ctrl.onLink(element, attr);
            }
        };
    }

    angular.module('uic').directive('disableForReadonly', disableForReadonlyDirective);
}
