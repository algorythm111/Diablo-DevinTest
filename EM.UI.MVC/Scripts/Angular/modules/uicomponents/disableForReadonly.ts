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

                    const isReadOnly = this.profileState.isReadOnly;
                    const disabled = isReadOnly || this.$scope.$eval(attr.ngDisabled) as boolean;

                    if (element.parent().attr('role') === 'menuitem') {
                        element.parent().toggleClass('disabled', disabled);
                    }
                    attr.$set('disabled', disabled);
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
