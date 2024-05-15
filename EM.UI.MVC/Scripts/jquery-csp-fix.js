// This code will fix CSP for Angular v1, preventing it to add scripts and styles without nonce
var meta = document.querySelector('meta[name="CSP_NONCE"]');
var nonce = meta && meta.content;
var prependRef = jQuery.fn.prepend;

// jQuery fn to add nonce attr in STYLES and SCRIPTS elements
jQuery.fn.addNonceAttr = function() {
    if (this.length === 1 && ["SCRIPT", "STYLE"].includes(this[0].nodeName)) {
        this.attr('nonce', nonce);
    }
    return this;
};

// replace jQuery.prepend.fn to add nonce before inserting elem into the DOM
nonce && jQuery.fn.extend({
    prepend: function(elem) {
        var $elem = $(elem).addNonceAttr();
        return prependRef.call(this, $elem);
    }
});