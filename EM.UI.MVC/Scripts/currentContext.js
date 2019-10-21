var currentContext = (function () {
    var current = "";
    return {
        set: function (location) {
            //console.log('current location: ' + location);
            current = location;
        },
        get: function () {
            return current;
        },
        go: function (roleid) {
            if (roleid === 23 || roleid === 550794 || roleid === 550793 || roleid === 550792 || roleid === 30766) //ESPP roles should take to different help pages
            {
                MadCap.OpenHelp(current.replace(/\./g, "_"), null, null, null, window.location.origin + "/em/help_espp");
            }
            else
            {
                MadCap.OpenHelp(current.replace(/\./g, "_"), null, null, null, window.location.origin + "/em/help");
            }

        }
    };
})();