if (userProfile) {
    if (userProfile["showChat"]) {
        useContivio = true;
    }
}


if (userProfile && useContivio) {

    (function() {
        var e = document.createElement('script');
        e.type = 'text/javascript';
        e.async = true;
        e.src = ('https:' == document.location.protocol ? 'https://' : 'http://') +
            'uschat1.contivio.com/uschat2/ContivioChatPlugin.js';
        var s = document.getElementsByTagName('script')[0];
        s.parentNode.insertBefore(e, s);
    })();

}