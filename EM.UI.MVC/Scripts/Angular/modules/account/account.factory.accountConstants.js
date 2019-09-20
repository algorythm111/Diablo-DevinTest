(function() {
    angular.module('account').factory('accountConstants', fn);
    function fn() {
        return {
            changePassword: {
                loginUrl: '/EM/Account/Login',
                errorMessage: {
                    passwordDoNotMatch: 'Password does not match.',
                    loginIdRequired: 'Login ID required.',
                    tempPasswordExpired: 'Temporary password has expired.'
                }
            }
        };
    }
})();