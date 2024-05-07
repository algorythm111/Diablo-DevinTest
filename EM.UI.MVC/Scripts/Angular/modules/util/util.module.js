(function () {
    angular
        .module("util", [])
        .config(["$mdThemingProvider", $mdThemingProvider => {
            // add nonce to mdTheme if it exists
            const nonce = (document.querySelector('meta[name="CSP_NONCE"]'))?.content;
            nonce && $mdThemingProvider.setNonce(nonce);
        }]);
})();