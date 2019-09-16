var fields = $("[ng-model],[ng-value],.form-control,button");
var definitions = "";
var accessors = "";
var publicProperties = "";
var clickMethods = "";

fields.each((i, element) => {
    //console.log(element);
    var ngModel = element.getAttribute("ng-model");
    var ngValue = element.getAttribute("ng-value");
    var ngClick = element.getAttribute("ng-click");
    var form = findAncestorForm(element);
    if (!element.hasAttribute("uib-datepicker-popup-wrap") && !element.closest('nav') && !element.closest('actions-dropdown') && !element.closest('[ui-grid]') && !element.closest('list-page .title-bar [ng-model="vm.filterPicker"]')) {
        var selector = "";
        if (element.id) {
            if (element.id.match(/_\d+$/g))
                selector += "[id^='" + element.id.replace(/\d+$/g, '') + "']";
            else
                selector += "#" + element.id;
        }
        if (element.name) {
            if (element.name.match(/_\d+$/g))
                selector += "[name^='" + element.name.replace(/\d+$/g, '') + "']";
            else
                selector += "[name='" + element.name + "']";
        }
        if (ngModel)
            selector += "[ng-model='" + ngModel + "']";
        else if (ngValue) {
            if (ngValue.includes('|'))
                selector += "[ng-value^='" + ngValue.replace(/\s+\|.*$/ig, '') + "']";
            else
                selector += "[ng-value='" + ngValue + "']";
        }
        else if (ngClick)
            selector += "[ng-click='" + ngClick + "']";
        if (selector != "") {
            var clickMethodNameMatch = (ngClick || '').match(/[a-z0-9_]+(?=\()/ig);
            var clickMethodName = clickMethodNameMatch ? clickMethodNameMatch[0] : null;
            var name = element.id || element.name || ngModel || ngValue || clickMethodName || "element_" + (i + 1);
            name = name.substring(name.lastIndexOf(".") + 1);
            var propertyName;
            if (name[0] == name[0].toUpperCase()) {
                propertyName = name;
                name = '_' + name;
            } else
                propertyName = name[0].toUpperCase() + name.substring(1);
            if (form)
                selector = "[ng-form='" + form + "'] " + selector;
            definitions += '[FindsBy(How = How.CssSelector, Using = "' + selector + '")]\n';
            definitions += 'private IWebElement ' + name + ';\n';
            var fieldType = getFieldType(element);
            if (fieldType == "button") {
                clickMethods += 'public PAGEOBJECTTYPE ' + propertyName + '()\n' + '{\n' + '    ' + name + '.Click();\n' + '    throw new NotImplementedException();\n' + '}\n';
            }
            if (fieldType == "text") {
                accessors += "public string " + propertyName + " => " + name + ".Value();\n";
                accessors += "public PAGEOBJECTTYPE Enter" + propertyName + "(string value) => EnterValue(" + name + ", value);\n";
            } else if (fieldType == "select") {
                accessors += "public string " + propertyName + " => " + name + ".Value();\n";
                accessors += "//public ENUMTYPE " + propertyName + "AsEnum => " + name + ".Value().GetValueFromDescription<ENUMTYPE>();\n";
                accessors += "public PAGEOBJECTTYPE Select" + propertyName + "(string value) => EnterValue(" + name + ", value);\n";
                accessors += "//public PAGEOBJECTTYPE Select" + propertyName + "(ENUMTYPE value) => EnterValue(" + name + ", value.GetDescription());\n";
            } else if (fieldType == "number") {
                accessors += "public decimal " + propertyName + " => GetDecimal(" + name + ");\n";
                accessors += "public PAGEOBJECTTYPE Enter" + propertyName + "(decimal value) => EnterDecimal(" + name + ", value);\n";
            } else if (fieldType == "date") {
                accessors += "public DateTime " + propertyName + " => GetDate(" + name + ");\n";
                accessors += "public PAGEOBJECTTYPE Enter" + propertyName + "(DateTime value) => EnterDate(" + name + ", value);\n";
            } else if (fieldType == "check") {
                accessors += "public bool " + propertyName + " => GetCheckBoxSelected(" + name + ");\n";
                accessors += "public PAGEOBJECTTYPE Set" + propertyName + "(bool value) => SetCheckBoxSelected(" + name + ", value);\n";
            } else if (fieldType == "radio") {
                accessors += "public CheckboxElement " + propertyName + " => new CheckboxElement(" + name + ");\n";
            }
        }
    }
}
);

$("[ng-form]").each((i, element) => {
    var formName = element.getAttribute('ng-form');
    definitions += '[FindsBy(How = How.CssSelector, Using = "[ng-form=\'' + formName + '\']")]\n';
    definitions += 'private IWebElement form' + formName.replace(/[^a-z0-9_]/ig, '') + ';\n';
}
);

var gridContainer = $(".ui-grid-contents-wrapper");
if(gridContainer) {
    definitions += '[FindsBy(How = How.ClassName, Using = "ui-grid-contents-wrapper")]\n';
    definitions += 'private IWebElement gridContainer;\n';
    publicProperties += 'public UiGrid Grid { get; }\n'
}

console.log(
    'public class PAGEOBJECTTYPE : BaseEmPage<PAGEOBJECTTYPE>\n' +
    '{\n' +
    'private const string PATH = "' + location.pathname + '";\n' +
    'private const string FRAGMENT = "' + location.hash.replace(/^#/, '') + '";\n\n\n' +
    '#region Elements\n' +
    '#pragma warning disable 649, 169\n\n' +
    definitions + '\n' +
    '#pragma warning restore 649, 169\n' +
    '#endregion\n\n' +
    '#region Accessors\n\n' +
    accessors + '\n' +
    '#endregion\n\n' +
    publicProperties + '\n' + 
    clickMethods +
    '}\n'
);

function findAncestorForm(element) {
    var formElement = element.closest('[ng-form]');
    if (formElement)
        return formElement.getAttribute('ng-form');
    return null;
}

function getFieldType(element) {
    if (element.tagName.toLowerCase() == "input") {
        if (element.type.toLowerCase() == "checkbox")
            return "check";
        else if (element.type.toLowerCase() == "radio")
            return "radio";
        else if (element.type.toLowerCase() == "number")
            return "number";
        else if (element.type.toLowerCase() == "text") {
            if (element.parentNode && element.parentNode.parentNode && element.parentNode.parentNode.tagName.toLowerCase() == "date-picker-input")
                return "date";
            else if (element.hasAttribute("format-numbers"))
                return "number";
            else if (element.hasAttribute("ng-value") && element.getAttribute("ng-value").match(/\|\s*(number|customCurrency)/ig))
                return "number";
            else
                return "text";
        }
    } else if (element.tagName.toLowerCase() == "select")
        return "select";
    else if (element.tagName.toLowerCase() == "button")
        return "button";
    return null;
}
