(function () {
    angular
    .module("userprofile", ["gateway", "ngStorage", "ngMaterial"])
    .config(["$mdThemingProvider", $mdThemingProvider => {
        const nonce = (document.querySelector('meta[name="CSP_NONCE"]'))?.content;
        nonce && $mdThemingProvider.setNonce(nonce);
    }]);
})();

