Snackbar = (function () {
    /**@type {HTMLElement} */
    var element;

    /**@type {number} */
    var timeoutId;

    /**
     * Create singlton instance
     * */
    function create() {
        if (!element) {
            element = document.createElement('snackbar');

            element.addEventListener("click", function () {
                destroy();
            });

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
     * @param {string} text message
     * @param {('danger'|'success'|'warnnig'|'info')} type type
     * @param {number} [timeout] timeout in milliseconds
     */
    function show(text, type, timeout) {
        create();

        element.className = 'snackbar-show snackbar-' + type;
        element.innerHTML = text;

        if (timeoutId) {
            clearTimeout(timeoutId);
        }

        if (timeout) {
            timeoutId = setTimeout(function () {
                Snackbar.destroy();
            }, timeout);
        }
    }

    function hide() {
        if (element) {
            element.className = element.className.replace('snackbar-show', '');
        }
    }

    /**
     * Show danger message
     * @param {string} text message
     * @param {number} [timeout] timeout in milliseconds
     */
    function danger(text, timeout) {
        show(text, 'danger', timeout);
    }

    /**
     * Show warning message
     * @param {string} text message
     * @param {number} [timeout] timeout in milliseconds
     */
    function warning(text, timeout) {
        show(text, 'warning', timeout);
    }

    /**
     * Show info message
     * @param {any} text message
     * @param {number} [timeout] timeout in milliseconds
     */
    function info(text, timeout) {
        show(text, 'info', timeout);
    }

    /**
     * Show success message
     * @param {string} text message
     * @param {number} [timeout] timeout in milliseconds
     */
    function success(text, timeout) {
        show(text, 'success', timeout);
    }

    return {
        show: show,
        hide: hide,
        success: success,
        info: info,
        warning: warning,
        danger: danger,
        destroy: destroy
    };
})();