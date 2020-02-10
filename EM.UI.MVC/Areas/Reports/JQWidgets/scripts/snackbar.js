Snackbar = (function () {

    /**@enum {number} */
    var type = {
        success: 0,
        danger: 1,
        warning: 2,
        info: 3
    };

    var element;

    /**
     * Create singlton instance
     * */
    function create() {
        if (!element) {
            element = document.createElement('snackbar');
            element.id = 'snackbar';
            document.body.appendChild(element);
        }
    }

    /** Remove from DOM */
    function destroy() {
        if (element) {
            document.body.removeChild(element);
            element = undefined;
        }
    }

    /**
     * Show alert
     * @param {any} text message
     * @param {any} type type
     * @param {any} timeout timeout in milliseconds
     */
    function show(text, type, timeout) {
        create();

        element.className = 'show';
        element.innerHTML = text;

        if (timeout) {
            setTimeout(function () {
                Snackbar.destroy();
            }, timeout);
        }
    }

    function hide() {
        element.className = element.className.replace("show", "");
    }

    /**
     * Show error message
     * @param {any} text error text
     * @param {any} timeout timeout in milliseconds
     */
    function error(text, timeout) {
        show(text, type.error, timeout);
    }

    return {
        error: error,
        destroy: destroy
    };
})();

function myFunction() {
    Snackbar.error('Session timeoutSession timeoutSession timeoutSession timeoutSession timeoutSession timeoutSession timeoutSession timeoutSession timeoutSession timeout');
}