(function() {
    angular.module('util').config([function() {
        String.prototype.capitalize = function () {
            // this is a super-duper-mega cool solution for capitalizing the words
            // BUT, IE doesn't support the arrow functions (yet, Dec 2016) and basically breaks the whole solution.
            // so I'm commenting this out and replacing it with an underscorejs solution.
            // Alas, I hope I uncomment this out in the near (ha!) future.
            //return (allWords) ? // if all words
            //   this.split(' ').map(word => word.capitalize()).join(' ') : //break down phrase to words then  recursive calls until capitalizing all words
            //   this.charAt(0).toUpperCase() + this.slice(1); // if allWords is undefined , capitalize only the first word , mean the first char of the whole string

            return _.map(this.split(' '), function (word) {
                return word.charAt(0).toUpperCase() + word.slice(1);
            }).join(' ');
        };

        /**
         * Determines if two string values are equal ignoring case and any leading or trailing whitespace.
         * @param {string} value the value to compare.
         * @returns {boolean} true if the values are equal; otherwise, false.
         */
        String.prototype.equalsIgnoreCase = function(value) {
            if (typeof value === "string") {
                return this.toString().trim().toLowerCase() === value.trim().toLowerCase();
            }
            return this === value;
        };

        Array.prototype.clean = function () {
            return this.filter(function (n) { return n; });
        };

        Number.prototype.pad = function (length) {
            var str = '' + this;
            while (str.length < length) {
                str += '0' + str;
            }
            return str * 1;
        };

        Number.isInteger = Number.isInteger || function (value) {
            return typeof value === 'number' &&
                isFinite(value) &&
                Math.floor(value) === value;
        };

        Date.prototype.formatMMDDYYYY = function () {
            return (this.getMonth() + 1) +
            "/" + this.getDate() +
            "/" + this.getFullYear();
        }

        if (!String.prototype.endsWith) {
            String.prototype.endsWith = function (searchString, position) {
                var subjectString = this.toString();
                if (typeof position !== 'number' || !isFinite(position) || Math.floor(position) !== position || position > subjectString.length) {
                    position = subjectString.length;
                }
                position -= searchString.length;
                var lastIndex = subjectString.lastIndexOf(searchString, position);
                return lastIndex !== -1 && lastIndex === position;
            };
        }

        //.find() polyfill from https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Array/find#Polyfill
        if (!Array.prototype.find) {
            Object.defineProperty(Array.prototype, 'find', {
                value: function (predicate) {
                    // 1. Let O be ? ToObject(this value).
                    if (this == null) {
                        throw new TypeError('"this" is null or not defined');
                    }

                    var o = Object(this);

                    // 2. Let len be ? ToLength(? Get(O, "length")).
                    var len = o.length >>> 0;

                    // 3. If IsCallable(predicate) is false, throw a TypeError exception.
                    if (typeof predicate !== 'function') {
                        throw new TypeError('predicate must be a function');
                    }

                    // 4. If thisArg was supplied, let T be thisArg; else let T be undefined.
                    var thisArg = arguments[1];

                    // 5. Let k be 0.
                    var k = 0;

                    // 6. Repeat, while k < len
                    while (k < len) {
                        // a. Let Pk be ! ToString(k).
                        // b. Let kValue be ? Get(O, Pk).
                        // c. Let testResult be ToBoolean(? Call(predicate, T, « kValue, k, O »)).
                        // d. If testResult is true, return kValue.
                        var kValue = o[k];
                        if (predicate.call(thisArg, kValue, k, o)) {
                            return kValue;
                        }
                        // e. Increase k by 1.
                        k++;
                    }

                    // 7. Return undefined.
                    return undefined;
                },
                configurable: true,
                writable: true
            });
        }
    }]);
})();
