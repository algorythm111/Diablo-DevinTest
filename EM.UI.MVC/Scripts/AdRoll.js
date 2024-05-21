adroll_adv_id = "U3AICQ4CKNCCTLXTOWNOVT";
adroll_pix_id = "AXTJUQBPRRE5LE4YPQRCVK";
(function () {
    var oldonload = window.onload;
    window.onload = function () {
        __adroll_loaded = true;
        var scr = document.createElement("script");
        if (window.CSP_NONCE) scr.setAttribute("nonce", window.CSP_NONCE);
        var host = (("https:" == document.location.protocol) ? "https://s.adroll.com" : "http://a.adroll.com");
        scr.setAttribute('async', 'true');
        scr.type = "text/javascript";
        scr.src = host + "/j/roundtrip.js";
        ((document.getElementsByTagName('head') || [null])[0] ||
              document.getElementsByTagName('script')[0].parentNode).appendChild(scr);
        if (oldonload) { oldonload() } 
    };
} ());
