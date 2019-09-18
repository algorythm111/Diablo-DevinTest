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
    }]);
})();
