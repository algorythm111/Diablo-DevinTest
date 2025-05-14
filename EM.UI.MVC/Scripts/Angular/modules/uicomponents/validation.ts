angular.module('uic').factory('inputValModifier', [
    () => {

        let addValidationStateIcons = false;

        const reset = (el): void => {

            angular.forEach(el.find('i'),
                spanEl => {
                    spanEl = angular.element(spanEl);
                    if (spanEl.hasClass('error-msg') ||
                        spanEl.hasClass('form-control-feedback') ||
                        spanEl.hasClass('control-feedback')) {
                        spanEl.remove();
                    }
                });

            el.removeClass('has-success has-error has-feedback');
        };

        const insertAfter = (referenceNode, newNode) => {
            referenceNode[0].parentNode.insertBefore(newNode[0], referenceNode[0].nextSibling);
        };

        const findWithClassElementDesc = (el, klass) => {
            let child;
            for (let i = 0; i < el.children.length; i += 1) {
                child = el.children[i];
                if (child !== undefined && angular.element(child).hasClass(klass)) {
                    break;
                } else if (child.children !== undefined) {
                    child = findWithClassElementDesc(child, klass);
                    if (child.length > 0) {
                        break;
                    }
                }
            }

            return angular.element(child);
        };

        const findWithClassElementAsc = (el, klass) => {
            let returnEl;
            let parent = el;
            for (let i = 0; i <= 10; i += 1) {
                if (parent !== undefined && parent.hasClass(klass)) {
                    returnEl = parent;
                    break;
                } else if (parent !== undefined) {
                    parent = parent.parent();
                }
            }

            return returnEl;
        }

        const findFormGroupElement = el => findWithClassElementAsc(el, 'form-group');

        const findInputGroupElement = el => findWithClassElementDesc(el, 'input-group');

        const getCorrectElementToPlaceErrorElementAfter = el => {
            let correctEl = el;
            const elType = el[0].type ? el[0].type.toLowerCase() : '';

            if ((elType === 'checkbox' || elType === 'radio') && el.parent()[0].nodeName.toLowerCase() === 'label') {
                correctEl = el.parent();
            }

            return correctEl;
        }

        const makeValid = el => {

            const frmGroupEl = findFormGroupElement(el);
            let inputGroupEl;

            if (frmGroupEl) {
                reset(frmGroupEl);
                inputGroupEl = findInputGroupElement(frmGroupEl[0]);
                frmGroupEl.addClass('has-success ' + (inputGroupEl.length > 0 || addValidationStateIcons === false ? '' : 'has-feedback'));
                let theLabel = frmGroupEl[0].children[0];
                if (addValidationStateIcons) {
                    let iconElText = '<span class="glyphicon glyphicon-ok form-control-feedback"></span>';
                    if (inputGroupEl.length > 0) {
                        iconElText = iconElText.replace('form-', '');
                        iconElText = '<span class="input-group-addon control-feedback">' + iconElText + '</span';
                    }

                    insertAfter(el, angular.element(iconElText));
                }

                // bill's stuff
                el.removeClass('input-invalid');
                el.removeClass('select-invalid');
                theLabel.classList.remove('label-invalid');
            }
        };

        const makeInvalid = (el, errorMsg) => {
            const frmGroupEl = findFormGroupElement(el);
            //help-block css class intentionally omitted as it alters row spacing
            const helpTextEl = angular.element('<i class="ri-error-warning-fill has-error error-msg" data-toggle="tooltip" title="' + errorMsg + '"></i>');
            let inputGroupEl;

            if (frmGroupEl) {
                reset(frmGroupEl);
                inputGroupEl = findInputGroupElement(frmGroupEl[0]);
                frmGroupEl.addClass('has-error ' + (inputGroupEl.length > 0 || addValidationStateIcons === false ? '' : 'has-feedback'));
                //insertAfter(inputGroupEl.length > 0 ? inputGroupEl : getCorrectElementToPlaceErrorElementAfter(el), helpTextEl);
                let theLabel = frmGroupEl[0].children[0];
                if (theLabel.tagName.toLowerCase() === "fieldset") {
                    theLabel = theLabel.querySelector('legend');
                }
                if (['label', 'legend'].indexOf(theLabel.tagName.toLowerCase()) !== -1) {
                    theLabel.appendChild(helpTextEl[0]);
                }
                if (addValidationStateIcons) {
                    let iconElText = '<span class="glyphicon glyphicon-remove form-control-feedback"></span>';
                    if (inputGroupEl.length > 0) {
                        iconElText = iconElText.replace('form-', '');
                        iconElText = '<span class="input-group-addon control-feedback">' + iconElText + '</span>';
                    }

                    insertAfter(getCorrectElementToPlaceErrorElementAfter(el), angular.element(iconElText));
                }

                // bill's stuff
                el.addClass('input-invalid');
                el.addClass('select-invalid');
                theLabel.classList.add('label-invalid');
            }
        };

        const makeDefault = el => {
            const frmGroupEl = findFormGroupElement(el);
            if (frmGroupEl) {
                reset(frmGroupEl);
            }

            // bill's stuff
            el.removeClass('input-invalid');
            el.removeClass('label-invalid');
            el.removeClass('select-invalid');
        };

        return {
            makeValid: makeValid,
            makeInvalid: makeInvalid,
            makeDefault: makeDefault,
            key: 'inputValModifier'
        };
    }
]);

angular.module('uic').run([
    'validator',
    'inputValModifier',
    (validator, inputValModifier) => {
        validator.registerDomModifier(inputValModifier.key, inputValModifier);
    }
])
    .run([
        'defaultErrorMessageResolver', defaultErrorMessageResolver => {
            defaultErrorMessageResolver.getErrorMessages().then(errorMessages => {
                errorMessages['inputNumberPrecisionValidationForbiddenValue'] = 'This field has an invalid precision';
                errorMessages['invalidRepurchaseDateInPiuRepurchaseEvent'] = 'Repurchase date should be same or before today\'s date';
                errorMessages['invalidRangeDate'] = '\'To\' date should be after \'From\' date';
                errorMessages['alphanumericOnly'] = 'Only alphanumeric characters are allowed';
                errorMessages['greaterThanZero'] = 'This value must be greater than zero';
                errorMessages['notNegative'] = 'This value cannot be negative';
                errorMessages['requireNonEmpty'] = 'Please select at least one item';
                errorMessages['invalidFormat'] = 'Input is not in the correct format';
                errorMessages['requireSecurityCurrency'] = 'No Security Currency available, please add Security Currency: Settings > Security > General > Stock Exchange Currency';
                errorMessages['noExchangeRate'] = 'No exchange rate available';
                errorMessages['taxIdPattern'] = 'Please use the following pattern ##-#######';
                errorMessages['numericOnly'] = 'Please enter valid number';
                errorMessages['editable'] = 'Please select a value'; // uib-typeahead message when typeahead-editable="false"
                errorMessages['invalidShares'] = 'Invalid amount of shares';
                errorMessages['invalidDividends'] = 'Invalid amount of dividends';
                errorMessages['invalidFutureDate'] = 'Date must be today or a future date.';
            });
        }
    ]);
