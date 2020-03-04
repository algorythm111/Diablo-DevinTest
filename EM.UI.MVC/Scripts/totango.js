if (userProfile) {

    if (userProfile.enableTotango) {
        // 152506 is Certent Admin Services
        if (userProfile["channelPartnerId"] === 152506 || !userProfile["certentEmployee"]) {
            useTotango = true;
        }
    }

}

if (userProfile && useTotango) {
    var productIds = {
        EMSADM: 312, // em.certent.com
        ECHO: 317,
        ECHOW: 319,
        ECHOM: 1923,
        ECHOQ: 1924,
        QAINTMAN: 312,
        QAHFWEEKLY: 312,
        QAWEBMAN: 312
    }

    var productId = productIds[userProfile["defaultSchema"]];
    var totango_tmp_stack = [];
    var totango_options = {
        service_id: "SP-25461-01",                    // your unique Totango service id is SP-25461-01. Don't change this. 
        user: {
            id: userProfile["userId"],
            name: userProfile["userName"],
            email: userProfile["userEmail"],
            role: userProfile["roleName"],
            contact_organization: userProfile["companyName"]
        },
        account: {
            id: productId + "-" + userProfile["companyId"], // 312 is for "EMP: Equity Management"
            parent_id: "EM Pillar - " + userProfile["companyId"]
        },
        module: "",
        tracker_name: ""
    };

    (function () {
        var tracker_name = window.totango_options.tracker_name || "totango"; window.totango_tmp_stack = []; window[tracker_name] = { go: function () { return -1; }, setAccountAttributes: function () { }, identify: function () { }, track: function (t, o, n, a) { window.totango_tmp_stack.push({ activity: t, module: o, org: n, user: a }); return -1; } };
        var e = document.createElement('script'); e.type = 'text/javascript'; e.async = true;
        e.src = ('https:' == document.location.protocol ? 'https://' : 'http://') + 'tracker.totango.com/totango3.js';
        var s = document.getElementsByTagName('script')[0]; s.parentNode.insertBefore(e, s);
    })();
};

var totangoModules = {
    dashboard: "Dashboard",
    grant: "Grants",
    participant: "Participants",
    report: "Reports",
    setting: "Settings"
}

