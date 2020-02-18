//SubModule 1
var subModuleG = (function (jqxGrid, window) {

    var _generalMenuSource = [
        { id: "genMenuChangeText", html: "<div class='genMenu_text'>Change Text</div>" },
        { id: "genMenuChangeStyle", html: "<div id='ff_generalRows' class='genMenu_style formatFont'>Change Style</div>" }
    ];

    var _gridMenuSource = [
        {
            id: "menuHeader", html: "<div class='sublevel'>Header</div>", items: [
                { html: "<div id='ghchangetext'>Change Text</div>" },
                {
                    id: "menuHeaderAlign", html: "<div class='sublevel'>Alignment</div>", items: [
                        { html: "<div id='hleftbutton'>Left Align</div>" },
                        { html: "<div id='hrightbutton'>Right Align</div>" },
                        { html: "<div id='hcenterbutton'>Center Align</div>" }]
                },
                { html: "<div class='formatFont' id='ff_gridHeader'>Font</div>" }]
        },
        {
            id: "menuColumns", html: "<div class='sublevel'>Columns</div>", items: [
                { id: "menuCustomizeColumns", html: "<div id='divShow'>Customize Columns</div>" },
                { id: "menuHideColumn", html: "<div id='divHide'>Hide Column</div>" },
                { id: "menuDeleteColumn", html: "<div id='divDeleteCol'>Delete Column</div>" },
                { id: "menuComputedColumn", html: "<div id='divComputedColumn'>New Computed Column</div>" },
                { id: "menuEditComputedColumn", html: "<div id='divEditComputedColumn'>Edit Computed Column</div>" },
                { id: "menuDoNotRepeat", html: "<div id='divDNRV'>Do Not Repeat Values</div>" }
            ]
        },
        {
            id: "menuSort", html: "<div class='sublevel'>Sort</div>", items: [
                /*{ html: "<div id='divAsc'>Ascending</div>" },
                { html: "<div id='divDesc'>Descending</div>" },
                { html: "<div id='divRemoveSort'>Remove Sort</div>" },*/
                { html: "<div id='divSortGroup'>Sorting & Grouping</div>" },
                { html: "<div id='divPageBreak'>Page Break</div>" },
                { html: "<div id='divShowDetails'>Show Details</div>" },
                { html: "<div id='divHideDetails'>Hide Details</div>" }
            ]
        },
        {
            id: "menuFilter", html: "<div id='divFilter'>Filter</div>"
        },
        {
            id: "menuAlignment", html: "<div class='sublevel'>Alignment</div>", items: [
                { html: "<div id='leftbutton'>Left Align</div>" },
                { html: "<div id='rightbutton'>Right Align</div>" },
                { html: "<div id='centerbutton'>Center Align</div>" }
            ]
        },
        {
            id: "menuFormat", html: "<div class='sublevel'>Format</div>", items: [
                { html: "<div id='ff_gridClumns' class='formatFont'>Font and Fill</div>" },
                { html: "<div id='divCopyStyle'>Copy Font and Fill</div>" },
                { html: "<div id='cdf_condtformat'>Conditional Formatting</div>" },
                { html: "<div id='lnk_FormatData'>Numbers</div>" },
                { html: "<div id='lnk_CopyFormat'>Copy Number Format</div>" }
            ]
        },
        {
            id: "menuAggregationGroup", html: "<div id='ag_gridaggregate_menu'>Aggregation</div>", items: [
                { id: "menuAggregation", html: "<div id='ag_gridaggregate'>Set Aggregation</div>" },
                { id: "menuDeleteAggregation", html: "<div id='ag_grid_delete_aggregate'>Delete Aggregations</div>" },
                { id: "menuEditGrandTotal", html: "<div id='ag_grid_edit_grand_total'>Edit Grand Total Label</div>" },
            ]
        }
    ];
    var _gridMenuemptySource = [
        { html: "<div id='emptyclearfilter'>Clear Filter</div>" }
    ]
    var _cdfconditionelements = [
        //{ type: "number", conditions: [{ "Title": "Equal To", "Id": "equal", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Not Equal To", "Id": "not_equal", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Less Than", "Id": "less_than", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Less Than or Equal To", "Id": "less_than_or_equal", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Greater Than", "Id": "greater_than", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Greater Than or Equal To", "Id": "greater_than_or_equal", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Between", "Id": "between", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Not Between", "Id": "not between", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Is Null", "Id": "null", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Is Not Null", "Id": "not_null", "displayfor": "advfilter,filter,condtformat" }, { "Title": "In", "Id": "In", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Not In", "Id": "Not In", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Is True", "Id": "Is True", "displayfor": "condtformat" }, { "Title": "Is False", "Id": "Is False", "displayfor": "condtformat" }, { "Title": "Top N", "Id": "Top N", "displayfor": "condtformat" }, { "Title": "Bottom N", "Id": "Bottom N", "displayfor": "condtformat" }, { "Title": "Top Percent", "Id": "Top Percent", "displayfor": "condtformat" }, { "Title": "Bottom Percent", "Id": "Bottom Percent", "displayfor": "condtformat" }, { "Title": "No Condition", "Id": "No_Condition", "displayfor": "filter,condtformat" }] },
        //{ type: "float", conditions: [{ "Title": "Equal To", "Id": "equal", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Not Equal To", "Id": "not_equal", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Less Than", "Id": "less_than", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Less Than or Equal To", "Id": "less_than_or_equal", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Greater Than", "Id": "greater_than", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Greater Than or Equal To", "Id": "greater_than_or_equal", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Between", "Id": "between", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Not Between", "Id": "not between", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Is Null", "Id": "null", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Is Not Null", "Id": "not_null", "displayfor": "advfilter,filter,condtformat" }, { "Title": "In", "Id": "In", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Not In", "Id": "Not In", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Is True", "Id": "Is True", "displayfor": "condtformat" }, { "Title": "Is False", "Id": "Is False", "displayfor": "condtformat" }, { "Title": "Top N", "Id": "Top N", "displayfor": "condtformat" }, { "Title": "Bottom N", "Id": "Bottom N", "displayfor": "condtformat" }, { "Title": "Top Percent", "Id": "Top Percent", "displayfor": "condtformat" }, { "Title": "Bottom Percent", "Id": "Bottom Percent", "displayfor": "condtformat" }, { "Title": "No Condition", "Id": "No_Condition", "displayfor": "filter,condtformat" }] },
        //{ type: "date", conditions: [{ "Title": "Equal To", "Id": "equal", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Not Equal To", "Id": "not_equal", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Less Than", "Id": "less_than", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Less Than or Equal To", "Id": "less_than_or_equal", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Greater Than", "Id": "greater_than", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Greater Than or Equal To", "Id": "greater_than_or_equal", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Between", "Id": "between", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Not Between", "Id": "not between", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Is Null", "Id": "null", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Is Not Null", "Id": "not_null", "displayfor": "advfilter,filter,condtformat" }, { "Title": "No Condition", "Id": "No_Condition", "displayfor": "filter,condtformat" }] },
        //{ type: "string", conditions: [{ "Title": "Equal To", "Id": "equal", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Not Equal To", "Id": "not_equal", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Is Null", "Id": "null", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Is Not Null", "Id": "not_null", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Top N", "Id": "Top N", "displayfor": "condtformat" }, { "Title": "Bottom N", "Id": "Bottom N", "displayfor": "condtformat" }, { "Title": "Like", "Id": "contains", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Not Like", "Id": "does_not_contain", "displayfor": "advfilter,filter,condtformat" }, { "Title": "No Condition", "Id": "No_Condition", "displayfor": "filter,condtformat" }] }
        { type: "number", conditions: [{ "Title": "Equal To", "Id": "equal", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Not Equal To", "Id": "not_equal", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Less Than", "Id": "less_than", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Less Than or Equal To", "Id": "less_than_or_equal", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Greater Than", "Id": "greater_than", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Greater Than or Equal To", "Id": "greater_than_or_equal", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Between", "Id": "between", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Not Between", "Id": "not between", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Is Null", "Id": "null", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Is Not Null", "Id": "not_null", "displayfor": "advfilter,filter,condtformat" }, { "Title": "In", "Id": "In", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Not In", "Id": "Not In", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Is True", "Id": "Is True", "displayfor": "condtformat" }, { "Title": "Is False", "Id": "Is False", "displayfor": "condtformat" }, { "Title": "No Condition", "Id": "No_Condition", "displayfor": "filter,condtformat" }] },
        { type: "float", conditions: [{ "Title": "Equal To", "Id": "equal", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Not Equal To", "Id": "not_equal", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Less Than", "Id": "less_than", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Less Than or Equal To", "Id": "less_than_or_equal", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Greater Than", "Id": "greater_than", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Greater Than or Equal To", "Id": "greater_than_or_equal", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Between", "Id": "between", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Not Between", "Id": "not between", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Is Null", "Id": "null", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Is Not Null", "Id": "not_null", "displayfor": "advfilter,filter,condtformat" }, { "Title": "In", "Id": "In", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Not In", "Id": "Not In", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Is True", "Id": "Is True", "displayfor": "condtformat" }, { "Title": "Is False", "Id": "Is False", "displayfor": "condtformat" }, { "Title": "No Condition", "Id": "No_Condition", "displayfor": "filter,condtformat" }] },
        { type: "date", conditions: [{ "Title": "Equal To", "Id": "equal", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Not Equal To", "Id": "not_equal", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Less Than", "Id": "less_than", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Less Than or Equal To", "Id": "less_than_or_equal", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Greater Than", "Id": "greater_than", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Greater Than or Equal To", "Id": "greater_than_or_equal", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Between", "Id": "between", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Not Between", "Id": "not between", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Is Null", "Id": "null", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Is Not Null", "Id": "not_null", "displayfor": "advfilter,filter,condtformat" }, { "Title": "No Condition", "Id": "No_Condition", "displayfor": "filter,condtformat" }] },
        { type: "string", conditions: [{ "Title": "Equal To", "Id": "equal", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Not Equal To", "Id": "not_equal", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Is Null", "Id": "null", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Is Not Null", "Id": "not_null", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Like", "Id": "contains", "displayfor": "advfilter,filter,condtformat" }, { "Title": "Not Like", "Id": "does_not_contain", "displayfor": "advfilter,filter,condtformat" }, { "Title": "No Condition", "Id": "No_Condition", "displayfor": "filter,condtformat" }] }

    ];
    var _displaytextbox = {
        //displaytextbox (0 - no textbox, 1 - display textbox, 2- display 2 textbox, 3 - display listbox), operators to display(=), match condition in jqxwidget, (~)not condition
        "equal": [1, '=', 'equal', 'not_equal'],
        "not_equal": [1, '!=', 'not_equal', 'equal'],
        "less_than": [1, '<', 'less_than', 'greater_than'],
        "less_than_or_equal": [1, '<=', 'less_than_or_equal', 'greater_than_or_equal'],
        "greater_than": [1, '>', 'greater_than', 'less_than'],
        "greater_than_or_equal": [1, '>=', 'greater_than_or_equal', 'less_than_or_equal'],
        "between": [2, 'between', 'between', 'not between'],
        "not between": [2, 'not between', 'not between', 'between'],
        "null": [0, 'is null', 'null', 'not_null'],
        "not_null": [0, 'is not null', 'not_null', 'null'],
        "In": [3, 'in', 'In', 'Not In'],
        "Not In": [3, 'not in', 'Not In', 'In'],
        "Is True": [0, 'is true', 'Is True', 'is false'],
        "Is False": [0, 'is false', 'Is False', 'is true'],
        "Top N": [1, '', 'Top N'],
        "Bottom N": [1, '', 'Bottom N'],
        "Top Percent": [1, '', 'Top Percent'],
        "Bottom Percent": [1, '', 'Bottom Percent'],
        "contains": [1, 'like', 'contains', 'not-like'],
        "does_not_contain": [1, 'not-like', 'does_not_contain', 'like'],
        "No_Condition": [4, '', 'No Condition']
    }
    var _filterdatatypes = {
        "number": "numericfilter",
        "float": "numericfilter",
        "string": "stringfilter",
        "date": "datefilter",
        "boolean": "booleanfilter",
        "numericfilter": "numericfilter",
        "stringfilter": "stringfilter",
        "datefilter": "datefilter",
        "booleanfilter": "booleanfilter"
    };
    var jqxGenMenu,
        jqxGridMenu;
    var jqxEmptyGridMenu;
    //var _columnheadercell;
    var _localstate;

    /** @type {HiddenColumnItem[]} */
    var _hidecolumnobj = [];

    /** @type {HiddenColumnItem[]} */
    var _temphiddencolumns = [];

    /** @type {DeletedColumnItem[]} */
    var _deletedcolumns = [];

    /** @type {{enName:string}[]} */
    var _gcustomsorting = [];

    /** @type {SortingGroupingItem[]} */
    var _gchkgroupheader = [];
    var _gcountgroup = 0;
    var _getcondtformat = [];
    var _tempcondtformat = [];
    var _cdfcountelements = 0;
    var _cdfdataAdaptersorting;
    var _currentformatdivelement;
    var _setchangevaluetext;
    var _filtercondition = [];
    var _filtertempcoditio = [];
    var _tempfiltercondition = [];
    var _chkclearfiltercondition = false;
    var _af_getselectindex = 0;
    var _afaddcondition = "";
    var chkINcondition = 0;
    var getcdfchangevalueid = 0;
    //  var _agcountelements = [];
    var _setafcondition = "";
    var _hasdatafield1 = 0;
    var _hasdatafield2 = 0;
    var arrytemprowcellclass = [];
    var objfilter = {
        "datafield": "",
        "datatype": "",
        "filtervalue1": "",
        "filtervalue2": "",
        "filtercondition": "",
        "filter_or_operator": "",
        "chkremoveoradd": "",
        "advancefiltercondition": "",
        "notcond": "",
        "rightcond": "",
        "leftcond": "",
        "afcondition": "",
        "chkdatafield1": "",
        "chkdatafield2": ""
    };
    var objfontcellclass = {
        "datafield": "",
        "value": "",
        "cellclassname": "",
        "chkcolumnstyleorconditionalstyle": ""
    }

    /** @type {string} datafield */
    var previousselectedcell = "";
    var chkcloseokpopup = false;
    var _customreorder = [];
    var chkcdfvalidation = false;
    var chkfilterdatatype = "";
    //////////////Common methods//////////////////////////////////////
    var getVisibleobj = function () {
        return _hidecolumnobj;
    }
    var sortByKeyAsc = function (array, key) {
        return array.sort(function (a, b) {
            var x = a[key]; var y = b[key];
            return ((x < y) ? -1 : ((x > y) ? 1 : 0));
        });
    };

    var _pushToAry = function (name, val, isshowcolumn, objcolumn) {
        var obj = {};
        obj["id"] = name;
        obj["title"] = val;
        obj["isshowcol"] = isshowcolumn;
        objcolumn.push(obj);
    };

    var _updategroupingArybyID = function (id, chkremoveoradd, objcolumn) {
        for (var i = 0; i < objcolumn.length; i++) {
            if (objcolumn[i]["id"] === id) {
                objcolumn[i]["chkremoveoradd"] = chkremoveoradd;
                break;
            }
        }
        return objcolumn;
    }
    var _updateAry = function (id, val, objcolumn, displayname) {
        for (var i = 0; i < objcolumn.length; i++) {
            if (objcolumn[i]["id"] == id) {
                objcolumn[i]["title"] = val
                if (displayname !== undefined) {
                    objcolumn[i]["displayname"] = displayname;
                }
                break;
            }
        }
        return objcolumn;
    }
    var _removeDuplicates = function (originalArray, prop) {
        var newArray = [];
        var lookupObject = {};
        if (prop == "") {
            for (var i in originalArray) {
                lookupObject[originalArray[i]] = originalArray[i];
            }
        }
        else {
            for (var i in originalArray) {
                lookupObject[originalArray[i][prop]] = originalArray[i];
            }
        }
        for (i in lookupObject) {
            newArray.push(lookupObject[i]);
        }
        return newArray;
    }

    /**
     * @param {SortingGroupingItem[]} originalArray a
     * @param {('title')} prop a
     * @param {('chkremoveoradd')} prop1 a
     * @returns {SortingGroupingItem[]} filtered SortingGrouping data
     */
    var _removeDuplicatesforgrouping = function (originalArray, prop, prop1) {
        var newArray = [];
        var lookupObject = {};
        if (prop == "") {
            for (var i in originalArray) {
                lookupObject[originalArray[i]] = originalArray[i];
            }
        }
        else {
            for (var i in originalArray) {
                if (originalArray[i][prop1] == "Add") {
                    lookupObject[originalArray[i][prop]] = originalArray[i];
                }
            }
        }
        for (i in lookupObject) {
            newArray.push(lookupObject[i]);
        }
        return newArray;
    }
    var _pushconditionalformat = function (elementid, divid, datafield, val, condition, changevalue1, changevalue2, objcolumn, columntype) {
        var obj = {};
        obj["elementid"] = elementid;
        obj["id"] = divid;
        obj["title"] = val;
        obj["datafield"] = datafield;
        obj["columnname"] = val;
        obj["columntype"] = columntype;
        obj["condition"] = condition;
        obj["changevalue1"] = changevalue1;
        obj["changevalue2"] = changevalue2;
        obj["chkremoveoradd"] = 'Add';
        obj["css"] = '';
        obj["style"] = {
            "fontfamily": '',
            "fontweight": '',
            "fontstyle": '',
            "textdecorationline": '',
            "backgroundcolor": '',
            "color": '',
            "fontsize": ''
        };
        objcolumn.push(obj);
    }

    var _updateconditionalAry = function (divid, updatedvalue, selectevent, objcolumn) {
        if (objcolumn !== undefined) {
            for (var i = 0; i < objcolumn.length; i++) {
                if (objcolumn[i]["id"] == divid) {
                    if (selectevent == "drpcolumn") {
                        objcolumn[i]["title"] = updatedvalue;
                        objcolumn[i]["columnname"] = updatedvalue;
                    }
                    if (selectevent == "drpcondition") {
                        objcolumn[i]["condition"] = updatedvalue;
                    }
                    if (selectevent == "changevalue1") {
                        objcolumn[i]["changevalue1"] = updatedvalue;
                    }
                    if (selectevent == "changevalue2") {
                        objcolumn[i]["changevalue2"] = updatedvalue;
                    }
                    if (selectevent == "css") {
                        //console.log(updatedvalue);
                        objcolumn[i]["style"]["fontfamily"] = updatedvalue["fontfamily"];
                        objcolumn[i]["style"]["fontweight"] = updatedvalue["fontweight"];
                        objcolumn[i]["style"]["fontstyle"] = updatedvalue["fontstyle"];
                        objcolumn[i]["style"]["textdecorationline"] = updatedvalue["textdecorationline"];
                        objcolumn[i]["style"]["backgroundcolor"] = updatedvalue["backgroundcolor"];
                        objcolumn[i]["style"]["color"] = updatedvalue["color"];
                        objcolumn[i]["style"]["fontsize"] = updatedvalue["fontsize"];
                        objcolumn[i]["style"]["applyToSrc"] = updatedvalue["applyToSrc"];
                    }
                    if (selectevent == "chkaddremove") {
                        objcolumn[i]["chkremoveoradd"] = updatedvalue;
                    }
                    if (selectevent == "columntype") {
                        objcolumn[i]["columntype"] = updatedvalue;
                    }
                    break;
                }
            }
        }
        // console.log(objcolumn);
        return objcolumn;
    }
    var _updatecondtformataddremoveAry = function (chkremoveoradd, objcolumn) {
        for (var i = 0; i < objcolumn.length; i++) {
            objcolumn[i]["chkremoveoradd"] = chkremoveoradd;
        }
        return objcolumn;
    }
    var _pushfiltercondition = function (objcolumn) {
        var obj = {};
        var chkexists = false;
        if (objcolumn !== undefined) {
            for (var i = 0; i < objcolumn.length; i++) {
                if (i == _af_getselectindex) {
                    objcolumn[i]["datafield"] = objfilter.datafield;
                    objcolumn[i]["datatype"] = _filterdatatypes[objfilter.datatype];
                    objcolumn[i]["filtervalue1"] = objfilter.filtervalue1;
                    objcolumn[i]["filtervalue2"] = objfilter.filtervalue2;
                    objcolumn[i]["filtercondition"] = objfilter.filtercondition;
                    objcolumn[i]["filter_or_operator"] = objfilter.filter_or_operator;
                    objcolumn[i]["chkremoveoradd"] = objfilter.chkremoveoradd;
                    objcolumn[i]["advancefiltercondition"] = objfilter.advancefiltercondition;
                    objcolumn[i]["notcond"] = objfilter.notcond;
                    objcolumn[i]["rightcond"] = objfilter.rightcond;
                    objcolumn[i]["leftcond"] = objfilter.leftcond;
                    obj["afcondition"] = objfilter.afcondition;
                    obj["chkdatafield1"] = objfilter.chkdatafield1;
                    obj["chkdatafield2"] = objfilter.chkdatafield2;
                    chkexists = true;
                    break;
                }
            }
        }
        if (chkexists == false) {
            obj["datafield"] = objfilter.datafield;
            obj["datatype"] = _filterdatatypes[objfilter.datatype];
            obj["filtervalue1"] = objfilter.filtervalue1;
            obj["filtervalue2"] = objfilter.filtervalue2;
            obj["filtercondition"] = objfilter.filtercondition;
            obj["filter_or_operator"] = objfilter.filter_or_operator;
            obj["chkremoveoradd"] = objfilter.chkremoveoradd;
            obj["advancefiltercondition"] = objfilter.advancefiltercondition;
            obj["notcond"] = objfilter.notcond;
            obj["rightcond"] = objfilter.rightcond;
            obj["leftcond"] = objfilter.leftcond;
            obj["afcondition"] = objfilter.afcondition;
            obj["chkdatafield1"] = _hasdatafield1;
            obj["chkdatafield2"] = _hasdatafield2;
            objcolumn.push(obj);
        }
        return objcolumn;
    }
    var _pushfilterobject = function (objcolumn) {
        var obj = {};
        var chkexists = false;
        var tempsetafcond = "";
        tempsetafcond = objfilter.afcondition;
        if (objcolumn !== undefined) {
            for (var i = 0; i < objcolumn.length; i++) {
                if (objcolumn[i]["datafield"] == CustomJQX.columnheadercell) {
                    objcolumn[i]["datafield"] = objfilter.datafield;
                    objcolumn[i]["datatype"] = _filterdatatypes[objfilter.datatype];
                    objcolumn[i]["filtervalue1"] = objfilter.filtervalue1;
                    objcolumn[i]["filtervalue2"] = objfilter.filtervalue2;
                    objcolumn[i]["filtercondition"] = objfilter.filtercondition;
                    objcolumn[i]["filter_or_operator"] = objfilter.filter_or_operator;
                    objcolumn[i]["chkremoveoradd"] = objfilter.chkremoveoradd;
                    objcolumn[i]["advancefiltercondition"] = objfilter.advancefiltercondition;
                    objcolumn[i]["notcond"] = objfilter.notcond;
                    objcolumn[i]["rightcond"] = objfilter.rightcond;
                    objcolumn[i]["leftcond"] = objfilter.leftcond;
                    objcolumn[i]["afcondition"] = objfilter.afcondition;
                    objcolumn[i]["chkdatafield1"] = objfilter.chkdatafield1;
                    objcolumn[i]["chkdatafield2"] = objfilter.chkdatafield2;
                    chkexists = true;
                    break;
                }
            }
        }
        if (chkexists == false) {
            obj["datafield"] = objfilter.datafield;
            obj["datatype"] = _filterdatatypes[objfilter.datatype];
            obj["filtervalue1"] = objfilter.filtervalue1;
            obj["filtervalue2"] = objfilter.filtervalue2;
            obj["filtercondition"] = objfilter.filtercondition;
            obj["filter_or_operator"] = objfilter.filter_or_operator;
            obj["chkremoveoradd"] = objfilter.chkremoveoradd;
            obj["advancefiltercondition"] = objfilter.advancefiltercondition;
            obj["notcond"] = objfilter.notcond;
            obj["rightcond"] = objfilter.rightcond;
            obj["leftcond"] = objfilter.leftcond;
            if (objcolumn !== undefined) {
                if (objcolumn.length == 0)
                    tempsetafcond = objfilter.afcondition;
                else
                    tempsetafcond = "or " + objfilter.afcondition;
            }
            obj["afcondition"] = tempsetafcond;
            obj["chkdatafield1"] = _hasdatafield1;
            obj["chkdatafield2"] = _hasdatafield2;
            objcolumn.push(obj);
        }
        // console.log(objcolumn);
        return objcolumn;
    }
    function _searchinarray(namekey, fieldvalue, columnarry) {
        for (var i = 0; i < columnarry.length; i++) {
            if (columnarry[i][namekey] === fieldvalue) {
                return columnarry[i];
            }
        }
    }
    function dynamicSort(property) {
        var sortOrder = 1;
        if (property[0] === "-") {
            sortOrder = -1;
            property = property.substr(1);
        }
        return function (a, b) {
            var result = (a[property] < b[property]) ? -1 : (a[property] > b[property]) ? 1 : 0;
            return result * sortOrder;
        }
    }
    function _searchbyproperty(namekey, fieldvalue, columnarry) {
        var searcharray = [];
        for (var i = 0; i < columnarry.length; i++) {
            if (columnarry[i][namekey].indexOf(fieldvalue) !== -1) {
                searcharray.push(columnarry[i]);
            }
        }
        return searcharray;
    }
    var _getselectedcolumnvalues = function (drpselectedvalue, columnarry, datatype) {
        var rows = $('#grid').jqxGrid('getrows');
        for (var j = 0; j < rows.length; j++) {
            if (datatype == "date") {
                columnarry.push(getFormattedDate(rows[j][drpselectedvalue]));
            }
            else
                columnarry.push(rows[j][drpselectedvalue]);
        }
        return columnarry;
    };
    function getFormattedDate(date) {
        if (date !== "") {
            date = new Date(date);
            var year = date.getFullYear();

            var month = (1 + date.getMonth()).toString();
            month = month.length > 1 ? month : '0' + month;

            var day = date.getDate().toString();
            day = day.length > 1 ? day : '0' + day;

            return month + '/' + day + '/' + year;
        }
        else
            return "";
    }
    var _setFontcellclass = function (objfontcellclass, tempcellclass, rowdata) {
        if (tempcellclass !== undefined) {
            var objgridcellindex;
            if (/*@cc_on!@*/false || !!document.documentMode) {
                objgridcellindex = tempcellclass.indexOf(tempcellclass.filter(function (obj) { return obj.datafield == objfontcellclass.datafield && obj.valuebydatafield === objfontcellclass.valuebydatafield })[0]);
            } else {
                objgridcellindex = tempcellclass.findIndex(function (obj) { return obj.datafield == objfontcellclass.datafield && obj.valuebydatafield === objfontcellclass.valuebydatafield });
            }
            if (objgridcellindex !== -1) {
                if (tempcellclass[objgridcellindex].chkcolumnstyleorconditionalstyle == false) {
                    tempcellclass.splice(objgridcellindex, 1);
                }
                else {
                    if (rowdata !== undefined) {
                        // debugger
                        if (rowdata.bounddata !== undefined) {
                            if (rowdata.bounddata[tempcellclass[objgridcellindex].title] === tempcellclass[objgridcellindex].value) {
                                //  tempcellclass[objgridcellindex].datafield = objfontcellclass.datafield;
                                //  tempcellclass[objgridcellindex].value = objfontcellclass.value;
                                // tempcellclass[objgridcellindex].valuebydatafield = objfontcellclass.valuebydatafield;
                                tempcellclass[objgridcellindex].cellclassname = objfontcellclass.cellclassname;
                            }
                            else {
                                var objgridcellindextemp;
                                if (/*@cc_on!@*/false || !!document.documentMode) {
                                    objgridcellindextemp = tempcellclass.indexOf(tempcellclass.filter(function (obj) { return obj.datafield == objfontcellclass.datafield && obj.valuebydatafield === objfontcellclass.valuebydatafield && obj.title === objfontcellclass.title && obj.value === objfontcellclass.value; })[0]);
                                } else {
                                    objgridcellindextemp = tempcellclass.findIndex(function (obj) { return obj.datafield == objfontcellclass.datafield && obj.valuebydatafield === objfontcellclass.valuebydatafield && obj.title === objfontcellclass.title && obj.value === objfontcellclass.value; });
                                }
                                if (objgridcellindextemp === -1) {
                                    tempcellclass = pushtempclassname(objfontcellclass, tempcellclass);
                                }
                            }
                        }
                    }
                    else {
                        // tempcellclass[objgridcellindex].datafield = objfontcellclass.datafield;
                        //  tempcellclass[objgridcellindex].value = objfontcellclass.value;
                        //tempcellclass[objgridcellindex].valuebydatafield = objfontcellclass.valuebydatafield;
                        tempcellclass[objgridcellindex].cellclassname = objfontcellclass.cellclassname;
                    }

                }
            }
            else {
                tempcellclass = pushtempclassname(objfontcellclass, tempcellclass);
            }
        }
        else {
            tempcellclass = pushtempclassname(objfontcellclass, tempcellclass);
            // tempcellclass.push(objfontcellclass);
        }
        arrytemprowcellclass = tempcellclass;
        return tempcellclass;
    }
    var _removeFontcellclass = function (objfontcellclass, tempcellclass, rowdata) {
        if (tempcellclass !== undefined) {
            var objgridcellindex;
            if (/*@cc_on!@*/false || !!document.documentMode) {
                objgridcellindex = tempcellclass.indexOf(tempcellclass.filter(function (obj) {
                    return obj.datafield == objfontcellclass.datafield && obj.valuebydatafield === objfontcellclass.valuebydatafield && obj.title === objfontcellclass.title && obj.value === objfontcellclass.value
                })[0]);
            } else {
                objgridcellindex = tempcellclass.findIndex(function (obj) {
                    return obj.datafield == objfontcellclass.datafield && obj.valuebydatafield === objfontcellclass.valuebydatafield && obj.title === objfontcellclass.title && obj.value === objfontcellclass.value
                });
            }
            if (objgridcellindex !== -1) {
                tempcellclass.splice(objgridcellindex, 1);
            }
        }
        arrytemprowcellclass = tempcellclass;
        return tempcellclass;
    }
    var _getFontcellclass = function (objfontcellclass, hiderepeat, rowdata) {
        var tempfontcellcalss = arrytemprowcellclass.filter(function (obj) { return obj.datafield == objfontcellclass.datafield && obj.valuebydatafield === objfontcellclass.valuebydatafield });
        var tempclssname = "";
        if (tempfontcellcalss.length !== 0) {
            tempfontcellcalss.reverse();
            for (var i = 0; i < tempfontcellcalss.length; i++) {
                if (rowdata !== undefined) {
                    if (rowdata.bounddata !== undefined) {
                        if (tempfontcellcalss[i].value == rowdata.bounddata[tempfontcellcalss[i].title]) {
                            tempclssname = tempfontcellcalss[i].cellclassname;
                            break;
                        }
                    }

                }
            }
            if (tempclssname == "") {
                return objfontcellclass.cellclassname;
            }
            else {
                return tempclssname;
            }
        }
        else {
            return objfontcellclass.cellclassname;
        }
    }
    var pushtempclassname = function (objfontcellclass, tempcellclass) {
        var obj = {};
        obj["title"] = objfontcellclass.title;
        obj["datafield"] = objfontcellclass.datafield;
        obj["value"] = objfontcellclass.value;
        obj["valuebydatafield"] = objfontcellclass.valuebydatafield;
        obj["cellclassname"] = objfontcellclass.cellclassname;
        obj["chkcolumnstyleorconditionalstyle"] = objfontcellclass.chkcolumnstyleorconditionalstyle;
        tempcellclass.push(objfontcellclass);
        return tempcellclass;
    }

    /**
     * 
     * @param {string} id datafield
     * @param {SortOrder} val sortBy
     * @param {('add'|'remove')} chkaddremove ???
     * @param {any} chksortbygrp sortByGroup
     * @param {any} objcolumn ???
     * @returns {{elName:any,sortBy:any,sortByGroup:any}} objcolumn ???
     */
    var _updatesortingarray = function (id, val, chkaddremove, chksortbygrp, objcolumn) {
        var getsortIndex;
        if (/*@cc_on!@*/false || !!document.documentMode) {
            getsortIndex = objcolumn.indexOf(objcolumn.filter(function (newobj) { return newobj.elName === id; })[0]);
        } else {
            getsortIndex = objcolumn.findIndex(function (newobj) { return newobj.elName === id; });
        }

        if (chkaddremove == "add") {
            var obj = {};
            obj["elName"] = id;
            obj["sortBy"] = val;
            obj["sortByGroup"] = chksortbygrp;

            if (getsortIndex == -1) {
                objcolumn.push(obj);
            }
            else {
                // objcolumn.splice(getsortIndex, 1);
                objcolumn[getsortIndex].sortBy = obj.sortBy;
            }

        }
        else {
            if (getsortIndex > -1) {
                objcolumn.splice(getsortIndex, 1);
            }
        }

        return objcolumn;
    }
    /////////////////////Context menu events ///////////////////////
    var _createMenuElements = function (className, dataSrc) {
        var genMenuBox = "<div class='" + className + "'>";
        $('body').append(genMenuBox);
        return $("." + className).jqxMenu({
            source: dataSrc, width: '128px', autoOpenPopup: false, mode: 'popup'
        });
    };

    var generateMenu = function (target) {
        if (target == 'general') {
            jqxGenMenu = _createMenuElements('contextGeneralMenu', _generalMenuSource);
        } else if (target == 'grid') {
            jqxGridMenu = _createMenuElements('contextGridMenu', _gridMenuSource);
        } else if (target == 'emptygrid') {
            jqxEmptyGridMenu = _createMenuElements('contextGridEmptyMenu', _gridMenuemptySource);
        }
    };

    /**
     * Display Context Menu for Report heading section 
     * @param {any} event event
     * @param {JQuery<HTMLElement>} controltext element
     * @returns {boolean} false
     */
    var _displayContextGenMenu = function (event, controltext) {
        _headercontrol = controltext;
        var scrollTop = $(window).scrollTop();
        var scrollLeft = $(window).scrollLeft();
        var windowWidth = $(window).width();
        var leftpos;
        var cposx = parseInt(event.originalEvent.clientX);
        if ((windowWidth - cposx) < 130) {
            leftpos = parseInt(event.originalEvent.clientX) - 130;
            $.each(_generalMenuSource, function (i, el) {
                jqxGenMenu.jqxMenu('setItemOpenDirection', el.id, 'left', 'down');
            })
            jqxGenMenu.jqxMenu('setItemOpenDirection', 'menuHeaderAlign', 'left', 'down');
        } else {
            leftpos = cposx;
            $.each(_generalMenuSource, function (i, el) {
                jqxGenMenu.jqxMenu('setItemOpenDirection', el.id, 'right', 'down');
            })
            jqxGenMenu.jqxMenu('setItemOpenDirection', 'menuHeaderAlign', 'right', 'down');
        }
        // jqxGenMenu.jqxMenu('open', parseInt(event.originalEvent.clientX) + 5 + scrollLeft, parseInt(event.originalEvent.clientY) + 5 + scrollTop);
        jqxGenMenu.jqxMenu('open', leftpos + 5 + scrollLeft, parseInt(event.originalEvent.clientY) + 5 + scrollTop);
        return false;
    };

    /**
     * Display Context Menu for Grid
     * @param {any} event event
     * @param {('headercontext')} [headercontext] unknown flag
     * @returns {boolean} false
     */
    var _displayContextGridMenu = function (event, headercontext) {
        if (event !== undefined) {
            var scrollTop = $(window).scrollTop();
            var scrollLeft = $(window).scrollLeft();
            var windowWidth = $(window).width();
            var windowHeight = $(window).height();
            var leftpos, cposx, left, top, horizontalDirection, verticalDirection2, horizontalDirection2;
            if (event.args !== undefined) {
                cposx = parseInt(event.args.originalEvent.clientX);
                CustomJQX.columnheadercell = event.args.datafield;
                CustomJQX.columnheadertext = event.args.column.text;
                CustomJQX.columnheaderindex = event.args.columnindex;
                $("#grid").jqxGrid('selectcell', event.args.rowindex);
                setRepeatMenuState(CustomJQX.columnheadercell);

                horizontalDirection = windowWidth - cposx < 285 ? 'left' : 'right';
                $.each(_gridMenuSource, function (i, el) {
                    jqxGridMenu.jqxMenu('setItemOpenDirection', el.id, horizontalDirection, 'down');
                });

                horizontalDirection2 = windowWidth - cposx < 427 ? 'left' : 'right';
                jqxGridMenu.jqxMenu('setItemOpenDirection', 'menuHeaderAlign', horizontalDirection2, 'down');

                left = windowWidth - jqxGridMenu.width() - 3;
                leftpos = left < cposx ? left : cposx;

                top = parseInt(event.args.originalEvent.clientY) + scrollTop;
                if (top + jqxGridMenu.height() + 3 > windowHeight) {
                    top -= jqxGridMenu.height();
                }

                verticalDirection2 = windowHeight - top < 312 ? 'up' : 'down';
                jqxGridMenu.jqxMenu('setItemOpenDirection', 'menuAlignment', horizontalDirection, verticalDirection2);
                jqxGridMenu.jqxMenu('setItemOpenDirection', 'menuFormat', horizontalDirection, verticalDirection2);
                jqxGridMenu.jqxMenu('setItemOpenDirection', 'menuAggregationGroup', horizontalDirection, verticalDirection2);

                jqxGridMenu.jqxMenu('open', leftpos + scrollLeft, top);
                // for checking whether the selected cell is in grouping list
                checkGroupingState(CustomJQX.columnheadercell);
                checkComputedState(CustomJQX.columnheadercell);
                checkShowHideState(CustomJQX.columnheadercell);

                jqxGridMenu.jqxMenu('disable', 'menuAggregationGroup', CustomJQX.columnheaderindex === 1);
                jqxGridMenu.jqxMenu('disable', 'menuHideColumn', CustomJQX.getDisplayedColumns().length < 2);
            }
            else {
                if (headercontext !== undefined) {
                    var selectedColumn = headercontext === 'headercontext' ? CustomJQX.columnheadercell : headercontext;
                    cposx = parseInt(event.clientX);
                    setRepeatMenuState(selectedColumn);
                    checkGroupingState(selectedColumn);
                    checkComputedState(selectedColumn);
                    checkShowHideState(selectedColumn);

                    horizontalDirection = windowWidth - cposx < 285 ? 'left' : 'right';
                    $.each(_gridMenuSource, function (i, el) {
                        jqxGridMenu.jqxMenu('setItemOpenDirection', el.id, horizontalDirection, 'down');
                    });

                    horizontalDirection2 = windowWidth - cposx < 427 ? 'left' : 'right';
                    jqxGridMenu.jqxMenu('setItemOpenDirection', 'menuHeaderAlign', horizontalDirection2, 'down');

                    left = windowWidth - jqxGridMenu.width() - 3;
                    leftpos = left < cposx ? left : cposx;

                    top = parseInt(event.clientY) + scrollTop;
                    if (top + jqxGridMenu.height() + 3 > windowHeight) {
                        top -= jqxGridMenu.height();
                    }

                    verticalDirection2 = windowHeight - top < 312 ? 'up' : 'down';
                    jqxGridMenu.jqxMenu('setItemOpenDirection', 'menuAlignment', horizontalDirection, verticalDirection2);
                    jqxGridMenu.jqxMenu('setItemOpenDirection', 'menuFormat', horizontalDirection, verticalDirection2);
                    jqxGridMenu.jqxMenu('setItemOpenDirection', 'menuAggregationGroup', horizontalDirection, verticalDirection2);

                    jqxGridMenu.jqxMenu('open', leftpos + scrollLeft, top);

                    jqxGridMenu.jqxMenu('disable', 'menuAggregationGroup', CustomJQX.columnheaderindex === 1);
                    jqxGridMenu.jqxMenu('disable', 'menuHideColumn', CustomJQX.getDisplayedColumns().length < 2);
                }
                else {
                    jqxEmptyGridMenu.jqxMenu({ clickToOpen: true });
                    jqxEmptyGridMenu.jqxMenu('open', parseInt(event.clientX) + scrollLeft, parseInt(event.clientY) + scrollTop);
                }
            }
        }

        return false;
    };

    var setRepeatMenuState = function (col) {
        var _customState = CustomJQX.getCustomSaveStateObj();
        var h;
        if (/*@cc_on!@*/false || !!document.documentMode) {
            h = _customState.customJqxState.doNotRepeat.filter(function (newobj) { return newobj.elName === CustomJQX.columnheadercell; })[0];
        } else {
            h = _customState.customJqxState.doNotRepeat.find(function (newobj) { return newobj.elName === CustomJQX.columnheadercell; });
        }
        if (h === null || h === undefined || h.notRepeat === false) {
            $('#divDNRV').html('Do Not Repeat Values');
        } else {
            $('#divDNRV').html('Repeat Values');
        }
    }

    var checkShowHideState = function (col) {
        var _customState = CustomJQX.getCustomSaveStateObj();
        if (_customState.customJqxState.showhidedetails) {
            var h = _customState.customJqxState.showhidedetails.find(function (newobj) { return newobj.elName === col; });
            if (h !== null && h !== undefined) {
                if (h.state === true) {
                    $('#divShowDetails').parent().css('display', 'block');
                    $('#divHideDetails').parent().css('display', 'none');
                } else {
                    $('#divShowDetails').parent().css('display', 'none');
                    $('#divHideDetails').parent().css('display', 'block');
                }
            }
        }



    }

    var checkGroupingState = function (col) {
        //var _customState = CustomJQX.getCustomSaveStateObj();
        var h;
        if (/*@cc_on!@*/false || !!document.documentMode) {
            h = _gchkgroupheader.filter(function (newobj) { return newobj.title === col; })[0];
        } else {
            h = _gchkgroupheader.find(function (newobj) { return newobj.title === col; });
        }
        if (h !== undefined && h.chkremoveoradd == 'Add' && h.isgroup == true) {
            // $('#divDNRV').parent().css('display', 'none');
            $('#menuFilter').hide();
            //jqxGridMenu.jqxMenu('disable', 'menuFilter', true);
            jqxGridMenu.jqxMenu('disable', 'divAsc', true);
            $('#divAsc').parent().css('display', 'none');
            $('#divDesc').parent().css('display', 'none');
            $('#divRemoveSort').parent().css('display', 'none');
            $('#divShowDetails').parent().css('display', 'none');
            $('#divHideDetails').parent().css('display', 'block');
        }
        else {
            //   $('#divDNRV').parent().css('display', 'block'); 
            $('#menuFilter').show();
            //jqxGridMenu.jqxMenu('disable', 'menuFilter', false);
            $('#divAsc').parent().css('display', 'block');
            $('#divDesc').parent().css('display', 'block');
            $('#divRemoveSort').parent().css('display', 'block');
            $('#divShowDetails').parent().css('display', 'none');
            $('#divHideDetails').parent().css('display', 'none');
        }
    }

    var checkComputedState = function (col) {
        // commented for development
        var rData = CustomJQX.getRptData();
        var hIn;
        if (/*@cc_on!@*/false || !!document.documentMode) {
            hIn = rData.ColumnInformation.indexOf(rData.ColumnInformation.filter(function (newobj) { return newobj.SqlColumnName.toUpperCase() === col.toUpperCase(); })[0]);
        } else {
            hIn = rData.ColumnInformation.findIndex(function (newobj) { return newobj.SqlColumnName.toUpperCase() === col.toUpperCase(); });
        }

        if (hIn > -1) {
            if (rData.ColumnInformation[hIn].IsComputedColumn) {
                $('#divEditComputedColumn').parent().css('display', 'block');
                // $('#divComputedColumn').parent().css('display', 'none');
            }
            else {
                $('#divEditComputedColumn').parent().css('display', 'none');
                //  $('#divComputedColumn').parent().css('display', 'block');
            }
        }
    };

    /**
     * Select a column and remove selection from reviously selected column
     * @param {string} col Column ID aka datafield
     */
    var _selectgridcell = function (col) {
        if (col) {
            if (previousselectedcell) {
                deselectColumn(previousselectedcell);
            }
            selectColumn(col);
            previousselectedcell = col;
        }
    };

    /**
     * Select the column by changing its color and backgroud-color
     * @param {string} datafield Column ID aka datafield
     */
    var selectColumn = function (datafield) {
        $("div[data-col^='" + datafield + "-']").not(":has(.groupsheaderbar)").css({ 'background-color': '#0077BE', 'color': '#fff' });
    };

    /**
     * Remove selection from the column by removing its color and backgroud-color
     * @param {string} datafield Column ID aka datafield
     */
    var deselectColumn = function (datafield) {
        $("div[data-col^='" + datafield + "-']").css({ 'background-color': '', 'color': '' });
    };

    ////////// Report header change event for text/////////////////////
    var _onChangeText = function (val, tid) {
        if (val !== '') {
            $(_headercontrol).html(val);
            var _customState = CustomJQX.getCustomSaveStateObj();
            _customState.reportHeader[tid].text = val;
            _headercontrol = "";
        } else {
            var oldtext = $(_headercontrol)[0].textContent;
            $(_headercontrol).html(oldtext);
            _headercontrol = "";
        }
    }
    var _changeGeneralText = function () {
        var oldtext = $(_headercontrol)[0].textContent;
        var gridtext = $(_headercontrol)[0].id;
        var gridtexthash = "#textbox" + $(_headercontrol)[0].id;
        $(_headercontrol).html('<textarea  rows="5" cols="30" data-id="' + gridtext + '" onchange="subModuleG.onChangeText(this.value, this.id)" id="' + gridtext + '" onfocusout="subModuleG.onChangeText(this.value, this.id); return true;">' + oldtext + '</textarea>')
        $('textarea#' + gridtext).focus().putCursorAtEnd();
        $('textarea#' + gridtext).off('contextmenu').on('contextmenu', function (e) {
            e.stopImmediatePropagation();
        });
    }

    ////////Grid Header change text events ///////////////////////
    var _onGridheaderChange = function (val, headerdivid, selectedCol, oldtext) {

        //$("#grid").jqxGrid('beginupdate');
        // $(headerdivid).html(val);
        var newtext = val; //.replace(/\n/g, "<br />");
        var allCols = CustomJQX.getallreportColumns();
        var colArrIndex;
        if (/*@cc_on!@*/false || !!document.documentMode) {
            colArrIndex = allCols.indexOf(allCols.filter(function (newobj) {
                return newobj.datafield === $.trim(newtext.toLowerCase());
            })[0]);
        } else {
            colArrIndex = allCols.findIndex(function (newobj) {
                return newobj.datafield === $.trim(newtext.toLowerCase());
            });
        }

        if (colArrIndex == -1 || $.trim(newtext.toLowerCase()) === CustomJQX.columnheadercell) {
            var headselectedcol = "gridheader-" + selectedCol.replace(/ /g, '');
            var customState = CustomJQX.getCustomSaveStateObj();
            // return true;
            var headerTextArr = customState.customJqxState.headertext;
            var h;
            if (/*@cc_on!@*/false || !!document.documentMode) {
                h = headerTextArr.filter(function (newobj) { return newobj.refName === headselectedcol; })[0];
            } else {
                h = headerTextArr.find(function (newobj) { return newobj.refName === headselectedcol; });
            }
            //  CustomJQX.columnheadertext = val;
            if (h === null || h === undefined) {
                var tempObj = {};
                tempObj.elName = selectedCol;
                tempObj.textValue = $.trim(newtext);
                tempObj.refName = headselectedcol;
                customState.customJqxState.headertext.push(tempObj);
                CustomJQX.renameColName(tempObj)
            } else {
                h.textValue = $.trim(newtext);
                CustomJQX.renameColName(h)
            }

            // update the column name in report column list
            var _getrptcolumns = CustomJQX.getreportColumns();
            for (var i = 0; i < _getrptcolumns.length; i++) {
                if (_getrptcolumns[i].datafield === selectedCol) {
                    _getrptcolumns[i].text = $.trim(newtext);
                    break;
                }
            }
            CustomJQX.setreportColumns(_getrptcolumns);


            var _computedclm = customState.customJqxState.computedColumns;
            for (var i = 0; i < _computedclm.length; i++) {
                if (_computedclm[i].SqlColumnName === selectedCol) {
                    _computedclm[i].ColumnName = $.trim(newtext);
                    break;
                }
            }

            CustomJQX.setCustomSaveStateObj(customState);
            $("#grid").jqxGrid('setcolumnproperty', selectedCol, 'text', newtext);

            CustomJQX.getNewColumnHeight();
            //$('#grid').jqxGrid('autoresizecolumns', 'column');
            //$('#grid').jqxGrid('endupdate');
            //$('#grid').jqxGrid('updatebounddata');
        } else {
            var _errorTxt = '<div id="errorRenameHeader" style="position: absolute; z-index: 9999999; background: rgba(0,0,0,0.3); top:0%; left:0%; width: 100%; height: 100%;"><div class="jqx-notification-error" style="transform: translateX(-50%); left: 50%; top: 60px; border-radius:4px; width:50%; line-height: 100%; min-height:40px; text-align:center; position: relative;padding: 5px; padding-top: 10px;">Duplicate column names not allowed</div></div>'
            $('body').append(_errorTxt);
            setTimeout(function () {
                $('#errorRenameHeader').remove();
            }, 2000);
            $('.txtcontent').val(oldtext);
            // $("#grid").jqxGrid('setcolumnproperty', selectedCol, 'text', oldtext);
            //return false;
        }

        $("#grid").jqxGrid({ columnsreorder: true });
        $("#grid").jqxGrid("refreshdata");
    };

    var _changeGridHeaderText = function () {
        var headerdivid = "";
        var selectedCol = CustomJQX.columnheadercell;
        headerdivid = "#gridheader-" + CustomJQX.columnheadercell.replace(/ /g, '');
        //$(headerdivid)[0].innerHTML
        //$(headerdivid)[0].innerText
        var customState = CustomJQX.getCustomSaveStateObj();
        var headerTextArr = customState.customJqxState.headertext;
        var oldtext;
        var headIndex;
        if (/*@cc_on!@*/false || !!document.documentMode) {
            headIndex = headerTextArr.indexOf(headerTextArr.filter(function (newobj) { return newobj.elName === CustomJQX.columnheadercell; })[0]);
        } else {
            headIndex = headerTextArr.findIndex(function (newobj) { return newobj.elName === CustomJQX.columnheadercell; });
        }
        if (headIndex !== -1) {
            oldtext = headerTextArr[headIndex].textValue;
        } else {
            oldtext = CustomJQX.columnheadertext;
        }
        oldtext = oldtext.replace(/<br *\/?>/gi, '\n');
        var gridtext = "textbox" + CustomJQX.columnheadercell.replace(/ /g, '')
        var gridtexthash = "#textbox" + CustomJQX.columnheadercell.replace(/ /g, '')


        $(gridtexthash).css("z-index", "999");
        $(headerdivid).html('<textarea class="txtcontent" style="width:99%; position:absolute; left:2px; top:2px; z-index:9999" rows="3" id="' + gridtext + '">' + oldtext + '</textarea>')
        $(gridtexthash).focus().putCursorAtEnd();

        $(gridtexthash).off('contextmenu').on('contextmenu', function (e) {
            e.stopImmediatePropagation();
        });

        $(gridtexthash).off("focusout").on("focusout", function () {
            var t = $(gridtexthash).val();
            if (t !== '') {
                $('.modalbox').show();
                setTimeout(function () {
                    _onGridheaderChange(t, headerdivid, selectedCol, oldtext);
                    $('.modalbox').hide();
                }, 5);
            } else {
                $('.txtcontent').val(oldtext);
                $(gridtexthash).focus();

            }
        });
        $(gridtexthash).off("keydown").on("keydown", function (e) {
            if (e.keyCode == 65 && e.ctrlKey) {
                e.target.select()
            }
        })
        $(gridtexthash).off("keypress").on("keypress", function () {
            $(gridtexthash).focus();
        });
    }

    ////////////////////////// Show/Hide columns events ///////////////////////
    var callDeleteBox = function (ctrls) {
        ctrls.deleteConfirmpopup.jqxWindow({
            maxHeight: 150, maxWidth: 300, height: 150, width: 250,
            resizable: false, isModal: true, autoOpen: false, modalOpacity: 0.2,
            cancelButton: $('#btndeletecancel'),
            initContent: function () {
                $('#btndeleteok').jqxButton({ width: '65px' });
                $('#btndeletecancel').jqxButton({ width: '65px' });
            }
        });
    };

    /**
     * Create Customize Columns window
     * @param {any} ctrls Controls
     */
    var callshowhidepopup = function (ctrls) {
        /**@type {('none'|'contains'|'containsignorecase'|'equals'|'equalsignorecase'|'startswithignorecase'|'startswith'|'endswithignorecase'|'endswith')} */
        var searchMode = 'containsignorecase';

        var dc_btnAdd = $("#dc_btnAdd");
        var dc_btnRemove = $("#dc_btnRemove");
        var dc_btnOk = $('#dc_btnOk');
        var dc_btnCancel = $('#dc_btnCancel');
        var dc_btnReset = $('#dc_btnReset');
        var dc_lbHiddenCols = $("#dc_lbHiddenCols");
        var dc_lbSelectedCols = $("#dc_lbSelectedCols");

        ctrls.dc_window.jqxWindow({
            animationType: 'none',
            maxHeight: 450, minHeight: 450, height: 450,
            maxWidth: 646, minWidth: 646, width: 646,
            resizable: false, isModal: true, autoOpen: false, modalOpacity: 0.2,
            okButton: dc_btnOk, cancelButton: dc_btnCancel,
            initContent: function () {
                dc_btnAdd.jqxButton({ width: 80, height: 24 });
                dc_btnRemove.jqxButton({ width: 80, height: 24 });
                dc_btnReset.jqxButton({ width: 65 });
                dc_btnCancel.jqxButton({ width: 65 });
                dc_btnOk.jqxButton({ width: 65 });
                dc_btnOk.focus();
            }
        });

        dc_btnAdd.on('click', function (event) {
            moveListBoxItems(dc_lbHiddenCols, dc_lbSelectedCols);
        });

        dc_btnRemove.on('click', function (event) {
            moveListBoxItems(dc_lbSelectedCols, dc_lbHiddenCols);
        });

        dc_btnReset.on('click', function (event) {
            var columns = CustomJQX.getreportColumns();
            var hiddenColumns = columns.filter(function (x) { return !x.showonreport; });
            var displayedColumns = columns.filter(function (x) { return x.showonreport; });
            initListBox(dc_lbHiddenCols, hiddenColumns);
            initListBox(dc_lbSelectedCols, displayedColumns);
            var items = dc_lbSelectedCols.jqxListBox('getItems');
            dc_btnOk.jqxButton({ disabled: !items.length });
        });

        ctrls.dc_window.on('open', function (event) {
            var hiddenColumns = CustomJQX.getHiddenColumns();
            var displayedColumns = CustomJQX.getDisplayedColumns();

            initListBox(dc_lbHiddenCols, hiddenColumns);
            initListBox(dc_lbSelectedCols, displayedColumns);

            setTimeout(function () { dc_btnOk.jqxButton('focus'); }, 500);
        });

        ctrls.dc_window.on('close', function (event) {
            if (event.args.dialogResult.OK) {
                ctrls.grid.jqxGrid('showloadelement');

                var hiddenItems = dc_lbHiddenCols.jqxListBox('getItems');
                var selectedItems = dc_lbSelectedCols.jqxListBox('getItems');

                var customState = CustomJQX.getCustomSaveStateObj();
                customState.customJqxState.hiddencolumn = hiddenItems.map(function (x) {
                    return { id: x.value, title: x.label, isshowcol: false };
                });
                CustomJQX.setCustomSaveStateObj(customState);

                // Leaving this line of code for compatibility reason only. 
                // Some fuctions are incorrectly rely on _hidecolumnobj global array.
                // _hidecolumnobj global array should be removed.
                _hidecolumnobj = customState.customJqxState.hiddencolumn;

                setTimeout(function () {
                    ctrls.grid.jqxGrid('beginupdate');

                    // Hide columns
                    $.each(hiddenItems, function (i, val) {
                        if (ctrls.grid.jqxGrid('iscolumnvisible', val.value)) {
                            ctrls.grid.jqxGrid('hidecolumn', val.value);
                        }
                    });

                    // Show columns
                    $.each(selectedItems, function (i, val) {
                        if (!ctrls.grid.jqxGrid('iscolumnvisible', val.value)) {
                            ctrls.grid.jqxGrid('showcolumn', val.value);
                        }
                    });

                    ctrls.grid.jqxGrid('endupdate');
                    ctrls.grid.jqxGrid('hideloadelement');
                });
            }
        });

        /**
         * Move the selected items of source ListBox to target ListBox
         * @param {JQuery<HTMLElement>} sourceListBox A list box whos item will be removed
         * @param {JQuery<HTMLElement>} targetListBox A list box that will receive the items
         * @param {any} ctrls Controls
         */
        var moveListBoxItems = function (sourceListBox, targetListBox) {
            var selectedItems = sourceListBox.jqxListBox('getSelectedItems');
            sourceListBox.jqxListBox('clearSelection');
            $.each(selectedItems, function (i, val) {
                targetListBox.jqxListBox('addItem', val);
                sourceListBox.jqxListBox('removeItem', val);
            });
            setFilterPlaceHolder(sourceListBox);
            setFilterPlaceHolder(targetListBox);
            var items = dc_lbSelectedCols.jqxListBox('getItems');
            dc_btnOk.jqxButton({ disabled: !items.length });
        };

        /**
         * Initialize JqxListBox with given columns
         * @param {JQuery<HTMLElement>} jqxListBox A listbox to be initialized
         * @param {ReportColumn[]} columns Columns data
         * @param {any} ctrls Controls
         */
        var initListBox = function (jqxListBox, columns) {

            var renderer = function (index, label, value) {
                var showonreport = CustomJQX.getreportColumns().some(function (x) {
                    return x.datafield === value && !x.showonreport;
                });

                return showonreport ? label : '<i>' + label + '</i>';
            };

            var columnsData = {
                localdata: columns,
                datatype: "array",
                datafields: [{ name: 'datafield' }, { name: 'displaytext' }]
            };

            var source = new $.jqx.dataAdapter(columnsData);

            jqxListBox.jqxListBox({
                source: source,
                multipleextended: true,
                displayMember: 'displaytext',
                valueMember: 'datafield',
                width: '270px',
                height: '300px',
                filterable: true,
                searchMode: searchMode,
                renderer: renderer,
                enableHover: false
            });

            setFilterPlaceHolder(jqxListBox);
            clearFilter(jqxListBox);

            // Add or remove items on double click
            jqxListBox.dblclick(function (event) {
                if ($('.jqx-listitem-element').has(event.target).length) {
                    var source = $(event.currentTarget);
                    var target;
                    if (dc_lbHiddenCols.is(source)) {
                        target = dc_lbSelectedCols;
                    }
                    else if (dc_lbSelectedCols.is(source)) {
                        target = dc_lbHiddenCols;
                    }
                    moveListBoxItems(source, target);
                }
            });

            // Select all on Ctrl + A
            jqxListBox.keydown(function (event) {
                if (event.ctrlKey) {
                    var source = $(event.currentTarget);
                    source.jqxListBox({ searchMode: 'none' });

                    // Ctrl + 'A' or 'a'
                    if (event.keyCode === 65 || event.keyCode === 97) {
                        var selectedIndex = source.jqxListBox('selectedIndex');
                        var items = source.jqxListBox('getItems');
                        $.each(items, function (i) {
                            if (selectedIndex !== i) {
                                source.jqxListBox('selectIndex', i);
                            }
                        });
                        source.jqxListBox({ searchMode: searchMode });
                    }
                }
            });

            // Clear filter on Esc
            jqxListBox.find('[id^=filter]').keydown(function (event) {
                if (event.keyCode === 27) {
                    var filter = $(event.currentTarget);
                    if (filter.find('input').val()) {
                        event.stopPropagation();
                        var id = filter.attr('id').replace(/^filter/, '');
                        $('#' + id).jqxListBox('clearFilter');
                    }
                }
            });
        };

        /**
         * Set placeholder text for filter bases on current number of items in this ListBox
         * @param {JQuery<HTMLElement>} jqxListBox A jqxListBox
         */
        var setFilterPlaceHolder = function (jqxListBox) {
            var len = jqxListBox.jqxListBox('getItems').length;
            var text = 'filter columns (' + len + ')';
            jqxListBox.jqxListBox({ filterPlaceHolder: text });
        };

        /**
         * Clear jqxListBox filter if it is not empty
         * @param {JQuery<HTMLElement>} jqxListBox A jqxListBox
         */
        var clearFilter = function (jqxListBox) {
            var input = jqxListBox.find('input');
            if (input.length && input.val()) {
                jqxListBox.jqxListBox('clearFilter');
            }
        };
    };

    var _setcustomhiddencolum = function (ctrls) {
        var _customState = CustomJQX.getCustomSaveStateObj();
        _pushToAry(CustomJQX.columnheadercell, CustomJQX.columnheadertext, false, _hidecolumnobj);
        _customState.customJqxState.hiddencolumn = _hidecolumnobj;
        // _addremoveGroup(ctrls, CustomJQX.columnheadercell, 1, 1);
        CustomJQX.setCustomSaveStateObj(_customState);
        ctrls.grid.jqxGrid('setcolumnproperty', CustomJQX.columnheadercell, 'hidden', true);
        //  $('.modalbox').hide();
    }
    var getDeletedColumns = function () {
        return _deletedcolumns;
    }
    ////////////////////// Font Alignment events///////////////////////////////
    var _setAlignment = function (align, headerorcell, ctrls) {
        ctrls.grid.jqxGrid('beginupdate');
        var tempObj = {
        };
        tempObj.elName = CustomJQX.columnheadercell;
        if (headerorcell == "cell") {
            ctrls.grid.jqxGrid('setcolumnproperty', CustomJQX.columnheadercell, 'cellsalign', align);
            tempObj.cellsalign = align;
        }
        else if (headerorcell == "header") {
            ctrls.grid.jqxGrid('setcolumnproperty', CustomJQX.columnheadercell, 'align', align);
            tempObj.align = align;
        }

        ctrls.grid.jqxGrid('endupdate');

        var _customState = CustomJQX.getCustomSaveStateObj();
        var t;
        if (/*@cc_on!@*/false || !!document.documentMode) {
            t = _customState.customJqxState.alignment.filter(function (obj) {
                return obj.elName === CustomJQX.columnheadercell;
            })[0];
        } else {
            t = _customState.customJqxState.alignment.find(function (obj) {
                return obj.elName === CustomJQX.columnheadercell;
            });
        }

        if (t === null || t === undefined) {
            _customState.customJqxState.alignment.push(tempObj);
        }
        else {
            if (headerorcell == "cell") {
                t.cellsalign = align;
            } else {
                t.align = align;
            }
        }
        CustomJQX.setCustomSaveStateObj(_customState);
    };

    var _customFormatting = function (ctrls) {
        console.time('_customFormatting');

        var customSaveState = JSON.parse(localStorage.getItem('customSaveState'));
        CustomJQX.setCustomSaveStateObj(customSaveState);
        ctrls.grid.jqxGrid('beginupdate');
        for (var i = 0; i < customSaveState.customJqxState.format.length; i++) {
            var style = document.createElement('style');
            style.type = 'text/css';
            style.id = customSaveState.customJqxState.format[i].elName;
            if (style.id === 'aggr-cell') {
                style.innerHTML = ".jqx-grid-aggr-cell" + '{ font-family:' + customSaveState.customJqxState.format[i].style['fontfamily'] + '!important;font-weight: ' + customSaveState.customJqxState.format[i].style['fontweight'] + '!important;font-style:' + customSaveState.customJqxState.format[i].style['fontstyle'] + '!important; text-decoration-line:' + customSaveState.customJqxState.format[i].style['textdecorationline'] + '!important; background-color:#' + customSaveState.customJqxState.format[i].style['backgroundcolor'] + '!important; color:#' + customSaveState.customJqxState.format[i].style['color'] + '!important;font-size:' + customSaveState.customJqxState.format[i].style['fontsize'] + 'px !important;} ';
                document.getElementsByTagName('head')[0].appendChild(style);
            }
            else {
                style.innerHTML += ".jqx-grid-column-" + customSaveState.customJqxState.format[i].elName + '{ font-family:' + customSaveState.customJqxState.format[i].style['fontfamily'] + ';font-weight: ' + customSaveState.customJqxState.format[i].style['fontweight'] + ';font-style:' + customSaveState.customJqxState.format[i].style['fontstyle'] + '; text-decoration-line:' + customSaveState.customJqxState.format[i].style['textdecorationline'] + '; background-color:#' + customSaveState.customJqxState.format[i].style['backgroundcolor'] + '; color:#' + customSaveState.customJqxState.format[i].style['color'] + ';font-size:' + customSaveState.customJqxState.format[i].style['fontsize'] + 'px;} ';
                document.getElementsByTagName('head')[0].appendChild(style);
            }
        }

        for (var i = 0; i < customSaveState.customJqxState.format.length; i++) {
            if (customSaveState.customJqxState.format[i].elName != 'aggr-cell') {
                ctrls.grid.jqxGrid('setcolumnproperty', customSaveState.customJqxState.format[i].elName, 'cellclassname', 'jqx-grid-column-' + customSaveState.customJqxState.format[i].elName);
                subModuleG.objfontcellclass = {};
                subModuleG.objfontcellclass["datafield"] = customSaveState.customJqxState.format[i].elName;
                subModuleG.objfontcellclass["title"] = customSaveState.customJqxState.format[i].elName;
                subModuleG.objfontcellclass["value"] = "";
                subModuleG.objfontcellclass["cellclassname"] = 'jqx-grid-column-' + customSaveState.customJqxState.format[i].elName;
                subModuleG.objfontcellclass["chkcolumnstyleorconditionalstyle"] = true;
                subModuleG._setFontcellclass(subModuleG.objfontcellclass, subModuleG.arrytemprowcellclass)
            }
        }

        for (var i = 0; i < customSaveState.customJqxState.headformat.length; i++) {
            var headstyle = document.createElement('style');
            headstyle.type = 'text/css';
            headstyle.id = 'header' + customSaveState.customJqxState.headformat[i].elName;
            headstyle.innerHTML += ".jqx-grid-column-header-" + customSaveState.customJqxState.headformat[i].elName + '{ font-family:' + customSaveState.customJqxState.headformat[i].style['fontfamily'] + ';font-weight: ' + customSaveState.customJqxState.headformat[i].style['fontweight'] + ';font-style:' + customSaveState.customJqxState.headformat[i].style['fontstyle'] + ';text-decoration-line:' + customSaveState.customJqxState.headformat[i].style['textdecorationline'] + ';background-color:#' + customSaveState.customJqxState.headformat[i].style['backgroundcolor'] + ';color:#' + customSaveState.customJqxState.headformat[i].style['color'] + ';font-size:' + customSaveState.customJqxState.headformat[i].style['fontsize'] + 'px;} ';

            document.getElementsByTagName('head')[0].appendChild(headstyle);
            ctrls.grid.jqxGrid('setcolumnproperty', customSaveState.customJqxState.headformat[i].elName, 'classname', 'jqx-grid-column-header-' + customSaveState.customJqxState.headformat[i].elName);
        }

        for (var i = 0; i < customSaveState.customJqxState.alignment.length; i++) {
            ctrls.grid.jqxGrid('setcolumnproperty', customSaveState.customJqxState.alignment[i].elName, 'align', customSaveState.customJqxState.alignment[i].align);
            ctrls.grid.jqxGrid('setcolumnproperty', customSaveState.customJqxState.alignment[i].elName, 'cellsalign', customSaveState.customJqxState.alignment[i].cellsalign);
        }

        ctrls.grid.jqxGrid('endupdate');
        ////////////////////For Report Header text change///////////////////////////////////////////////
        _setReportTextChange(customSaveState.reportHeader.companyName, ctrls.genCompanyName);
        _setReportTextChange(customSaveState.reportHeader.reportCode, ctrls.genReportCode);

        if (customSaveState.customJqxState.headertext.length !== 0) {
            CustomJQX.renameColNames(customSaveState.customJqxState.headertext);
        }

        if (customSaveState.customJqxState.formatData.length !== 0) {
            subModuleJ.setFormattedData(ctrls, customSaveState.customJqxState.formatData);
        }

        if (customSaveState.customJqxState.aggregation.length !== 0) {
            subModuleJ.setSavedAggregation(ctrls, customSaveState.customJqxState.aggregation);
        }

        if (customSaveState.customJqxState.doNotRepeat.length !== 0) {
            subModuleJ.setDoNotRepeat(ctrls, customSaveState.customJqxState.doNotRepeat, _gchkgroupheader);
        }

        if (customSaveState.customJqxState.conditionalformatting.length !== 0) {
            _getcondtformat = customSaveState.customJqxState.conditionalformatting;
            _applyconditionformat(ctrls, true);
        }

        //TODO set pagesize on jqxGrid init
        if (customSaveState.customJqxState.pageBreak !== '') {
            ctrls.grid.jqxGrid('pagesize', parseInt(customSaveState.customJqxState.pageBreak));
        }

        // TODO no need to hide deleted columns, they should already be hidden on jqxGrid init
        if (customSaveState.customJqxState.deletecolumns.length !== 0) {
            _deletedcolumns = customSaveState.customJqxState.deletecolumns;
            ctrls.grid.jqxGrid('beginupdate');
            $.each(_deletedcolumns, function (i, el) {
                CustomJQX.removereportColumns(_deletedcolumns[i]["datafield"]);
                ctrls.grid.jqxGrid('setcolumnproperty', _deletedcolumns[i]["datafield"], 'hidden', true);
            });
            ctrls.grid.jqxGrid('endupdate');
        }


        if (customSaveState.customJqxState.sortOrder.length !== 0) {
            _gcustomsorting = customSaveState.customJqxState.sortOrder;
        }

        if (customSaveState.customJqxState.filtercondition.length !== 0) {
            _filtercondition = customSaveState.customJqxState.filtercondition;
            _tempfiltercondition = _filtercondition;
            _applyfilterconditions(ctrls, "temp");
        }
        else {
            _applysorting(ctrls);
            subModuleJ.toggleTempDNR(ctrls, true);
        }

        // TODO remove hide, columns are already hidden!
        if (customSaveState.customJqxState.hiddencolumn.length !== 0) {
            var hiddenColumns = customSaveState.customJqxState.hiddencolumn;
            _hidecolumnobj = hiddenColumns;
            ctrls.grid.jqxGrid('beginupdate');
            $.each(hiddenColumns, function (i, el) {
                ctrls.grid.jqxGrid('setcolumnproperty', hiddenColumns[i]["id"], 'hidden', true);
            });
            ctrls.grid.jqxGrid('endupdate');
        }

        subModuleJ.calcColWidth(); //TODO calcColWidth method is slow
        subModuleJ.setTableHeaderAggr();

        console.timeEnd('_customFormatting');
    };


    var removeobjectformatting = function (array, fieldname, chkparam) {
        var clmnvalue = CustomJQX.columnheadercell;
        var tarr = [];
        $.each(array, function (i, el) {
            if (array[i] !== undefined) {
                if (array[i][fieldname] !== clmnvalue) {
                    tarr.push(array[i]);
                }
            }
        });
        return tarr;
    }
    var _deleteFormatting = function (ctrls) {
        var _deletecustomState = CustomJQX.getCustomSaveStateObj();
        var _daggregation = _deletecustomState.customJqxState.aggregation;
        var _dalignment = _deletecustomState.customJqxState.alignment;
        var _dcdfformat = _deletecustomState.customJqxState.conditionalformatting;
        var _ddonotrepeat = _deletecustomState.customJqxState.doNotRepeat;
        var _dfiltercondition = _deletecustomState.customJqxState.filtercondition;
        var _dformat = _deletecustomState.customJqxState.format;
        var _dformatData = _deletecustomState.customJqxState.formatData;
        var _dheadertext = _deletecustomState.customJqxState.headertext;
        var _dheadformat = _deletecustomState.customJqxState.headformat;
        var _dhiddencolumn = _deletecustomState.customJqxState.hiddencolumn;
        var _dsortOrder = _deletecustomState.customJqxState.sortOrder;
        var _dsortinggrouping = _deletecustomState.customJqxState.sortinggrouping;
        //var _dchkfilter = false;
        _daggregation = removeobjectformatting(_daggregation, "elName");
        _deletecustomState.customJqxState.aggregation = _daggregation;
        _dalignment = removeobjectformatting(_dalignment, "elName");
        _deletecustomState.customJqxState.alignment = _dalignment;
        _dcdfformat = removeobjectformatting(_dcdfformat, "datafield");
        _getcondtformat = _dcdfformat;
        _deletecustomState.customJqxState.conditionalformatting = _dcdfformat;
        _ddonotrepeat = removeobjectformatting(_ddonotrepeat, "elName");
        _deletecustomState.customJqxState.doNotRepeat = _ddonotrepeat;
        _dformat = removeobjectformatting(_dformat, "elName");
        _deletecustomState.customJqxState.format = _dformat;
        _dformatData = removeobjectformatting(_dformatData, "elName");
        _deletecustomState.customJqxState.formatData = _dformatData;
        _dheadertext = removeobjectformatting(_dheadertext, "elName", "header");
        _deletecustomState.customJqxState.headertext = _dheadertext;
        _dheadformat = removeobjectformatting(_dheadformat, "elName");
        _deletecustomState.customJqxState.headformat = _dheadformat;
        _dhiddencolumn = removeobjectformatting(_dhiddencolumn, "id");
        _hidecolumnobj = _dhiddencolumn;
        _deletecustomState.customJqxState.hiddencolumn = _dhiddencolumn;
        _dsortOrder = removeobjectformatting(_dsortOrder, "elName");
        _deletecustomState.customJqxState.sortOrder = _dsortOrder;
        _gcustomsorting = _dsortOrder;
        _dsortinggrouping = removeobjectformatting(_dsortinggrouping, "title");
        _deletecustomState.customJqxState.sortinggrouping = _dsortinggrouping;
        _gchkgroupheader = _dsortinggrouping;
        //if (_dfiltercondition.length > 0) {
        //    _dchkfilter = true;
        //}
        _dfiltercondition = removeobjectformatting(_dfiltercondition, "datafield");
        _filtercondition = _dfiltercondition;
        _applyfilterconditions(ctrls);
        //  _deletecustomState.customJqxState.filtercondition = _dfiltercondition;
        CustomJQX.setCustomSaveStateObj(_deletecustomState);
        // _customFormatting(ctrls);
    };

    /**
     * @param {ReportHeaderDefinition} arr ReportHeaderDefinition
     * @param {JQuery<HTMLElement>} _headercontrol element
     */
    var _setReportTextChange = function (arr, _headercontrol) {
        if (arr.text != "") {
            $(_headercontrol)[0].textContent = arr.text;
            $(_headercontrol).css("font-family", arr.style['fontfamily']);
            $(_headercontrol).css("font-weight", arr.style['fontweight']);
            $(_headercontrol).css("font-style", arr.style['fontstyle']);
            $(_headercontrol).css("text-decoration-line", arr.style['textdecorationline']);
            $(_headercontrol).css("background-color", "#" + arr.style['backgroundcolor']);
            $(_headercontrol).css("color", "#" + arr.style['color']);
            $(_headercontrol).css("font-size", arr.style['fontsize'] + 'px');
        }
        _headercontrol = "";
    }
    var _setDefault = function (ctrls) {
        ctrls.genCompanyName.removeClass('report-table-header-border');
        ctrls.genReportTitle.removeClass('report-table-header-border');
        ctrls.genDateRange.removeClass('report-table-header-border');
        ctrls.genReportCode.removeClass('report-table-header-border');
        jqxGenMenu.jqxMenu('close');
    }

    /**
     * Create Sorting and Grouping window
     * @param {any} ctrls Controls
     */
    var callgroupingsortingBox = function (ctrls) {
        var dataAdapter;

        /** @type {string[]} */
        var groups;

        var sg_staticcontols = $('#divstatictimecontrols');
        var sg_linkaddsort = $('#hrefAddsort');
        var sg_btnok = $('#btngroupingOk');
        var sg_btncancel = $('#btngroupingCancel');
        var sg_btnClear = $('#btngroupingClear');

        ctrls.sg_popup.jqxWindow({
            animationType: 'none',
            maxWidth: 620, minWidth: 250, height: 'auto', width: 620,
            resizable: false, isModal: true, autoOpen: false, modalOpacity: 0.2,
            okButton: sg_btnok, cancelButton: sg_btncancel,
            initContent: function () {
                sg_btnok.jqxButton({ width: '65px' });
                sg_btncancel.jqxButton({ width: '65px' });
                sg_btnClear.jqxButton({ width: '65px' });
                isInitialized = true;
            }
        });

        ctrls.sg_popup.on('open', function (event) {
            groups = CustomJQX.getGroups();

            if (!dataAdapter) {
                // Init data adapter on first open
                dataAdapter = getColumnsDataAdapter();

                // Center window if it was opened for the first time
                ctrls.sg_popup.jqxWindow({ position: 'center' });
            }

            sg_staticcontols.empty();
            var sortinggrouping = CustomJQX.getSortingGrouping();
            $.each(sortinggrouping, function (i, x) {
                createSortingGrouping(dataAdapter, x, i);
            });

            sg_staticcontols.jqxSortable({
                cancel: '.jqx-dropdownlist,a.deleteSG',
                cursor: 'move'
            });

            updateAddLinkVisibility();

            setTimeout(function () { sg_btnok.jqxButton('focus'); }, 500);
        });

        ctrls.sg_popup.on('close', function (event) {
            if (event.args.dialogResult.OK) {
                var sortinggrouping = getSortingGroupingData();
                CustomJQX.getCustomSaveStateObj().customJqxState.sortinggrouping = sortinggrouping;

                // TODO: the assigment to _gchkgroupheader global object kept for compatibility only.
                // This global object should be removed as well as the following line of code.
                _gchkgroupheader = sortinggrouping;

                console.time('apply sorting/grouping/pagebreaks');
                ctrls.grid.jqxGrid('showloadelement');
                setTimeout(function () {
                    var autorowheight = ctrls.grid.jqxGrid('autorowheight');
                    var autoheight = ctrls.grid.jqxGrid('autoheight');
                    ctrls.grid.jqxGrid({ autorowheight: false, autoheight: false });

                    // when this report is standard, 
                    // and do-not-repeat is enabled for a column, 
                    // and user removes grouping for this column,
                    // disable do-not-repeat for this column
                    if (CustomJQX.isStandardReport()) {
                        $.each(sortinggrouping, function (i, x) {
                            if (!x.isgroup && groups.indexOf(x.title) > -1) {
                                subModuleJ.removeDNR(x.title, ctrls);
                            }
                        });
                    }

                    // apply sorting
                    ctrls.grid.jqxGrid('removesort');
                    $.each(sortinggrouping, function (i, x) {
                        ctrls.grid.jqxGrid('sortby', x.title, x.sorting);
                    });

                    // apply grouping
                    ctrls.grid.jqxGrid({ groups: CustomJQX.getGroups() });

                    _applyPBbygroup(ctrls);
                    ctrls.grid.jqxGrid('expandallgroups');
                    ctrls.grid.jqxGrid({ autorowheight: autorowheight, autoheight: autoheight });
                    _selectgridcell(previousselectedcell);
                    ctrls.grid.jqxGrid('hideloadelement');
                    console.timeEnd('apply sorting/grouping/pagebreaks');
                });
            }
        });

        ctrls.sg_popup.on('moving', function (event) {
            sg_staticcontols.jqxValidator('hide');
        });

        sg_linkaddsort.on('click', function () {
            // Adjust window position
            var windowHeight = $(window).height();
            var top = windowHeight - ctrls.sg_popup.height() - 2;
            var position = ctrls.sg_popup.position();
            if (position.top > top) {
                ctrls.sg_popup.jqxWindow('move', position.left, top);
            }

            // Add item
            createSortingGrouping(dataAdapter);
            updateAddLinkVisibility();
        });

        sg_btnClear.on('click', function () {
            $('.classruntimediv').remove();
            sg_staticcontols.jqxValidator('hide');
            sg_staticcontols.jqxValidator('validate');
            updateAddLinkVisibility();
        });

        sg_staticcontols.on('start', function (event) {
            sg_staticcontols.jqxValidator('hide');
        });

        sg_staticcontols.on('stop', function (event) {
            sg_staticcontols.jqxValidator('updatePosition');
            updateLabels();
            updateCheckBoxes(event);
        });

        sg_staticcontols.on('validationSuccess validationError', function (event) {
            sg_btnok.jqxButton({ disabled: !!event.args });
        });

        /**
         * Returns the list of sort columns
         * @returns {string[]} An array of selected sorting columns
         * */
        var getSortColumns = function () {
            return sg_staticcontols.find('.jqx-dropdownlist').map(function (i, e) {
                try {
                    return $(e).jqxDropDownList('getSelectedItem').value;
                } catch (e) {
                    return null;
                }
            }).toArray().filter(function (x) {
                return !!x;
            });
        };

        /**
         * Builds a SortingGroupingItem object based on current content of Sorting & Grouping window
         * @returns {SortingGroupingItem[]} sortinggrouping array
         */
        var getSortingGroupingData = function () {
            return $('.runtimediv').map(function (i, e) {
                var id = e.id.replace('runtimediv', "");
                var listBoxSelectedItem = $(e).find('.jqx-dropdownlist').jqxDropDownList('getSelectedItem');
                var sortdirection = $($(e).find('.jqx-radiobutton')[0]).jqxRadioButton('checked') ? 'asc' : 'desc';
                var isGroup = $(e).find('#jqxcheckboxgroupBy' + id).jqxCheckBox('checked');
                var isPageBreak = $(e).find('#jqxcheckboxpagebreak' + id).jqxCheckBox('checked');

                return {
                    title: listBoxSelectedItem.value,
                    chkremoveoradd: "Add", // remove?
                    isshowcol: true, // remove?
                    isgroup: isGroup,
                    displayname: listBoxSelectedItem.label,
                    //id: e.id, // remove?
                    position: i + 1,
                    sorting: sortdirection,
                    ispagebreak: isPageBreak
                };
            }).toArray();
        };

        /**
         * Builds a DataAdapter for columns DropDownList based on current report columns
         * @returns {any} DataAdapter
         * */
        var getColumnsDataAdapter = function () {
            var columns = CustomJQX.getreportColumns();
            var mappedColumns = columns.filter(function (x) {
                return x.datafield !== null;
            }).map(function (x) {
                return {
                    id: x.datafield,
                    title: x.text,
                    displaytext: x.text.replace(/<br *\/?>/gi, ' ').replace(/(\r\n|\n|\r)/gm, " ")
                };
            });

            var columnsData = {
                localdata: mappedColumns,
                datatype: "array"
            };

            return new $.jqx.dataAdapter(columnsData);
        };

        /**
         * Returns a next available numeric ID based on current content of Sorting & Grouping window
         * @returns {number} numeric ID
         * */
        var getNextId = function () {
            var ids = $('.runtimediv').map(function (i, e) {
                var id = e.id.replace('runtimediv', '');
                return parseInt(id);
            });

            var max = Math.max.apply(Math, ids);
            return ids.length ? max + 1 : 0;
        };

        /**
         * Create a SortingGrouping element and attaches it to the DOM
         * @param {any} dataAdapter A DataADapter for columns doropdown list
         * @param {SortingGroupingItem} data sortinggrouping data
         * @param {number} [index] element index (optional)
         */
        var createSortingGrouping = function (dataAdapter, data, index) {
            var sorting = data ? data.sorting : 'asc';
            var isgroup = data ? !!data.isgroup : false;
            var ispagebreak = data ? !!data.ispagebreak : false;
            var datafield = data ? data.title : undefined;
            var id = index || getNextId();

            if (!datafield) {
                var sortColumns = getSortColumns();
                var column = dataAdapter.records.filter(function (x) { return sortColumns.indexOf(x.id) === -1; })[0];
                datafield = column ? column.id : undefined;
            }

            var mainruntimediv = document.getElementById("divstatictimecontrols");
            var runtimediv = document.createElement("div");
            runtimediv.id = "runtimediv" + id;
            runtimediv.className = "runtimediv";
            mainruntimediv.appendChild(runtimediv);

            var reorderdiv = document.createElement('div');
            reorderdiv.id = 'reorderdiv-' + id;
            reorderdiv.className = 'reorder-wrap';

            var reorderbtn = document.createElement('div');
            reorderbtn.id = 'reorder-' + id;
            reorderbtn.className = 'reorderbtn';
            reorderbtn.title = 'Reorder';
            reorderdiv.appendChild(reorderbtn);

            var sortbydiv = document.createElement("div");
            sortbydiv.style.cssText = "height:20px;";

            var wrapdiv = document.createElement('div');
            wrapdiv.id = 'runtime-div-' + id;
            wrapdiv.className = 'classruntimediv runtimediv-content';
            wrapdiv.appendChild(reorderdiv);
            wrapdiv.appendChild(runtimediv);
            var clearbothdiv = document.createElement('div');
            clearbothdiv.cssText = 'clear: both;';
            wrapdiv.appendChild(clearbothdiv);
            mainruntimediv.appendChild(wrapdiv);
            runtimediv.appendChild(sortbydiv);

            // Create Sort By / Then By label
            var isortbydiv = document.createElement("div");
            isortbydiv.classList.add('sg-label', 'sort-by-label');
            isortbydiv.style.cssText = "float: left";
            isortbydiv.textContent = id === 0 ? "Sort By" : "Then By";
            sortbydiv.appendChild(isortbydiv);

            // Page Break label
            var pbdiv = document.createElement("div");
            pbdiv.classList.add('sg-label', 'page-break-label');
            pbdiv.style.cssText = "float:right;margin-right: 45px;";
            pbdiv.textContent = id === 0 ? "Page Break" : '';
            sortbydiv.appendChild(pbdiv);

            // Group By label
            var gsortbydiv = document.createElement("div");
            gsortbydiv.classList.add('sg-label', 'group-by-label');
            gsortbydiv.style.cssText = "float:right;margin-right: 20px;";
            gsortbydiv.textContent = id === 0 ? "Group By" : '';
            sortbydiv.appendChild(gsortbydiv);

            // Create dropdownlist
            var drpdiv = document.createElement("div");
            drpdiv.id = "jqxsortingdropdown" + id;
            drpdiv.style.cssText = "float:left;width:350px;";
            runtimediv.appendChild(drpdiv);

            // Create radio buttons
            var rdldiv = document.createElement("div");
            rdldiv.id = "jqxascending" + id;
            rdldiv.style.cssText = "float:left;margin-top:-14px;margin-left: 10px";
            runtimediv.appendChild(rdldiv);

            var rdlinsidediv = document.createElement("div");
            rdlinsidediv.style.cssText = "float:right;";
            rdldiv.appendChild(rdlinsidediv);

            var rdl1div = document.createElement("div");
            rdl1div.id = "jqxradiobutton-" + id;
            rdl1div.textContent = "Ascending";
            rdlinsidediv.appendChild(rdl1div);

            var rdl2div = document.createElement("div");
            rdl2div.id = "jqxradiobutton_" + id;
            rdl2div.textContent = "Descending";
            rdlinsidediv.appendChild(rdl2div);


            // Group by check box
            var chkdiv = document.createElement("div");
            chkdiv.style.cssText = "float:right;margin-right: 45px";
            runtimediv.appendChild(chkdiv);

            var chk1div = document.createElement("div");
            chk1div.id = "jqxcheckboxgroupBy" + id;
            chkdiv.appendChild(chk1div);

            // Page break by group by check box
            var pbchkdiv = document.createElement("div");
            pbchkdiv.style.cssText = "float:right;margin-top:-25px;margin-right: -30px";
            runtimediv.appendChild(pbchkdiv);

            var pbchk1div = document.createElement("div");
            pbchk1div.id = "jqxcheckboxpagebreak" + id;
            pbchkdiv.appendChild(pbchk1div);

            // Delete link
            var ahyperlinkelement = document.createElement('a');
            var textnode = document.createTextNode("Delete");
            ahyperlinkelement.appendChild(textnode);
            ahyperlinkelement.id = "DeleteSort" + id;
            ahyperlinkelement.title = "Delete";
            ahyperlinkelement.className = "deleteSG";
            ahyperlinkelement.href = "#";
            runtimediv.appendChild(ahyperlinkelement);

            // Init components
            var dropDownList = $('#' + drpdiv.id);
            var sortAsc = $("#" + rdl1div.id);
            var sortDesc = $("#" + rdl2div.id);
            var groupCheckBox = $("#" + chk1div.id);
            var pageBreakCheckBox = $("#" + pbchk1div.id);

            dropDownList.jqxDropDownList({
                selectedIndex: 0,
                width: 250,
                height: 32,
                source: dataAdapter,
                displayMember: "displaytext",
                valueMember: "id"
            });

            if (datafield) {
                dropDownList.jqxDropDownList('selectItem', datafield);
            }

            dropDownList.on('open', function (event) {
                sg_staticcontols.jqxValidator('hide');
            });

            sortAsc.jqxRadioButton({ groupName: id, width: 120, height: 25, checked: sorting === 'asc' });
            sortDesc.jqxRadioButton({ groupName: id, width: 120, height: 25, checked: sorting === 'desc' });
            groupCheckBox.jqxCheckBox({ width: 120, height: 25, checked: isgroup });
            pageBreakCheckBox.jqxCheckBox({ width: 120, height: 25, checked: ispagebreak });

            sg_staticcontols.jqxValidator('hide');
            sg_staticcontols.jqxValidator({ rules: getValidationRules(), position: 'top' });
            sg_staticcontols.jqxValidator('validate');

            $("#" + ahyperlinkelement.id).bind('click', function (event) {
                document.getElementById(wrapdiv.id).remove();
                sg_staticcontols.jqxValidator('hide');
                sg_staticcontols.jqxValidator({ rules: getValidationRules() });
                sg_staticcontols.jqxValidator('validate');
                updateAddLinkVisibility();
            });

            groupCheckBox.on('click', function (e) {
                var checked = $(this).jqxCheckBox('checked');
                var groupByCheckBoxes = $('[id^="jqxcheckboxgroupBy"]');
                var pageBreakCheckBoxes = $('[id^="jqxcheckboxpagebreak"]');
                var index = groupByCheckBoxes.index($(this));
                $.each(groupByCheckBoxes, function (i, x) {
                    if (checked && i <= index)
                        $(x).jqxCheckBox({ checked: true });
                    if (!checked && i >= index) {
                        $(x).jqxCheckBox({ checked: false });
                        $(pageBreakCheckBoxes[i]).jqxCheckBox({ checked: false });
                    }
                });
            });

            pageBreakCheckBox.on('click', function (e) {
                var checked = $(this).jqxCheckBox('checked');
                var groupByCheckBoxes = $('[id^="jqxcheckboxgroupBy"]');
                var pageBreakCheckBoxes = $('[id^="jqxcheckboxpagebreak"]');
                var index = pageBreakCheckBoxes.index($(this));
                $.each(pageBreakCheckBoxes, function (i, x) {
                    if (checked && i <= index) {
                        $(x).jqxCheckBox({ checked: true });
                        $(groupByCheckBoxes[i]).jqxCheckBox({ checked: true });
                    }
                    if (!checked && i > index) {
                        $(x).jqxCheckBox({ checked: false });
                    }
                });
            });
        };

        /**
         * Selects or deselects Group By and Page Break checkboes based on their position.
         * @param {any} event JQuery event. TODO pass element instead of an event.
         */
        var updateCheckBoxes = function (event) {
            var groupByCheckBox = $(event.args.item).find('[id^="jqxcheckboxgroupBy"]');
            var pageBreakCheckBox = $(event.args.item).find('[id^="jqxcheckboxpagebreak"]');
            var groupByChecked = groupByCheckBox.jqxCheckBox('checked');
            var pageBreakChecked = pageBreakCheckBox.jqxCheckBox('checked');

            var groupByCheckBoxes = $('[id^="jqxcheckboxgroupBy"]');
            var pageBreakCheckBoxes = $('[id^="jqxcheckboxpagebreak"]');

            var groupByIndex = groupByCheckBoxes.index(groupByCheckBox);
            var pageBreakIndex = pageBreakCheckBoxes.index(pageBreakCheckBox);

            $.each(groupByCheckBoxes, function (i, x) {
                if (groupByChecked && i <= groupByIndex)
                    $(x).jqxCheckBox({ checked: true });
                if (!groupByChecked && i >= groupByIndex) {
                    $(x).jqxCheckBox({ checked: false });
                    $(pageBreakCheckBoxes[i]).jqxCheckBox({ checked: false });
                }
            });

            $.each(pageBreakCheckBoxes, function (i, x) {
                if (pageBreakChecked && i <= pageBreakIndex) {
                    $(x).jqxCheckBox({ checked: true });
                    $(groupByCheckBoxes[i]).jqxCheckBox({ checked: true });
                }
                if (!pageBreakChecked && i > pageBreakIndex) {
                    $(x).jqxCheckBox({ checked: false });
                }
            });
        };

        /**
         * Returns validation rules for columns DropDownLists
         * @returns {{input:string, message:string, action:string, rule:(Function|string)}} validation rule object
         * */
        var getValidationRules = function () {
            return sg_staticcontols.find('.classruntimediv').map(function (i, element) {
                var id = element.id.replace('runtime-div-', '');
                var selector = '#jqxsortingdropdown' + id;

                $(selector).on('change', function (event) {
                    sg_staticcontols.jqxValidator('validate');
                });

                return {
                    input: selector,
                    message: 'Duplicate values are not allowed',
                    action: 'valuechanged',
                    rule: (function (target) {
                        return function () {
                            var dropdown = target.jqxDropDownList('getSelectedItem');
                            if (!dropdown) {
                                return true;
                            }
                            var selected = dropdown.value;
                            var duplicates = getSortColumns().filter(function (x) {
                                return x === selected;
                            });
                            var isValid = duplicates.length === 1;

                            var border = isValid ? '' : '2px solid red';
                            $(target).css('outline', border);

                            return isValid;
                        };
                    })($(selector))
                };
            });
        };

        /**
         * Makes the ADD MORE link visible or hidden based on current
         * number of sortinggrouping items on the window
         * */
        var updateAddLinkVisibility = function () {
            var controls = $('#divstatictimecontrols > div.classruntimediv');
            if (controls.length < 6) {
                sg_linkaddsort.show();
            } else {
                sg_linkaddsort.hide();
            }
        };

        /**
         * Changes label's text of sortinggrouping items based on their position
         * */
        var updateLabels = function () {
            $('.sort-by-label').each(function (i, x) {
                $(x).text(i === 0 ? 'Sort By' : 'Then By');
            });
            $('.group-by-label').each(function (i, x) {
                $(x).text(i === 0 ? 'Group By' : '');
            });
            $('.page-break-label').each(function (i, x) {
                $(x).text(i === 0 ? 'Page Break' : '');
            });
        };
    }; // End Sorting and Grouping window

    var capitaliseFirstLetter = function (string) {
        return string.charAt(0).toUpperCase() + string.slice(1);
    };

    /**
     * 
     * @param {Array} rows sortdata array
     * @param {string[]} groupsname groups with page breaks
     * @returns {Object.<number, number>} page break structure
     */
    var getPBstrucrureByGroups = function (rows, groupsname) {
        if (groupsname.length == 0 || !rows)
            return null;
        var pages_size = {};//example {page_number: rows_count}
        var count = 0;
        var page_number = 0;
        var currEl, nextEl;
        for (var i = 0; i < rows.length - 1; i++) {
            count++;
            for (var j = 0; j < groupsname.length; j++) {
                currEl = rows[i].value[groupsname[j]];
                nextEl = rows[i + 1].value[groupsname[j]];
                if (Object.prototype.toString.call(nextEl) === '[object Date]') {
                    if (currEl.valueOf() != nextEl.valueOf()) {
                        pages_size[page_number++] = count;
                        if (i + 2 == rows.length) {
                            pages_size[page_number] = count;
                        }
                        count = 0;
                        break;
                    }
                }
                else if (currEl != nextEl) {
                    pages_size[page_number++] = count;
                    if (i + 2 == rows.length) {
                        pages_size[page_number] = count;
                    }
                    count = 0;
                    break;
                }
                else if (i + 2 == rows.length) {
                    pages_size[page_number] = ++count;
                    break;
                }
            }
        }
        return pages_size;
    };

    var getPBstrucrureByRows = function (pbstructure, rowscount, pbsize) {
        var newPBStructure = {};
        var newPageNumber = 0;
        if (pbstructure) {
            var pagesize;
            var pagecount;
            for (var page in pbstructure) {
                pagesize = pbstructure[page];
                pagecount = parseInt(pagesize / pbsize);
                for (var i = 0; i < pagecount; i++) {
                    newPBStructure[newPageNumber++] = pbsize;
                }
                if (pagesize % pbsize > 0)
                    newPBStructure[newPageNumber++] = pagesize % pbsize;
            }
        }
        else {
            for (var i = pbsize; i <= rowscount; i += pbsize) {
                newPBStructure[newPageNumber++] = pbsize;
            }
            if (rowscount % pbsize > 0)
                newPBStructure[newPageNumber++] = rowscount % pbsize;
        }
        return Object.size(newPBStructure) > 0 ? newPBStructure : null;
    };

    /**
     * @returns {string[]} An array of grouped datafiels with page breaks
     */
    var getPBGroupsName = function () {
        var grp = CustomJQX.getCustomSaveStateObj().customJqxState.sortinggrouping;
        var groupsName = [];
        var i = 0;
        for (; i < grp.length; i++) {
            if (!grp[i].ispagebreak)
                break;
            groupsName.push(grp[i].title);
        }
        return groupsName;
    }
    var getPBstructure = function (rows) {
        var grpsName = getPBGroupsName();
        var pbStructureByGroups = getPBstrucrureByGroups(rows, grpsName);
        var pb = CustomJQX.getCustomSaveStateObj().customJqxState.pageBreak;
        var pbStructureByRows = getPBstrucrureByRows(pbStructureByGroups, Object.size(rows), pb ? parseInt(pb) : CustomJQX.getBasePageSize());
        return pbStructureByRows;
    }

    var getNumberRowsbyPagenum = function (pbstructure, pagenum) {
        var numberRows = 0;
        for (var i = 0; i < pagenum && i < Object.size(pbstructure); i++) {
            numberRows += pbstructure[i];
        }
        return numberRows;
    }

    var getPagenumbyNumberRows = function (pbstructure, numberRows) {
        var newNumberRows = 0;
        var pagenum = 0;
        for (; pagenum < Object.size(pbstructure) && newNumberRows < numberRows; pagenum++) {
            newNumberRows += pbstructure[pagenum];
        }
        return pagenum > 0 ? pagenum - 1 : 0;
    };

    var _applyPBbygroup = function (ctrls) {
        console.time('_applyPBbygroup');

        var _pbstructure = getPBstructure(ctrls.grid.jqxGrid('dataview').sortdata);
        if (_pbstructure) {
            var old_pbstructure = ctrls.grid.jqxGrid('pbstructure');
            var currentPage = ctrls.grid.jqxGrid('dataview').pagenum;
            var currNumberRows = getNumberRowsbyPagenum(old_pbstructure, currentPage);
            var newPageNum = getPagenumbyNumberRows(_pbstructure, currNumberRows);
            ctrls.grid.jqxGrid('pbstructure', _pbstructure);
            ctrls.grid.jqxGrid('pagesize', _pbstructure[newPageNum]);
            if (currentPage != newPageNum)
                ctrls.grid.jqxGrid('gotopage', newPageNum);
            else {
                $("#grid div[title='previous']").jqxButton({ disabled: newPageNum == 0 });
                $("#grid div[title='next']").jqxButton({ disabled: newPageNum == (Object.size(_pbstructure) - 1) });
            }
        }
        else {
            var pb = CustomJQX.getCustomSaveStateObj().customJqxState.pageBreak;
            ctrls.grid.jqxGrid('pbstructure', null);
            ctrls.grid.jqxGrid('pagesize', pb ? parseInt(pb) : CustomJQX.getBasePageSize());
        }

        console.timeEnd('_applyPBbygroup');
    };

    /**
    *
    * @param {any} ctrls Controls
    * @param {boolean} chkcondforgroup unknown
    */
    var _applysortinggrouping = function (ctrls, chkcondforgroup) {
        console.time('_applysortinggrouping');
        if (chkcondforgroup !== undefined) {
            ctrls.grid.jqxGrid({ autorowheight: false, autoheight: false });
        }

        subModuleJ.toggleTempDNR(ctrls, false);
        _removesorting(ctrls);
        _gchkgroupheader = _applygrouping(ctrls, chkcondforgroup);
        _applysorting(ctrls, chkcondforgroup);

        if (chkcondforgroup !== undefined) {
            ctrls.grid.jqxGrid({ autorowheight: true, autoheight: true });
        }
        subModuleJ.toggleTempDNR(ctrls, true);
        console.timeEnd('_applysortinggrouping');
    };

    /**
     * 
     * @param {any} ctrls Controls
     * @param {any} chkcondforgroup unknown
     * @returns {SortingGroupingItem[]} Sorting Grouping data
     */
    var _applygrouping = function (ctrls, chkcondforgroup) {
        /**  @type {string[]} */
        var temprptcolumn = [];

        /**  @type {SortingGroupingItem[]} */
        var tempgrparray = [];

        /**  @type {SortingGroupingItem[]} */
        var newgrparray = [];

        $.extend(tempgrparray, _gchkgroupheader);
        tempgrparray = _removeDuplicatesforgrouping(tempgrparray, "title", "chkremoveoradd");
        tempgrparray = tempgrparray.sort(function (a, b) { return a.position - b.position });

        for (var i = 0; i < tempgrparray.length; i++) {
            if (chkcondforgroup !== undefined) {
                ctrls.grid.jqxGrid('sortby', tempgrparray[i]["title"], null); // removes sorting
            }
            ctrls.grid.jqxGrid('setcolumnproperty', tempgrparray[i]["title"], 'hidden', false);
            var hiddenindex;
            if (/*@cc_on!@*/false || !!document.documentMode) {
                hiddenindex = _hidecolumnobj.indexOf(_hidecolumnobj.filter(function (newobj) {
                    return newobj.id == tempgrparray[i]["title"];
                })[0]);
            } else {
                hiddenindex = _hidecolumnobj.findIndex(function (newobj) {
                    return newobj.id == tempgrparray[i]["title"];
                });
            }
            if (hiddenindex != -1) {
                _hidecolumnobj.splice(hiddenindex, 1);
            }
            if (tempgrparray[i]["chkremoveoradd"] == "Add") {
                if (tempgrparray[i]["isgroup"] == true) {
                    temprptcolumn.push(tempgrparray[i]["title"]);
                }
                newgrparray.push(tempgrparray[i]);
            }
        }

        for (var i = 0; i < _temphiddencolumns.length; i++) {
            ctrls.grid.jqxGrid('setcolumnproperty', _temphiddencolumns[i]["id"], 'hidden', true);
            _hidecolumnobj.push(_temphiddencolumns[i]);
        }

        _temphiddencolumns = [];
        ctrls.grid.jqxGrid({ groups: temprptcolumn });
        ctrls.grid.jqxGrid('expandallgroups');
        ctrls.grid.jqxGrid('hideloadelement');
        _gchkgroupheader = newgrparray;
        return _gchkgroupheader;
    };

    var _removesorting = function (ctrls, chkcondforgroup) {
        var sortcolumns = ctrls.grid.jqxGrid("getsortcolumns");
        var chkhidden = false;
        if (sortcolumns.length !== 0) {
            for (var i = 0; i < sortcolumns.length; i++) {
                chkhidden = ctrls.grid.jqxGrid('getcolumnproperty', sortcolumns[i]["dataField"], 'hidden');
                if (chkhidden) {
                    ctrls.grid.jqxGrid('setcolumnproperty', sortcolumns[i]["dataField"], 'hidden', false);
                    var hiddenindex;
                    if (/*@cc_on!@*/false || !!document.documentMode) {
                        hiddenindex = _hidecolumnobj.indexOf(_hidecolumnobj.filter(function (newobj) {
                            return newobj.id == sortcolumns[i]["dataField"];
                        })[0]);
                    } else {
                        hiddenindex = _hidecolumnobj.findIndex(function (newobj) {
                            return newobj.id == sortcolumns[i]["dataField"];
                        });
                    }
                    if (hiddenindex != -1) {
                        _temphiddencolumns.push(_hidecolumnobj[hiddenindex]);
                        _hidecolumnobj.splice(hiddenindex, 1);
                    }
                }
                ctrls.grid.jqxGrid('sortby', sortcolumns[i]["dataField"], null);
            }
        }
    };

    var _applysorting = function (ctrls, chkcondforgroup) {
        _gchkgroupheader = CustomJQX.getSortingGrouping();
        for (var i = 0; i < _gchkgroupheader.length; i++) {
            ctrls.grid.jqxGrid('sortby', _gchkgroupheader[i]["title"], _gchkgroupheader[i]["sorting"]);
        }
        ctrls.grid.jqxGrid('beginupdate');
        for (var i = 0; i < _gchkgroupheader.length; i++) {
            if (_gchkgroupheader[i]["isgroup"] == true) {
                var hiddenindex;
                if (/*@cc_on!@*/false || !!document.documentMode) {
                    hiddenindex = _hidecolumnobj.indexOf(_hidecolumnobj.filter(function (newobj) {
                        return newobj.id == _gchkgroupheader[i]["title"];
                    })[0]);
                } else {
                    hiddenindex = _hidecolumnobj.findIndex(function (newobj) {
                        return newobj.id == _gchkgroupheader[i]["title"];
                    });
                }
                if (_gchkgroupheader[i]["isshowcol"] == false) {
                    if (hiddenindex == -1) {
                        _pushToAry(_gchkgroupheader[i]["title"], _gchkgroupheader[i]["displayname"], false, _hidecolumnobj);
                    }
                    ctrls.grid.jqxGrid('setcolumnproperty', _gchkgroupheader[i]["title"], 'hidden', true);

                }

            }
        }
        ctrls.grid.jqxGrid('endupdate');
        if (chkcondforgroup !== undefined && chkcondforgroup == true) {
            subModuleJ.calcColWidth();
            subModuleJ.setTableHeaderAggr();
        }
    };

    var _applysortingbyIndividuals = function (ctrls, sorttype) {
        var gSort = [];
        if (_gcustomsorting.length !== 0) {
            for (var i = 0; i < _gcustomsorting.length; i++) {
                if (_gcustomsorting !== undefined) {
                    var csortindex;
                    if (/*@cc_on!@*/false || !!document.documentMode) {
                        csortindex = _gchkgroupheader.indexOf(_gchkgroupheader.filter(function (newobj) {
                            return newobj.title === _gcustomsorting[i]["elName"] && newobj.chkremoveoradd == "Add";
                        })[0]);
                    } else {
                        csortindex = _gchkgroupheader.findIndex(function (newobj) {
                            return newobj.title === _gcustomsorting[i]["elName"] && newobj.chkremoveoradd == "Add";
                        });
                    }
                    if (csortindex == -1) {
                        $("#grid").jqxGrid('sortby', _gcustomsorting[i]["elName"], null);
                        //  _gcustomsorting.splice(i, 1);
                    }
                    else {
                        gSort.push(_gcustomsorting[i]);
                    }
                }
            }
        }
        _gcustomsorting = gSort;
        _gcustomsorting = _updatesortingarray(CustomJQX.columnheadercell, sorttype, 'add', false, _gcustomsorting);

        return _gcustomsorting;
    };

    var _setcustomsorting = function () {
        var _customState = CustomJQX.getCustomSaveStateObj();
        _customState.customJqxState.sortOrder = _gcustomsorting;
        CustomJQX.setCustomSaveStateObj(_customState);
    }
    //////////////////////// show / hide details ////////////////////////////
    var showhideGroupDetails = function (ctrls, collapseGroup, columnname, updateState) {
        var groupsCount = ctrls.grid.jqxGrid('groups');
        var grouplevel = groupsCount.indexOf(columnname);
        ctrls.grid.jqxGrid({ grouplevel: grouplevel });
        // var grp =  ctrls.grid.jqxGrid('grouplevel');
        var rootgroupnum = ctrls.grid.jqxGrid('getrootgroupscount');
        var rows = ctrls.grid.jqxGrid('getdisplayrows');
        for (var i = 0; i < rootgroupnum; i++) {
            var rootgroup = ctrls.grid.jqxGrid('getgroup', i);
            var currRootGroup;
            if (/*@cc_on!@*/false || !!document.documentMode) {
                currRootGroup = rows.filter(function (obj) { return obj.group === rootgroup.group })[0];
            } else {
                currRootGroup = rows.find(function (obj) { return obj.group === rootgroup.group });
            }
            if (currRootGroup.level !== grouplevel) {
                loopSubGroup(ctrls, currRootGroup.subGroups, grouplevel, i, collapseGroup);
            } else {
                toggleGroupEvent(ctrls, i, collapseGroup, grouplevel);
            }
        }

        if (updateState) {
            updateShowHideState(ctrls, columnname, collapseGroup);
            $('.modalbox').hide();
        }
    }

    var loopSubGroup = function (ctrls, group, grouplevel, indexCount, collapseGroup) {
        for (var i = 0; i < group.length; i++) {
            if (group[i].totalsrow !== true) {
                currCount = indexCount + '.' + i;
                var currgroup = group[i];
                if (currgroup.level !== grouplevel) {
                    loopSubGroup(ctrls, currgroup.subGroups, grouplevel, currCount, collapseGroup);
                } else {
                    toggleGroupEvent(ctrls, currCount, collapseGroup, grouplevel);
                }
            }
        }
    }

    var toggleGroupEvent = function (ctrls, count, collapseGroup, grplevel) {
        //    console.log(grplevel)
        var cg = (collapseGroup === true) ? 'collapsegroup' : 'expandgroup';
        // if(collapseGroup){
        //     cg =  'collapsegroup';
        // }else{
        //     cg =  'expandgroup';
        // }
        ctrls.grid.jqxGrid(cg, count, grplevel);
    }

    var updateShowHideState = function (ctrls, colname, collapsegroup) {

        var customSaveState = CustomJQX.getCustomSaveStateObj();
        var tempCustState = $.extend({}, customSaveState);
        if (!tempCustState.customJqxState.showhidedetails) {
            tempCustState.customJqxState.showhidedetails = new Array();
        }
        if (collapsegroup) {
            var showhideObj = {};
            showhideObj.elName = colname;
            showhideObj.state = collapsegroup;
            tempCustState.customJqxState.showhidedetails.push(showhideObj);
        } else {
            var tempIndex;
            if (/*@cc_on!@*/false || !!document.documentMode) {
                tempIndex = tempCustState.customJqxState.showhidedetails.indexOf(tempCustState.customJqxState.showhidedetails.filter(function (newobj) {
                    return obj.elName === colname;
                })[0]);
            } else {
                tempIndex = tempCustState.customJqxState.showhidedetails.findIndex(function (obj) { return obj.elName === colname });
            }
            tempCustState.customJqxState.showhidedetails.splice(tempIndex, 1);
        }
        CustomJQX.setCustomSaveStateObj(tempCustState);
        // console.log(tempCustState.customJqxState.showhidedetails);

        //var showhideObj = CustomJQX.getCustomSaveStateObj().customJqxState.showhidedetails.find(function (obj) { return obj.applyToSrc == "table" });
    }




    /////////////////// Conditional formatting////////////////////////////////
    var callconditformatBox = function (ctrls) {
        //var _customState = CustomJQX.getCustomSaveStateObj();
        //_getcondtformat = _customState.customJqxState.conditionalformatting;
        //_tempcondtformat = _customState.customJqxState.conditionalformatting;
        _createconditformatpopup(ctrls);
        //_applyconditionformat(ctrls, true);
    }
    var _createconditformatpopup = function (ctrls) {
        ctrls.cdf_popup.jqxWindow({
            maxHeight: 480, maxWidth: 500, minHeight: 30, minWidth: 250, height: 350, width: 470,
            position: 'center', resizable: false, isModal: true, autoOpen: false, modalOpacity: 0.2,
            cancelButton: ctrls.cdf_btncancel,
            initContent: function () {
                ctrls.cdf_btnok.jqxButton({
                    width: '65px'
                });
                ctrls.cdf_btncancel.jqxButton({
                    width: '65px'
                });
                ctrls.cdf_btnok.focus();
            }
        });
    };
    var updatetemprowcellclass = function (ctrls, chkfontstyle, callback) {
        var temprowcellclass1 = [];
        $.each(arrytemprowcellclass, function (i, el) {
            if (arrytemprowcellclass[i] !== undefined) {
                if ((arrytemprowcellclass[i]["datafield"] == CustomJQX.columnheadercell)) {
                    if (arrytemprowcellclass[i]["chkcolumnstyleorconditionalstyle"] == true) {
                        temprowcellclass1.push(arrytemprowcellclass[i]);
                        //arrytemprowcellclass.splice(i, 1);
                    }
                }
                else {
                    temprowcellclass1.push(arrytemprowcellclass[i]);
                }
            }
        });
        callback(temprowcellclass1);
        //        return ;
        // _applyconditionformat(ctrls, temprowcellclass1);
        //  return temprowcellclass1;
    }
    var updatetempconditionformat = function (ctrls) {
        _cdfcountelements = 0;
        $.each(_getcondtformat, function (i, el) {
            //  _updatecondtformataddremoveAry('Add', _getcondtformat);
            if (_getcondtformat[i] !== undefined) {
                if (_tempcondtformat.length == 0) {
                    if (_getcondtformat[i].chkremoveoradd == "Add") {
                        _getcondtformat = _updategroupingArybyID(_getcondtformat[i].id, 'Add', _getcondtformat);
                    }
                }
                else {
                    $.each(_tempcondtformat, function (j, el) {
                        if (_tempcondtformat[j].id === _getcondtformat[i].id) {
                            _getcondtformat.splice(i, 1);
                        }
                        else {
                            if (_tempcondtformat[j].title == "Add") {
                                _getcondtformat = _updategroupingArybyID(_getcondtformat[i].id, 'Add', _getcondtformat);
                            }
                        }
                    });
                }
            }
        });
        _tempcondtformat = [];
        $("#divcdfstatictimecontrols").html('');
    };

    var _applyconditionformat = function (ctrls, chkfontstyle) {
        console.time('_applyconditionformat');
        var _tempgetcondtformat = _getcondtformat;
        var _newgrparray = [];
        var chkfonttableexists = false;
        var getfonttable;
        if (/*@cc_on!@*/false || !!document.documentMode) {
            getfonttable = CustomJQX.getCustomSaveStateObj().customJqxState.format.filter(function (obj) { return obj.applyToSrc == "table" })[0];
        } else {
            getfonttable = CustomJQX.getCustomSaveStateObj().customJqxState.format.find(function (obj) { return obj.applyToSrc == "table" });
        }
        if (getfonttable !== undefined)
            chkfonttableexists = true;
        arrytemprowcellclass = [];
        //  $('#grid').jqxGrid('beginupdate');
        _tempgetcondtformat.sort(dynamicSort("-chkremoveoradd"));
        updatetemprowcellclass(ctrls, chkfontstyle, function (returnarry) {

            arrytemprowcellclass = returnarry;
            //   console.log(arrytemprowcellclass);
            $.each(_tempgetcondtformat, function (i, el) {
                //     console.log(_tempgetcondtformat[i])
                if (_tempgetcondtformat[i] !== undefined) {
                    if (_tempgetcondtformat[i].chkremoveoradd == "Add") {
                        _newgrparray.push(_tempgetcondtformat[i]);
                    }
                    _applycellclassnamebycondition(ctrls, _tempgetcondtformat[i], i, chkfonttableexists);
                    subModuleJ.checkDNRStatus(_tempgetcondtformat[i]["title"], ctrls);
                }
            });
            $('#grid').jqxGrid('refresh');
        });
        // $('#grid').jqxGrid('endupdate');
        _getcondtformat = _newgrparray;
        console.timeEnd('_applyconditionformat');
    };

    var _applycellclassnamebycondition = function (ctrls, cfdobject, i, chkfonttableexists) {
        var getcolumnvalues = [];
        var gettopbottomvalues = [];
        var getchangevalues1 = [];
        var getchangevalues2 = [];
        var changevalue1;
        var changevalue2 = "";
        var replaceclass = "";
        var objgridcell;
        var valuebydatafield = "";
        // var classexists = "";
        //  console.log(arrytemprowcellclass);


        ctrls.grid.jqxGrid('setcolumnproperty', cfdobject["datafield"], 'cellclassname', function (row, columnfield, value, columnproperties, rows) {
            //  console.log(columnfield);
            objfontcellclass = {};
            if (rows.boundindex !== undefined) {
                value = rows.bounddata[cfdobject["title"]];
                valuebydatafield = rows.bounddata[cfdobject["datafield"]];
            }
            if (/*@cc_on!@*/false || !!document.documentMode) {
                objgridcell = arrytemprowcellclass.filter(function (obj) { return obj.datafield == cfdobject["datafield"] && obj.title == cfdobject["title"] && obj.value == value && obj.valuebydatafield == valuebydatafield && obj.chkcolumnstyleorconditionalstyle == true })[0];
            } else {
                objgridcell = arrytemprowcellclass.find(function (obj) { return obj.datafield == cfdobject["datafield"] && obj.title == cfdobject["title"] && obj.value == value && obj.valuebydatafield == valuebydatafield && obj.chkcolumnstyleorconditionalstyle == true });
            }


            var classexists = objgridcell !== undefined ? objgridcell["cellclassname"] : "";
            replaceclass = "jqx-grid-column-cell-" + cfdobject["datafield"] + i;
            replaceclass = classexists.replace(replaceclass, "");

            if (cfdobject["columntype"] == "date") {
                value = getFormattedDate(value);
            }
            if (cfdobject !== undefined) {
                //  if (_getcondtformat[i]["datafield"] == CustomJQX.columnheadercell) {
                objfontcellclass["title"] = cfdobject["title"];
                if (row == 0) {
                    getchangevalues1 = [];
                    if (cfdobject["changevalue1"] != "") {
                        if (cfdobject["changevalue1"].indexOf('[') != "-1") {
                            var rows = $('#grid').jqxGrid('getrows');
                            for (var j = 0; j < rows.length; j++) {
                                getchangevalues1.push(rows[j][cfdobject["changevalue1"].replace('[', '').replace(']', '')]);
                            }
                        }
                    }
                    getchangevalues2 = [];
                    if (cfdobject["changevalue2"] != "") {
                        if (cfdobject["changevalue2"].indexOf('[') != "-1") {
                            var rows = $('#grid').jqxGrid('getrows');
                            for (var j = 0; j < rows.length; j++) {
                                getchangevalues2.push(rows[j][cfdobject["changevalue2"].replace('[', '').replace(']', '')]);
                            }
                        }
                    }
                }

                if (getchangevalues1.length == 0) {
                    changevalue1 = cfdobject["changevalue1"];
                    //changevalue1 = valuebydatafield1;
                }
                else {
                    objfontcellclass["title"] = cfdobject["changevalue1"].replace('[', '').replace(']', '');
                    changevalue1 = getchangevalues1[row];

                }
                if (getchangevalues2.length == 0)
                    changevalue2 = cfdobject["changevalue2"];
                else {
                    objfontcellclass["title"] = cfdobject["changevalue2"].replace('[', '').replace(']', '');
                    changevalue2 = getchangevalues2[row];
                }

                if ((cfdobject["condition"] == "Top N") || (cfdobject["condition"] == "Bottom N")) {
                    if (cfdobject["datafield"] == columnfield) {
                        if (row == 0) {
                            var rows = $('#grid').jqxGrid('getrows');
                            for (var j = 0; j < rows.length; j++) {
                                getcolumnvalues.push(rows[j][columnfield]);
                            }
                            if (cfdobject["condition"] == "Top N")
                                gettopbottomvalues = getcolumnvalues.sort(function (a, b) { return a < b; }).slice(0, cfdobject["changevalue1"])
                            if (cfdobject["condition"] == "Bottom N")
                                gettopbottomvalues = getcolumnvalues.sort(function (a, b) { return a > b; }).slice(0, cfdobject["changevalue2"])
                        }
                    }
                }

                objfontcellclass["datafield"] = cfdobject["datafield"];
                objfontcellclass["valuebydatafield"] = valuebydatafield;
                objfontcellclass["value"] = value;
                if ((cfdobject["condition"] == "Not In") || (cfdobject["condition"] == "Not Like")) {
                    if (checkformatcondition(cfdobject["condition"], cfdobject["columntype"], changevalue1, changevalue2, value, gettopbottomvalues)) {

                        objfontcellclass["cellclassname"] = classexists;
                        var updatefontclass = _getFontcellclass(objfontcellclass, false, rows);
                        if (updatefontclass == "") {
                            if (chkfonttableexists)
                                return " jqx-grid-column-" + cfdobject["datafield"];
                            else
                                return classexists;
                        }
                        else {
                            return updatefontclass;
                        }
                    }
                    else {
                        _removestylefromheader(cfdobject, i);
                        var style = document.createElement('style');
                        style.type = 'text/css';
                        style.id = 'gridcell' + cfdobject["datafield"] + i;
                        //  style.innerHTML = ".jqx-grid-column-cell-" + cfdobject["title"] + i + '{' + cfdobject["css"] + '}';
                        style.innerHTML = ".jqx-grid-column-cell-" + cfdobject["datafield"] + i + '{' + "font-family:" + cfdobject["style"]["fontfamily"] + ";font-weight:" + cfdobject["style"]["fontweight"] + ";font-style:" + cfdobject["style"]["fontstyle"] + ";text-decoration-line:" + cfdobject["style"]["textdecorationline"] + ";background-color:" + "#" + cfdobject["style"]["backgroundcolor"] + ";color:" + "#" + cfdobject["style"]["color"] + ";font-size:" + cfdobject["style"]["fontsize"] + "px;" + "}";

                        objfontcellclass["value"] = value;

                        if (cfdobject["chkremoveoradd"] == "Add") {
                            document.getElementsByTagName('head')[0].appendChild(style);
                            objfontcellclass["chkcolumnstyleorconditionalstyle"] = true;
                            objfontcellclass["cellclassname"] = classexists.replace(replaceclass, "") + " jqx-grid-column-cell-" + cfdobject["datafield"] + i;
                            _setFontcellclass(objfontcellclass, arrytemprowcellclass, rows);
                        }
                        else {

                            objfontcellclass["chkcolumnstyleorconditionalstyle"] = false;
                            objfontcellclass["cellclassname"] = classexists.replace(replaceclass, "");
                            // objfontcellclass["cellclassname"] = classexists;
                            if (chkfonttableexists) {
                                // console.log(value + " else-" + updatefontclass1);
                                objfontcellclass["cellclassname"] = " jqx-grid-column-" + cfdobject["datafield"];
                            }
                            else {
                                objfontcellclass["cellclassname"] = classexists.replace(replaceclass, "");
                            }
                            _removeFontcellclass(objfontcellclass, arrytemprowcellclass, rows);
                        }

                        return _getFontcellclass(objfontcellclass, false, rows);
                    }
                }
                else {
                    if (checkformatcondition(cfdobject["condition"], cfdobject["columntype"], changevalue1, changevalue2, value, gettopbottomvalues)) {
                        _removestylefromheader(cfdobject, i);
                        var style = document.createElement('style');
                        style.type = 'text/css';
                        style.id = 'gridcell' + cfdobject["datafield"] + i;
                        //  style.innerHTML = ".jqx-grid-column-cell-" + cfdobject["title"] + i + '{' + cfdobject["css"] + '}';
                        style.innerHTML = ".jqx-grid-column-cell-" + cfdobject["datafield"] + i + '{' + "font-family:" + cfdobject["style"]["fontfamily"] + ";font-weight:" + cfdobject["style"]["fontweight"] + ";font-style:" + cfdobject["style"]["fontstyle"] + ";text-decoration-line:" + cfdobject["style"]["textdecorationline"] + ";background-color:" + "#" + cfdobject["style"]["backgroundcolor"] + ";color:" + "#" + cfdobject["style"]["color"] + ";font-size:" + cfdobject["style"]["fontsize"] + "px;" + "}";
                        objfontcellclass["value"] = value;

                        //  objfontcellclass["value"] = rows.bounddata[cfdobject["datafield"]];

                        if (cfdobject["chkremoveoradd"] == "Add") {
                            document.getElementsByTagName('head')[0].appendChild(style);
                            //  console.log(valuebydatafield + "-value-" + value + " Add-" + classexists);
                            objfontcellclass["chkcolumnstyleorconditionalstyle"] = true;
                            objfontcellclass["cellclassname"] = classexists.replace(replaceclass, "") + " jqx-grid-column-cell-" + cfdobject["datafield"] + i;
                            _setFontcellclass(objfontcellclass, arrytemprowcellclass, rows);
                        }
                        else {
                            objfontcellclass["chkcolumnstyleorconditionalstyle"] = false;
                            if (chkfonttableexists) {
                                objfontcellclass["cellclassname"] = " jqx-grid-column-" + cfdobject["datafield"];
                            }
                            else {
                                objfontcellclass["cellclassname"] = classexists.replace(replaceclass, "");
                            }
                            _removeFontcellclass(objfontcellclass, arrytemprowcellclass, rows);
                        }
                        return _getFontcellclass(objfontcellclass, false, rows);
                    }
                    else {
                        objfontcellclass["value"] = value;
                        //objfontcellclass["value"] = rows.bounddata[cfdobject["datafield"]];
                        objfontcellclass["cellclassname"] = classexists;
                        var updatefontclass1 = _getFontcellclass(objfontcellclass, false, rows);
                        if (updatefontclass1 == "") {
                            if (chkfonttableexists) {
                                return " jqx-grid-column-" + cfdobject["datafield"];
                            }
                            else {
                                return classexists.replace(replaceclass, "");
                            }

                        }
                        else {
                            return updatefontclass1;
                        }

                    }
                }
            }
            //     }
        });

    }
    var customEventconditformat = function (ctrls) {
        _cdfcountelements = 0;
        _applyconditionformat(ctrls, false);
        $("#divcdfstatictimecontrols").html('');
        $.each(_getcondtformat, function (i, el) {
            if (_getcondtformat[i] !== undefined) {
                if ((_getcondtformat[i]["chkremoveoradd"] == "Remove") || (_getcondtformat[i]["condition"] == "No_Condition")) {
                    _getcondtformat.splice(i, 1);
                }
            }
        });
        _setcustomconditionalformatting();
        ctrls.grid.jqxGrid('hideloadelement');
    }
    var _cdfshowhideaddrule = function (ctrls, chkaddrule) {
        var chkelemets = 0;
        var chkhiderulecon = true;
        ctrls.cdf_addrule.show();
        for (var i = 0; i < _getcondtformat.length; i++) {
            if (_getcondtformat[i]['datafield'] === CustomJQX.columnheadercell) {
                if (chkaddrule == true) {
                    _cdfcountelements = _getcondtformat[i]['elementid'];
                }
                if (_getcondtformat[i]['chkremoveoradd'] != "Remove") {
                    chkelemets = chkelemets + 1;
                }
            }
        }
        if (chkelemets == 3) {
            ctrls.cdf_addrule.hide();
        }
        if (chkelemets <= 2) {
            if (chkaddrule == true) {
                _cdfcountelements = _cdfcountelements + 1;
                createcondtformatHtml(_cdfcountelements, '', '', _cdfconditionelements, '1', ctrls, "chktemp");
                if (chkelemets == 2) {
                    ctrls.cdf_addrule.hide();
                }
            }
        }

        //if (chkelemets <= 2) {
        //    ctrls.cdf_addrule.show();
        //}
        //else {
        //    ctrls.cdf_addrule.hide();
        //}

    }
    function checkformatcondition(condition, columntype, value1, value2, value, gettopbottomvalues) {
        var chkcondition = false;
        if (condition == "In" && condition == "Not In") {
            if (columntype == "date") {
                if (value != "")
                    value = new Date(value);
                if (value1 != "")
                    value1 = new Date(value1);
                if (value2 != "")
                    value2 = new Date(value2);
            }
            if (columntype == "number") {
                //value = parseInt(value);
                //value1 = parseInt(value1);
                //value2 = parseInt(value2);
                if (value != "")
                    value = parseInt(value);
                if (value1 != "")
                    value1 = parseInt(value1); //new Date(value1);
                if (value2 != "")
                    value2 = parseInt(value2);
            }
            if (columntype == "float") {
                //value = parseFloat(value);
                //value1 = parseFloat(value1);
                //value2 = parseFloat(value2);

                if (value != "")
                    value = parseFloat(value);
                if (value1 != "")
                    value1 = parseFloat(value1); //new Date(value1);
                if (value2 != "")
                    value2 = parseFloat(value2);
            }
        }
        switch (condition) {
            case 'equal':
                if (columntype == "date") {
                    if (value1.toString() == value.toString())
                        chkcondition = true;
                    break;
                }
                else {
                    if (value1 == value)
                        chkcondition = true;
                    break;
                }
            case 'not_equal':
                if (value != value1)
                    chkcondition = true;
                break;
            case 'less_than':
                if (value < value1)
                    chkcondition = true;
                break;
            case 'less_than_or_equal':
                if (value <= value1)
                    chkcondition = true;
                break;
            case 'greater_than':
                if (value > value1)
                    chkcondition = true;
                break;
            case 'greater_than_or_equal':
                if (value >= value1)
                    chkcondition = true;
                break;
            case 'between':
                if (value1 <= value && value <= value2)
                    chkcondition = true;
                break;
            case 'not between':
                if (value1 >= value || value >= value2)
                    chkcondition = true;
                break;
            case 'null':
                if (value == null)
                    chkcondition = true;
                break;
            case 'not_null':
                if (value != null)
                    chkcondition = true;
                break;
            case 'In':
                var arrvalue1 = value1.split(',');
                for (var v = 0; v < arrvalue1.length; v++) {
                    if (arrvalue1[v] == value) {
                        chkcondition = true;
                        break;
                    }
                }
                break;
            case 'Not In':
                var arrvalue1 = value1.split(',');
                for (var v = 0; v < arrvalue1.length; v++) {
                    if (arrvalue1[v] == value) {
                        chkcondition = true;
                        break;
                    }
                }
                break;
            case 'Is True':
                if (value !== 0)
                    chkcondition = true;
                break;
            case 'Is False':
                if (value == 0)
                    chkcondition = true;
                break;
            case 'Top N':
                if (gettopbottomvalues.indexOf(value) > -1) {
                    chkcondition = true;
                }
                break;
            case 'Bottom N':
                if (gettopbottomvalues.indexOf(value) > -1) {
                    chkcondition = true;
                }
                break;
            case 'Top Percent':
                break;
            case 'Bottom Percent':
                break;
            case 'contains':
                if (value.search(value1) >= 0)
                    chkcondition = true;
                break;
            case 'does_not_contain':
                if (value.search(value1) == -1)
                    chkcondition = true;
                break;
        }
        return chkcondition;
    }
    var _createElementscondtformat = function (ctrls) {
        // _gcountgroup = 0;
        var divstaticcontrol = "divcdfstatictimecontrols";
        var _cdfdataAdaptersorting = CustomJQX.getreportColumns();

        if (_getcondtformat.length == 0) {
            createcondtformatHtml(0, 0, '', _cdfconditionelements, 1, ctrls);
            _cdfcountelements = 0;
        }
        else {
            var displayelmentid = 0;
            var temp_getcondtformat = [];
            for (var i = 0; i < _getcondtformat.length; i++) {
                if (_getcondtformat[i]['datafield'] === CustomJQX.columnheadercell) {
                    temp_getcondtformat.push(_getcondtformat[i]);
                    //self.cdf_addrule
                }
            }

            if ((temp_getcondtformat === undefined) || (temp_getcondtformat.length == 0)) {
                createcondtformatHtml(0, 0, '', _cdfconditionelements, 1, ctrls);
                _cdfcountelements = 0;
            }
            else {
                $.each(temp_getcondtformat, function (i, el) {
                    //displayelmentid = i;
                    //if (temp_getcondtformat[i]["chkremoveoradd"] == "Remove") {
                    //    displayelmentid = displayelmentid - 1;
                    //}
                    //else {
                    //    createcondtformatHtml(displayelmentid, displayelmentid, temp_getcondtformat[i], _cdfconditionelements, 0, ctrls);
                    //}
                    displayelmentid = temp_getcondtformat[i]["elementid"];
                    createcondtformatHtml(displayelmentid, displayelmentid, temp_getcondtformat[i], _cdfconditionelements, 0, ctrls);

                });
                //_cdfcountelements = displayelmentid;
            }
        }

    }
    function _checkChangevaluecontrols(divname, value, id, _headertextvalue, _cdfarrayelements, ctrls) {
        chkINcondition = 0;
        if ((value == 0) || (value == 4)) {
            var cdfdisplaydiv = $('#cddisplayvalues' + id);
            $("#divcdfRuntimecontrols" + id).css("height", "auto");
            cdfdisplaydiv.html('');
        }
        else if (value == 1) {
            var cdfdisplaydiv = $('#cddisplayvalues' + id);
            cdfdisplaydiv.html('');
            $("#divcdfRuntimecontrols" + id).css("height", "auto");
            var strcdfdisplaydiv = '<div class="cdf_height"><div class="cdf_floatleft"><label class="lbl_controls">Value:</label></div><div class="cdf_rightDiv" ><input id="jqxcdfinputvalue1' + id + '"/></div><div class="cdf_rightDiv" style="padding-left:5px; padding-top:10px"><a href="javascript:void(0);" id="hrefValue1' + id + '">Change Value</a></div></div>';
            cdfdisplaydiv.html(strcdfdisplaydiv);
            $('#' + 'jqxcdfinputvalue1' + id).jqxInput({
                width: '200px', height: 32
            });

            if (_cdfarrayelements != '') {
                $('#' + 'jqxcdfinputvalue1' + id).val(_cdfarrayelements["changevalue1"]);
            }
            _updateconditionalAry(divname + id, $('#' + 'jqxcdfinputvalue1' + id).val(), 'changevalue1', _getcondtformat);

            // bind to 'change' event.
            $('#' + 'jqxcdfinputvalue1' + id).on('change', function (event) {
                _updateconditionalAry(divname + id, $('#' + 'jqxcdfinputvalue1' + id).val(), 'changevalue1', _getcondtformat);
            });

            $('#hrefValue1' + id).on('click', function () {
                _setchangevaluetext = $('#' + 'jqxcdfinputvalue1' + id);
                _createElementsselectvalues(ctrls, id);
                //ctrls.cdfsv_popup
                $('#selectvaluetPopup').jqxWindow('open');
            });

        }
        else if (value == 2) {
            var cdfdisplaydiv = $('#cddisplayvalues' + id);
            cdfdisplaydiv.html('');
            $("#divcdfRuntimecontrols" + id).css("height", "auto");
            var strcdfdisplaydiv = '<div class="cdf_height"><div class="cdf_floatleft"><label class="lbl_controls">Value 1:</label></div><div class="cdf_rightDiv" ><input id="jqxcdfinputvalue1' + id + '"/></div><div class="cdf_rightDiv"  style="padding-left:5px; padding-top:10px"><a href="javascript:void(0);" id="hrefValue1' + id + '">Change Value</a></div></div>';
            strcdfdisplaydiv += '<div class="cdf_height"><div class="cdf_floatleft"><label class="lbl_controls">Value 2:</label></div><div class="cdf_rightDiv" ><input id="jqxcdfinputvalue2' + id + '"/></div><div class="cdf_rightDiv"  style="padding-left:5px; padding-top:10px"><a href="javascript:void(0);" id="hrefValue2' + id + '">Change Value</a></div></div>';
            cdfdisplaydiv.html(strcdfdisplaydiv);
            $('#' + 'jqxcdfinputvalue1' + id).jqxInput({
                width: '200px', height: 32
            });
            if (_cdfarrayelements != '') {
                $('#' + 'jqxcdfinputvalue1' + id).val(_cdfarrayelements["changevalue1"])
            }

            // bind to 'change' event.
            $('#' + 'jqxcdfinputvalue1' + id).on('change', function (event) {
                _updateconditionalAry(divname + id, $('#' + 'jqxcdfinputvalue1' + id).val(), 'changevalue1', _getcondtformat);
            });
            $('#' + 'jqxcdfinputvalue2' + id).jqxInput({
                width: '200px', height: 32
            });
            if (_cdfarrayelements != '') {
                $('#' + 'jqxcdfinputvalue2' + id).val(_cdfarrayelements["changevalue2"])
            }
            _updateconditionalAry(divname + id, $('#' + 'jqxcdfinputvalue1' + id).val(), 'changevalue1', _getcondtformat);
            _updateconditionalAry(divname + id, $('#' + 'jqxcdfinputvalue2' + id).val(), 'changevalue2', _getcondtformat);

            // bind to 'change' event.
            $('#' + 'jqxcdfinputvalue2' + id).on('change', function (event) {
                _updateconditionalAry(divname + id, $('#' + 'jqxcdfinputvalue2' + id).val(), 'changevalue2', _getcondtformat);
            });
            $('#hrefValue1' + id).on('click', function () {
                _setchangevaluetext = $('#' + 'jqxcdfinputvalue1' + id);
                _createElementsselectvalues(ctrls, id);
                $('#selectvaluetPopup').jqxWindow('open');
            });
            $('#hrefValue2' + id).on('click', function () {
                _setchangevaluetext = $('#' + 'jqxcdfinputvalue2' + id);
                _createElementsselectvalues(ctrls, id);
                $('#selectvaluetPopup').jqxWindow('open');
            });
        }
        else if (value == 3) {
            var cdfdisplaydiv = $('#cddisplayvalues' + id);
            cdfdisplaydiv.html('');
            $("#divcdfRuntimecontrols" + id).css("height", "auto");
            //   var strcdfdisplaydiv = '<div class="cdf_height"><div class="cdf_floatleft">Value:</div><div style="display: none;"><input id="jqxcdfinputvalue1' + id + '"/></div><div class=""  ><div style="float: left;" id="jqxcdfInCondition' + id + '"></div></div><div class="cdf_rightDiv"><a href="javascript:void(0);" id="hrefcdfselectValue1' + id + '">Select Values</a></div><div><a href="javascript:void(0);" id="hrefcdfclearvalues">Clear Values</a></div></div>';
            var strcdfdisplaydiv = '<div><div class="cdf_floatleft"><label class="lbl_controls">Value:</label></div><div class="cdf_rightDiv" style="display: none;"><input id="jqxcdfinputvalue1' + id + '"/></div><div class="cdf_rightDiv" style="float: left;" id="jqxcdfInCondition' + id + '"></div></div>';
            strcdfdisplaydiv += '<div class="ctrl-misc"><div><div><a style="margin-left:3px; display:block" href="javascript:void(0);" id="hrefcdfselectValue1' + id + '">Select Values</a>&nbsp;<a style="margin-left:3px; display:block" href="javascript:void(0);" id="hrefcdfclearvalues' + id + '">Clear Values</a>&nbsp;<a style="margin-left:3px; display:block" href="javascript:void(0);" id="hrefcdfclearselectedvalues' + id + '">Clear Selected Values</a></div></div></div><div class="findblock" id="divcdfINselectedvalues' + id + '" style="display: none;"><div class="cdf_height" style="padding-top: 7px;"><div class="cdf_floatleft" style="float: left;"> Find Value:</div><div class="cdf_rightDiv"><input id="jqxcdffinputfindvalue' + id + '" /><input class="secButton" type="button" id="btncdffind' + id + '" value="Find" /></div></div><div style="margin-left: 132px;"><div id="jqxcdflistselectvalues' + id + '"></div></div></div>';
            cdfdisplaydiv.html(strcdfdisplaydiv);
            // ("#divcdfINselectedvalues" + id).css("display", "block");
            $("#jqxcdfInCondition" + id).jqxListBox({
                source: '', width: '200px', height: '100px'
            });
            $('#' + 'jqxcdfinputvalue1' + id).on('change', function (event) {
                _updateconditionalAry(divname + id, $('#' + 'jqxcdfinputvalue1' + id).val(), 'changevalue1', _getcondtformat);
            });
            if (_cdfarrayelements != '') {
                // $('#' + 'jqxcdfinputvalue1' + id).val(_cdfarrayelements["changevalue1"]);
                if (_cdfarrayelements["changevalue1"] != "") {
                    var changevalue1 = _cdfarrayelements["changevalue1"].split(',');
                    for (var i = 0; i < changevalue1.length; i++) {
                        $("#jqxcdfInCondition" + id).jqxListBox('addItem', { label: changevalue1[i], value: changevalue1[i] });
                    }
                    $('#' + 'jqxcdfinputvalue1' + id).val(changevalue1);
                }
            }
            $("#hrefcdfselectValue1" + id).on('click', function () {
                $("#divcdfINselectedvalues" + id).css("display", "block");
                $("#divcdfRuntimecontrols" + id).css("height", "auto");
                $("#jqxcdflistselectvalues" + id).jqxListBox({
                    source: '', width: '200px', height: '150px'
                });
                chkINcondition = 1;
                _displayselectvalues($("#jqxcdfinputvalue1" + id), $("#jqxcdffinputfindvalue" + id), $("#jqxcdfcolumndropdown" + id), $("#jqxcdflistselectvalues" + id), $("#btncdffind" + 1), 2, $("#jqxcdfInCondition" + id), divname + id);

            });
            _updateconditionalAry(divname + id, $('#' + 'jqxcdfinputvalue1' + id).val(), 'changevalue1', _getcondtformat);

            $("#hrefcdfclearvalues" + id).on('click', function () {
                $("#jqxcdfInCondition" + id).jqxListBox('clear');
                _updateconditionalAry(divname + id, "", 'changevalue1', _getcondtformat);
                $("#divcdfINselectedvalues" + id).css("display", "none");
            });

            $("#hrefcdfclearselectedvalues" + id).on('click', function () {
                // $("#jqxcdfInCondition" + id).jqxListBox('clear');

                var selectedItems = $("#jqxcdfInCondition" + id).jqxListBox('getSelectedItems');
                if (selectedItems.length > 0) {
                    for (var i = 0; i < selectedItems.length; i++) {
                        $("#jqxcdfInCondition" + id).jqxListBox('removeItem', selectedItems[i].label);
                    }
                    // alert(labels);
                }
                var listcond = $("#jqxcdfInCondition" + id).jqxListBox('getItems');
                var listvalues = "";
                for (var i = 0; i < listcond.length; i++) {
                    if (listvalues == "") {
                        listvalues = listcond[i].value;
                    } else {
                        listvalues = listvalues + "," + listcond[i].value;
                    }
                }
                $('#' + 'jqxcdfinputvalue1' + id).val(listvalues);
                _updateconditionalAry(divname + id, listvalues, 'changevalue1', _getcondtformat);
            });

        }
    }
    function _setconditionalformatsettings(styless) {
        _updateconditionalAry(_currentformatdivelement, styless, 'css', _getcondtformat);
    }
    function _removestylefromheader(getcondtformat, i) {
        var sheetToBeRemoved = document.getElementById('gridcell' + getcondtformat.datafield + i);
        if (sheetToBeRemoved !== null) {
            var sheetParent = sheetToBeRemoved.parentNode;
            sheetParent.removeChild(sheetToBeRemoved);
        }
    }
    function createcondtformatHtml(id, displayelmentid, _cdfarrayelements, conditionBox, pushtoarray, ctrls, chktemp) {
        // $("#divcdfstatictimecontrols").html('');
        var _reportcolumns = CustomJQX.getreportColumns();
        var currColName = '';
        $.each(_reportcolumns, function (i, l) {
            if (l.datafield === CustomJQX.columnheadercell) {
                currColName = l.displaytext;
            }
        });
        var conditionvalue = 1;
        var clmnarry = [];
        var mainruntimediv = $("#divcdfstatictimecontrols");
        var _headertextvalue = '';
        if (_cdfarrayelements == '')
            _headertextvalue = CustomJQX.columnheadercell;
        else
            _headertextvalue = _cdfarrayelements["datafield"];

        _currentformatdivelement = 'cdfruntimediv' + _headertextvalue + id;

        var selectedydiv = '<div class="cdf_runtimediv" id=' + _currentformatdivelement + '>';
        if (displayelmentid == '0')
            selectedydiv += '<div class="cdf_selectedclm"><div>Selected Column: <strong>' + currColName + '</strong></div></div>';
        selectedydiv += '<div id="divcdfRuntimecontrols"><div class="cdf_style_Delete"><a href="javascript:void(0);" id="hrefdeletrules' + id + '">Delete Rule</a></div><div class="cdf_style_Format" id="divcdfRuntimecontrols' + id + '">';
        selectedydiv += '<div class="cdf_height"><div class="cdf_floatleft"><label class="lbl_controls"><a href="javascript:void(0);" class="formatFont" id="hrefcdfFormat' + id + '">Format</a></label></div>';
        if (_cdfarrayelements != '')
            selectedydiv += '<div class="cdf_rightDiv cdf_preview" style=' + + "font-family:" + _cdfarrayelements["style"]["fontfamily"] + ";font-weight:" + _cdfarrayelements["style"]["fontweight"] + ";font-style:" + _cdfarrayelements["style"]["fontstyle"] + ";text-decoration-line:" + _cdfarrayelements["style"]["textdecorationline"] + ";background-color:" + "#" + _cdfarrayelements["style"]["backgroundcolor"] + ";color:" + "#" + _cdfarrayelements["style"]["color"] + ";font-size:" + _cdfarrayelements["style"]["fontsize"] + "px;" + ' id="divpreview' + id + '">Preview</div></div>';
        else
            selectedydiv += '<div class="cdf_rightDiv cdf_preview" id="divpreview' + id + '">Preview</div></div>';

        selectedydiv += '<div class="cdf_height"><div class="cdf_floatleft"><label class="lbl_controls">Column Name:</label></div><div class="cdf_rightDiv" id="jqxcdfcolumndropdown' + id + '"></div></div>';
        selectedydiv += '<div class="cdf_height"><div class="cdf_floatleft"><label class="lbl_controls">Condition:</label></div><div class="cdf_rightDiv" id="jqxcdfconditiondropdown' + id + '"></div></div>';
        selectedydiv += '<div class="cdf_height" id=cddisplayvalues' + id + '>';
        selectedydiv += '</div></div></div></div>';
        mainruntimediv.append(selectedydiv);

        ////////////////// Format popup/////////////
        $('#hrefcdfFormat' + id).on('click', function (event) {
            // _srcId = this.id;
            _currentformatdivelement = 'cdfruntimediv' + _headertextvalue + id;
            // set current format settings
            _cdfpreviewcontrol = $("#divpreview" + id);

            if (_cdfarrayelements != '') {
                subModuleJ.formatStyle("ff_conditionformatpreview", ctrls, _cdfarrayelements["style"]);
            }
            else {
                subModuleJ.formatStyle("ff_conditionformatpreview", ctrls, '');
            }

        });
        //////////////////Initialize controls for advance sorting
        $('#' + 'jqxcdfcolumndropdown' + id).jqxDropDownList({
            selectedIndex: 0, height: 32, source: CustomJQX.getreportColumns(), displayMember: "displaytext", valueMember: "datafield"
        });
        if (_cdfarrayelements != '') {
            $('#' + 'jqxcdfcolumndropdown' + id).jqxDropDownList('selectItem', _cdfarrayelements["title"]);
        }
        else {
            $('#' + 'jqxcdfcolumndropdown' + id).jqxDropDownList('selectItem', _headertextvalue);
        }
        $('#' + 'jqxcdfcolumndropdown' + id).on('select', function (event) {
            var args = event.args;
            var item = $('#' + 'jqxcdfcolumndropdown' + id).jqxDropDownList('getItem', args.index);
            clmnarry = _searchinarray("datafield", item.value, CustomJQX.getreportColumns());
            var conditionsource = _searchinarray("type", clmnarry.type, _cdfconditionelements);
            var conditionsource2 = _searchbyproperty("displayfor", "condtformat", conditionsource["conditions"]);
            $('#' + 'jqxcdfconditiondropdown' + id).jqxDropDownList({
                selectedIndex: 0, height: 32, source: conditionsource2, displayMember: "Title", valueMember: "Id"
            });
            $('#' + 'jqxcdfconditiondropdown' + id).on('select', function (event) {
                var args = event.args;
                var item = $('#' + 'jqxcdfconditiondropdown' + id).jqxDropDownList('getItem', args.index);

                _checkChangevaluecontrols('cdfruntimediv' + _headertextvalue, _displaytextbox[item.value][0], id, _headertextvalue, _cdfarrayelements, ctrls);
                _updateconditionalAry('cdfruntimediv' + _headertextvalue + id, $('#jqxcdfconditiondropdown' + id).jqxDropDownList('getSelectedItem').value, 'drpcondition', _getcondtformat);
            });

            _updateconditionalAry('cdfruntimediv' + _headertextvalue + id, $('#jqxcdfcolumndropdown' + id).jqxDropDownList('getSelectedItem').value, 'drpcolumn', _getcondtformat);
            _updateconditionalAry('cdfruntimediv' + _headertextvalue + id, clmnarry.type, 'columntype', _getcondtformat);

        });

        if (_cdfarrayelements == '') {
            $('#' + 'jqxcdfconditiondropdown' + id).jqxDropDownList({
                selectedIndex: 0, height: 32, source: conditionBox, displayMember: "Title", valueMember: "Id"
            });
            $('#' + 'jqxcdfconditiondropdown' + id).on('select', function (event) {
                var args = event.args;
                var item = $('#' + 'jqxcdfconditiondropdown' + id).jqxDropDownList('getItem', args.index);

                _checkChangevaluecontrols('cdfruntimediv' + _headertextvalue, _displaytextbox[item.value][0], id, _headertextvalue, _cdfarrayelements, ctrls);
                _updateconditionalAry('cdfruntimediv' + _headertextvalue + id, $('#jqxcdfconditiondropdown' + id).jqxDropDownList('getSelectedItem').value, 'drpcondition', _getcondtformat);
            });
        }
        if ($('#jqxcdfcolumndropdown' + id).jqxDropDownList('getSelectedItem') !== null);
        {
            if ($('#jqxcdfcolumndropdown' + id).jqxDropDownList('getSelectedItem').value != "") {
                clmnarry = _searchinarray("datafield", $('#jqxcdfcolumndropdown' + id).jqxDropDownList('getSelectedItem').value, CustomJQX.getreportColumns());
                var conditionsource = _searchinarray("type", clmnarry.type, _cdfconditionelements);
                var conditionsource2 = _searchbyproperty("displayfor", "condtformat", conditionsource["conditions"]);
                $('#' + 'jqxcdfconditiondropdown' + id).jqxDropDownList({
                    selectedIndex: 0, height: 32, source: conditionsource2, displayMember: "Title", valueMember: "Id"
                });
                $('#' + 'jqxcdfconditiondropdown' + id).on('select', function (event) {
                    var args = event.args;
                    var item = $('#' + 'jqxcdfconditiondropdown' + id).jqxDropDownList('getItem', args.index);
                    _checkChangevaluecontrols('cdfruntimediv' + _headertextvalue, _displaytextbox[item.value][0], id, _headertextvalue, _cdfarrayelements);
                    _updateconditionalAry('cdfruntimediv' + _headertextvalue + id, $('#jqxcdfconditiondropdown' + id).jqxDropDownList('getSelectedItem').value, 'drpcondition', _getcondtformat);
                });

                if (_cdfarrayelements != '') {
                    $('#' + 'jqxcdfconditiondropdown' + id).jqxDropDownList('selectItem', _cdfarrayelements["condition"]);
                }
                _updateconditionalAry('cdfruntimediv' + _headertextvalue + id, $('#jqxcdfcolumndropdown' + id).jqxDropDownList('getSelectedItem').value, 'drpcolumn', _getcondtformat);
                if ($('#jqxcdfconditiondropdown' + id).jqxDropDownList('getSelectedItem') != null) {
                    if ($('#jqxcdfconditiondropdown' + id).jqxDropDownList('getSelectedItem').value != "") {

                        if (_cdfarrayelements != '')
                            _checkChangevaluecontrols('cdfruntimediv' + _headertextvalue, _displaytextbox[_cdfarrayelements["condition"]][0], id, _headertextvalue, _cdfarrayelements);
                        else
                            _checkChangevaluecontrols('cdfruntimediv' + _headertextvalue, _displaytextbox[$('#jqxcdfconditiondropdown' + id).jqxDropDownList('getSelectedItem').value][0], id, _headertextvalue, _cdfarrayelements);

                        _updateconditionalAry('cdfruntimediv' + _headertextvalue + id, $('#jqxcdfconditiondropdown' + id).jqxDropDownList('getSelectedItem').value, 'drpcondition', _getcondtformat);
                    }
                }

            }
        }

        if (pushtoarray == 1) {
            _pushconditionalformat(id, 'cdfruntimediv' + _headertextvalue + id, _headertextvalue, $('#jqxcdfcolumndropdown' + id).jqxDropDownList('getSelectedItem').value, $('#jqxcdfconditiondropdown' + id).jqxDropDownList('getSelectedItem').value, '', '', _getcondtformat, clmnarry.type);
            if (chktemp !== undefined)
                _pushToAry('cdfruntimediv' + _headertextvalue + id, 'Add', false, _tempcondtformat);
        }
        // bind to 'delete' event.
        $('#hrefdeletrules' + id).on('click', function (event) {
            ctrls.cdf_addrule.show();
            document.getElementById('cdfruntimediv' + _headertextvalue + id).remove();
            $.each(_getcondtformat, function (i, el) {
                if (_getcondtformat[i].id == 'cdfruntimediv' + _headertextvalue + id) {
                    _updateconditionalAry('cdfruntimediv' + _headertextvalue + id, 'Remove', 'chkaddremove', _getcondtformat);
                    _updateAry('cdfruntimediv' + _headertextvalue + id, 'Remove', _tempcondtformat);
                    // _pushToAry('cdfruntimediv' + _headertextvalue + id, 'Remove', _tempcondtformat);
                    //_getcondtformat.splice(i, 1);
                }
            });
        });

    }
    var _setcustomconditionalformatting = function () {
        var _customState = CustomJQX.getCustomSaveStateObj();
        _customState.customJqxState.conditionalformatting = _getcondtformat;
        // _tempcondtformat = _getcondtformat;
        CustomJQX.setCustomSaveStateObj(_customState);
    }
    /////////////////Select values /////////////////////
    var callselectvaluesBox = function (ctrls) {
        _createselectvaluespopup(ctrls);
        _addEventListenersselectvalues(ctrls);
    }
    var _createselectvaluespopup = function (ctrls) {
        ctrls.cdfsv_popup.jqxWindow({
            maxHeight: 440, maxWidth: 500, minWidth: 250, height: 'auto', width: 470,
            resizable: false, isModal: true, autoOpen: false, modalOpacity: 0.2,
            okButton: ctrls.cfdsv_ok, cancelButton: ctrls.cfdsv_cancel,
            initContent: function () {
                ctrls.cfdsv_ok.jqxButton({
                    width: '65px'
                });
                ctrls.cfdsv_cancel.jqxButton({
                    width: '65px'
                });
                ctrls.cfdsv_ok.focus();
            }
        });
    };
    var _addEventListenersselectvalues = function (ctrls) {
        //Close event
        ctrls.cdfsv_popup.on('close', function (event) {
            displayEventselectvalues(event, ctrls);
        });
        //Dragstarted event
        ctrls.cdfsv_popup.on('moved', function (event) {
            displayEventselectvalues(event, ctrls);
        });
        //Open event
        ctrls.cdfsv_popup.on('open', function (event) {
            displayEventselectvalues(event, ctrls);
        });
    }
    var displayEventselectvalues = function (event, ctrls) {
        var getcolumnvalues = [];
        var gettopbottomvalues = [];
        if (event.type === 'moved') {
        }
        if (event.type === 'close') {
            if (event.args.dialogResult.OK) {
                if ($("#jqxrblspecify").jqxRadioButton('checked') == true) {
                    _setchangevaluetext.val($("#jqxcdfinputselectvalue").val());
                }
                else if ($("#jqxrbldatafield").jqxRadioButton('checked') == true) {
                    _setchangevaluetext.val("[" + $("#jqxdrpselectedvalues").jqxDropDownList('getSelectedItem').value + "]");
                }
                // ctrls.cdfsv_runtimediv.html('');
            } else if (event.args.dialogResult.Cancel) {
                // ctrls.cdfsv_runtimediv.html('');
            } else {
            }
        }
    }
    var _createElementsselectvalues = function (ctrls, id) {
        getcdfchangevalueid = id;
        if ($("#jqxrblspecify") !== undefined) {
            $("#jqxrblspecify").jqxRadioButton({
                groupName: "selectvalues", height: 25
            });
            // bind to change event.
            $("#jqxrblspecify").bind('change', function (event) {
                var checked = event.args.checked;
                var strselectvlues = "";
                if (checked) {
                    $("#divselectedvalues1").css("display", "block");
                    $("#divselectedvalues2").css("display", "none");
                    $("#divcdfselectvalues").css("display", "none");
                }
            });

        }
        if ($("#jqxrbldatafield") !== undefined) {
            $("#jqxrbldatafield").jqxRadioButton({
                groupName: "selectvalues", height: 25
            });
            $("#jqxrbldatafield").bind('change', function (event) {
                var checked = event.args.checked;
                if (checked) {
                    $("#divselectedvalues1").css("display", "none");
                    $("#divselectedvalues2").css("display", "block");
                    $("#divcdfselectvalues").css("display", "none");
                }
            });
        }

        $("#jqxrblspecify").jqxRadioButton({
            checked: true
        });
        //ctrls.cdfsv_selectvalue
        if ($("#jqxcdfinputselectvalue") !== undefined) {
            $("#jqxcdfinputselectvalue").jqxInput({
                width: '200px', height: 32
            });
            $("#jqxcdfinputselectvalue").val('');
            //ctrls.cdfsv_datafield
            $("#jqxdrpselectedvalues").jqxDropDownList({
                selectedIndex: 0, height: 32, source: CustomJQX.getreportColumns(), displayMember: "displaytext", valueMember: "datafield"
            });
        }
        //ctrls.cdfsv_selectvalue1
        //ctrls.cdfsv_selectvalue2
        $("#divselectedvalues1").css("display", "block");
        $("#divselectedvalues2").css("display", "none");
    }

    ////////////////////Filter Box/////////////////////////////////
    var callfilterBox = function (ctrls) {
        //var _customState = CustomJQX.getCustomSaveStateObj();
        //_filtercondition = _customState.customJqxState.filtercondition;
        //_applyfilterconditions(ctrls);
        _createfilterpopup(ctrls);
    }
    var _createfilterpopup = function (ctrls) {
        ctrls.fb_popup.jqxWindow({
            minWidth: 250, width: 470, height: 'auto',
            resizable: false, isModal: true, autoOpen: false, modalOpacity: 0.2,
            cancelButton: ctrls.fb_btncancel,
            initContent: function () {
                ctrls.fb_btnok.jqxButton({
                    width: '65px'
                });
                ctrls.fb_btncancel.jqxButton({
                    width: '65px'
                });
                ctrls.fb_btnok.focus();
            }
        });
    };
    var customEventfilter = function (ctrls, chkfiltervalidation) {
        var clmnarry = _searchinarray("datafield", CustomJQX.columnheadercell, CustomJQX.getreportColumns());
        //  if (_setfilterlistboxcondition(0, ctrls) == true) {
        if (_chkclearfiltercondition == false) {
            objfilter.datafield = CustomJQX.columnheadercell;
            objfilter.datatype = clmnarry.type;
            objfilter.filtervalue1 = $("#jqxfbinputselectvalue").val();
            objfilter.filtervalue2 = $("#jqxfbinputselectvalue2").val();
            objfilter.filtercondition = _displaytextbox[$('#jqxfbconditionropdown').jqxDropDownList('getSelectedItem').value][2];
            objfilter.filter_or_operator = 1;
            objfilter.chkremoveoradd = "add";
            objfilter.advancefiltercondition = 0;
            objfilter.notcond = "";
            objfilter.rightcond = "";
            objfilter.leftcond = "";
            objfilter.afcondition = _setafcondition;
            objfilter.chkdatafield = 0;
            _filtercondition = _pushfilterobject(_filtercondition);
            //_pushfiltercondition(CustomJQX.columnheadercell, clmnarry.type, $("#jqxfbinputselectvalue").val(), $("#jqxfbinputselectvalue2").val(), _displaytextbox[$('#jqxfbconditionropdown').jqxDropDownList('getSelectedItem').value][2], 0, "add", 0, '', '', '', _filtercondition, _setafcondition);
            _applyfilterconditions(ctrls);
        }
        else {
            _applyfilterconditions(ctrls);
        }

        $.each(_filtercondition, function (i, el) {
            if (_filtercondition[i] !== undefined) {
                if ((_filtercondition[i]["chkremoveoradd"] == "remove") || (_filtercondition[i]["filtercondition"] == "No Condition")) {
                    if (_filtercondition[i]["datafield"] == CustomJQX.columnheadercell)
                        _filtercondition.splice(i, 1);
                }
            }
        });
        _setcustomfilter();
    };

    var _applyfilterconditions = function (ctrls, target) {
        console.time('_applyfilterconditions');
        var filter1 = "";
        var filtergroup = "";
        /// Clear groups
        ctrls.grid.jqxGrid('showloadelement');
        if (target === undefined || target !== 'custom') {
            ctrls.grid.jqxGrid('cleargroups');
            $('#grid').jqxGrid('updatebounddata');
        }

        var tempfiltercondition = _filtercondition;
        $.each(tempfiltercondition, function (i, el) {
            if (target !== undefined && target === 'temp') {
                _filtertempcoditio.push(_filtercondition[i])
            }

            if (_filtercondition[i]["filtercondition"] != "No Condition") {
                if (tempfiltercondition[i]["chkremoveoradd"] == "add") {
                    if (tempfiltercondition[i]["advancefiltercondition"] == 0) {
                        tempfiltercondition[i]["filter_or_operator"] = 1;

                    }
                    if (tempfiltercondition[i]["notcond"] !== "") {
                        filtergroup = new $.jqx.filter();
                        filter1 = filtergroup.createfilter(tempfiltercondition[i]["datatype"], tempfiltercondition[i]["filtervalue1"], _displaytextbox[tempfiltercondition[i]["filtercondition"]][3]);
                        filtergroup.addfilter(tempfiltercondition[i]["filter_or_operator"], filter1);
                        $("#grid").jqxGrid('addfilter', tempfiltercondition[i]["datafield"], filtergroup);
                        $("#grid").jqxGrid('applyfilters');

                    }
                    else {
                        if (tempfiltercondition[i]["filtercondition"] == "between") {
                            var betweenvalues = [];
                            var rows = $('#grid').jqxGrid('getrows');
                            var value = "";
                            var value1 = "";
                            var value2 = "";
                            if ((tempfiltercondition[i]["chkdatafield1"] == 1) && (tempfiltercondition[i]["chkdatafield2"] == 1)) {

                                for (var j = 0; j < rows.length; j++) {
                                    value = rows[j][tempfiltercondition[i]["datafield"]];
                                    value1 = rows[j][tempfiltercondition[i]["filtervalue1"]];
                                    value2 = rows[j][tempfiltercondition[i]["filtervalue2"]];
                                    if (value1 <= value && value <= value2)
                                        betweenvalues.push(value);
                                }

                                for (var v = 0; v < betweenvalues.length; v++) {
                                    filtergroup = new $.jqx.filter();
                                    filter1 = filtergroup.createfilter(tempfiltercondition[i]["datatype"], betweenvalues[v], tempfiltercondition[i]["filtercondition"]);
                                    filtergroup.addfilter(1, filter1);
                                    $("#grid").jqxGrid('addfilter', tempfiltercondition[i]["datafield"], filtergroup);
                                    $("#grid").jqxGrid('applyfilters');
                                }
                            }
                            else if ((tempfiltercondition[i]["chkdatafield1"] == 1) && (tempfiltercondition[i]["chkdatafield2"] == 0)) {
                                for (var j = 0; j < rows.length; j++) {
                                    value = rows[j][tempfiltercondition[i]["datafield"]];
                                    value1 = rows[j][tempfiltercondition[i]["filtervalue1"]];
                                    value2 = tempfiltercondition[i]["filtervalue2"];
                                    if (value1 <= value && value <= value2)
                                        betweenvalues.push(value);
                                }
                                for (var v = 0; v < betweenvalues.length; v++) {
                                    filtergroup = new $.jqx.filter();
                                    filter1 = filtergroup.createfilter(tempfiltercondition[i]["datatype"], betweenvalues[v], tempfiltercondition[i]["filtercondition"]);
                                    filtergroup.addfilter(1, filter1);
                                    $("#grid").jqxGrid('addfilter', tempfiltercondition[i]["datafield"], filtergroup);
                                    $("#grid").jqxGrid('applyfilters');
                                }
                            }
                            else if ((tempfiltercondition[i]["chkdatafield1"] == 0) && (tempfiltercondition[i]["chkdatafield2"] == 1)) {
                                for (var j = 0; j < rows.length; j++) {
                                    value = rows[j][tempfiltercondition[i]["datafield"]];
                                    value1 = tempfiltercondition[i]["filtervalue1"];
                                    value2 = rows[j][tempfiltercondition[i]["filtervalue2"]];
                                    if (value1 <= value && value <= value2)
                                        betweenvalues.push(value);
                                }
                                for (var v = 0; v < betweenvalues.length; v++) {
                                    filtergroup = new $.jqx.filter();
                                    filter1 = filtergroup.createfilter(tempfiltercondition[i]["datatype"], betweenvalues[v], tempfiltercondition[i]["filtercondition"]);
                                    filtergroup.addfilter(1, filter1);
                                    $("#grid").jqxGrid('addfilter', tempfiltercondition[i]["datafield"], filtergroup);
                                    $("#grid").jqxGrid('applyfilters');
                                }
                            }
                            else if ((tempfiltercondition[i]["chkdatafield1"] == 0) && (tempfiltercondition[i]["chkdatafield2"] == 0)) {
                                filtergroup = new $.jqx.filter();
                                filter1 = filtergroup.createfilter(tempfiltercondition[i]["datatype"], tempfiltercondition[i]["filtervalue1"], _displaytextbox["greater_than_or_equal"][2]);
                                filtergroup.addfilter(0, filter1);
                                $("#grid").jqxGrid('addfilter', tempfiltercondition[i]["datafield"], filtergroup);
                                //  $("#grid").jqxGrid('applyfilters');

                                filtergroup = new $.jqx.filter();
                                filter1 = filtergroup.createfilter(tempfiltercondition[i]["datatype"], tempfiltercondition[i]["filtervalue2"], _displaytextbox["less_than_or_equal"][2]);
                                filtergroup.addfilter(0, filter1);
                                $("#grid").jqxGrid('addfilter', tempfiltercondition[i]["datafield"], filtergroup);
                                $("#grid").jqxGrid('applyfilters');


                            }
                        }
                        //  $("#grid").jqxGrid('applyfilters');
                        else if (tempfiltercondition[i]["filtercondition"] == "not between") {
                            var betweenvalues = [];
                            var rows = $('#grid').jqxGrid('getrows');
                            var value = "";
                            var value1 = "";
                            var value2 = "";
                            if ((tempfiltercondition[i]["chkdatafield1"] == 1) && (tempfiltercondition[i]["chkdatafield2"] == 1)) {

                                for (var j = 0; j < rows.length; j++) {
                                    value = rows[j][tempfiltercondition[i]["datafield"]];
                                    value1 = rows[j][tempfiltercondition[i]["filtervalue1"]];
                                    value2 = rows[j][tempfiltercondition[i]["filtervalue2"]];
                                    if (value1 > value || value > value2)
                                        betweenvalues.push(value);
                                }

                                for (var v = 0; v < betweenvalues.length; v++) {
                                    filtergroup = new $.jqx.filter();
                                    filter1 = filtergroup.createfilter(tempfiltercondition[i]["datatype"], betweenvalues[v], tempfiltercondition[i]["filtercondition"]);
                                    filtergroup.addfilter(1, filter1);
                                    $("#grid").jqxGrid('addfilter', tempfiltercondition[i]["datafield"], filtergroup);
                                    $("#grid").jqxGrid('applyfilters');
                                }
                            }
                            else if ((tempfiltercondition[i]["chkdatafield1"] == 1) && (tempfiltercondition[i]["chkdatafield2"] == 0)) {
                                for (var j = 0; j < rows.length; j++) {
                                    value = rows[j][tempfiltercondition[i]["datafield"]];
                                    value1 = rows[j][tempfiltercondition[i]["filtervalue1"]];
                                    value2 = tempfiltercondition[i]["filtervalue2"];
                                    if (value1 > value || value > value2)
                                        betweenvalues.push(value);
                                }
                                for (var v = 0; v < betweenvalues.length; v++) {
                                    filtergroup = new $.jqx.filter();
                                    filter1 = filtergroup.createfilter(tempfiltercondition[i]["datatype"], betweenvalues[v], tempfiltercondition[i]["filtercondition"]);
                                    filtergroup.addfilter(1, filter1);
                                    $("#grid").jqxGrid('addfilter', tempfiltercondition[i]["datafield"], filtergroup);
                                    $("#grid").jqxGrid('applyfilters');
                                }
                            }
                            else if ((tempfiltercondition[i]["chkdatafield1"] == 0) && (tempfiltercondition[i]["chkdatafield2"] == 1)) {
                                for (var j = 0; j < rows.length; j++) {
                                    value = rows[j][tempfiltercondition[i]["datafield"]];
                                    value1 = tempfiltercondition[i]["filtervalue1"];
                                    value2 = rows[j][tempfiltercondition[i]["filtervalue2"]];
                                    if (value1 > value || value > value2)
                                        betweenvalues.push(value);
                                }
                                for (var v = 0; v < betweenvalues.length; v++) {
                                    filtergroup = new $.jqx.filter();
                                    filter1 = filtergroup.createfilter(tempfiltercondition[i]["datatype"], betweenvalues[v], tempfiltercondition[i]["filtercondition"]);
                                    filtergroup.addfilter(1, filter1);
                                    $("#grid").jqxGrid('addfilter', tempfiltercondition[i]["datafield"], filtergroup);
                                    $("#grid").jqxGrid('applyfilters');
                                }
                            }
                            else if ((tempfiltercondition[i]["chkdatafield1"] == 0) && (tempfiltercondition[i]["chkdatafield2"] == 0)) {
                                filtergroup = new $.jqx.filter();
                                //   filter1 = filtergroup.createfilter(tempfiltercondition[i]["datatype"], tempfiltercondition[i]["filtervalue1"], _displaytextbox["less_than_or_equal"][2]);
                                filter1 = filtergroup.createfilter(tempfiltercondition[i]["datatype"], tempfiltercondition[i]["filtervalue1"], _displaytextbox["less_than"][2]);
                                filtergroup.addfilter(1, filter1);
                                $("#grid").jqxGrid('addfilter', tempfiltercondition[i]["datafield"], filtergroup);
                                // $("#grid").jqxGrid('applyfilters');
                                // filtergroup = new $.jqx.filter();
                                // filter1 = filtergroup.createfilter(tempfiltercondition[i]["datatype"], tempfiltercondition[i]["filtervalue2"], _displaytextbox["greater_than_or_equal"][2]);
                                filtergroup = new $.jqx.filter();
                                filter1 = filtergroup.createfilter(tempfiltercondition[i]["datatype"], tempfiltercondition[i]["filtervalue2"], _displaytextbox["greater_than"][2]);
                                filtergroup.addfilter(1, filter1);
                                $("#grid").jqxGrid('addfilter', tempfiltercondition[i]["datafield"], filtergroup);
                                $("#grid").jqxGrid('applyfilters');
                            }
                        }
                        else if (tempfiltercondition[i]["filtercondition"] == "In") {
                            var filtervalues = [];
                            filtervalues = tempfiltercondition[i]["filtervalue1"].split(',');
                            for (var v = 0; v < filtervalues.length; v++) {
                                filtergroup = new $.jqx.filter();
                                filter1 = filtergroup.createfilter(tempfiltercondition[i]["datatype"], filtervalues[v], _displaytextbox["equal"][2]);
                                filtergroup.addfilter(1, filter1);
                                $("#grid").jqxGrid('addfilter', tempfiltercondition[i]["datafield"], filtergroup);
                            }

                            $("#grid").jqxGrid('applyfilters');
                        }
                        else if (tempfiltercondition[i]["filtercondition"] == "Not In") {
                            var filtervalues = tempfiltercondition[i]["filtervalue1"].split(',');
                            for (var v = 0; v < filtervalues.length; v++) {
                                filtergroup = new $.jqx.filter();
                                filter1 = filtergroup.createfilter(tempfiltercondition[i]["datatype"], filtervalues[v], _displaytextbox["not_equal"][2]);
                                filtergroup.addfilter(0, filter1);
                                $("#grid").jqxGrid('addfilter', tempfiltercondition[i]["datafield"], filtergroup);
                            }
                            $("#grid").jqxGrid('applyfilters');

                        }
                        else {
                            if (tempfiltercondition[i]["chkdatafield1"] == 1) {
                                var rows = $('#grid').jqxGrid('getrows');
                                for (var j = 0; j < rows.length; j++) {
                                    if (tempfiltercondition[i].afcondition.indexOf("[") !== -1 && tempfiltercondition[i].afcondition.indexOf("]") !== -1) {

                                        if (tempfiltercondition[i]["filtercondition"] == "equal") {
                                            if (rows[j][tempfiltercondition[i]["datafield"]] == rows[j][tempfiltercondition[i]["filtervalue1"]]) {
                                                filtergroup = new $.jqx.filter();
                                                filter1 = filtergroup.createfilter(tempfiltercondition[i]["datatype"], rows[j][tempfiltercondition[i]["datafield"]], tempfiltercondition[i]["filtercondition"]);
                                                filtergroup.addfilter(1, filter1);
                                                $("#grid").jqxGrid('addfilter', tempfiltercondition[i]["datafield"], filtergroup);
                                                filtergroup = new $.jqx.filter();
                                                filter1 = filtergroup.createfilter(tempfiltercondition[i]["datatype"], rows[j][tempfiltercondition[i]["filtervalue1"]], tempfiltercondition[i]["filtercondition"]);
                                                filtergroup.addfilter(1, filter1);
                                                $("#grid").jqxGrid('addfilter', tempfiltercondition[i]["filtervalue1"], filtergroup);
                                            }
                                        }
                                        else if (tempfiltercondition[i]["filtercondition"] == "not_equal") {
                                            if (rows[j][tempfiltercondition[i]["datafield"]] !== rows[j][tempfiltercondition[i]["filtervalue1"]]) {
                                                filtergroup = new $.jqx.filter();
                                                filter1 = filtergroup.createfilter(tempfiltercondition[i]["datatype"], rows[j][tempfiltercondition[i]["datafield"]], tempfiltercondition[i]["filtercondition"]);
                                                filtergroup.addfilter(1, filter1);
                                                $("#grid").jqxGrid('addfilter', tempfiltercondition[i]["datafield"], filtergroup);
                                                filtergroup = new $.jqx.filter();
                                                filter1 = filtergroup.createfilter(tempfiltercondition[i]["datatype"], rows[j][tempfiltercondition[i]["datafield"]], tempfiltercondition[i]["filtercondition"]);
                                                filtergroup.addfilter(0, filter1);
                                                $("#grid").jqxGrid('addfilter', tempfiltercondition[i]["filtervalue1"], filtergroup);
                                            }
                                        }
                                        else if (tempfiltercondition[i]["filtercondition"] == "less_than") {
                                            if (rows[j][tempfiltercondition[i]["datafield"]] < rows[j][tempfiltercondition[i]["filtervalue1"]]) {
                                                filtergroup = new $.jqx.filter();
                                                filter1 = filtergroup.createfilter(tempfiltercondition[i]["datatype"], rows[j][tempfiltercondition[i]["datafield"]], tempfiltercondition[i]["filtercondition"]);
                                                filtergroup.addfilter(1, filter1);
                                                $("#grid").jqxGrid('addfilter', tempfiltercondition[i]["datafield"], filtergroup);
                                                filtergroup = new $.jqx.filter();
                                                filter1 = filtergroup.createfilter(tempfiltercondition[i]["datatype"], rows[j][tempfiltercondition[i]["filtervalue1"]], tempfiltercondition[i]["filtercondition"]);
                                                filtergroup.addfilter(1, filter1);
                                                $("#grid").jqxGrid('addfilter', tempfiltercondition[i]["filtervalue1"], filtergroup);
                                            }
                                        }
                                        else if (tempfiltercondition[i]["filtercondition"] == "less_than_or_equal") {
                                            if (rows[j][tempfiltercondition[i]["datafield"]] <= rows[j][tempfiltercondition[i]["filtervalue1"]]) {
                                                filtergroup = new $.jqx.filter();
                                                filter1 = filtergroup.createfilter(tempfiltercondition[i]["datatype"], rows[j][tempfiltercondition[i]["datafield"]], tempfiltercondition[i]["filtercondition"]);
                                                filtergroup.addfilter(1, filter1);
                                                $("#grid").jqxGrid('addfilter', tempfiltercondition[i]["datafield"], filtergroup);
                                                filtergroup = new $.jqx.filter();
                                                filter1 = filtergroup.createfilter(tempfiltercondition[i]["datatype"], rows[j][tempfiltercondition[i]["filtervalue1"]], tempfiltercondition[i]["filtercondition"]);
                                                filtergroup.addfilter(1, filter1);
                                                $("#grid").jqxGrid('addfilter', tempfiltercondition[i]["filtervalue1"], filtergroup);
                                            }
                                        }
                                        else if (tempfiltercondition[i]["filtercondition"] == "greater_than") {
                                            if (rows[j][tempfiltercondition[i]["datafield"]] > rows[j][tempfiltercondition[i]["filtervalue1"]]) {
                                                filtergroup = new $.jqx.filter();
                                                filter1 = filtergroup.createfilter(tempfiltercondition[i]["datatype"], rows[j][tempfiltercondition[i]["datafield"]], tempfiltercondition[i]["filtercondition"]);
                                                filtergroup.addfilter(1, filter1);
                                                $("#grid").jqxGrid('addfilter', tempfiltercondition[i]["datafield"], filtergroup);
                                                filtergroup = new $.jqx.filter();
                                                filter1 = filtergroup.createfilter(tempfiltercondition[i]["datatype"], rows[j][tempfiltercondition[i]["filtervalue1"]], tempfiltercondition[i]["filtercondition"]);
                                                filtergroup.addfilter(1, filter1);
                                                $("#grid").jqxGrid('addfilter', tempfiltercondition[i]["filtervalue1"], filtergroup);
                                            }
                                        }
                                        else if (tempfiltercondition[i]["filtercondition"] == "greater_than_or_equal") {
                                            if (rows[j][tempfiltercondition[i]["datafield"]] >= rows[j][tempfiltercondition[i]["filtervalue1"]]) {
                                                filtergroup = new $.jqx.filter();
                                                filter1 = filtergroup.createfilter(tempfiltercondition[i]["datatype"], rows[j][tempfiltercondition[i]["datafield"]], tempfiltercondition[i]["filtercondition"]);
                                                filtergroup.addfilter(1, filter1);
                                                $("#grid").jqxGrid('addfilter', tempfiltercondition[i]["datafield"], filtergroup);
                                                filtergroup = new $.jqx.filter();
                                                filter1 = filtergroup.createfilter(tempfiltercondition[i]["datatype"], rows[j][tempfiltercondition[i]["filtervalue1"]], tempfiltercondition[i]["filtercondition"]);
                                                filtergroup.addfilter(1, filter1);
                                                $("#grid").jqxGrid('addfilter', tempfiltercondition[i]["filtervalue1"], filtergroup);
                                            }
                                        }
                                        //  $("#grid").jqxGrid('applyfilters');
                                    }
                                    else {
                                        filter1 = filtergroup.createfilter(tempfiltercondition[i]["datatype"], rows[j][tempfiltercondition[i]["filtervalue1"]], tempfiltercondition[i]["filtercondition"]);
                                        filtergroup.addfilter(1, filter1);
                                        $("#grid").jqxGrid('addfilter', tempfiltercondition[i]["datafield"], filtergroup);

                                    }

                                }
                                $("#grid").jqxGrid('applyfilters');
                            }
                            else {
                                //console.log("test-" + tempfiltercondition[i]["filtercondition"]);
                                filtergroup = new $.jqx.filter();
                                filter1 = filtergroup.createfilter(tempfiltercondition[i]["datatype"], tempfiltercondition[i]["filtervalue1"], tempfiltercondition[i]["filtercondition"]);
                                filtergroup.addfilter(tempfiltercondition[i]["filter_or_operator"], filter1);
                                $("#grid").jqxGrid('addfilter', tempfiltercondition[i]["datafield"], filtergroup);
                                $("#grid").jqxGrid('applyfilters');
                            }

                        }
                    }
                }
                else if (tempfiltercondition[i]["chkremoveoradd"] == "remove") {
                    filtergroup = new $.jqx.filter();
                    $("#grid").jqxGrid('removefilter', tempfiltercondition[i]["datafield"]);
                    _chkclearfiltercondition = false;
                    $("#grid").jqxGrid('applyfilters');
                }
                subModuleJ.checkDNRStatus(tempfiltercondition[i]["datafield"], ctrls);
            }
        });




        if ($('#grid').jqxGrid('getdisplayrows').length == 0) {
            $('#grid').jqxGrid({ showemptyrow: true });
        }
        ///if groups available then reapply group
        if (target === undefined || target !== 'custom') {
            _applysortinggrouping(ctrls, false);
        }

        ctrls.grid.jqxGrid('hideloadelement');

        _applyPBbygroup(ctrls);

        console.timeEnd('_applyfilterconditions');
    };

    var _setfilterlistboxcondition = function (filteroradvance, ctrls) {
        if (filteroradvance == 0) {
            filtervalue = CustomJQX.columnheadercell;
            drpconditionvalue = $('#jqxfbconditionropdown').jqxDropDownList('getSelectedItem').value;
            value1 = $("#jqxfbinputselectvalue");
            value2 = $("#jqxfbinputselectvalue2");
        }
        else {
            filtervalue = $("#jqxaffilterbyropdown").jqxDropDownList('getSelectedItem').value;
            drpconditionvalue = $("#jqxafconditionropdown").jqxDropDownList('getSelectedItem').value;
            value1 = $("#jqxaffinputselectvalue1");
            value2 = $("#jqxaffinputselectvalue2");
        }
        _setafcondition = "";
        if (drpconditionvalue == "between") {
            if (filteroradvance == 0) {
                if (_validatecontrols(value1, 1, "Value 1") == false)
                    return false;
                if (_validatecontrols(value2, 1, "Value 2") == false)
                    return false;
                if (_validatecontrols(value1, 4, "") == false)
                    return false;
                if (_validatecontrols(value2, 4, "") == false)
                    return false;
                _setafcondition = filtervalue + " " + _displaytextbox[drpconditionvalue][1] + " " + value1.val() + " and " + value2.val();
            }
            else {
                if ((_hasdatafield1 == 0) && (_hasdatafield2 == 0)) {
                    if (_validatecontrols(value1, 1, "Value 1") == false)
                        return false;
                    if (_validatecontrols(value1, 1, "Value 2") == false)
                        return false;
                    if (_validatecontrols(value1, 4, "") == false)
                        return false;
                    if (_validatecontrols(value2, 4, "") == false)
                        return false;
                    _setafcondition = filtervalue + " " + _displaytextbox[drpconditionvalue][1] + " " + value1.val() + " and " + value2.val();
                }
                else if ((_hasdatafield1 == 1) && (_hasdatafield2 == 0)) {
                    if (_validatecontrols(value1, 1, "Value 2") == false)
                        return false;
                    if (_validatecontrols(value1, 4, "") == false)
                        return false;

                    _setafcondition = filtervalue + " " + _displaytextbox[drpconditionvalue][1] + " [" + ctrls.af_drp1.jqxDropDownList('getSelectedItem').value + "]" + " and " + value2.val();

                }
                else if ((_hasdatafield1 == 0) && (_hasdatafield2 == 1)) {
                    if (_validatecontrols(value1, 1, "Value 1") == false)
                        return false;
                    if (_validatecontrols(value1, 4, "") == false)
                        return false;

                    _setafcondition = filtervalue + " " + _displaytextbox[drpconditionvalue][1] + " " + value1.val() + " and " + " [" + ctrls.af_drp2.jqxDropDownList('getSelectedItem').value + "]";

                }
                else if ((_hasdatafield1 == 1) && (_hasdatafield2 == 1)) {
                    _setafcondition = filtervalue + " " + _displaytextbox[drpconditionvalue][1] + " [" + ctrls.af_drp1.jqxDropDownList('getSelectedItem').value + "]" + " and " + " [" + ctrls.af_drp2.jqxDropDownList('getSelectedItem').value + "]";
                }
            }
        }
        else if (drpconditionvalue == "not between") {
            if (filteroradvance == 0) {
                if (_validatecontrols(value1, 1, "Value 1") == false)
                    return false;
                if (_validatecontrols(value2, 1, "Value 2") == false)
                    return false;
                if (_validatecontrols(value1, 4, "") == false)
                    return false;
                if (_validatecontrols(value2, 4, "") == false)
                    return false;
                _setafcondition = filtervalue + " " + _displaytextbox[drpconditionvalue][1] + " " + value1.val() + " and " + value2.val();
            }
            else {
                if ((_hasdatafield1 == 0) && (_hasdatafield2 == 0)) {
                    if (_validatecontrols(value1, 1, "Value 1") == false)
                        return false;
                    if (_validatecontrols(value1, 1, "Value 2") == false)
                        return false;
                    if (_validatecontrols(value1, 4, "") == false)
                        return false;
                    if (_validatecontrols(value2, 4, "") == false)
                        return false;
                    _setafcondition = filtervalue + " " + _displaytextbox[drpconditionvalue][1] + " " + value1.val() + " and " + value2.val();
                }
                else if ((_hasdatafield1 == 1) && (_hasdatafield2 == 0)) {
                    if (_validatecontrols(value1, 1, "Value 2") == false)
                        return false;
                    if (_validatecontrols(value1, 4, "") == false)
                        return false;

                    _setafcondition = filtervalue + " " + _displaytextbox[drpconditionvalue][1] + " [" + ctrls.af_drp1.jqxDropDownList('getSelectedItem').value + "]" + " and " + value2.val();

                }
                else if ((_hasdatafield1 == 0) && (_hasdatafield2 == 1)) {
                    if (_validatecontrols(value1, 1, "Value 1") == false)
                        return false;
                    if (_validatecontrols(value1, 4, "") == false)
                        return false;

                    _setafcondition = filtervalue + " " + _displaytextbox[drpconditionvalue][1] + " " + value1.val() + " and " + " [" + ctrls.af_drp2.jqxDropDownList('getSelectedItem').value + "]";

                }
                else if ((_hasdatafield1 == 1) && (_hasdatafield2 == 1)) {
                    _setafcondition = filtervalue + " " + _displaytextbox[drpconditionvalue][1] + " [" + ctrls.af_drp1.jqxDropDownList('getSelectedItem').value + "]" + " and " + " [" + ctrls.af_drp2.jqxDropDownList('getSelectedItem').value + "]";
                }
            }
        }
        else if (drpconditionvalue == "In") {
            if (_validatecontrols(value1, 3, "") == false)
                return false;
            _setafcondition = filtervalue + " " + _displaytextbox[drpconditionvalue][1] + "[" + value1.val() + "]";
        }
        else if (drpconditionvalue == "Not In") {
            if (_validatecontrols(value1, 3, "") == false)
                return false;
            _setafcondition = filtervalue + " " + _displaytextbox[drpconditionvalue][1] + "[" + value1.val() + "]";
        }
        else {
            if ((drpconditionvalue.trim() == 'null') || (drpconditionvalue.trim() == 'not_null')) {
                _setafcondition = filtervalue + " " + _displaytextbox[drpconditionvalue][1];
            }
            else {
                if (filteroradvance == 0) {
                    if (drpconditionvalue.trim() == 'No_Condition') {
                        // _setafcondition = "";
                    }
                    else {
                        if (_validatecontrols(value1, 1, "Value 1") == false)
                            return false;
                        if (_validatecontrols(value1, 4, "") == false)
                            return false;

                        _setafcondition = filtervalue + " " + _displaytextbox[drpconditionvalue][1] + " " + value1.val();
                    }
                }
                else {
                    if (ctrls.af_rbl1.jqxRadioButton('checked') == true) {
                        if (_validatecontrols(value1, 1, "Value 1") == false)
                            return false;
                        if (_validatecontrols(value1, 4, "") == false)
                            return false;

                        _setafcondition = filtervalue + " " + _displaytextbox[drpconditionvalue][1] + " " + value1.val();
                    }
                    else if (ctrls.af_rbl2.jqxRadioButton('checked') == true) {
                        _setafcondition = filtervalue + " " + _displaytextbox[drpconditionvalue][1] + " [" + ctrls.af_drp1.jqxDropDownList('getSelectedItem').value + "]";
                    }
                }
            }

        }
        // _setafcondition = _afaddcondition + " " + _setafcondition;
        return true;
    }
    var _createElementsfilter = function (ctrls) {
        $("#divfilterselectedvalues").css("display", "none");
        if (_filtercondition.length != 0) {
            createfilterHTML(ctrls);
            $("#jqxfbinputselectvalue").val('');
            $("#jqxfbinputselectvalue2").val('');
            $.each(_filtercondition, function (i, el) {
                if ((_filtercondition[i]["chkremoveoradd"] == "add") && (_filtercondition[i]["advancefiltercondition"] == 0) && (_filtercondition[i]["datafield"] == CustomJQX.columnheadercell)) {
                    var itemcond = $('#jqxfbconditionropdown').jqxDropDownList('getItemByValue', _filtercondition[i]["filtercondition"]);
                    $('#jqxfbconditionropdown').jqxDropDownList('selectItem', itemcond);
                    if ($("#jqxfbinputselectvalue") !== undefined) {
                        $("#jqxfbinputselectvalue").val(_filtercondition[i]["filtervalue1"]);
                    }
                    if ($("#jqxfbinputselectvalue2") !== undefined) {
                        $("#jqxfbinputselectvalue2").val(_filtercondition[i]["filtervalue2"]);
                    }
                    if ($("#jqxfblistIncondition") !== undefined) {
                        chkINcondition = 1;
                        $("#jqxfblistIncondition").val(_filtercondition[i]["filtervalue1"]);
                        var incond = _filtercondition[i]["filtervalue1"].toString().split(',');
                        for (var v = 0; v < incond.length; v++) {
                            $("#jqxfblistIncondition").jqxListBox('addItem', incond[v].value);
                        }
                    }
                }
            });
        }
        else
            createfilterHTML(ctrls);
    }
    var createfilterHTML = function (ctrls) {
        var _reportcolumns = CustomJQX.getreportColumns();
        var currColName = '';
        $.each(_reportcolumns, function (i, l) {
            if (l.datafield === CustomJQX.columnheadercell) {
                currColName = l.displaytext;
            }
        });
        ctrls.fbdisplayselecvalues.css("display", "none");

        $("#jqxfbfilterbyropdown").html('<strong>' + currColName + '<strong>');
        //$("#jqxchkrecalculate").jqxCheckBox({ height: 25 });
        //// bind to change event.
        //$("#jqxchkrecalculate").bind('change', function (event) {
        //    var checked = event.args.checked;
        // });
        var clmnarry = "";
        if (CustomJQX.columnheadercell != "") {
            clmnarry = _searchinarray("datafield", CustomJQX.columnheadercell, CustomJQX.getreportColumns());
            var conditionsource = _searchinarray("type", clmnarry.type, _cdfconditionelements);
            var conditionsource2 = _searchbyproperty("displayfor", "filter", conditionsource["conditions"]);
            $('#jqxfbconditionropdown').jqxDropDownList({
                selectedIndex: 0, height: 32, source: conditionsource2, displayMember: "Title", valueMember: "Id"
            });
            $('#jqxfbconditionropdown').on('select', function (event) {
                var args = event.args;
                var item = $('#jqxfbconditionropdown').jqxDropDownList('getItem', args.index);
                _fbChangevaluecontrols(_displaytextbox[item.value][0], ctrls, clmnarry.type);
            });
            if ($('#jqxfbconditionropdown').jqxDropDownList('getSelectedItem') != null) {
                if ($('#jqxfbconditionropdown').jqxDropDownList('getSelectedItem').value != "") {
                    _fbChangevaluecontrols(_displaytextbox[$('#jqxfbconditionropdown').jqxDropDownList('getSelectedItem').value][0], ctrls, clmnarry.type);
                }
            }
        }
    }
    var _displayselectvalues = function (txtinput, txtinputfind, drpfilter, svlistbox, btnfind, chkfilterpopup, listboxincondition, cdfdivname) {
        var fbcolumnvalues = [];
        var fbsearchcolumnvalues = [];
        //$("#jqxfbfinputfindvalue")
        txtinputfind.val('');
        txtinputfind.jqxInput({
            width: '200px', height: 32
        });
        //$('#jqxfbfilterbyropdown')
        var clmnarry = "";
        if (chkfilterpopup == 0) {
            clmnarry = _searchinarray("datafield", CustomJQX.columnheadercell, CustomJQX.getreportColumns());
            fbcolumnvalues = _getselectedcolumnvalues(CustomJQX.columnheadercell, fbcolumnvalues, clmnarry.type);
        }
        else if (chkfilterpopup == 2) {////For conditional format
            clmnarry = _searchinarray("datafield", drpfilter.jqxDropDownList('getSelectedItem').value, CustomJQX.getreportColumns());
            fbcolumnvalues = _getselectedcolumnvalues(drpfilter.jqxDropDownList('getSelectedItem').value, fbcolumnvalues, clmnarry.type);
        }
        else {
            clmnarry = _searchinarray("datafield", drpfilter.jqxDropDownList('getSelectedItem').value, CustomJQX.getreportColumns());
            fbcolumnvalues = _getselectedcolumnvalues(drpfilter.jqxDropDownList('getSelectedItem').value, fbcolumnvalues, clmnarry.type);
        }
        fbcolumnvalues = _removeDuplicates(fbcolumnvalues, "");

        svlistbox.jqxListBox({
            source: fbcolumnvalues, width: '200px', height: '100px'
        });
        svlistbox.on('select', function (event) {
            if (event.args) {
                var item = event.args.item;
                if (item) {
                    txtinput.val(item.value);
                    if (chkINcondition == 1) {
                        listboxincondition.jqxListBox('addItem', item.value);
                        var incond = listboxincondition.jqxListBox("getItems");
                        var invalues = "";
                        for (var v = 0; v < incond.length; v++) {
                            if (invalues == "")
                                invalues = incond[v].value;
                            else
                                invalues = invalues + "," + incond[v].value;
                        }
                        txtinput.val(invalues);
                        if (chkfilterpopup == 2) ////For conditional format
                            _updateconditionalAry(cdfdivname, invalues, 'changevalue1', _getcondtformat);
                    }
                }
            }
        });
        btnfind.on('click', function (event) {
            fbsearchcolumnvalues = [];
            for (var j = 0; j < fbcolumnvalues.length; j++) {
                if (fbcolumnvalues[j] !== null) {
                    if (fbcolumnvalues[j].toString().indexOf(txtinputfind.val()) !== -1)
                        fbsearchcolumnvalues.push(fbcolumnvalues[j]);
                }
            }
            svlistbox.jqxListBox({
                source: fbsearchcolumnvalues // width: '200px', height: '200px'
            });
        });
    }
    var _fbChangevaluecontrols = function (value, ctrls, datatype) {
        chkfilterdatatype = datatype;

        if (value == 0) {
            chkINcondition = 0;
            $("#divfbcond1").css("display", "none");
            $("#divfbcond2").css("display", "none");
            $("#divfilterselectedvalues").css("display", "none");
            $("#divfbclearvalues").css("display", "none");
            $("#hreffbclearselectedvalues").css("display", "none");

        }
        if (value == 1) {
            chkINcondition = 0;
            $("#divfbcond1").css("display", "block");
            $("#divfbinputvalue").css("display", "block");
            $("#divfbcond2").css("display", "none");
            $("#divfilterselectedvalues").css("display", "none");
            $("#jqxfblistIncondition").css("display", "none");
            $("#divfbclearvalues").css("display", "none");
            $("#hreffbclearselectedvalues").css("display", "none");
            $("#jqxfbinputselectvalue").jqxInput({ width: '200px', height: 32 });
            $("#jqxfbinputselectvalue").val('');
            $("#jqxfbinputselectvalue").on('change', function (event) {
                // var value = $('#jqxInput').val();
                // _pushfiltercondition($('#jqxfbfilterbyropdown').jqxDropDownList('getSelectedItem').value, '', $("#jqxfbinputselectvalue").val(), $("#jqxfbinputselectvalue2").val(), _displaytextbox[$('#jqxfbconditionropdown').jqxDropDownList('getSelectedItem').label][2], 0, "add", 1, _filtercondition);
                // var type = event.args.type; // keyboard, mouse or null depending on how the value was changed. 
            });


        }
        if (value == 2) {
            chkINcondition = 0;
            $("#divfbcond1").css("display", "block");
            $("#divfbcond2").css("display", "block");
            $("#divfbinputvalue").css("display", "block");

            $("#divfilterselectedvalues").css("display", "none");
            $("#divfilterselectedvalues").css("margin-top", "0px");
            $("#jqxfblistIncondition").css("display", "none");
            $("#divfbclearvalues").css("display", "none");
            $("#hreffbclearselectedvalues").css("display", "none");
            $("#jqxfbinputselectvalue").jqxInput({
                width: '200px', height: 32
            });
            $("#jqxfbinputselectvalue").val('');
            $("#jqxfbinputselectvalue").on('change', function (event) {
                var value = $('#jqxInput').val();
                // var type = event.args.type; // keyboard, mouse or null depending on how the value was changed. 
            });
            $("#jqxfbinputselectvalue2").jqxInput({
                width: '200px', height: 32
            });
            $("#jqxfbinputselectvalue2").val('');
            $("#jqxfbinputselectvalue2").on('change', function (event) {
                var value = $('#jqxInput').val();
            });
        }
        if (value == 3) {
            chkINcondition = 1;
            //divfbinputvalue        
            $("#divfbcond1").css("display", "block");
            $("#divfbcond2").css("display", "none");
            $("#divfbinputvalue").css("display", "none");
            $("#divfilterselectedvalues").css("display", "none");
            $("#divfbclearvalues").css("display", "block");
            $("#hreffbclearselectedvalues").css("display", "block");
            $("#divfilterselectedvalues").css("margin-top", "0px");
            $("#jqxfblistIncondition").css("display", "block");
            $("#jqxfbinputselectvalue").jqxInput({
                width: '200px', height: 32
            });
            $("#jqxfbinputselectvalue").val('');

            $("#jqxfbinputselectvalue").on('change', function (event) {
                // var value = $('#jqxInput').val();
                // var type = event.args.type; // keyboard, mouse or null depending on how the value was changed. 
            });

            $("#jqxfblistIncondition").jqxListBox({
                source: '', width: '200px', height: '150px'
            });
            $("#jqxfblistIncondition").on('select', function (event) {
                if (event.args) {
                    var item = event.args.item;
                    if (item) {
                        //item.value, item.label
                        //txtinput.val(item.value);
                        //svlistbox.jqxListBox('close');
                    }
                }
            });
        }
        if (value == 4) { /// No condition
            chkINcondition = 0;
            $("#divfbcond1").css("display", "none");
            $("#divfbcond2").css("display", "none");
            $("#divfilterselectedvalues").css("display", "none");
            $("#divfbclearvalues").css("display", "none");
            $("#hreffbclearselectedvalues").css("display", "none");

        }
    }
    var _setcustomfilter = function () {
        var _customState = CustomJQX.getCustomSaveStateObj();
        _tempfiltercondition = _filtercondition;
        _customState.customJqxState.filtercondition = _filtercondition;
        CustomJQX.setCustomSaveStateObj(_customState);
    }
    /////////////////////Advance filter//////////////////////////////////////////
    var calladvancefilterBox = function (ctrls) {
        _createadvancefilterpopup(ctrls);
    }
    var _createadvancefilterpopup = function (ctrls) {
        $("#divadvancefilterpopup").jqxWindow({
            maxWidth: 500, minWidth: 250, height: 'auto', width: 450,
            resizable: false, isModal: true, autoOpen: false, modalOpacity: 0.2,
            cancelButton: ctrls.af_btncancel,
            initContent: function () {
                ctrls.af_btnok.jqxButton({
                    width: '65px'
                });
                ctrls.af_btncancel.jqxButton({
                    width: '65px'
                });
                ctrls.af_btnok.focus();
            }
        });
    };
    var customEventadvancefilter = function (ctrls) {
        if (_validateconditions(ctrls)) {
            $("#grid").jqxGrid('clearfilters');
            var listboxcondition = ctrls.af_txtarea.jqxListBox('getItems');
            $.each(listboxcondition, function (i, el) {
                _filtercondition[i]["afcondition"] = listboxcondition[i].value;
                _filtercondition[i]["advancefiltercondition"] = 1;
            });
            _applyfilterconditions(ctrls);
            $.each(_filtercondition, function (i, el) {
                if (_filtercondition[i] !== undefined) {
                    if (_filtercondition[i]["chkremoveoradd"] == "remove") {
                        _filtercondition.splice(i, 1);
                    }
                }
            });
            $.each(_filtercondition, function (i, el) {
                if (_filtercondition[i] !== undefined) {
                    if (i == 0) {
                        _filtercondition[i]["afcondition"] = _filtercondition[i]["afcondition"].replace("or", "").replace("and", "");
                    }
                }
            });
            _setcustomfilter()
        }
        else {
            ctrls.af_popup.jqxWindow('open');
        }
    }
    var _displayadvancevaluecontrols = function (value, rbl1, rbl2, divselect1, divselect2, drp, txt, chkvaluefromdb, datafieldcontrols) {
        var sethasfieldvalue = 0;

        rbl1.jqxRadioButton({
            groupName: "selectvalues" + value, height: 25
        });
        // bind to change event.
        if (datafieldcontrols !== undefined)
            sethasfieldvalue = datafieldcontrols;
        rbl1.bind('change', function (event) {
            var checked = event.args.checked;
            var strselectvlues = "";
            if (checked) {
                if (sethasfieldvalue == 1)
                    _hasdatafield1 = 0;
                else if (sethasfieldvalue == 2)
                    _hasdatafield2 = 0;
                divselect1.css("display", "block");
                divselect2.css("display", "none");
                $("#jqxaffinputselectvalue1").val('');
                $("#divaffilterselectedvalues").css("display", "none");

            }
        });
        rbl2.jqxRadioButton({
            groupName: "selectvalues" + value, height: 25
        });
        // bind to change event.
        rbl2.bind('change', function (event) {

            var checked = event.args.checked;
            var strselectvlues = "";
            if (checked) {
                if (sethasfieldvalue == 1)
                    _hasdatafield1 = 1;
                else if (sethasfieldvalue == 2)
                    _hasdatafield2 = 1;
                divselect1.css("display", "none");
                divselect2.css("display", "block");
                $("#divaffilterselectedvalues").css("display", "none");
                drp.jqxDropDownList({
                    selectedIndex: 0, height: 32, source: CustomJQX.getreportColumns(), displayMember: "displaytext", valueMember: "datafield"
                });
                txt.val(drp.jqxDropDownList('getItem', 0).value);
                drp.on('select', function (event) {
                    var args = event.args;
                    var item = drp.jqxDropDownList('getItem', args.index);
                    txt.val(item.value);
                });
            }
        });

        if (_hasdatafield1 == 0) {
            rbl1.jqxRadioButton({ checked: true });
        }
        else {
            rbl2.jqxRadioButton({ checked: true });
        }
        $("#jqxaffinputselectvalue1").jqxInput({
            width: '200px', height: 32
        });
        $("#jqxaffinputselectvalue2").jqxInput({
            width: '200px', height: 32
        });

    }
    var _displayadvanceconditioncontrols = function (value, ctrls, chkfromdb, setfiltervalue) {
        if (value == 0) {
            chkINcondition = 0;

            $("#divafaddcondition").css("margin-top", "20px");
            $("#divaffilterselectedvalues").css("margin-top", "5px");
            //$("#divaffilterbox").css("margin-top", "40px");
            $("#divcond1").css("display", "none");
            $("#divcond2").css("display", "none");
            $("#divafselectcontrols").css("display", "none");
            $("#divafselectinputvalue1").css("display", "none");
            $("#jqxafInCondition").css("display", "none");
            $("#divafclearvalues").css("display", "none");
            $("#hrefafbclearselectedvalues").css("display", "none");

            ctrls.afdisplayselecvalues.css("display", "none");
        }
        if (value == 1) {
            chkINcondition = 0;

            $("#divafaddcondition").css("margin-top", "20px");
            $("#divaffilterselectedvalues").css("margin-top", "5px");
            // $("#divaffilterbox").css("margin-top", "40px");
            // cdfdisplaydiv.html('');
            $("#divcond1").css("display", "block");
            $("#divafselectcontrols").css("display", "block");
            $("#divafselectinputvalue1").css("display", "block");
            $("#jqxafInCondition").css("display", "none");
            $("#divafclearvalues").css("display", "none");
            $("#hrefafbclearselectedvalues").css("display", "none");
            $("#divcond2").css("display", "none");
            ctrls.afdisplayselecvalues.css("display", "none");
            $("#jqxaffinputselectvalue1").val('');
            _displayadvancevaluecontrols(value + 1, ctrls.af_rbl1, ctrls.af_rbl2, ctrls.af_divselect1, ctrls.af_divselect2, ctrls.af_drp1, $("#jqxaffinputselectvalue1"), chkfromdb, 1);

        }
        if (value == 2) {
            chkINcondition = 0;
            $("#divafaddcondition").css("margin-top", "20px");
            $("#divaffilterselectedvalues").css("margin-top", "0px");
            //$("#divaffilterbox").css("margin-top", "40px");

            $("#divcond1").css("display", "block");
            $("#divcond2").css("display", "block");
            $("#divafselectcontrols").css("display", "block");
            $("#divafselectinputvalue1").css("display", "block");

            $("#jqxafInCondition").css("display", "none");
            $("#divafclearvalues").css("display", "none");
            $("#hrefafbclearselectedvalues").css("display", "none");
            ctrls.afdisplayselecvalues.css("display", "none");
            $("#jqxaffinputselectvalue1").val('');
            $("#jqxaffinputselectvalue2").val('');
            if (setfiltervalue == undefined) {
                _displayadvancevaluecontrols(value + 1, ctrls.af_rbl1, ctrls.af_rbl2, ctrls.af_divselect1, ctrls.af_divselect2, ctrls.af_drp1, $("#jqxaffinputselectvalue1"), chkfromdb, 1);

                _displayadvancevaluecontrols(value + 2, ctrls.af_rbl21, ctrls.af_rbl22, ctrls.af_divselect21, ctrls.af_divselect22, ctrls.af_drp2, $("#jqxaffinputselectvalue2"), chkfromdb, 2);
            }
            else {
                if (setfiltervalue == 1) {
                    _displayadvancevaluecontrols(value + 1, ctrls.af_rbl1, ctrls.af_rbl2, ctrls.af_divselect1, ctrls.af_divselect2, ctrls.af_drp1, $("#jqxaffinputselectvalue1"), chkfromdb, 1);
                }
                $("#jqxaffinputselectvalue2").val('');
                if (setfiltervalue == 2) {
                    _displayadvancevaluecontrols(value + 2, ctrls.af_rbl21, ctrls.af_rbl22, ctrls.af_divselect21, ctrls.af_divselect22, ctrls.af_drp2, $("#jqxaffinputselectvalue2"), chkfromdb, 2);
                }
            }
        }
        if (value == 3) {
            chkINcondition = 1;
            $("#divafaddcondition").css("margin-top", "30px");
            $("#divaffilterselectedvalues").css("margin-top", "30px");
            //$("#divaffilterbox").css("margin-top", "0px");
            var cdfdisplaydiv = ctrls.af_conditionctrls;
            // cdfdisplaydiv.html('');
            $("#divcond1").css("display", "block");
            $("#divafselectcontrols").css("display", "none");
            $("#divafselectinputvalue1").css("display", "none");
            $("#divafclearvalues").css("display", "block");
            $("#hrefafbclearselectedvalues").css("display", "block");
            $("#divcond2").css("display", "none");
            $("#jqxafInCondition").css("display", "block");
            ctrls.afdisplayselecvalues.css("display", "none");
            $("#jqxaffinputselectvalue1").val('');
            $("#jqxafInCondition").jqxListBox({
                source: '', width: '200px', height: '150px'
            });
            $("#jqxafInCondition").on('select', function (event) {
                if (event.args) {
                    var item = event.args.item;
                    if (item) {
                        //item.value, item.label
                        //txtinput.val(item.value);
                        //svlistbox.jqxListBox('close');
                    }
                }
            });
        }
    }
    var _setadvancevaluecontrols = function (value, rbl1, rbl2, divselect1, divselect2, drp, txt, chkvaluefromdb, datafieldcontrols) {
        if (chkvaluefromdb !== undefined) {
            if (datafieldcontrols == 1) {
                if ((_hasdatafield1 == 1)) {
                    rbl2.jqxRadioButton({ checked: true });
                    divselect1.css("display", "none");
                    divselect2.css("display", "block");
                    $("#divaffilterselectedvalues").css("display", "none");
                    //drp.jqxDropDownList({
                    //    selectedIndex: 0, source: CustomJQX.getreportColumns(), displayMember: "text", valueMember: "datafield"
                    //});
                    //// txt.val(drp1.jqxDropDownList('getItem', 0).value);
                    //drp.on('select', function (event) {
                    //    var args = event.args;
                    //    var item = drp.jqxDropDownList('getItem', args.index);
                    //    txt.val(item.value);
                    //});
                    var itemdatafield = drp.jqxDropDownList('getItemByValue', chkvaluefromdb);
                    drp.jqxDropDownList('selectItem', itemdatafield);
                }
                else {
                    rbl1.jqxRadioButton({ checked: true });
                    divselect1.css("display", "block");
                    divselect2.css("display", "none");
                    $("#divaffilterselectedvalues").css("display", "none");
                    txt.val(chkvaluefromdb);
                }
            }
            else if (datafieldcontrols == 2) {
                if ((_hasdatafield2 == 1)) {
                    rbl2.jqxRadioButton({ checked: true });
                    divselect1.css("display", "none");
                    divselect2.css("display", "block");
                    $("#divaffilterselectedvalues").css("display", "none");
                    //drp.jqxDropDownList({
                    //    selectedIndex: 0, source: CustomJQX.getreportColumns(), displayMember: "text", valueMember: "datafield"
                    //});
                    //// txt.val(drp1.jqxDropDownList('getItem', 0).value);
                    //drp.on('select', function (event) {
                    //    var args = event.args;
                    //    var item = drp.jqxDropDownList('getItem', args.index);
                    //    txt.val(item.value);
                    //});
                    var itemdatafield = drp.jqxDropDownList('getItemByValue', chkvaluefromdb);
                    drp.jqxDropDownList('selectItem', itemdatafield);
                }
                else {
                    rbl1.jqxRadioButton({ checked: true });
                    divselect1.css("display", "block");
                    divselect2.css("display", "none");
                    $("#divaffilterselectedvalues").css("display", "none");
                    txt.val(chkvaluefromdb);
                }
            }
        }
    }

    var _createElementsadvancefilter = function (ctrls) {
        _filtercondition = [];
        $.each(_tempfiltercondition, function (i, el) {
            _filtercondition.push(_tempfiltercondition[i]);
        });
        ctrls.af_txtarea.unbind();
        ctrls.af_filterdrp.unbind();
        ctrls.af_conditiondrp.unbind();
        createadvancefilterHTML(ctrls);

    }
    var createadvancefilterHTML = function (ctrls) {
        //jqxaffilterbyropdown
        //ctrls.af_rbl1.unbind();
        //ctrls.af_rbl2.unbind();
        ctrls.afdisplayselecvalues.css("display", "none");
        ctrls.af_filterdrp.jqxDropDownList({
            selectedIndex: 0, height: 32, source: CustomJQX.getreportColumns(), displayMember: "displaytext", valueMember: "datafield"
        });
        ctrls.af_filterdrp.jqxDropDownList('selectItem', CustomJQX.columnheadercell);

        ctrls.af_filterdrp.on('select', function (event) {
            var args = event.args;
            var item = ctrls.af_filterdrp.jqxDropDownList('getItem', args.index);

            var clmnarry = _searchinarray("datafield", item.value, CustomJQX.getreportColumns());
            var conditionsource = _searchinarray("type", clmnarry.type, _cdfconditionelements);
            var conditionsource2 = _searchbyproperty("displayfor", "advfilter", conditionsource["conditions"]);
            ctrls.af_conditiondrp.jqxDropDownList({
                selectedIndex: 0, height: 32, source: conditionsource2, displayMember: "Title", valueMember: "Id"
            });
            ctrls.af_conditiondrp.on('select', function (event) {
                var args = event.args;
                var item = ctrls.af_conditiondrp.jqxDropDownList('getItem', args.index);
                _displayadvanceconditioncontrols(_displaytextbox[item.value][0], ctrls);
            });
        });
        //ctrls.af_conditiondrp.jqxDropDownList({
        //    selectedIndex: 0, source: '', displayMember: "Title", valueMember: "Id"
        //});
        var condarry1 = [];
        ctrls.af_txtarea.jqxListBox({
            source: condarry1, width: '300', height: '100'
        });

        ctrls.af_txtarea.on('select', function (event) {
            //_af_getselectindex = event.args.index
            if (event.args) {
                var itemindex = event.args.index;
                _af_getselectindex = event.args.index
                if (_filtercondition.length != 0) {

                    for (var i = 0; i < _filtercondition.length; i++) {
                        if (i == _af_getselectindex) {
                            var itemfilter = ctrls.af_filterdrp.jqxDropDownList('getItemByValue', _filtercondition[i]["datafield"]);
                            var itemcond = ctrls.af_conditiondrp.jqxDropDownList('getItemByValue', _filtercondition[i]["filtercondition"]);
                            ctrls.af_filterdrp.jqxDropDownList('selectItem', itemfilter);
                            ctrls.af_conditiondrp.jqxDropDownList('selectItem', itemcond);

                            if ((_filtercondition[i]["filtercondition"] == "between") || (_filtercondition[i]["filtercondition"] == "not between")) {
                                if ((_filtercondition[i]["chkdatafield1"] == 1) && (_filtercondition[i]["chkdatafield2"] == 1)) {
                                    _hasdatafield1 = 1;
                                    _hasdatafield2 = 1;
                                }
                                else if ((_filtercondition[i]["chkdatafield1"] == 1) && (_filtercondition[i]["chkdatafield2"] == 0)) {
                                    _hasdatafield1 = 1;
                                    _hasdatafield2 = 0;
                                }
                                else if ((_filtercondition[i]["chkdatafield1"] == 0) && (_filtercondition[i]["chkdatafield2"] == 1)) {
                                    _hasdatafield1 = 0;
                                    _hasdatafield2 = 1;
                                }
                                else if ((_filtercondition[i]["chkdatafield1"] == 0) && (_filtercondition[i]["chkdatafield2"] == 0)) {
                                    _hasdatafield1 = 0;
                                    _hasdatafield2 = 0;
                                }
                                _setadvancevaluecontrols(1, ctrls.af_rbl1, ctrls.af_rbl2, ctrls.af_divselect1, ctrls.af_divselect2, ctrls.af_drp1, $("#jqxaffinputselectvalue1"), _filtercondition[i]["filtervalue1"], 1);
                                _setadvancevaluecontrols(2, ctrls.af_rbl21, ctrls.af_rbl22, ctrls.af_divselect21, ctrls.af_divselect22, ctrls.af_drp2, $("#jqxaffinputselectvalue2"), _filtercondition[i]["filtervalue2"], 2);

                            }
                            else {
                                if (_filtercondition[i]["chkdatafield1"] == 1)
                                    _hasdatafield1 = 1;
                                else
                                    _hasdatafield1 = 0;
                                _displayadvanceconditioncontrols(_displaytextbox[_filtercondition[i]["filtercondition"]][0], ctrls, _filtercondition[i]["filtervalue1"], 1);
                            }
                            if ($("#jqxaffinputselectvalue1") !== undefined) {
                                $("#jqxaffinputselectvalue1").val(_filtercondition[i]["filtervalue1"]);
                            }
                            if ($("#jqxaffinputselectvalue2") !== undefined) {
                                $("#jqxaffinputselectvalue2").val(_filtercondition[i]["filtervalue2"]);
                            }
                            if ($("#jqxafInCondition") !== undefined) {
                                chkINcondition = 1;
                                $("#jqxafInCondition").val(_filtercondition[i]["filtervalue1"]);
                                var incond = _filtercondition[i]["filtervalue1"].toString().split(',');
                                for (var v = 0; v < incond.length; v++) {
                                    $("#jqxafInCondition").jqxListBox('addItem', incond[v].value);
                                }
                            }
                            break;
                        }
                    }
                }
            }
        });
        ctrls.af_txtarea.jqxListBox('clear');
        if (_filtercondition.length != 0) {
            var filtercond = ""
            $.each(_filtercondition, function (i, el) {
                if (_filtercondition[i]["chkremoveoradd"] == "add") {
                    filtercond = _filtercondition[i]["afcondition"];
                    ctrls.af_txtarea.jqxListBox('addItem', { label: filtercond, value: filtercond });
                }
            });
        }
        if (ctrls.af_filterdrp.jqxDropDownList('getSelectedItem') !== null) {
            if (ctrls.af_filterdrp.jqxDropDownList('getSelectedItem').value != "") {
                var clmnarry = _searchinarray("datafield", ctrls.af_filterdrp.jqxDropDownList('getSelectedItem').value, CustomJQX.getreportColumns());
                var conditionsource = _searchinarray("type", clmnarry.type, _cdfconditionelements);
                var conditionsource2 = _searchbyproperty("displayfor", "advfilter", conditionsource["conditions"]);
                ctrls.af_conditiondrp.jqxDropDownList({
                    selectedIndex: 0, height: 32, source: conditionsource2, displayMember: "Title", valueMember: "Id"
                });

                ctrls.af_conditiondrp.jqxDropDownList('selectItem', $("#jqxfbconditionropdown").jqxDropDownList('getSelectedItem').value);
                ctrls.af_conditiondrp.on('select', function (event) {
                    var args = event.args;
                    var item = ctrls.af_conditiondrp.jqxDropDownList('getItem', args.index);
                    _displayadvanceconditioncontrols(_displaytextbox[item.value][0], ctrls);
                });
                if (ctrls.af_conditiondrp.jqxDropDownList('getSelectedItem') != null) {
                    if (ctrls.af_conditiondrp.jqxDropDownList('getSelectedItem').value != "") {
                        _displayadvanceconditioncontrols(_displaytextbox[ctrls.af_conditiondrp.jqxDropDownList('getSelectedItem').value][0], ctrls);
                    }
                }
                //     console.log($("#jqxfbinputselectvalue").val());
                //     console.log($("#jqxaffinputselectvalue1").val());
                var fbval1 = $("#jqxfbinputselectvalue").val();
                var fbval2 = $("#jqxfbinputselectvalue2").val();
                if ($("#jqxfbconditionropdown").jqxDropDownList('getSelectedItem').value == "between") {
                    $("#jqxaffinputselectvalue1").val(fbval1);
                    $("#jqxaffinputselectvalue2").val(fbval2);
                }
                else if ($("#jqxfbconditionropdown").jqxDropDownList('getSelectedItem').value == "not between") {
                    $("#jqxaffinputselectvalue1").val(fbval1);
                    $("#jqxaffinputselectvalue2").val(fbval2);
                }
                else if ($("#jqxfbconditionropdown").jqxDropDownList('getSelectedItem').value == "null") {
                    $("#divcond1").css("display", "none");
                    $("#divcond2").css("display", "none");
                }
                else if ($("#jqxfbconditionropdown").jqxDropDownList('getSelectedItem').value == "not_null") {
                    $("#divcond1").css("display", "none");
                    $("#divcond2").css("display", "none");
                }
                else if ($("#jqxfbconditionropdown").jqxDropDownList('getSelectedItem').value == "In") {
                    var selectedItems = $("#jqxfblistIncondition").jqxListBox('getItems');
                    if (selectedItems.length > 0) {
                        for (var i = 0; i < selectedItems.length; i++) {
                            $("#jqxafInCondition").jqxListBox('addItem', selectedItems[i].label);
                        }
                    }
                }
                else if ($("#jqxfbconditionropdown").jqxDropDownList('getSelectedItem').value == "Not In") {
                    var selectedItems = $("#jqxfblistIncondition").jqxListBox('getItems');
                    if (selectedItems.length > 0) {
                        for (var i = 0; i < selectedItems.length; i++) {
                            $("#jqxafInCondition").jqxListBox('addItem', selectedItems[i].label);
                        }
                        // alert(labels);
                    }
                }
                else {
                    $("#jqxaffinputselectvalue1").val(fbval1);
                }
            }
        }


    }
    var _updateadvancefiltercondition = function (advancecondition, chkcondexists, _af_getselectindex, ctrls) {
        var strrightcond = ""
        $.each(_filtercondition, function (i, el) {
            if (i == _af_getselectindex) {
                strrightcond = _filtercondition[i][advancecondition];
                if (chkcondexists == true) {
                    strrightcond = strrightcond.toString().replace(_af_getselectindex, '');
                }
                else {
                    strrightcond = _af_getselectindex;
                }
                _filtercondition[i][advancecondition] = strrightcond;
                _filtercondition[i]["chkdatafield1"] = _hasdatafield1;
                _filtercondition[i]["chkdatafield2"] = _hasdatafield2;
                _updatefilterobject(_filtercondition[i], ctrls);
                //_pushfiltercondition(_filtercondition[i]["datafield"], _filtercondition[i]["datatype"], _filtercondition[i]["filtervalue1"], _filtercondition[i]["filtervalue2"], _filtercondition[i]["filtercondition"], _filtercondition[i]["filter_or_operator"], "add", 1, _filtercondition[i]["notcond"], _filtercondition[i]["rightcond"], _filtercondition[i]["leftcond"], _filtercondition, _filtercondition[i]["afcondition"]);
            }

        });
    }
    var _updatefilterobject = function (filtercond, ctrls, chkorcondition) {
        objfilter.datafield = filtercond.datafield;
        if (chkorcondition === undefined)
            objfilter.datatype = filtercond.datatype;
        objfilter.filtervalue1 = filtercond.filtervalue1;
        objfilter.filtervalue2 = filtercond.filtervalue2;
        objfilter.filtercondition = filtercond.filtercondition;
        objfilter.filter_or_operator = filtercond.filter_or_operator;
        objfilter.chkremoveoradd = filtercond.chkremoveoradd;
        objfilter.advancefiltercondition = filtercond.advancefiltercondition;
        objfilter.notcond = filtercond.notcond;
        objfilter.rightcond = filtercond.rightcond;
        objfilter.leftcond = filtercond.leftcond;
        objfilter.afcondition = filtercond.afcondition;
        objfilter.chkdatafield1 = filtercond.chkdatafield1;
        objfilter.chkdatafield2 = filtercond.chkdatafield2;
        _pushfiltercondition(_filtercondition);

    }
    var _addadvancefilterobject = function (clmntype, filterremoveadd, ctrls) {
        objfilter.datafield = $("#jqxaffilterbyropdown").jqxDropDownList('getSelectedItem').value;
        objfilter.datatype = clmntype;
        objfilter.filtervalue1 = $("#jqxaffinputselectvalue1").val();
        objfilter.filtervalue2 = $("#jqxaffinputselectvalue2").val();
        objfilter.filtercondition = _displaytextbox[$('#jqxafconditionropdown').jqxDropDownList('getSelectedItem').value][2];
        objfilter.filter_or_operator = 1;
        objfilter.chkremoveoradd = filterremoveadd;
        objfilter.advancefiltercondition = 1;
        objfilter.notcond = "";
        objfilter.rightcond = "";
        objfilter.leftcond = "";
        objfilter.afcondition = _setafcondition;
        objfilter.chkdatafield1 = _hasdatafield1;
        objfilter.chkdatafield2 = _hasdatafield2;
        _pushfiltercondition(_filtercondition);

    }
    var _advance_addcondition = function (listitemcount, ctrls) {
        if (_afaddcondition == "")
            _afaddcondition = "and";
        _setfilterlistboxcondition(1, ctrls);
        if (_setafcondition != "") {
            if (listitemcount == 0) {
                _af_getselectindex = 0;
                ctrls.af_txtarea.jqxListBox('addItem', { label: _setafcondition, value: _setafcondition });
                ctrls.af_txtarea.jqxListBox('selectIndex', _af_getselectindex);
            }
            else {
                _setafcondition = _afaddcondition + " " + _setafcondition;
                ctrls.af_txtarea.jqxListBox('addItem', { label: _setafcondition, value: _setafcondition });
                _af_getselectindex = ctrls.af_txtarea.jqxListBox('getItems').length - 1;
                ctrls.af_txtarea.jqxListBox('selectIndex', _af_getselectindex);
            }
            var clmnarry = _searchinarray("datafield", $("#jqxaffilterbyropdown").jqxDropDownList('getSelectedItem').value, CustomJQX.getreportColumns());
            _addadvancefilterobject(clmnarry.type, "add", ctrls);

        }
    }
    var _advancefiltercondition = function (avcondition, ctrls) {
        var cond = "";
        var chkcondexists = false;
        if (avcondition == "add") {
            if (ctrls.af_txtarea.jqxListBox('getItems') === undefined) {
                _advance_addcondition(0, ctrls);
            }
            else {
                if (ctrls.af_txtarea.jqxListBox('getItems').length == 0) {
                    _advance_addcondition(0, ctrls);
                }
                else {
                    _advance_addcondition(1, ctrls);
                }

            }

        }
        else if (avcondition == "change") {
            cond = "";
            var chkoperator = 0;
            $.each(_filtercondition, function (i, el) {
                if (i == _af_getselectindex) {
                    _setfilterlistboxcondition(1, ctrls);
                    if (_filtercondition[i]["chkremoveoradd"] == "add") {
                        if (_afaddcondition == "or")
                            chkoperator = 1;
                        var clmnarry = _searchinarray("datafield", $("#jqxaffilterbyropdown").jqxDropDownList('getSelectedItem').value, CustomJQX.getreportColumns());
                        if (_af_getselectindex == 0) {
                            cond = _setafcondition;
                            //if (_hasdatafield1 == 0)
                            //    cond = _setafcondition
                            //  // cond = $("#jqxaffilterbyropdown").jqxDropDownList('getSelectedItem').value + " " + _displaytextbox[$("#jqxafconditionropdown").jqxDropDownList('getSelectedItem').value][1] + " " + $("#jqxaffinputselectvalue1").val();
                            //else
                            //    //cond = $("#jqxaffilterbyropdown").jqxDropDownList('getSelectedItem').value + " " + _displaytextbox[$("#jqxafconditionropdown").jqxDropDownList('getSelectedItem').value][1] + " [" + $("#jqxaffinputselectvalue1").val() + "]";
                        }
                        else {
                            cond = _afaddcondition + " " + _setafcondition;
                            //if (_hasdatafield1 == 0)
                            //    cond = _afaddcondition + " " + $("#jqxaffilterbyropdown").jqxDropDownList('getSelectedItem').value + " " + _displaytextbox[$("#jqxafconditionropdown").jqxDropDownList('getSelectedItem').value][1] + " " + $("#jqxaffinputselectvalue1").val();
                            //else
                            //    cond = _afaddcondition + " " + $("#jqxaffilterbyropdown").jqxDropDownList('getSelectedItem').value + " " + _displaytextbox[$("#jqxafconditionropdown").jqxDropDownList('getSelectedItem').value][1] + " [" + $("#jqxaffinputselectvalue1").val() + "]";
                        }
                        _filtercondition[i]["datafield"] = $("#jqxaffilterbyropdown").jqxDropDownList('getSelectedItem').value;
                        _filtercondition[i]["datatype"] = clmnarry.type;
                        _filtercondition[i]["filtervalue1"] = $("#jqxaffinputselectvalue1").val();
                        _filtercondition[i]["filtervalue2"] = $("#jqxaffinputselectvalue2").val();
                        _filtercondition[i]["filtercondition"] = _displaytextbox[$('#jqxafconditionropdown').jqxDropDownList('getSelectedItem').value][2];
                        _filtercondition[i]["filter_or_operator"] = chkoperator;
                        _filtercondition[i]["afcondition"] = cond;
                        _filtercondition[i]["chkdatafield1"] = _hasdatafield1;
                        _filtercondition[i]["chkdatafield2"] = _hasdatafield2;
                        _updatefilterobject(_filtercondition[i], ctrls);
                        //_pushfiltercondition($("#jqxaffilterbyropdown").jqxDropDownList('getSelectedItem').value, clmnarry.type, $("#jqxaffinputselectvalue1").val(), $("#jqxaffinputselectvalue2").val(), _displaytextbox[$('#jqxafconditionropdown').jqxDropDownList('getSelectedItem').value][2], chkoperator, "add", _filtercondition[i]["advancefiltercondition"], _filtercondition[i]["notcond"], _filtercondition[i]["rightcond"], _filtercondition[i]["leftcond"], _filtercondition, cond);
                    }
                }
            });
            if (_filtercondition.length != 0)
                ctrls.af_txtarea.jqxListBox('updateAt', { label: cond }, _af_getselectindex);
        }
        else if (avcondition == "and") {
            _afaddcondition = "and";
            cond = "";

            if (ctrls.af_txtarea.jqxListBox('getSelectedItem') !== null) {
                cond = ctrls.af_txtarea.jqxListBox('getSelectedItem').label;
                if (_af_getselectindex == 0)
                    ctrls.af_txtarea.jqxListBox('updateAt', { label: ctrls.af_txtarea.jqxListBox('getSelectedItem').label }, _af_getselectindex);
                else {
                    cond = cond.replace("and ", "").replace("or ", "")
                    ctrls.af_txtarea.jqxListBox('updateAt', { label: _afaddcondition + " " + cond }, _af_getselectindex);

                    $.each(_filtercondition, function (i, el) {
                        if (i == _af_getselectindex) {
                            if (_filtercondition[i]["chkremoveoradd"] == "add") {
                                _filtercondition[i]["filter_or_operator"] = 0;
                                _filtercondition[i]["advancefiltercondition"] = 1;
                                _filtercondition[i]["chkdatafield1"] = _hasdatafield1;
                                _filtercondition[i]["chkdatafield2"] = _hasdatafield2;
                                _updatefilterobject(_filtercondition[i], ctrls, 1);
                                //_pushfiltercondition(_filtercondition[i]["datafield"], _filtercondition[i]["datatype"], _filtercondition[i]["filtervalue1"], _filtercondition[i]["filtervalue2"], _displaytextbox[_filtercondition[i]["filtercondition"]][2], 0, "add", 1, _filtercondition[i]["notcond"], _filtercondition[i]["rightcond"], _filtercondition[i]["leftcond"], _filtercondition, _filtercondition[i]["afcondition"]);
                            }
                        }
                    });
                }
            }
        }
        else if (avcondition == "or") {
            _afaddcondition = "or";
            cond = "";
            if (ctrls.af_txtarea.jqxListBox('getSelectedItem') !== null) {
                cond = ctrls.af_txtarea.jqxListBox('getSelectedItem').label;
                if (_af_getselectindex == 0)
                    ctrls.af_txtarea.jqxListBox('updateAt', { label: cond }, _af_getselectindex);
                else {
                    cond = cond.replace("and ", "").replace("or ", "")
                    ctrls.af_txtarea.jqxListBox('updateAt', { label: _afaddcondition + " " + cond }, _af_getselectindex);
                    $.each(_filtercondition, function (i, el) {
                        if (i == _af_getselectindex) {
                            if (_filtercondition[i]["chkremoveoradd"] == "add") {
                                _filtercondition[i]["filter_or_operator"] = 1;
                                _filtercondition[i]["advancefiltercondition"] = 1;
                                _filtercondition[i]["chkdatafield1"] = _hasdatafield1;
                                _filtercondition[i]["chkdatafield2"] = _hasdatafield2;
                                _updatefilterobject(_filtercondition[i], ctrls, 1);
                                //_pushfiltercondition(_filtercondition[i]["datafield"], _filtercondition[i]["datatype"], _filtercondition[i]["filtervalue1"], _filtercondition[i]["filtervalue2"], _displaytextbox[_filtercondition[i]["filtercondition"]][2], 1, "add", 1, _filtercondition[i]["notcond"], _filtercondition[i]["rightcond"], _filtercondition[i]["leftcond"], _filtercondition, _filtercondition[i]["afcondition"]);
                            }
                        }
                    });
                }
            }
        }
        else if (avcondition == "not") {
            cond = "";
            chkcondexists = false;
            var strrightcond = "";
            var strleftcond = "";
            if (ctrls.af_txtarea.jqxListBox('getSelectedItem') !== null) {
                cond = ctrls.af_txtarea.jqxListBox('getSelectedItem').label;
                if (cond.indexOf('not') !== -1) {
                    chkcondexists = true;
                    cond = cond.replace("not(", "");
                    if ((cond.indexOf(')') !== -1)) {
                        cond = cond.replace(")", "");
                    }
                }
                else {
                    if (cond.substring(0, 1) == "(") { //str.substring(str.length-1, str.length);
                        cond = cond.substring(1, cond.length);
                        strrightcond = "(";
                    }
                    if (cond.substring(cond.length - 1, cond.length) == ")") {
                        cond = cond.substring(0, cond.length);
                        strleftcond = ")";
                    }
                    if (_af_getselectindex == 0) {
                        cond = strrightcond + "not(" + cond.replace("and", '').replace("or", '').trim() + ")";
                    }
                    else
                        cond = _afaddcondition + strrightcond + " not(" + cond.replace("and", '').replace("or", '').trim() + ")" + strleftcond;

                    cond = cond.trim();
                }
                _updateadvancefiltercondition("notcond", chkcondexists, _af_getselectindex);

                if (_af_getselectindex == 0) {
                    ctrls.af_txtarea.jqxListBox('updateAt', { label: cond }, _af_getselectindex);
                }
                else {
                    ctrls.af_txtarea.jqxListBox('updateAt', { label: cond }, _af_getselectindex);
                }

            }
        }
        else if (avcondition == "right") {
            cond = "";
            chkcondexists = false;
            var strrightcond = "";
            if (ctrls.af_txtarea.jqxListBox('getSelectedItem') !== null) {
                cond = ctrls.af_txtarea.jqxListBox('getSelectedItem').label;
                if (_af_getselectindex == 0) {
                    if (cond.substring(0, 1) == "(") { //str.substring(str.length-1, str.length);
                        cond = cond.substring(1, cond.length);
                        chkcondexists = true;
                    }
                    else {
                        cond = "(" + cond;
                    }
                    ctrls.af_txtarea.jqxListBox('updateAt', { label: cond }, _af_getselectindex);
                }
                else {
                    cond = cond.replace("and", '').replace("or", '').trim();
                    if (cond.substring(0, 1) == "(") {//str.substring(str.length-1, str.length);
                        cond = cond.substring(1, cond.length);
                        chkcondexists = true;
                    }
                    else {
                        cond = "(" + cond;
                    }
                    //else if (cond.substring(cond.length - 1, cond.length) == ")");
                    //    cond = cond.substring(1, cond.length - 1);
                    ctrls.af_txtarea.jqxListBox('updateAt', { label: _afaddcondition + " " + cond }, _af_getselectindex);
                }
                _updateadvancefiltercondition("rightcond", chkcondexists, _af_getselectindex)
            }

        }
        else if (avcondition == "left") {
            cond = "";
            chkcondexists = false;

            if (ctrls.af_txtarea.jqxListBox('getSelectedItem') !== null) {
                cond = ctrls.af_txtarea.jqxListBox('getSelectedItem').label;
                if (_af_getselectindex == 0) {
                    if (cond.substring(cond.length - 1, cond.length) == ")")
                        if (cond.indexOf('not') !== -1) {
                            if (cond.substring(cond.length - 1, cond.length - 2) == ")") {
                                cond = cond.substring(0, cond.length - 1);
                                chkcondexists = true;
                            }
                            else
                                cond = cond + ")";
                        }
                        else {
                            cond = cond.substring(0, cond.length - 1);
                            chkcondexists = true;
                        }
                    else
                        cond = cond + ")";
                    ctrls.af_txtarea.jqxListBox('updateAt', { label: cond }, _af_getselectindex);
                }
                else {
                    cond = cond.replace("and", '').replace("or", '').trim();
                    if (cond.substring(cond.length - 1, cond.length) == ")") {
                        if (cond.indexOf('not') !== -1) {
                            if (cond.substring(cond.length - 1, cond.length - 2) == ")") {
                                cond = cond.substring(0, cond.length - 1);
                                chkcondexists = true;
                            }
                            else
                                cond = cond + ")";
                        }
                        else {
                            cond = cond.substring(0, cond.length - 1);
                            chkcondexists = true;
                        }
                    }
                    else
                        cond = cond + ")";
                    ctrls.af_txtarea.jqxListBox('updateAt', { label: _afaddcondition + " " + cond }, _af_getselectindex);
                }
                _updateadvancefiltercondition("leftcond", chkcondexists, _af_getselectindex);
            }

        }
        else if (avcondition == "delete") {
            var gettxtareaitem = $("#jqxconditiontextarea").jqxListBox('getSelectedItems')[0].value;
            $.each(_filtercondition, function (i, el) {
                if (i == _af_getselectindex) {
                    _filtercondition.splice(i, 1);
                }
            });

            ctrls.af_txtarea.jqxListBox('removeAt', _af_getselectindex);
            if (_af_getselectindex == 0) {
                for (var i = 0; i < ctrls.af_txtarea.length; i++) {
                    if (i == 0) {
                        var item = ctrls.af_txtarea.jqxListBox('getItem', 0);
                        if ((item === undefined) || (item === null)) {
                            continue;
                        }
                        else {
                            item.value = item.value.replace("or", "").replace("and", "");
                            ctrls.af_txtarea.jqxListBox('updateAt', { label: item.value, value: item.value }, 0);
                            // ctrls.af_txtarea.jqxListBox('removeAt', 0);
                            break;
                        }
                    }
                    // filterstring += filtercon[i].value;
                }
            }
            else {
                _af_getselectindex = _af_getselectindex - 1;
            }

        }
    }
    var _validateconditions = function (ctrls) {
        var filtercon = ctrls.af_txtarea.jqxListBox("getItems");
        var filterstring = "";
        if (filtercon !== undefined) {
            for (var i = 0; i < filtercon.length; i++) {
                filterstring += filtercon[i].value;
            }
        }
        if (filterstring !== "") {
            if (filterstring.indexOf("(") !== -1 || filterstring.indexOf(")") !== -1) {
                if (filterstring.split('(').length != filterstring.split(')').length) {
                    $("#afberrormsg").css('background', '#ff9393')
                    $("#afberrormsg").html("Please check filter condition");
                    $("#afberrormsg").show();
                    //alert("Please check filter conditions.");
                    return false;
                }
                else {
                    $("#afberrormsg").css('background', '#b4de7d')
                    $("#afberrormsg").html("Valid filter condition");
                    $("#afberrormsg").show();
                    return true;
                }
            }
            else {
                $("#afberrormsg").css('background', '#b4de7d')
                $("#afberrormsg").html("Valid filter condition");
                $("#afberrormsg").show();
                return true;
            }
        }
        else {
            $("#afberrormsg").css('background', '#ff9393')
            $("#afberrormsg").html("Please check filter condition");
            $("#afberrormsg").show();
            return true;
        }
    }

    var _validatecontrols = function (ctrls, ctrltype, errormessage) {
        if (ctrltype == 1)//input
        {
            if (ctrls.val() == "") {
                ctrls.focus();
                $("#fberrormsg").show();
                $("#afberrormsg").show();
                //alert("Please enter " + errormessage);
                return false;
            }
            else {
                return true;
            }

        }
        else if (ctrltype == 2)//listbox
        {
            var filtercon = ctrls.jqxListBox("getItems");
            if (filtercon.length == 0) {
                $("#fberrormsg").show();
                $("#afberrormsg").show();
                //alert("Values cannot be blank" + errormessage);
                ctrls.focus();
                return false;
            }
            else {
                return true;
            }
        }
        else if (ctrltype == 3) {
            if (ctrls.val() == "") {
                ctrls.focus();
                $("#fberrormsg").show();
                $("#afberrormsg").show();
                //alert("Values cannot be blank " + errormessage);
                return false;
            }
            else {
                return true;
            }

        }
        else if (ctrltype == 4) {
            if (chkfilterdatatype == "number" || chkfilterdatatype == "float") {
                var regx = /^[\d\(\)\-+\.]+$/m;
                if (ctrls.val() !== "") {
                    if (regx.test(ctrls.val())) {
                        $("#fberrormsg").hide();
                        $("#afberrormsg").hide();
                        return true;
                    } else {
                        $("#fberrormsg").show();
                        $("#afberrormsg").show();
                        $("#fberrormsg").html("Value should be numeric");
                        $("#afberrormsg").html("Value should be numeric");
                        return false;
                    }
                }
            }
            else if (chkfilterdatatype == "date") {
                var regx = /^((0?[1-9]|1[012])[- /.](0?[1-9]|[12][0-9]|3[01])[- /.](19|20)?[0-9]{2})*$/;
                if (ctrls.val() !== "") {
                    if (regx.test(ctrls.val())) {
                        $("#fberrormsg").hide();
                        $("#afberrormsg").hide();
                        return true;
                    } else {
                        $("#fberrormsg").show();
                        $("#afberrormsg").show();
                        $("#fberrormsg").html("Please enter valid date format(MM/dd/yyyy)");
                        $("#afberrormsg").html("Please enter valid date format(MM/dd/yyyy)");
                        return false;
                    }
                }
            }
            else {
                return true;
            }
        }
    }

    //////////Aggregation/////////////////////////
    var callaggregationBox = function (ctrls) {
        //var _customState = CustomJQX.getCustomSaveStateObj();
        //_aggregatecondition = _customState.customJqxState.aggregatecondition;
        _createaggregationpopup(ctrls);
        // _addEventListenersaggregation(ctrls);
    }
    var _createaggregationpopup = function (ctrls) {
        ctrls.ag_popup.jqxWindow({
            animationType: 'none',
            maxWidth: 650, minHeight: 30, minWidth: 450, height: 'auto', width: 600,
            resizable: false, isModal: true, autoOpen: false, modalOpacity: 0.2,
            okButton: ctrls.ag_btnok, cancelButton: ctrls.ag_btncancel,
            initContent: function () {
                ctrls.ag_btnok.jqxButton({
                    width: '65px'
                });
                ctrls.ag_btncancel.jqxButton({
                    width: '65px'
                });
                ctrls.ag_btnok.focus();
            }
        });
    };
    /////////////////Column Reorder ////////////////////////////
    var setcustomreorder = function () {
        var _customState = CustomJQX.getCustomSaveStateObj();
        var _reportcolumns = CustomJQX.getreportColumns();
        var reOrder = [];
        var hiddenCols = _customState.customJqxState.hiddencolumn;
        //_customState.customJqxState['columnreorder'] = _customreorder;        
        //CustomJQX.setCustomSaveStateObj(_customState);

        $.each(_reportcolumns, function (i, l) {
            var reorderobj = {};
            var hIndex;
            if (/*@cc_on!@*/false || !!document.documentMode) {
                hIndex = hiddenCols.indexOf(hiddenCols.filter(function (obj) { return obj.id === l.datafield })[0]);
            } else {
                hIndex = hiddenCols.findIndex(function (obj) { return obj.id === l.datafield });
            }
            if (hIndex !== -1) {
                reorderobj.isHidden = true;
            } else {
                reorderobj.isHidden = false;
            }
            reorderobj.elName = l.datafield;
            reorderobj.elIndex = $('#grid').jqxGrid('getcolumnindex', l.datafield);
            reOrder.push(reorderobj);
        });
        //CustomJQX.setCustomSaveStateObj(_customState);
        return reOrder;


    }
    ///////////local    save object/////////////////////////
    var setDefaultState = function () {
        _saveSettings();
    };

    var _saveSettings = function () {
        var reorderedCols = setcustomreorder();
        _localstate = $("#grid").jqxGrid('savestate');
        var customState = CustomJQX.getCustomSaveStateObj();
        customState.reportHeader.companyName.text = $("#companyName")[0].textContent;//companyName
        customState.reportHeader.title.text = $("#title")[0].textContent;//title
        customState.reportHeader.dateRange.text = $("#dateRange")[0].textContent;//dateRange
        customState.reportHeader.reportCode.text = $("#reportCode")[0].textContent;//reportCode
        CustomJQX.setCustomSaveStateObj(customState);
        customState.customJqxState.columnreorder = reorderedCols;
        customState.defaultJqxState = _localstate;
        localStorage.setItem('localstate', JSON.stringify(_localstate));
        localStorage.setItem('customSaveState', JSON.stringify(customState));
    };

    var _loadSettings = function (ctrls) {
        if (_localstate) {
            ctrls.grid.jqxGrid('loadstate', _localstate);
        }
        else {
            var customState = JSON.parse(localStorage.getItem('customSaveState'));
            _localstate = customState.defaultJqxState;
            ctrls.grid.jqxGrid('loadstate', _localstate);
        }
        customFormatting(ctrls);
    };

    /**
     * @param {ReportResult} data ReportResult
     */
    var setLoadState = function (data) {
        var customState;
        var tempState = localStorage.getItem('tempCustState');
        if (tempState !== null) {
            customState = JSON.parse(tempState);
            customState = setCustomColFormatting(customState);
            localStorage.removeItem("tempCustState");
        }
        else {
            var serverData = JSON.parse(data.Report.InteractiveData);
            if (serverData !== null && serverData.overideDefault == true) {
                // for development
                //customState = JSON.parse(localStorage.getItem('customSaveState')); // use for development 
                customState = JSON.parse(data.Report.InteractiveData); // use for integration
                if (data) {
                    $.each(data.ColumnInformation, function (i, el) {
                        if (el.ShowOnReport === false) {
                            _pushToAry(el.SqlColumnName.toLowerCase(), el.ColumnHeading, false, _hidecolumnobj);
                        }
                    });
                    $.each(customState.customJqxState.sortinggrouping, function (index, el) {
                        var hiddenIndex;
                        if (/*@cc_on!@*/false || !!document.documentMode) {
                            hiddenIndex = customState.customJqxState.hiddencolumn.indexOf(customState.customJqxState.hiddencolumn.filter(function (obj) {
                                return obj.id === el.title;
                            })[0]);
                        } else {
                            hiddenIndex = customState.customJqxState.hiddencolumn.findIndex(function (obj) {
                                return obj.id === el.title;
                            });
                        }
                        if (hiddenIndex !== -1 && customState.customJqxState.hiddencolumn[hiddenIndex].isshowcolumn != undefined) {
                            customState.customJqxState.hiddencolumn.splice(hiddenIndex, 1);
                        }
                    });
                    if (customState.customJqxState.hiddencolumn.length == 0) {
                        customState.customJqxState.hiddencolumn = _hidecolumnobj;
                    }
                    else {
                        var flag = true;
                        for (var j = 0; j < customState.customJqxState.hiddencolumn.length; j++) {
                            var hiddenIndex;
                            if (/*@cc_on!@*/false || !!document.documentMode) {
                                hiddenIndex = _hidecolumnobj.indexOf(_hidecolumnobj.filter(function (obj) {
                                    return obj.id === customState.customJqxState.hiddencolumn[j].id;
                                })[0]);
                            } else {
                                hiddenIndex = _hidecolumnobj.findIndex(function (obj) {
                                    return obj.id === customState.customJqxState.hiddencolumn[j].id;
                                });
                            }
                            if (hiddenIndex !== -1) {
                                _hidecolumnobj = customState.customJqxState.hiddencolumn;
                                flag = false;
                                break;
                            }
                        }
                        if (flag) {
                            customState.customJqxState.hiddencolumn = customState.customJqxState.hiddencolumn.concat(_hidecolumnobj);
                            _hidecolumnobj = customState.customJqxState.hiddencolumn;
                        }
                    }
                }
            }
            else {

                customState = _runDefaultSaveState(data);
                customState.overideDefault = true;
            }
        }

        if (customState !== null && customState !== undefined && customState !== '') {
            localStorage.setItem('customSaveState', JSON.stringify(customState));
            CustomJQX.setCustomSaveStateObj(customState);

            //Reset position of column TO DO - we can do better then this
            if (customState != null && customState.defaultJqxState != null) {
                customState.defaultJqxState.columns = [];
                customState.defaultJqxState.sortcolumn = "";
            }
        } else {
            customState = CustomJQX.getCustomSaveStateObj();
        }
    };

    var checkShowHideDetails = function (ctrls) {
        console.time('checkShowHideDetails');

        var customSaveState = CustomJQX.getCustomSaveStateObj();

        if (customSaveState.customJqxState.showhidedetails) {
            if (customSaveState.customJqxState.showhidedetails.length !== 0) {
                var showhideArr = customSaveState.customJqxState.showhidedetails;
                $.each(showhideArr, function (i, el) {
                    showhideGroupDetails(ctrls, true, el.elName, false);
                });
            }
        }

        console.timeEnd('checkShowHideDetails');
    };

    var setCustomColFormatting = function (customObj) {
        //customObj.customJqxState.format
        var formatStatus = false;
        var headformatStatus = false;
        var styleToApply = {};
        var headstyleToApply = {};
        var formatArr = customObj.customJqxState.format;
        var headformatArr = customObj.customJqxState.headformat;
        var fLen = formatArr.length;
        var hfLen = headformatArr.length;
        if (fLen !== 0) {
            for (var i = 0; i < fLen; i++) {
                if (formatArr[i].applyToSrc == 'table') {
                    styleToApply = $.extend({}, formatArr[i]);

                    formatStatus = true;
                    break;
                }
            }
        }
        if (hfLen !== 0) {
            for (var i = 0; i < hfLen; i++) {
                if (headformatArr[i].applyToSrc == 'table') {
                    headstyleToApply = $.extend({}, headformatArr[i]);
                    headformatStatus = true;
                    break;
                }
            }
        }

        var _computedclm = customObj.customJqxState.computedColumns;
        $.each(_computedclm, function (index, value) {
            if (headformatStatus == true) {
                if ($.inArray(value.SqlColumnName, headformatArr) == -1) {
                    headstyleToApply.className = "jqx-grid-column-header-" + value.SqlColumnName;
                    headstyleToApply.elName = value.SqlColumnName;
                    headformatArr.push(headstyleToApply);
                }

            }
            if (formatStatus == true) {
                if ($.inArray(value.SqlColumnName, formatArr) == -1) {
                    styleToApply.className = "jqx-grid-column-" + value.SqlColumnName;
                    styleToApply.elName = value.SqlColumnName;
                    formatArr.push(styleToApply);
                }
            }
        });

        return customObj;

    };

    /**
     * @param {ReportResult} data ReportResult
     * @returns {CustomSaveState} CustomSaveState
     */
    var _runDefaultSaveState = function (data) {

        var customState = CustomJQX.getCustomSaveStateObj();
        var dArr = data.ColumnInformation;
        $.each(dArr, function (i, el) {
            if (el.ColumnAlignmentCode) {
                var tempObj = {};
                tempObj.elName = el.SqlColumnName.toLowerCase();
                if (el.ColumnAlignmentCode == 'L') {
                    tempObj.cellsalign = 'left';
                    customState.customJqxState.alignment.push(tempObj);
                } else if (el.ColumnAlignmentCode == 'R') {
                    tempObj.cellsalign = 'right';
                    customState.customJqxState.alignment.push(tempObj);
                }
                else if (el.ColumnAlignmentCode == 'C') {
                    tempObj.cellsalign = 'center';
                    customState.customJqxState.alignment.push(tempObj);
                }
            }
            if (el.DontPrintRepeatingValues) {
                var tempDNR = {};
                tempDNR.elName = el.SqlColumnName.toLowerCase();
                tempDNR.notRepeat = true;
                customState.customJqxState.doNotRepeat.push(tempDNR);
            }
            if (el.ColumnTypeCode) {
                if (el.ColumnTypeCode.substring(0, 3) == 'dec') {
                    var tempFD = {};
                    var tempFV = {};
                    tempFD.elName = el.SqlColumnName.toLowerCase();
                    tempFV.fd_drpDecimal = el.ColumnTypeCode.substring(3, 4);
                    tempFV.fd_drpNegative = 'withSign';
                    tempFD.formValues = tempFV;
                    tempFD.formatType = 'fixed';
                    customState.customJqxState.formatData.push(tempFD);
                }
            }
            if (el.SubTotalFlag == 'Y') {
                var tempAggr = {};
                var tempaggregateBy = {
                    avgCompareColumn: "",
                    func: "sum",
                    label: "",
                    onGrp: false,
                    onGrpFooterPos: true,
                    onTbl: true,
                    onTblFooterPos: true,
                    quartile: "",
                    sortDisabled: false,
                    sorting: "none"
                };
                tempAggr.elName = el.SqlColumnName.toLowerCase();
                tempAggr.mode = 'default';
                if (el.SortOrder > 0) {
                    tempAggr.sorting = 'asc';
                } else {
                    tempAggr.sorting = null;
                }
                tempAggr.aggregateBy = [];
                tempAggr.aggregateBy.push(tempaggregateBy);
                customState.customJqxState.aggregation.push(tempAggr);
            }
            if (el.SortOrder || el.ControlBreakLevel > 0) {
                /** @type {SortingGroupingItem} */
                var tempGroup = {};
                tempGroup.title = el.SqlColumnName.toLowerCase();
                tempGroup.chkremoveoradd = 'Add';
                tempGroup.isshowcol = true;
                if (el.ControlBreakLevel > 0) {
                    tempGroup.isgroup = true;
                }
                else {
                    tempGroup.isgroup = false;
                }
                tempGroup.displayname = el.ColumnHeading;
                if (el.SortOrder !== null && el.SortOrder !== "0") {
                    tempGroup.position = parseInt(el.SortOrder);
                    tempGroup.sorting = 'asc';
                    tempGroup.ispagebreak = false;
                    customState.customJqxState.sortinggrouping.push(tempGroup);
                    var sortedArr = [];
                    sortedArr = sortByKeyAsc(customState.customJqxState.sortinggrouping, "position");
                    customState.customJqxState.sortinggrouping = sortedArr;
                    customState.customJqxState.hiddencolumn = _hidecolumnobj;
                }
            }
            if (el.ShowOnReport === false) {
                _pushToAry(el.SqlColumnName.toLowerCase(), el.ColumnHeading, false, _hidecolumnobj);
            }
        });
        return customState;
    };

    var deleteColumnFunc = function (ctrls) {
        var chkStatus, chkexistscompute = false;
        var rData = CustomJQX.getRptData();
        var _customState = CustomJQX.getCustomSaveStateObj();
        var objd = {};
        objd["ReportCode"] = rData.Report.ReportCode;
        objd["datafield"] = CustomJQX.columnheadercell;
        objd["SqlColumnName"] = CustomJQX.columnheadercell;
        objd["status"] = "yes";


        // check if deleted column is computed column
        var _computedclm = _customState.customJqxState.computedColumns;
        if (_computedclm !== 0) {
            for (var i = 0; i < _computedclm.length; i++) {
                if (_computedclm[i].SqlColumnName == CustomJQX.columnheadercell) {
                    chkexistscompute = true;
                    break;
                }
            }
        }

        if (chkexistscompute) {
            // for integration
            interactiveReport.deleteComputedColumn(ctrls, objd);

            //for development
            // chkStatus = 'fail';
            // CustomJQX.callDeleteAction(ctrls, chkStatus);
        }
        else {
            _deletedcolumns.push(objd);
            //_customState.customJqxState.deletecolumns = _deletedcolumns;
            $.extend(_customState.customJqxState.deletecolumns, _deletedcolumns);
            CustomJQX.callDeleteAction(ctrls, 'success', false);
        }
        CustomJQX.setCustomSaveStateObj(_customState);
    }
    var checkDeleteColumnState = function (ctrls) {
        var customState = CustomJQX.getCustomSaveStateObj();
        var _computedclm = customState.customJqxState.computedColumns;

        // _createconfirmpopup(ctrls)
        var chkexistscompute = false;
        for (var i = 0; i < _computedclm.length; i++) {

            // for development
            //if (_computedclm[i].title == CustomJQX.columnheadercell) {
            //    chkexistscompute = true;
            //    break;
            //}
            // for integration
            if (_computedclm[i]["Formula"].toString().indexOf(CustomJQX.columnheadercell) !== -1) {
                chkexistscompute = true;
                break;
            }
        }
        if (chkexistscompute) {
            $('#nodeletecontent').show();
            $('#deleteboxcontent').hide();
            ctrls.deleteConfirmpopup.jqxWindow({ width: 300, height: 150 });


            // alert("");
        } else {
            $('#nodeletecontent').hide();
            $('#deleteboxcontent').show();
        }

        ctrls.deleteConfirmpopup.jqxWindow('open');
    }
    ////////////////Generate Click events //////////////////////////////
    var bindContextMenu = function (ctrls) {

        ctrls.generalLabels.off('click').on('click', function (e) {
            //ctrls.grid.jqxGrid('clearselection');
            jqxGridMenu.jqxMenu('close');
            var id = e.target.id;
            _setDefault(ctrls);
            $('#' + id).addClass('report-table-header-border');
            return false;
        })
        ctrls.genCompanyName.off('contextmenu').on('contextmenu', function (event) {
            _setDefault(ctrls);
            jqxGridMenu.jqxMenu('close');
            ctrls.genCompanyName.addClass('report-table-header-border');
            return _displayContextGenMenu(event, ctrls.genCompanyName);
        });
        ctrls.genReportTitle.off('contextmenu').on('contextmenu', function (event) {
            _setDefault(ctrls);
            jqxGridMenu.jqxMenu('close');
            ctrls.genReportTitle.addClass('report-table-header-border');
            return _displayContextGenMenu(event, ctrls.genReportTitle);
        });
        ctrls.genDateRange.off('contextmenu').on('contextmenu', function (event) {
            _setDefault(ctrls);
            jqxGridMenu.jqxMenu('close');
            ctrls.genDateRange.addClass('report-table-header-border');
            return _displayContextGenMenu(event, ctrls.genDateRange);
        });
        // ctrls.genReportCode.off('contextmenu').on('contextmenu', function (event) {
        //     _setDefault(ctrls);
        //     jqxGridMenu.jqxMenu('close');
        //     ctrls.genReportCode.addClass('report-table-header-border');
        //     return _displayContextGenMenu(event, ctrls.genReportCode);
        // });
        $(window).off('contextmenu').on('contextmenu', function () {
            _setDefault(ctrls);
        });
        ctrls.default.off('click').on('click', function (event) {
            _setDefault(ctrls);
        });
        ctrls.genChangeText.off('click').on('click', function (event) {
            _changeGeneralText()
        });
        ctrls.grid.off('contextmenu').on('contextmenu', function (e) {
            $(".jqx-grid-empty-cell").contextmenu(function () {
                return _displayContextGridMenu(event);
            });
            _setDefault(ctrls);
            return false;
        });
        ctrls.grid.off('cellclick').on('cellclick', function (event) {
            var _columnSelectcell = event.args.datafield;
            //  CustomJQX.columnheadercell = event.args.datafield;
            if (_columnSelectcell !== null) {
                if (event.args.rightclick) {
                    _displayContextGridMenu(event);
                }
                _selectgridcell(event.args.datafield);
            }
        });
        ctrls.grid.on("pagechanged", function (event) {
            if (_gchkgroupheader.length > 0) {
                ctrls.grid.jqxGrid('expandallgroups');
            }
            var paginginformation = ctrls.grid.jqxGrid('getpaginginformation');
            var pagescount = paginginformation.pagescount;
            var currentPage = event.args.pagenum;
            $("#grid div[title='previous']").jqxButton({ disabled: currentPage == 0 });
            $("#grid div[title='next']").jqxButton({ disabled: currentPage == (pagescount - 1) });
            var objDiv = document.getElementById("jqxWidget");
            objDiv.scrollTop = objDiv.scrollHeight;

        });
        ctrls.grid.on("columnreordered", function (event) {
            $("#grid").jqxGrid("refreshdata");
            subModuleJ.setTableHeaderAggr();
        });
        ctrls.gridheader.off('click').on('click', function (event) {
            ctrls.grid.jqxGrid({ columnsreorder: false });
            ctrls.grid.jqxGrid("refreshdata");
            _changeGridHeaderText();
        });
        ctrls.grid.on("columnclick", function (event) {
            var column = event.args.column;
            _selectgridcell(column.datafield);
        });
        ctrls.grid.on("groupexpand groupcollapse", function (event) {
            _selectgridcell(previousselectedcell);
        });
        ctrls.showCol.off('click').on('click', function (event) {
            ctrls.dc_window.jqxWindow('open');
        });

        ctrls.hideCol.off('click').on('click', function (event) {
            jqxGridMenu.jqxMenu('close');
            ctrls.grid.jqxGrid('showloadelement');
            setTimeout(function () {
                _setcustomhiddencolum(ctrls);
                subModuleJ.applyAggregation(ctrls);
                subModuleJ.calcColWidth();
                subModuleJ.setTableHeaderAggr();
                ctrls.grid.jqxGrid('hideloadelement');
            }, 10);
        });

        ctrls.deleteCol.off('click').on('click', function (event) {
            checkDeleteColumnState(ctrls);
        });
        ctrls.deleteConfirmOk.on('click', function () {
            $('.modalbox').show();
            setTimeout(function () {
                deleteColumnFunc(ctrls);
            }, 50);
        });

        ctrls.sortAsc.off('click').on('click', function () {
            ctrls.grid.jqxGrid('showloadelement');
            _gcustomsorting = _applysortingbyIndividuals(ctrls, 'asc');

            _setcustomsorting();
            $("#grid").jqxGrid('sortby', CustomJQX.columnheadercell, 'asc');
            subModuleJ.checkDNRStatus(CustomJQX.columnheadercell, ctrls);
            setTimeout(function () {
                ctrls.grid.jqxGrid('hideloadelement');
            }, 20);

        });
        ctrls.sortDesc.off('click').on('click', function () {
            ctrls.grid.jqxGrid('showloadelement');
            _gcustomsorting = _applysortingbyIndividuals(ctrls, 'desc');
            _setcustomsorting();
            $("#grid").jqxGrid('sortby', CustomJQX.columnheadercell, 'desc');
            subModuleJ.checkDNRStatus(CustomJQX.columnheadercell, ctrls);
            setTimeout(function () {
                ctrls.grid.jqxGrid('hideloadelement');
            }, 20);
        });
        ctrls.sortRemove.off('click').on('click', function () {
            _gcustomsorting = _updatesortingarray(CustomJQX.columnheadercell, 'asc', 'remove', false, _gcustomsorting);
            _setcustomsorting();
            $("#grid").jqxGrid('sortby', CustomJQX.columnheadercell, null);
            subModuleJ.checkDNRStatus(CustomJQX.columnheadercell, ctrls);
            _selectgridcell(CustomJQX.columnheadercell);
        });
        ctrls.sg_menusortgroup.off('click').on('click', function () {
            ctrls.sg_popup.jqxWindow('open');
        });
        ///////////////////// Hide Details //////////////////////////////////
        ctrls.sg_menuhidedetails.off('click').on('click', function () {
            $('.modalbox').show();
            setTimeout(function () {
                var colname = CustomJQX.columnheadercell;
                showhideGroupDetails(ctrls, true, colname, true);
            }, 30);


        });
        ///////////////////// Hide Details //////////////////////////////////
        ctrls.sg_menushowdetails.off('click').on('click', function () {
            $('.modalbox').show();
            setTimeout(function () {
                var colname = CustomJQX.columnheadercell;
                showhideGroupDetails(ctrls, false, colname, true);
            }, 30);
        });
        ///////////////////Condition format /////////////////////////////
        ctrls.cdf_condtformat.off('click').on('click', function () {
            _cdfshowhideaddrule(ctrls, false);
            _createElementscondtformat(ctrls);
            ctrls.cdf_popup.jqxWindow('open');
            $("#cdferrormsg").hide();
        });
        ctrls.cdf_addrule.off('click').on('click', function () {
            _cdfshowhideaddrule(ctrls, true);
        });
        $("#hrefcdfselectValue").on('click', function () {
            $("#divcdfselectvalues").css("display", "block");
            _displayselectvalues($("#jqxcdfinputselectvalue"), $("#jqxcdffindinput"), $("#jqxcdfcolumndropdown" + getcdfchangevalueid), $("#jqxlistcondtformat"), $("#btncdffind"), 2, "");
        });
        ctrls.cdf_btnok.off('click').on('click', function (event) {
            chkcdfvalidation = false;
            for (var i = 0; i < _getcondtformat.length; i++) {
                if (_getcondtformat[i]["condition"] == "between" || _getcondtformat[i]["condition"] == "not between") {
                    if (_getcondtformat[i]["changevalue1"] == "" && _getcondtformat[i]["chkremoveoradd"] == "Add" && _getcondtformat[i]["datafield"] == CustomJQX.columnheadercell) {
                        $("#cdferrormsg").show();
                        chkcloseokpopup = true;
                        chkcdfvalidation = true;
                        break;
                    }
                    if (_getcondtformat[i]["changevalue2"] == "" && _getcondtformat[i]["chkremoveoradd"] == "Add" && _getcondtformat[i]["datafield"] == CustomJQX.columnheadercell) {
                        $("#cdferrormsg").show();
                        chkcloseokpopup = true;
                        chkcdfvalidation = true;
                        break;
                    }

                }
                else if (_getcondtformat[i]["condition"] == "null" || _getcondtformat[i]["condition"] == "not_null" || _getcondtformat[i]["condition"] == "Is True" || _getcondtformat[i]["condition"] == "Is False") {
                    continue;
                }
                else {
                    if (_getcondtformat[i]["changevalue1"] == "" && _getcondtformat[i]["chkremoveoradd"] == "Add" && _getcondtformat[i]["datafield"] == CustomJQX.columnheadercell) {
                        $("#cdferrormsg").show();
                        chkcloseokpopup = true;
                        chkcdfvalidation = true;
                        break;
                    }
                }
            }

            if (chkcdfvalidation == false) {
                chkcloseokpopup = true;
                ctrls.grid.jqxGrid('showloadelement');
                chkcloseokpopup = false;
                setTimeout(function () {
                    customEventconditformat(ctrls);
                    ctrls.cdf_popup.jqxWindow('close');
                }, 200);
                _tempcondtformat = [];
            }
        });
        ctrls.cdf_btncancel.off('click').on('click', function (event) {
            _cdfcountelements = 0;
            $.each(_getcondtformat, function (i, el) {
                _updatecondtformataddremoveAry('Add', _getcondtformat);
                if (_getcondtformat[i] !== undefined) {
                    if (_tempcondtformat.length == 0) {
                        _getcondtformat = _updategroupingArybyID(_getcondtformat[i].id, 'Add', _getcondtformat);
                    }
                    else {
                        $.each(_tempcondtformat, function (j, el) {
                            if (_tempcondtformat[j].id === _getcondtformat[i].id) {
                                _getcondtformat.splice(i, 1);
                            }
                            else {
                                _getcondtformat = _updategroupingArybyID(_getcondtformat[i].id, 'Add', _getcondtformat);
                            }
                        });
                    }
                }
            });
            _tempcondtformat = [];
            $("#divcdfstatictimecontrols").html('');
        });
        ctrls.cdf_popup.on('close', function (event) {
            //    if (chkcdfvalidation == false) {
            updatetempconditionformat(ctrls);
            //  }
        });
        ///////////Filter box/////////////////////////
        ctrls.fb_filter.off('click').on('click', function () {
            var chkadvancefilter = false;
            $("#fberrormsg").hide();
            $("#afberrormsg").hide();
            _filtercondition = [];
            $.each(_tempfiltercondition, function (i, el) {
                _filtercondition.push(_tempfiltercondition[i]);
            });

            $.each(_filtercondition, function (i, el) {
                if (_filtercondition[i]["advancefiltercondition"] == 1) {
                    chkadvancefilter = true;
                }
            });
            if (chkadvancefilter == false) {
                _createElementsfilter(ctrls);
                ctrls.fb_popup.jqxWindow('open');
            }
            else {
                _createElementsadvancefilter(ctrls);
                ctrls.af_popup.jqxWindow('open');
            }

        });
        ctrls.afhrefadvancefilter.on('click', function () {
            $("#afberrormsg").hide();
            _createElementsadvancefilter(ctrls);
            ctrls.af_popup.jqxWindow('open');
            ctrls.fb_popup.jqxWindow('close');
        });
        ctrls.fbselecvalues.on('click', function () {
            ctrls.fblistboxCols.unbind();
            ctrls.fbdisplayselecvalues.css("display", "block");
            _displayselectvalues($("#jqxfbinputselectvalue"), $("#jqxfbfinputfindvalue"), $('#jqxfbfilterbyropdown'), ctrls.fblistboxCols, $("#btnfbfind"), 0, $("#jqxfblistIncondition"));

        });
        ctrls.fbdeletevalues.on('click', function () {
            //ctrls.fblistboxCols.unbind();
            //ctrls.fbdisplayselecvalues.css("display", "block");
            //_displayselectvalues($("#jqxfbinputselectvalue"), $("#jqxfbfinputfindvalue"), $('#jqxfbfilterbyropdown'), ctrls.fblistboxCols, $("#btnfbfind"), 0, $("#jqxfblistIncondition"));
            var selectedItems = $("#jqxfblistIncondition").jqxListBox('getSelectedItems');
            if (selectedItems.length > 0) {
                for (var i = 0; i < selectedItems.length; i++) {
                    $("#jqxfblistIncondition").jqxListBox('removeItem', selectedItems[i].label);
                }
                // alert(labels);
            }
            var incond = $("#jqxfblistIncondition").jqxListBox("getItems");
            var invalues = "";
            for (var v = 0; v < incond.length; v++) {
                if (invalues == "")
                    invalues = incond[v].value;
                else
                    invalues = invalues + "," + incond[v].value;
            }
            $("#jqxfbinputselectvalue").val(invalues);
        });
        ctrls.fbselecvalues2.on('click', function () {
            ctrls.fblistboxCols.unbind();
            ctrls.fbdisplayselecvalues.css("display", "block");
            _displayselectvalues($("#jqxfbinputselectvalue2"), $("#jqxfbfinputfindvalue"), $('#jqxfbfilterbyropdown'), ctrls.fblistboxCols, $("#btnfbfind"), 0, $("#jqxfblistIncondition"));
        });
        ctrls.fbclearfilters.on('click', function () {
            $.each(_filtercondition, function (i, el) {
                if (_filtercondition[i]["datafield"] == CustomJQX.columnheadercell) {
                    _chkclearfiltercondition = true;
                    _filtercondition[i]["chkremoveoradd"] = "remove";
                    _filtercondition[i]["advancefiltercondition"] = 0;
                    //   _updatefilterobject(_filtercondition[i], ctrls);
                }
            });

            $('#jqxfbconditionropdown').jqxDropDownList('selectItem', 'No_Condition');
            _fbChangevaluecontrols(4, ctrls, "");
        });
        ctrls.fbINclearfilters.on('click', function () {
            $("#jqxfblistIncondition").jqxListBox('clear')
        });
        ctrls.af_clearvalues.on('click', function () {
            $("#jqxafInCondition").jqxListBox('clear')
        });
        $("#emptyclearfilter").on('click', function () {
            var chkadvancefilter = false;
            $.each(_filtercondition, function (i, el) {
                if (_filtercondition[i]["advancefiltercondition"] == 1) {
                    chkadvancefilter = true;
                }
            });
            if (chkadvancefilter == false) {
                _createElementsfilter(ctrls);
                ctrls.fb_popup.jqxWindow('open');
            }
            else {
                _createElementsadvancefilter(ctrls);
                ctrls.af_popup.jqxWindow('open');
            }
        });
        ctrls.fb_btnok.off('click').on('click', function (event) {

            var chkfiltervalidation = false;
            if (_chkclearfiltercondition == false) {
                if (_setfilterlistboxcondition(0, ctrls) == false) {
                    $("#fberrormsg").show();
                    chkfiltervalidation = true;
                }
            }
            if (chkfiltervalidation == false) {
                ctrls.grid.jqxGrid('showloadelement');
                setTimeout(function () {
                    customEventfilter(ctrls);
                    ctrls.fb_popup.jqxWindow('close');
                }, 50);
            }

        });
        ctrls.fb_btncancel.off('click').on('click', function (event) {
            // ctrls.fb_popup.jqxWindow('close');
            // $("#divstatictimecontrols").html('');
        });
        /////////////////////Advance Filter//////////////////////////
        ctrls.afselecvalues1.on('click', function () {
            ctrls.aflistboxCols.unbind();
            ctrls.afdisplayselecvalues.css("display", "block");
            if (chkINcondition == 1) {
                $("#divafaddcondition").css("margin-top", "10px");
                $("#divaffilterselectedvalues").css("margin-top", "0px");
                $("#divaffilterbox").css("margin-top", "30px");
            }
            _displayselectvalues($("#jqxaffinputselectvalue1"), $("#jqxaffinputfindvalue"), ctrls.af_filterdrp, ctrls.aflistboxCols, $("#btnaffind"), 1, $("#jqxafInCondition"));
        });
        ctrls.afselecvalues2.on('click', function () {
            ctrls.aflistboxCols.unbind();
            ctrls.afdisplayselecvalues.css("display", "block");
            if (chkINcondition == 1) {
                $("#divafaddcondition").css("margin-top", "10px");
                $("#divaffilterselectedvalues").css("margin-top", "130px");
                $("#divaffilterbox").css("margin-top", "20px");
            }
            _displayselectvalues($("#jqxaffinputselectvalue2"), $("#jqxaffinputfindvalue"), ctrls.af_filterdrp, ctrls.aflistboxCols, $("#btnaffind"), 1, $("#jqxafInCondition"));
        });
        ctrls.af_addcondition.on('click', function () {
            if (_setfilterlistboxcondition(1, ctrls) == true) {
                $("#afberrormsg").hide();
                _advancefiltercondition("add", ctrls);
            }
            else {
                $("#afberrormsg").show();
            }

        });
        ctrls.af_changecondition.on('click', function () {
            if (_setfilterlistboxcondition(1, ctrls) == true) {
                $("#afberrormsg").hide();
                _advancefiltercondition("change", ctrls);
            }
            else {
                $("#afberrormsg").show();
            }
        });
        ctrls.afbdeletevalues1.on('click', function () {
            //ctrls.fblistboxCols.unbind();
            //ctrls.fbdisplayselecvalues.css("display", "block");
            //_displayselectvalues($("#jqxfbinputselectvalue"), $("#jqxfbfinputfindvalue"), $('#jqxfbfilterbyropdown'), ctrls.fblistboxCols, $("#btnfbfind"), 0, $("#jqxfblistIncondition"));
            var selectedItems = $("#jqxafInCondition").jqxListBox('getSelectedItems');
            if (selectedItems.length > 0) {
                for (var i = 0; i < selectedItems.length; i++) {
                    $("#jqxafInCondition").jqxListBox('removeItem', selectedItems[i].label);
                }
                // alert(labels);
            }
            //  $("#jqxfbinputselectvalue").val(invalues);
        });
        ctrls.af_and.on('click', function () {
            _advancefiltercondition("and", ctrls);
        });
        ctrls.af_or.on('click', function () {
            _advancefiltercondition("or", ctrls);
        });
        ctrls.af_not.on('click', function () {
            _advancefiltercondition("not", ctrls);
        });
        ctrls.af_right.on('click', function () {
            _advancefiltercondition("right", ctrls);
        });
        ctrls.af_left.on('click', function () {
            _advancefiltercondition("left", ctrls);
        });
        ctrls.af_delete.on('click', function () {
            _advancefiltercondition("delete", ctrls);
        });
        ctrls.af_validate.on('click', function () {
            _validateconditions(ctrls);
        });
        ctrls.af_btnok.off('click').on('click', function (event) {
            ctrls.grid.jqxGrid('showloadelement');
            ctrls.af_popup.jqxWindow('close');
            setTimeout(function () {
                customEventadvancefilter(ctrls);
            }, 50);
        });
        ctrls.af_btncancel.off('click').on('click', function (event) {
            // ctrls.fb_popup.jqxWindow('close');
            // $("#divstatictimecontrols").html('');
            _filtercondition = _filtertempcoditio;
        });
        /////////////////Alignment////////////////////////////
        ctrls.alignLeft.off('click').on('click', function () {
            _setAlignment('left', 'cell', ctrls);
        });
        ctrls.alignCenter.off('click').on('click', function () {
            _setAlignment('center', 'cell', ctrls);
        });
        ctrls.alignRight.off('click').on('click', function () {
            _setAlignment('right', 'cell', ctrls);
        });
        ctrls.alignHLeft.off('click').on('click', function () {
            _setAlignment('left', 'header', ctrls);
        });
        ctrls.alignHCenter.off('click').on('click', function () {
            _setAlignment('center', 'header', ctrls);
        });
        ctrls.alignHRight.off('click').on('click', function () {
            _setAlignment('right', 'header', ctrls);
        });
        ctrls.btnSaveState.off('click').on('click', function () {
            _saveSettings();
        });
        ctrls.btnLoadState.off('click').on('click', function () {
            _loadSettings(ctrls);
        });


    }

    /////////////////////// Return objects/////////////////////
    return {
        generalMenuSource: _generalMenuSource,
        gridMenuSource: _gridMenuSource,
        generateMenu: generateMenu,
        bindContextMenu: bindContextMenu,
        onChangeText: _onChangeText,
        setLoadState: setLoadState,
        setDefaultState: setDefaultState,
        _gchkgroupheader: _gchkgroupheader,
        callshowhidepopup: callshowhidepopup,
        capitaliseFirstLetter: capitaliseFirstLetter,
        callgroupingsortingBox: callgroupingsortingBox,
        callconditformatBox: callconditformatBox,
        createElementscondtformat: _createElementscondtformat,
        callselectvaluesBox: callselectvaluesBox,
        setconditionalformatsettings: _setconditionalformatsettings,
        callfilterBox: callfilterBox,
        calladvancefilterBox: calladvancefilterBox,
        callaggregationBox: callaggregationBox,
        arrytemprowcellclass: arrytemprowcellclass,
        objfontcellclass: objfontcellclass,
        _setFontcellclass: _setFontcellclass,
        _getFontcellclass: _getFontcellclass,
        _applyconditionformat: _applyconditionformat,
        _applyPBbygroup: _applyPBbygroup,
        getPBstructure: getPBstructure,
        getPBstrucrureByRows: getPBstrucrureByRows,
        getFormattedDate: getFormattedDate,
        _applysortinggrouping: _applysortinggrouping,
        customFormatting: _customFormatting,
        _displayContextGridMenu: _displayContextGridMenu,
        _selectgridcell: _selectgridcell,
        getVisibleobj: getVisibleobj,
        getDeletedColumns: getDeletedColumns,
        callDeleteBox: callDeleteBox,
        deleteFormatting: _deleteFormatting,
        setcustomreorder: setcustomreorder,
        applyfilterconditions: _applyfilterconditions,
        checkShowHideDetails: checkShowHideDetails
    };



})(jqxGrid, window);

var subModuleJ = (function (jqxGrid, window) {
    /** @type {('hue'|'saturation')} */
    var colorPickerColorMode = 'hue';

    var sourcefontfamily = [
        "Arial",
        "Calibri",
        "Comic Sans MS",
        "Courier New",
        "Georgia",
        "Lucida Console",
        "Tahoma",
        "Times New Roman",
        "Trebuchet MS",
        "Verdana"
    ];

    var sourcefontsize = [
        "12", "14", "16", "18", "20", "22", "24"
    ];

    var formatData = {
        string: [
            {
                format: 'Custom',
                value: 'stringCustom',
                code: '',
                dispHTML: '<ul class="staticgridnote"><li><h3>Code Examples</h3></li><li><div>Format</div><div>Code</div><div>Result</div></li><li><div>Uppercase</div><div>></div><div>MY STRING</div></li><li><div>Lowercase</div><div><</div><div style="text-transform:lowercase !important">my string</div></li><!--li><div>Zipcode + 4</div><div>@@@@@-@@@@</div><div>94103-1234</div></li><li><div>Phone number</div><div>(@@@)@@@-@@@@</div><div>(415)555-1111</div></li><li><div>Social security number</div><div>@@@-@@-@@@@</div><div>123-45-6789</div></li--></ul>',
                formElements: [
                    {
                        "name": "fd_txtCustomCode",
                        "id": "fd_txtCustomCode",
                        "caption": "Format Code",
                        "type": "text"
                    }
                ],
                formatCode: ['>', '<', '@@@@@-@@@@', '(@@@)@@@-@@@@', '@@@-@@-@@@@']
            },
            {
                format: 'Uppercase',
                value: 'uppercase',
                code: '',
                dispHTML: ''
            }, {
                format: 'Lowercase',
                value: 'lowercase',
                code: '',
                dispHTML: ''
            },
            {
                format: 'Unformatted',
                value: 'stringUnformatted',
                code: '',
                dispHTML: ''
            }
        ],
        number: [
            {
                format: 'Custom',
                value: 'numberCustom',
                code: '',
                dispHTML: '<ul class="staticgridnote"><li><h3>Code Examples</h3></li><li><div>Format</div><div>Code</div><div>Result</div></li><li><div>Prefix</div><div>$###</div><div>$123</div></li><li><div>Suffix</div><div>###$</div><div>123$</div></li><li><div>Separator</div><div>#,###</div><div>1,234</div></li><li><div>Decimal places</div><div>###0.0000</div><div>123.0000</div></li></ul>',
                formElements: [
                    {
                        "name": "fd_txtCustomCode",
                        "id": "fd_txtCustomCode",
                        "caption": "Format Code",
                        "type": "text"
                    }
                ],
                formatCode: ['$####', '####$', '#,###', '####0.000']
            }, {
                format: 'General Number',
                value: 'generalNumber',
                code: '',
                dispHTML: ''
            }, {
                format: 'Currency',
                value: 'currency',
                code: '',
                dispHTML: '',
                formElements: [
                    {
                        "name": "fd_drpSymbol",
                        "id": "fd_drpSymbol",
                        "caption": "Symbol",
                        "type": "select",
                        "options": {
                            "$": "$"
                        },
                        "class": "columnbox"
                    },
                    {
                        "name": "fd_drpSymbolPosition",
                        "id": "fd_drpSymbolPosition",
                        "caption": "Symbol Position",
                        "type": "select",
                        "options": {
                            "before": "Before",
                            "after": "After",
                        },
                        "class": "columnbox"
                    },
                    {
                        "name": "fd_drpDecimal",
                        "id": "fd_drpDecimal",
                        "caption": "Decimal Places",
                        "type": "select",
                        "options": {
                            "0": "0",
                            "1": "1",
                            "2": "2",
                            "3": "3",
                            "4": "4",
                            "5": "5",
                            "6": "6",
                            "7": "7",
                            "8": "8",
                            "9": "9",
                            "10": "10"
                        },
                        "class": "columnbox"
                    },
                    {
                        "name": "fd_thousandsSeparator",
                        "id": "fd_thousandsSeparator",
                        "type": "checkboxes",
                        "options": {
                            "thousands": "Use 1000s Separator"
                        },
                        "class": "chkbox"
                    },
                    {
                        "name": "fd_drpNegative",
                        "id": "fd_drpNegative",
                        "caption": "Negative Numbers",
                        "type": "select",
                        "options": {
                            "withSign": "-1234.56",
                            "withoutSign": "(1234.56)"
                        },
                        "placeholder": "Select Column 02",
                        "class": "columnbox"
                    }
                ]

            }, {
                format: 'Fixed',
                value: 'fixed',
                code: '',
                dispHTML: '',
                formElements: [
                    {
                        "name": "fd_drpDecimal",
                        "id": "fd_drpDecimal",
                        "caption": "Decimal Places",
                        "type": "select",
                        "options": {
                            "0": "0",
                            "1": "1",
                            "2": "2",
                            "3": "3",
                            "4": "4",
                            "5": "5",
                            "6": "6",
                            "7": "7",
                            "8": "8",
                            "9": "9",
                            "10": "10"
                        },
                        "placeholder": "Select Column 03",
                        "class": "columnbox"
                    },
                    {
                        "name": "fd_thousandsSeparator",
                        "id": "fd_thousandsSeparator",
                        "type": "checkboxes",
                        "options": {
                            "thousands": "Use 1000s Separator"
                        },
                        "class": "chkbox"
                    },
                    {
                        "name": "fd_drpNegative",
                        "id": "fd_drpNegative",
                        "caption": "Negative Numbers",
                        "type": "select",
                        "options": {
                            "withSign": "-1234.56",
                            "withoutSign": "(1234.56)"
                        },
                        "placeholder": "Select Column 02",
                        "class": "columnbox"
                    }
                ]
            }, {
                format: 'Percentage',
                value: 'percentage',
                code: '',
                dispHTML: '',
                formElements: [
                    {
                        "name": "fd_drpSymbolPosition",
                        "id": "fd_drpSymbolPosition",
                        "caption": "Symbol Position",
                        "type": "select",
                        "options": {
                            "after": "After",
                            "before": "Before"
                        },
                        "placeholder": "Select Column 02",
                        "class": "columnbox"
                    },
                    {
                        "name": "fd_drpDecimal",
                        "id": "fd_drpDecimal",
                        "caption": "Decimal Places",
                        "type": "select",
                        "options": {
                            "0": "0",
                            "1": "1",
                            "2": "2",
                            "3": "3",
                            "4": "4",
                            "5": "5",
                            "6": "6",
                            "7": "7",
                            "8": "8",
                            "9": "9",
                            "10": "10"
                        },
                        "placeholder": "Select Column 03",
                        "class": "columnbox"
                    },
                    {

                        "name": "fd_thousandsSeparator",
                        "id": "fd_thousandsSeparator",
                        "type": "checkboxes",
                        "options": {
                            "thousands": "Use 1000s Separator"
                        },
                        "class": "chkbox"
                    },
                    {
                        "name": "fd_drpNegative",
                        "id": "fd_drpNegative",
                        "caption": "Negative Numbers",
                        "type": "select",
                        "options": {
                            "withSign": "-1234.56",
                            "withoutSign": "(1234.56)"
                        },
                        "placeholder": "Select Column 02",
                        "class": "columnbox"
                    }
                ]
            }, {
                format: 'Scientific',
                value: 'scientific',
                code: '',
                dispHTML: '',
                formElements: [
                    {
                        "name": "fd_drpDecimal",
                        "id": "fd_drpDecimal",
                        "caption": "Decimal Places",
                        "type": "select",
                        "options": {
                            "0": "0",
                            "1": "1",
                            "2": "2",
                            "3": "3",
                            "4": "4",
                            "5": "5",
                            "6": "6",
                            "7": "7",
                            "8": "8",
                            "9": "9",
                            "10": "10"
                        },
                        "placeholder": "Select Column 03",
                        "class": "columnbox"
                    }
                ]
            }, {
                format: 'Unformatted',
                value: 'numberUnformatted',
                code: '',
                dispHTML: '',
                formElements: []
            }]
        ,
        date: [
            {
                format: 'Custom',
                value: 'dateCustom',
                code: '',
                dispHTML: '<ul class="staticgridnote"><li><h3>Code Examples</h3></li><li><div>Format</div><div>Code</div><div>Result</div></li><li><div>Day, date, year</div><div>MMM d, yy</div><div>FEB 5, 18</div></li><li><div>Time</div><div style="text-transform:lowercase">hh:mm:ss tt</div><div>12:01:00 AM</div></li></ul>',
                formElements: [
                    {
                        "name": "fd_txtCustomCode",
                        "id": "fd_txtCustomCode",
                        "caption": "Format Code",
                        "type": "text"
                    }
                ],
                formatCode: ['M/D/yyyy', 'dddd, MMMM DD, yyyy', 'MMMM DD', 'yyyy MMMM', 'MM/DD/yyyy', 'MM/DD/yy']
            }, {
                format: 'July 01, 2018',
                value: 'MMMM dd, YYYY',
                code: '',
                dispHTML: ''
            }, {
                format: 'Jul 01, 2018',
                value: 'MMM dd, yyyy',
                code: '',
                dispHTML: ''
            }, {
                format: '07/01/2018',
                value: 'MM/dd/yyyy',
                code: '',
                dispHTML: ''
            }, {
                format: '7/1/2018',
                value: 'm/d/yyyy',
                code: '',
                dispHTML: ''
            }, {
                format: '07/01/18',
                value: 'mm/dd/yy',
                code: '',
                dispHTML: ''
            }, {
                format: '7/1/18',
                value: 'm/d/yy',
                code: '',
                dispHTML: ''
            }, {
                format: '01 July 2018',
                value: 'dd MMMM YYYY',
                code: '',
                dispHTML: ''
            }, {
                format: '1 July 2018',
                value: 'd MMMM YYYY',
                code: '',
                dispHTML: ''
            }, {
                format: '1 July 18',
                value: 'd MMMM YY',
                code: '',
                dispHTML: ''
            }, {
                format: '01 July 18',
                value: 'dd MMMM YY',
                code: '',
                dispHTML: ''
            }, {
                format: '01 Jul 18',
                value: 'dd MMM YY',
                code: '',
                dispHTML: ''
            }, {
                format: '1 Jul 18',
                value: 'd MMM YY',
                code: '',
                dispHTML: ''
            }, {
                format: '1/7/18',
                value: 'd/m/yy',
                code: '',
                dispHTML: ''
            }, {
                format: '1/7/2018',
                value: 'd/m/yyyy',
                code: '',
                dispHTML: ''
            }, {
                format: '01/07/2018',
                value: 'dd/mm/yyyy',
                code: '',
                dispHTML: ''
            }, {
                format: '01/07/18',
                value: 'dd/mm/yy',
                code: '',
                dispHTML: ''
            }, {
                format: 'Unformatted',
                value: 'dateUnformated',
                code: '',
                dispHTML: ''
            }]
    }

    var computedCategory = [
        {
            category: 'Select',
            datatype: 'all',
            subFunc: [
                {
                    funcName: 'Select',
                    helptext: '',
                    formElements: []
                }
            ]
        },
        {
            category: 'Financial',
            datatype: 'number',
            subFunc: [
                {
                    funcName: 'Advanced',
                    helptext: '<h4>This option enables you to customize a function expression.</h4><p>Examples:</p><p>[LastName]&","&[FirstName]<br>[price]*0.10</p><h4>NOTE: Do not start your expression with "=" in an advanced formula</h4>',
                    formElements: [
                        {
                            "name": "cc_txtadvanced",
                            "id": "cc_txtadvanced",
                            "caption": "Enter expression",
                            "type": "textarea"
                        },
                        {
                            "name": "cc_lnkValidate",
                            "id": "cc_lnkValidate",
                            "type": "a",
                            "href": "#",
                            "html": "Validate",
                            "class": 'cc_lnkValidate'
                        }
                    ],
                    formula: "Advanced"
                },
                {
                    funcName: '% OF',
                    helptext: '<h4>% OF, Column1/Column2</h4><p>Calculates the percent for the selected column value in the scope of the selected base group. For the selected column value, the base group can be other column values, Aggregations like Group Total, Grand Total.</p>',
                    formElements: [
                        {
                            "name": "cc_drpColumn01",
                            "id": "cc_drpColumn01",
                            "caption": "Column 01",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Column 01",
                            "class": "columnbox"
                        },
                        {
                            "name": "cc_drpColumn02",
                            "id": "cc_drpColumn02",
                            "caption": "Column 02",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Column 02",
                            "class": "columnbox"
                        }
                    ],
                    formula: "(cc_drpColumn01/cc_drpColumn02)"
                },
                {
                    funcName: '% OF DIFFERENCE',
                    helptext: '<h4>% OF DIFFERENCE, ((Column2 - Column1)/Column1) * 100%</h4><p>Calculates the percent of the difference between values in two numbers number1 and number2 as , ((number2 - number1)/number1)*100%.</p>',
                    formElements: [
                        {
                            "name": "cc_drpColumn01",
                            "id": "cc_drpColumn01",
                            "caption": "Column 01",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Column 01",
                            "class": "columnbox"
                        },
                        {
                            "name": "cc_drpColumn02",
                            "id": "cc_drpColumn02",
                            "caption": "Column 02",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Column 02",
                            "class": "columnbox"
                        }
                    ],
                    formula: "(((cc_drpColumn02 - cc_drpColumn01)/cc_drpColumn01)*100)/100"
                },
                {
                    funcName: 'RUNNING SUM',
                    helptext: '<h4>RUNNING SUM</h4><p>	Calculates the running total for the selected Column at the specified base group level.</p>',
                    formElements: [
                        {
                            "name": "cc_drpColumn01",
                            "id": "cc_drpColumn01",
                            "caption": "Column",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Column 01",
                            "class": "columnbox"
                        },
                        {
                            "name": "cc_drpColumn02",
                            "id": "cc_drpColumn02",
                            "caption": "Group Level",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Group Level",
                            "class": "columnbox_group"
                        }
                    ],
                    formula: "RUNNING_SUM(cc_drpColumn01)"
                }
            ]
        },
        {
            category: 'Text',
            datatype: 'string',
            subFunc: [
                {
                    funcName: 'Advanced',
                    helptext: '<h4>This option enables you to customize a function expression.</h4><p>Examples:</p><p>[LastName]&","&[FirstName]<br>[price]*0.10</p><h4>NOTE: Do not start your expression with "=" in an advanced formula</h4>',
                    formElements: [
                        {
                            "name": "cc_txtadvanced",
                            "id": "cc_txtadvanced",
                            "caption": "Enter expression",
                            "type": "textarea"
                        },
                        {
                            "name": "cc_lnkValidate",
                            "id": "cc_lnkValidate",
                            "type": "a",
                            "href": "#",
                            "html": "Validate",
                            "class": 'cc_lnkValidate'
                        }
                    ],
                    formula: "Advanced"
                },
                {
                    funcName: 'FIND',
                    helptext: '<h4>FIND, FIND( strToFind, string, startPosition )</h4><p>Finds the location of a substring in a string.</p><p>NOTE: FIND is case sensitive</p>',
                    formElements: [
                        {
                            "name": "cc_find_txtStringToFind",
                            "id": "cc_find_txtStringToFind",
                            "caption": "String to find",
                            "type": "text",
                            "class": "jqx-widget-content jqx-widget-content-light jqx-input-widget jqx-input-widget-light jqx-input jqx-input-light jqx-widget jqx-widget-light jqx-rc-all jqx-rc-all-light"
                        },
                        {
                            "name": "cc_find_drpColumn",
                            "id": "cc_find_drpColumn",
                            "caption": "Column",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Column 02",
                            "class": "columnbox"
                        },
                        {
                            "name": "cc_find_txtStartPosition",
                            "id": "cc_find_txtStartPosition",
                            "caption": "Start Position",
                            "type": "text"
                        }
                    ],
                    formula: "FIND(cc_find_txtStringToFind, cc_find_drpColumn, cc_find_txtStartPosition )"
                },
                {
                    funcName: 'LEFT',
                    helptext: '<h4>LEFT, LEFT( string, n )</h4><p>Extracts a substring from a string, starting from the left-most, or first, character.</p>',
                    formElements: [
                        {
                            "name": "cc_left_drpColumn",
                            "id": "cc_left_drpColumn",
                            "caption": "Column",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Column",
                            "class": "columnbox"
                        },
                        {
                            "name": "cc_left_txtLength",
                            "id": "cc_left_txtLength",
                            "caption": "Length",
                            "type": "text"
                        }
                    ],
                    formula: "LEFT (cc_left_drpColumn, cc_left_txtLength)"
                },
                {
                    funcName: 'LEN',
                    helptext: '<h4>LEN, LEN( string )</h4><p>Counts the number of characters in a string.</p>',
                    formElements: [
                        {
                            "name": "cc_len_drpColumn",
                            "id": "cc_len_drpColumn",
                            "caption": "Column",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Column",
                            "class": "columnbox"
                        }
                    ],
                    formula: "LEN(cc_len_drpColumn)"
                },
                {
                    funcName: 'LOWER',
                    helptext: '<h4>LOWER, LOWER( string )</h4><p>Converts all letters in a string to lowercase.</p>',
                    formElements: [
                        {
                            "name": "cc_lower_drpColumn",
                            "id": "cc_lower_drpColumn",
                            "caption": "Column",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Column",
                            "class": "columnbox"
                        }
                    ],
                    formula: "LOWER(cc_lower_drpColumn)"
                },
                {
                    funcName: 'RIGHT',
                    helptext: '<h4>RIGHT, RIGHT( string, n )	TRIMLEFT, TRIMLEFT( string )</h4><p>Removes the leading blanks from a specified string. Extracts a substring from a string, starting from the right-most, or last, character.</p>',
                    formElements: [
                        {
                            "name": "cc_right_drpColumn",
                            "id": "cc_right_drpColumn",
                            "caption": "Column",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Column",
                            "class": "columnbox"
                        },
                        {
                            "name": "cc_right_txtLength",
                            "id": "cc_right_txtLength",
                            "caption": "Length",
                            "type": "text"
                        }
                    ],
                    formula: "RIGHT(cc_right_drpColumn, cc_right_txtLength)"
                },
                {
                    funcName: 'SEARCH',
                    helptext: '<h4>SEARCH, SEARCH( pattern, string, startPosition )</h4><p>Finds the location of a substring in a string. The substring can contain wildcard characters.</p><p>NOTE: SEARCH is not case sensitive</p>',
                    formElements: [
                        {
                            "name": "cc_search_txtPattern",
                            "id": "cc_search_txtPattern",
                            "caption": "Pattern",
                            "type": "text"
                        },
                        {
                            "name": "cc_search_drpColumn",
                            "id": "cc_search_drpColumn",
                            "caption": "Column",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Column",
                            "class": "columnbox"
                        },
                        {
                            "name": "cc_search_txtStartPosition",
                            "id": "cc_search_StartPosition",
                            "caption": "Start Position",
                            "type": "text"
                        }
                    ],
                    formula: "SEARCH(cc_search_txtPattern, cc_search_drpColumn, cc_search_txtStartPosition)"
                },
                {
                    funcName: 'TRIM',
                    helptext: '<h4>TRIM, TRIM( string )</h4><p>Removes the leading and trailing blanks from a specified string. TRIM( ) does not remove blank characters between words.</p>',
                    formElements: [
                        {
                            "name": "cc_trim_drpColumn",
                            "id": "cc_trim_drpColumn",
                            "caption": "Column",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Column",
                            "class": "columnbox"
                        }
                    ],
                    formula: "TRIM(cc_trim_drpColumn)"
                },
                {
                    funcName: 'TRIMLEFT',
                    helptext: '<h4>TRIMLEFT, TRIMLEFT( string )</h4><p>Removes the leading blanks from a specified string.</p>',
                    formElements: [
                        {
                            "name": "cc_trimleft_drpColumn",
                            "id": "cc_trimleft_drpColumn",
                            "caption": "Column",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Column",
                            "class": "columnbox"
                        }
                    ],
                    formula: "TRIMLEFT(cc_trimleft_drpColumn)"
                },
                {
                    funcName: 'TRIMRIGHT',
                    helptext: '<h4>TRIMRIGHT, TRIMRIGHT( string )</h4><p>Removes the trailing blanks from a specified string.</p>',
                    formElements: [
                        {
                            "name": "cc_trimright_drpColumn",
                            "id": "cc_trimright_drpColumn",
                            "caption": "Column",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Column",
                            "class": "columnbox"
                        }
                    ],
                    formula: "TRIMRIGHT(cc_trimright_drpColumn)"
                },
                {
                    funcName: 'UPPER',
                    helptext: '<h4>UPPER, UPPER( string )</h4><p>Converts all letters in a string to uppercase.</p>',
                    formElements: [
                        {
                            "name": "cc_upper_drpColumn",
                            "id": "cc_upper_drpColumn",
                            "caption": "Column",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Column",
                            "class": "columnbox"
                        }
                    ],
                    formula: "UPPER(cc_upper_drpColumn)"
                }
            ]
        },
        {
            category: 'Date &amp; Time',
            datatype: 'date',
            subFunc: [
                {
                    funcName: 'Advanced',
                    helptext: '<h4>This option enables you to customize a function expression.</h4><p>Examples:</p><p>[LastName]&","&[FirstName]<br>[price]*0.10</p><h4>NOTE: Do not start your expression with "=" in an advanced formula</h4>',
                    formElements: [
                        {
                            "name": "cc_txtadvanced",
                            "id": "cc_txtadvanced",
                            "caption": "Enter expression",
                            "type": "textarea"
                        },
                        {
                            "name": "cc_lnkValidate",
                            "id": "cc_lnkValidate",
                            "type": "a",
                            "href": "#",
                            "html": "Validate",
                            "class": 'cc_lnkValidate'
                        }
                    ],
                    formula: "Advanced"
                },
                {
                    funcName: 'ADD_DAY',
                    helptext: '<h4>ADD_DAY, ADD_DAY( date, daysToAdd )</h4><p>Adds a specified number of days to a date value.</p>',
                    formElements: [
                        {
                            "name": "cc_addday_drpColumn",
                            "id": "cc_addday_drpColumn",
                            "caption": "Column",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Column",
                            "class": "columnbox"
                        },
                        {
                            "name": "cc_addday_txtday",
                            "id": "cc_addday_txtday",
                            "caption": "Days",
                            "type": "text"
                        }
                    ],
                    formula: "ADD_DAY(cc_addday_drpColumn, cc_addday_txtday)"
                },
                {
                    funcName: 'ADD_MONTH',
                    helptext: '<h4>ADD_MONTH, ADD_MONTH( date, monthsToAdd )</h4><p>Adds a specified number of months to a date value.</p>',
                    formElements: [
                        {
                            "name": "cc_addmonth_drpColumn",
                            "id": "cc_addmonth_drpColumn",
                            "caption": "Column",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Column",
                            "class": "columnbox"
                        },
                        {
                            "name": "cc_addmonth_txtMonth",
                            "id": "cc_addmonth_txtMonth",
                            "caption": "Months",
                            "type": "text"
                        }
                    ],
                    formula: "ADD_MONTH(cc_addmonth_drpColumn, cc_addmonth_txtMonth)"
                },
                {
                    funcName: 'ADD_QUARTER',
                    helptext: '<h4>ADD_QUARTER, ADD_QUARTER( date, quartersToAdd )</h4><p>Adds a specified number of quarters to a date value.</p>',
                    formElements: [
                        {
                            "name": "cc_addquarter_drpColumn",
                            "id": "cc_addquarter_drpColumn",
                            "caption": "Column",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Column",
                            "class": "columnbox"
                        },
                        {
                            "name": "cc_addquarter_txtQuarter",
                            "id": "cc_addquarter_txtQuarter",
                            "caption": "Quarters",
                            "type": "text"
                        }
                    ],
                    formula: "ADD_QUARTER(cc_addquarter_drpColumn, cc_addquarter_txtQuarter)"
                },
                {
                    funcName: 'ADD_WEEK',
                    helptext: '<h4>ADD_WEEK, ADD_WEEK( date, weeksToAdd )</h4><p>Adds a specified number of weeks to a date value.</p>',
                    formElements: [
                        {
                            "name": "cc_addweek_drpColumn",
                            "id": "cc_addweek_drpColumn",
                            "caption": "Column",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Column",
                            "class": "columnbox"
                        },
                        {
                            "name": "cc_addweek_txtweek",
                            "id": "cc_addweek_txtweek",
                            "caption": "Weeks",
                            "type": "text"
                        }
                    ],
                    formula: "ADD_WEEK (cc_addweek_drpColumn, cc_addweek_txtweek)"
                },
                {
                    funcName: 'ADD_YEAR',
                    helptext: '<h4>ADD_YEAR, ADD_YEAR( date, yearsToAdd )</h4><p>Adds a specified number of years to a date value.</p>',
                    formElements: [
                        {
                            "name": "cc_addyear_drpColumn",
                            "id": "cc_addyear_drpColumn",
                            "caption": "Column",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Column",
                            "class": "columnbox"
                        },
                        {
                            "name": "cc_addyear_txtyear",
                            "id": "cc_addyear_txtyear",
                            "caption": "Years",
                            "type": "text"
                        }
                    ],
                    formula: "ADD_YEAR(cc_addyear_drpColumn, cc_addyear_txtyear)"
                },
                {
                    funcName: 'DAY',
                    helptext: '<h4>DAY, DAY( date )</h4><p>Returns a number from 1 to 31 representing the day of the month.</p>',
                    formElements: [
                        {
                            "name": "cc_day_drpColumn",
                            "id": "cc_day_drpColumn",
                            "caption": "Column",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Column",
                            "class": "columnbox"
                        }
                    ],
                    formula: "DAY(cc_day_drpColumn)"
                },
                {
                    funcName: 'DIFF_DAY',
                    helptext: '<h4>DIFF_DAY, DIFF_DAY( date1, date2 )</h4><p>Calculates the number of days between two date values.</p>',
                    formElements: [
                        {
                            "name": "cc_diffday_drpColumn1",
                            "id": "cc_diffday_drpColumn1",
                            "caption": "Column 1",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Column",
                            "class": "columnbox"
                        },
                        {
                            "name": "cc_diffday_drpColumn2",
                            "id": "cc_diffday_drpColumn2",
                            "caption": "Column 2",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Column",
                            "class": "columnbox"
                        }
                    ],
                    formula: "DIFF_DAY(cc_diffday_drpColumn1, cc_diffday_drpColumn2)"
                },
                {
                    funcName: 'DIFF_MONTH',
                    helptext: '<h4>DIFF_MONTH, DIFF_MONTH( date1, date2 )</h4><p>Calculates the number of months between two date values.</p>',
                    formElements: [
                        {
                            "name": "cc_diffmonth_drpColumn1",
                            "id": "cc_diffmonth_drpColumn1",
                            "caption": "Column 1",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Column",
                            "class": "columnbox"
                        },
                        {
                            "name": "cc_diffmonth_drpColumn2",
                            "id": "cc_diffmonth_drpColumn2",
                            "caption": "Column 2",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Column",
                            "class": "columnbox"
                        }
                    ],
                    formula: "DIFF_MONTH(cc_diffmonth_drpColumn1, cc_diffmonth_drpColumn2)"
                },
                {
                    funcName: 'DIFF_QUARTER',
                    helptext: '<h4>DIFF_QUARTER, DIFF_QUARTER( date1, date2 )</h4><p>Calculates the number of quarters between two date values.</p>',
                    formElements: [
                        {
                            "name": "cc_diffquarter_drpColumn1",
                            "id": "cc_diffquarter_drpColumn1",
                            "caption": "Column 1",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Column",
                            "class": "columnbox"
                        },
                        {
                            "name": "cc_diffquarter_drpColumn2",
                            "id": "cc_diffquarter_drpColumn2",
                            "caption": "Column 2",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Column",
                            "class": "columnbox"
                        }
                    ],
                    formula: "DIFF_QUARTER(cc_diffquarter_drpColumn1, cc_diffquarter_drpColumn2)"
                },
                {
                    funcName: 'DIFF_WEEK',
                    helptext: '<h4>DIFF_WEEK, DIFF_WEEK( date1, date2 )</h4><p>Calculates the number of weeks between two date values.</p>',
                    formElements: [
                        {
                            "name": "cc_diffweek_drpColumn1",
                            "id": "cc_diffweek_drpColumn1",
                            "caption": "Column 1",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Column",
                            "class": "columnbox"
                        },
                        {
                            "name": "cc_diffweek_drpColumn2",
                            "id": "cc_diffweek_drpColumn2",
                            "caption": "Column 2",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Column",
                            "class": "columnbox"
                        }
                    ],
                    formula: "DIFF_WEEK(cc_diffweek_drpColumn1, cc_diffweek_drpColumn2)"
                },
                {
                    funcName: 'DIFF_YEAR',
                    helptext: '<h4>DIFF_YEAR, DIFF_YEAR( date1, date2 )</h4><p>Calculates the number of years between two date values.</p>',
                    formElements: [
                        {
                            "name": "cc_diffyear_drpColumn1",
                            "id": "cc_diffyear_drpColumn1",
                            "caption": "Column 1",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Column",
                            "class": "columnbox"
                        },
                        {
                            "name": "cc_diffyear_drpColumn2",
                            "id": "cc_diffyear_drpColumn2",
                            "caption": "Column 2",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Column",
                            "class": "columnbox"
                        }
                    ],
                    formula: "DIFF_YEAR(cc_diffyear_drpColumn1, cc_diffyear_drpColumn2)"
                },
                {
                    funcName: 'TODAY',
                    helptext: '<h4>TODAY, TODAY( )</h4><p>Returns the current date.</p>',
                    formElements: [],
                    formula: "TODAY()"
                },
                {
                    funcName: 'WEEK',
                    helptext: '<h4>WEEK, WEEK( date )</h4><p>Returns a number from 1 to 52 representing the week of the year.</p>',
                    formElements: [
                        {
                            "name": "cc_week_drpColumn",
                            "id": "cc_week_drpColumn",
                            "caption": "Column",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Column",
                            "class": "columnbox"
                        }
                    ],
                    formula: "WEEK(cc_week_drpColumn)"
                },
                {
                    funcName: 'WEEKDAY',
                    helptext: '<h4>WEEKDAY, WEEKDAY( date, option )</h4><p>Returns the day of the week for a specified date value.</p>',
                    formElements: [
                        {
                            "name": "cc_weekday_drpColumn",
                            "id": "cc_weekday_drpColumn",
                            "caption": "Column",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Column",
                            "class": "columnbox"
                        },
                        {
                            "name": "cc_weekday_option",
                            "id": "cc_weekday_option",
                            "caption": "Option",
                            "type": "select",
                            "options": {
                                "1": "1 to get the day as a number from 1 (Sunday) to 7 (Saturday).",
                                "2": "2 to get the day as a number from 1 (Monday) to 7 (Sunday).",
                                "3": "3 to get the day as a number from 0 (Monday) to 6 (Sunday).",
                                "4": "4 to get the full weekday name, for example, Wednesday. The result is locale-specific.",
                                "5": "5 to get the abbreviated weekday name, for example, Wed. The result is locale-specific.",
                            },
                            "placeholder": "Select Option",
                            "class": "columnbox_2"
                        }
                    ],
                    formula: "WEEKDAY(cc_weekday_drpColumn, cc_weekday_option)"
                },
                {
                    funcName: 'YEAR',
                    helptext: '<h4>YEAR, YEAR( date )</h4><p>Returns the four-digit year value for a specified date value</p>',
                    formElements: [
                        {
                            "name": "cc_year_drpColumn",
                            "id": "cc_year_drpColumn",
                            "caption": "Column",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Column",
                            "class": "columnbox"
                        }
                    ],
                    formula: "YEAR(cc_year_drpColumn)"
                },
                {
                    funcName: 'MONTH',
                    helptext: '<h4>MONTH, MONTH( date, option )</h4><p>Returns the month for a specified date value.</p>',
                    formElements: [
                        {
                            "name": "cc_month_drpColumn",
                            "id": "cc_month_drpColumn",
                            "caption": "Column",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Column",
                            "class": "columnbox"
                        },
                        {
                            "name": "cc_month_option",
                            "id": "cc_month_option",
                            "caption": "Option",
                            "type": "select",
                            "options": {
                                "1": "To get the month as a number from 1 to 12.",
                                "2": "To get the full month name, for example, January. The result is locale-specific.",
                                "3": "To get the abbreviated month name, for example, Jan. The result is locale-specific."
                            },
                            "placeholder": "Select Option",
                            "class": "columnbox_2"
                        }
                    ],
                    formula: "MONTH(cc_month_drpColumn, cc_month_option)"
                },
                {
                    funcName: 'NOW',
                    helptext: '<h4>NOW, NOW( )</h4><p>Returns the current date and time.</p>',
                    formElements: [],
                    formula: "NOW()"
                },
                {
                    funcName: 'QUARTER',
                    helptext: '<h4>QUARTER, QUARTER( date )</h4><p>Returns the quarter number for a specified date value.</p>',
                    formElements: [
                        {
                            "name": "cc_year_drpColumn",
                            "id": "cc_year_drpColumn",
                            "caption": "Column",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Column",
                            "class": "columnbox"
                        }
                    ],
                    formula: "QUARTER(cc_year_drpColumn)"
                }
            ]
        },
        {
            category: 'Math',
            datatype: 'number',
            subFunc: [
                {
                    funcName: 'Advanced',
                    helptext: '<h4>This option enables you to customize a function expression.</h4><p>Examples:</p><p>[LastName]&","&[FirstName]<br>[price]*0.10</p><h4>NOTE: Do not start your expression with "=" in an advanced formula</h4>',
                    formElements: [
                        {
                            "name": "cc_txtadvanced",
                            "id": "cc_txtadvanced",
                            "caption": "Enter expression",
                            "type": "textarea"
                        },
                        {
                            "name": "cc_lnkValidate",
                            "id": "cc_lnkValidate",
                            "type": "a",
                            "href": "#",
                            "html": "Validate",
                            "class": 'cc_lnkValidate'
                        }
                    ],
                    formula: "Advanced"
                },
                {
                    funcName: 'ADD',
                    helptext: '<h4>ADD, Column1 + Column2</h4><p>Calculates the sum, number 1 + number 2.</p>',
                    formElements: [
                        {
                            "name": "cc_m_add_drpColumn1",
                            "id": "cc_m_add_drpColumn1",
                            "caption": "Column",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Column 1",
                            "class": "columnbox"
                        },
                        {
                            "name": "cc_m_add_drpColumn2",
                            "id": "cc_m_add_drpColumn2",
                            "caption": "Column",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Column 1",
                            "class": "columnbox"
                        }
                    ],
                    formula: "[cc_m_add_drpColumn1] + [cc_m_add_drpColumn2]"
                },
                {
                    funcName: 'ABS',
                    helptext: '<h4>Absolute value, ABS( number )</h4><p>Returns the absolute value of a number without regard to its sign. For example, 6 is the absolute value of 6 and -6.</p>',
                    formElements: [
                        {
                            "name": "cc_m_abs_drpColumn",
                            "id": "cc_m_abs_drpColumn",
                            "caption": "Column",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Column",
                            "class": "columnbox"
                        }
                    ],
                    formula: "ABS(cc_m_abs_drpColumn)"
                },
                {
                    funcName: 'CEILING',
                    helptext: '<h4>CEILING, CEILING( number, significance )</h4><p>Rounds a number to the nearest specified multiple of significance, away from zero.</p>',
                    formElements: [
                        {
                            "name": "cc_m_ceiling_drpColumn",
                            "id": "cc_m_ceiling_drpColumn",
                            "caption": "Column",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Column",
                            "class": "columnbox"
                        },
                        {
                            "name": "cc_m_ceiling_txtsignificance",
                            "id": "cc_m_ceiling_txtsignificance",
                            "caption": "Significance",
                            "type": "text"
                        }
                    ],
                    formula: "CEILING(cc_m_ceiling_drpColumn, cc_m_ceiling_txtsignificance)"
                },
                {
                    funcName: 'DIFFERENCE',
                    helptext: '<h4>DIFFERENCE, Column1 - Column2</h4><p>Calculates the difference, number1 - number2.</p>',
                    formElements: [
                        {
                            "name": "cc_m_diff_drpColumn1",
                            "id": "cc_m_diff_drpColumn1",
                            "caption": "Column 1",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Column 1",
                            "class": "columnbox"
                        },
                        {
                            "name": "cc_m_diff_drpColumn2",
                            "id": "cc_m_diff_drpColumn2",
                            "caption": "Column 2",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Column 2",
                            "class": "columnbox"
                        }
                    ],
                    formula: "[cc_m_diff_drpColumn1] - [cc_m_diff_drpColumn2]"
                },
                {
                    funcName: 'MOD',
                    helptext: '<h4>MOD, MOD( number, divisor )</h4><p>Calculates the remainder value of number divided by divisor. The remainder displays the same sign as the divisor.</p>',
                    formElements: [
                        {
                            "name": "cc_m_mod_drpColumn",
                            "id": "cc_m_mod_drpColumn",
                            "caption": "Column",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Column",
                            "class": "columnbox"
                        },
                        {
                            "name": "cc_m_mod_txtdivisor",
                            "id": "cc_m_mod_txtdivisor",
                            "caption": "Divisor",
                            "type": "text"
                        }
                    ],
                    formula: "MOD(cc_m_mod_drpColumn, cc_m_mod_txtdivisor)"
                },
                {
                    funcName: 'PRODUCT',
                    helptext: '<h4>PRODUCT, Column1 * Column2</h4><p>Calculates the product, number 1 * number 2.</p>',
                    formElements: [
                        {
                            "name": "cc_m_product_drpColumn1",
                            "id": "cc_m_product_drpColumn1",
                            "caption": "Column 1",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Column 1",
                            "class": "columnbox"
                        },
                        {
                            "name": "cc_m_product_drpColumn2",
                            "id": "cc_m_product_drpColumn2",
                            "caption": "Column 2",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Column 2",
                            "class": "columnbox"
                        }
                    ],
                    formula: "cc_m_product_drpColumn1 * cc_m_product_drpColumn2"
                },
                {
                    funcName: 'RATIO',
                    helptext: '<h4>RATIO, Column1 / Column2</h4><p>Calculates the ratio, number 1 / number 2.</p>',
                    formElements: [
                        {
                            "name": "cc_m_ratio_drpColumn1",
                            "id": "cc_m_ratio_drpColumn1",
                            "caption": "Column 1",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Column 1",
                            "class": "columnbox"
                        },
                        {
                            "name": "cc_m_ratio_drpColumn2",
                            "id": "cc_m_ratio_drpColumn2",
                            "caption": "Column 2",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Column 2",
                            "class": "columnbox"
                        }
                    ],
                    formula: "cc_m_ratio_drpColumn1 / cc_m_ratio_drpColumn2"
                },
                {
                    funcName: 'ROUND',
                    helptext: '<h4>ROUND, ROUND( number, decimal )</h4><p>Rounds the number to the specified number of decimal digits. Decimal is an integer and can be negative. The default value for decimal is 0</p>',
                    formElements: [
                        {
                            "name": "cc_m_round_drpColumn",
                            "id": "cc_m_round_drpColumn",
                            "caption": "Column",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Column",
                            "class": "columnbox"
                        },
                        {
                            "name": "cc_m_round_txtdecimal",
                            "id": "cc_m_round_txtdecimal",
                            "caption": "Decimal",
                            "type": "text"
                        }
                    ],
                    formula: "ROUND(cc_m_round_drpColumn, cc_m_round_txtdecimal)"
                },
                {
                    funcName: 'ROUNDDOWN',
                    helptext: '<h4>ROUNDDOWN, ROUNDDOWN( number, decimal )</h4><p>A number rounded down to a specified number of digits.</p>',
                    formElements: [
                        {
                            "name": "cc_m_rounddwn_drpColumn",
                            "id": "cc_m_rounddwn_drpColumn",
                            "caption": "Column",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Column",
                            "class": "columnbox"
                        },
                        {
                            "name": "cc_m_rounddwn_txtdecimal",
                            "id": "cc_m_rounddwn_txtdecimal",
                            "caption": "Decimal",
                            "type": "text"
                        }
                    ],
                    formula: "ROUNDDOWN(cc_m_rounddwn_drpColumn, cc_m_rounddwn_txtdecimal)"
                },
                {
                    funcName: 'ROUNDUP',
                    helptext: '<h4>ROUNDUP, ROUNDUP( number, decimal )</h4><p>A number rounded up to a specified number of digits.</p>',
                    formElements: [
                        {
                            "name": "cc_m_roundup_drpColumn",
                            "id": "cc_m_roundup_drpColumn",
                            "caption": "Column",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Column",
                            "class": "columnbox"
                        },
                        {
                            "name": "cc_m_roundup_txtdecimal",
                            "id": "cc_m_roundup_txtdecimal",
                            "caption": "Decimal",
                            "type": "text"
                        }
                    ],
                    formula: "ROUNDUP(cc_m_roundup_drpColumn, cc_m_roundup_txtdecimal)"
                },
                {
                    funcName: 'SQRT',
                    helptext: '<h4>SQRT, SQRT( number )</h4><p>Calculates the square root of a number.</p>',
                    formElements: [
                        {
                            "name": "cc_m_sqrt_drpColumn",
                            "id": "cc_m_sqrt_drpColumn",
                            "caption": "Column",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Column",
                            "class": "columnbox"
                        }
                    ],
                    formula: "SQRT(cc_m_sqrt_drpColumn)"
                }
            ]
        },
        {
            category: 'Comparison',
            datatype: 'all',
            subFunc: [
                {
                    funcName: 'Advanced',
                    helptext: '<h4>This option enables you to customize a function expression.</h4><p>Examples:</p><p>[LastName]&","&[FirstName]<br>[price]*0.10</p><h4>NOTE: Do not start your expression with "=" in an advanced formula</h4>',
                    formElements: [
                        {
                            "name": "cc_txtadvanced",
                            "id": "cc_txtadvanced",
                            "caption": "Enter expression",
                            "type": "textarea"
                        },
                        {
                            "name": "cc_lnkValidate",
                            "id": "cc_lnkValidate",
                            "type": "a",
                            "href": "#",
                            "html": "Validate",
                            "class": 'cc_lnkValidate'
                        }
                    ],
                    formula: "Advanced"
                },
                {
                    funcName: 'BETWEEN',
                    helptext: '<h4>BETWEEN, BETWEEN( value, lowerBound, upperBound )</h4><p>Tests if a value is between two specified values (Including lower bound & upper bound).</p>',
                    formElements: [
                        {
                            "name": "cc_com_between_drpColumn",
                            "id": "cc_com_between_drpColumn",
                            "caption": "Column",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Column",
                            "class": "columnbox"
                        },
                        {
                            "name": "cc_com_between_txtlower",
                            "id": "cc_com_between_txtlower",
                            "caption": "Lower Bound",
                            "type": "text"
                        },
                        {
                            "name": "cc_com_between_txtupper",
                            "id": "cc_com_between_txtupper",
                            "caption": "Upper Bound",
                            "type": "text"
                        }
                    ],
                    formula: "BETWEEN(cc_com_between_drpColumn, cc_com_between_txtupper, cc_com_between_txtlower)"
                },
                {
                    funcName: 'IN',
                    helptext: '<h4>IN, IN( value, check )</h4><p>Tests if a value is equal to a value in a list.</p>',
                    formElements: [
                        {
                            "name": "cc_com_in_drpColumn",
                            "id": "cc_com_in_drpColumn",
                            "caption": "Column",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Column",
                            "class": "columnbox"
                        },
                        {
                            "name": "cc_com_in_txtcheck",
                            "id": "cc_com_in_txtcheck",
                            "caption": "Check",
                            "type": "text"
                        }
                    ],
                    formula: "IN(cc_com_in_drpColumn, cc_com_in_txtcheck)"
                },
                {
                    funcName: 'ISNULL',
                    helptext: '<h4>ISNULL, ISNULL( value )</h4><p>Tests if a value in a specified data field is a null value. A null value means no value exists.</p>',
                    formElements: [
                        {
                            "name": "cc_com_isnull_drpColumn",
                            "id": "cc_com_isnull_drpColumn",
                            "caption": "Column",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Column",
                            "class": "columnbox"
                        }
                    ],
                    formula: "ISNULL(cc_com_isnull_drpColumn)"
                },
                {
                    funcName: 'LIKE',
                    helptext: '<h4>LIKE, LIKE( string, pattern )</h4><p>Tests if a string matches a pattern.</p>',
                    formElements: [
                        {
                            "name": "cc_com_like_drpColumn",
                            "id": "cc_com_like_drpColumn",
                            "caption": "Column",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Column",
                            "class": "columnbox"
                        },
                        {
                            "name": "cc_com_like_txtpattern",
                            "id": "cc_com_like_txtpattern",
                            "caption": "Pattern",
                            "type": "text"
                        }
                    ],
                    formula: "LIKE(cc_com_like_drpColumn, cc_com_like_txtpattern)"
                },
                {
                    funcName: 'NOTNULL',
                    helptext: '<h4>NOTNULL, NOTNULL( value )</h4><p>Tests if a value in a specified data field is a non-null value</p>',
                    formElements: [
                        {
                            "name": "cc_com_notnull_drpColumn",
                            "id": "cc_com_notnull_drpColumn",
                            "caption": "Column",
                            "type": "select",
                            "options": {},
                            "placeholder": "Select Column",
                            "class": "columnbox"
                        }
                    ],
                    formula: "NOTNULL(cc_com_notnull_drpColumn)"
                }
            ]
        }
    ];

    var customComputedFunctions = [
        { name: 'ABS(num)', value: 'ABS(num)' },
        { name: 'ADD_DAY(date, days_To_Add)', value: 'ADD_DAY(date, days_To_Add)' },
        // { name: 'ADD_HOUR(date, hours_To_Add)', value: 'ADD_HOUR(date, hours_To_Add)' },
        // { name: 'ADD_MINUTE(date, minutes_To_Add)', value: 'ADD_MINUTE(date, minutes_To_Add)' },
        { name: 'ADD_MONTH(date, months_To_Add)', value: 'ADD_MONTH(date, months_To_Add)' },
        { name: 'ADD_QUARTER(date, quarters_To_Add)', value: 'ADD_QUARTER(date, quarters_To_Add)' },
        // { name: 'ADD_SECOND(date, seconds_To_Add)', value: 'ADD_SECOND(date, seconds_To_Add)' },
        { name: 'ADD_WEEK(date, weeks_To_Add)', value: 'ADD_WEEK(date, weeks_To_Add)' },
        { name: 'ADD_YEAR(date, years_To_Add)', value: 'ADD_YEAR(date, years_To_Add)' },
        { name: 'BETWEEN(value, upper_Bound, lower_Bound)', value: 'BETWEEN(value, upper_Bound, lower_Bound)' },
        { name: 'CEILING(num, significance)', value: 'CEILING(num, significance)' },
        { name: 'DAY(date)', value: 'DAY(date)' },
        { name: 'DIFF_DAY(date1, date2)', value: 'DIFF_DAY(date1, date2)' },
        //{ name: 'DIFF_HOUR(date1, date2)', value: 'DIFF_HOUR(date1, date2)' },
        //{ name: 'DIFF_MINUTE(date1, date2)', value: 'DIFF_MINUTE(date1, date2)' },
        { name: 'DIFF_MONTH(date1, date2)', value: 'DIFF_MONTH(date1, date2)' },
        { name: 'DIFF_QUARTER(date1, date2)', value: 'DIFF_QUARTER(date1, date2)' },
        //{ name: 'DIFF_SECOND(date1, date2)', value: 'DIFF_SECOND(date1, date2)' },
        { name: 'DIFF_WEEK(date1, date2)', value: 'DIFF_WEEK(date1, date2)' },
        { name: 'DIFF_YEAR(date1, date2)', value: 'DIFF_YEAR(date1, date2)' },
        { name: 'FIND((string_to_find, string, start_Position)', value: 'FIND(string_to_find, string, start_Position)' },
        { name: 'IF(condition, do_If_True, do_If_False)', value: 'IF(condition, do_If_True, do_If_False)' },
        { name: 'IN(value, checkN)', value: 'IN(value, checkN)' },
        { name: 'ISNULL(value)', value: 'ISNULL(value)' },
        { name: 'LEFT(string, n)', value: 'LEFT(string, n)' },
        { name: 'LEN(string)', value: 'LEN(string)' },
        { name: 'LIKE(string, pattern)', value: 'LIKE(string, pattern)' },
        { name: 'LOWER(string)', value: 'LOWER(string)' },
        { name: 'MOD(number, divisor)', value: 'MOD(number, divisor)' },
        { name: 'MONTH(date, option)', value: 'MONTH(date, option)' },
        { name: 'NOTNULL(value)', value: 'NOTNULL(value)' },
        { name: 'NOW()', value: 'NOW( )' },
        { name: 'QUARTER(date)', value: 'QUARTER(date)' },
        { name: 'RIGHT(string,n)', value: 'RIGHT(string,n)' },
        { name: 'ROUND(num, decimal)', value: 'ROUND(num, decimal)' },
        { name: 'ROUNDDOWN(num, decimal)', value: 'ROUNDDOWN(num, decimal)' },
        { name: 'ROUNDUP(num, decimal)', value: 'ROUNDUP(num, decimal)' },
        { name: 'SEARCH(pattern, string, start_Position)', value: 'SEARCH(pattern, string, start_Position)' },
        { name: 'SQRT(num)', value: 'SQRT(num)' },
        { name: 'TODAY()', value: 'TODAY( )' },
        { name: 'TRIM(string)', value: 'TRIM(string)' },
        { name: 'UPPER(string)', value: 'UPPER(string)' },
        { name: 'WEEK(date)', value: 'WEEK(date)' },
        { name: 'WEEKDAY(date, option)', value: 'WEEKDAY(date, option)' },
        { name: 'YEAR(date)', value: 'YEAR(date)' },
        // { name: 'Mode', value: 'Mode' },
        { name: '/', value: '/' },
        { name: '^', value: '^' },
        { name: '%', value: '%' },
        { name: '=', value: '=' },
        { name: '> ', value: '> ' },
        { name: '< ', value: '< ' },
        { name: '>=', value: '>=' },
        { name: '<=', value: '<=' },
        { name: '<> ', value: '<> ' },
        { name: 'AND', value: 'AND' },
        { name: 'OR', value: 'OR' },
        { name: '&', value: '&' }
    ];
    var _defaultFontSetting = {
        "fontfamily": "Calibri",
        "fontsize": '12',
        "color": '#000000',
        "backgroundcolor": 'White/Gray',
        "fontweight": 'normal',
        "fontstyle": 'normal',
        "textdecorationline": '',
        "applyToSrc": ''
    };
    var _defaultHeaderFontSetting = {
        "fontfamily": "Calibri",
        "fontsize": '12',
        "color": '#000000',
        "backgroundcolor": '#edeef3',
        "fontweight": 'bold',
        "fontstyle": 'normal',
        "textdecorationline": '',
        "applyToSrc": ''
    };
    var _defaultAggFontSetting = {
        "fontfamily": "Calibri",
        "fontsize": '12',
        "color": '#000000',
        "backgroundcolor": '#e8e8e8',
        "fontweight": 'bold',
        "fontstyle": 'normal',
        "textdecorationline": '',
        "applyToSrc": ''
    };
    var _currentFontSetting = $.extend({}, _defaultFontSetting);
    var _currentAggrFontSetting = $.extend({}, _defaultFontSetting);
    var _currentDefaultFontSetting = $.extend({}, _defaultFontSetting);
    var _currentGrandTotalFontSetting = $.extend({}, _defaultAggFontSetting);
    var _currentGrandTotalText = 'Grand Total';

    var _currentFormatDataSetting = {
        "elName": '',
        "formatType": '',
        "formValues": '',
        "custCode": '',
    };

    var _aggrFunction = {
        string: [
            {
                name: 'First',
                value: 'first',
                expression: 'First(SelectedColumn)'
            },
            {
                name: 'Last',
                value: 'last',
                expression: 'Last(SelectedColumn)'
            },
            {
                name: 'Count',
                value: 'count',
                expression: 'count(SelectedColumn)'
            },
            // {
            //     name: 'Max',
            //     value: 'max',
            //     expression: 'Max(SelectedColumn)'
            // },
            // {
            //     name: 'Min',
            //     value: 'min',
            //     expression: 'Min(SelectedColumn)'
            // },
            {
                name: 'Count Distinct',
                value: 'countdistinct',
                expression: 'Countdistinct(SelectedColumn)'
            }
        ],
        date: [
            {
                name: 'First',
                value: 'first',
                expression: 'First(SelectedColumn)'
            },
            {
                name: 'Last',
                value: 'last',
                expression: 'Last(SelectedColumn)'
            },
            {
                name: 'Count',
                value: 'count',
                expression: 'count(SelectedColumn)'
            },
            {
                name: 'Max',
                value: 'max',
                expression: 'Max(SelectedColumn)'
            },
            {
                name: 'Min',
                value: 'min',
                expression: 'Min(SelectedColumn)'
            },
            {
                name: 'Count Distinct',
                value: 'countdistinct',
                expression: 'Countdistinct(SelectedColumn)'
            }
        ],
        number: [
            {
                name: 'First',
                value: 'first',
                expression: 'First(SelectedColumn)'
            },
            {
                name: 'Last',
                value: 'last',
                expression: 'Last(SelectedColumn)'
            },
            {
                name: 'Count',
                value: 'count',
                expression: 'count(SelectedColumn)'
            },
            {
                name: 'Max',
                value: 'max',
                expression: 'Max(SelectedColumn)'
            },
            {
                name: 'Min',
                value: 'min',
                expression: 'Min(SelectedColumn)'
            },
            {
                name: 'Count Distinct',
                value: 'countdistinct',
                expression: 'Countdistinct(SelectedColumn)'
            },
            {
                name: 'Sum',
                value: 'sum',
                expression: 'Sum(SelectedColumn)'
            },
            {
                name: 'Average',
                value: 'avg',
                expression: 'Ave(SelectedColumn)'
            },
            {
                name: 'Median',
                value: 'median',
                expression: 'Median(SelectedColumn)'
            },
            {
                name: 'Standard Deviation',
                value: 'stdev',
                expression: 'Stddev(SelectedColumn)'
            },
            {
                name: 'Variance',
                value: 'var',
                expression: 'Variance(SelectedColumn)'
            },
            {
                name: 'Mode',
                value: 'mode',
                expression: 'Mode(SelectedColumn)'
            },
            {
                name: 'Weighted Average',
                value: 'weightedavg',
                expression: 'WeightedAvg(SelectedColumn,2)'
            },
            {
                name: 'Quartile',
                value: 'quartile',
                expression: 'Quartile(SelectedColumn)'
            }
        ]
    };

    var _agsortdirection = [
        { "Title": "None", "Id": "none" },
        { "Title": "Ascending", "Id": "asc" },
        { "Title": "Descending", "Id": "desc" }
    ];
    //var _aggrouplevel = [
    //    { "Title": "For Group", "Id": "grp" },
    //    { "Title": "For all Groups", "Id": "allgrp" },
    //];

    var _agQuartile = [
        { "label": "First Quartile", "value": "25" },
        { "label": "Second Quartile", "value": "50" },
        { "label": "Third Quartile", "value": "75" },
        { "label": "Fourth Quartile", "value": "100" }
    ];

    var headFlg = false;
    var inEditComputedMode = false;
    var _categorySet = '';
    var columnVal = [];
    var columnDataType = '';
    var _agcountelements = [];
    var computedDataType = '';
    var popupboldcount, popupItaliccount, popupunderlinecount, gtpopupboldcount, gtpopupItaliccount, gtpopupunderlinecount, _srcId, _aggrStyleIndex, aggrStyle = {}, _agSortFlag = true;

    /***** Font Format Context Menu *****/
    var _formatStyle = function (srcId, ctrls, param1) {

        var targetRow;
        var tCont = "<div style='text-shadow: none; position: relative; padding-bottom: 2px; margin-top: 8px;'>White/Gray</div>";
        var _customState = CustomJQX.getCustomSaveStateObj();
        if (srcId == 'ff_generalRows') {
            targetRow = _headercontrol[0].id;

            var storedArr = _customState.reportHeader[targetRow].style;
            // var h = storedArr.find(function (newobj) { return newobj.targetRow === CustomJQX.columnheadercell; });
            _currentAggrFontSetting = _currentFontSetting = {
                "fontfamily": storedArr['fontfamily'],
                "fontsize": storedArr['fontsize'],
                "color": storedArr['color'],
                "backgroundcolor": storedArr['backgroundcolor'],
                "fontweight": storedArr['fontweight'],
                "fontstyle": storedArr['fontstyle'],
                "textdecorationline": storedArr['textdecorationline']
            };


        }
        else if (srcId == 'ff_gridHeader') {
            var storedArr = _customState.customJqxState.headformat;
            var h;
            if (/*@cc_on!@*/false || !!document.documentMode) {
                h = storedArr.filter(function (newobj) { return newobj.elName === CustomJQX.columnheadercell; })[0];
            } else {
                h = storedArr.find(function (newobj) { return newobj.elName === CustomJQX.columnheadercell; });
            }
            _currentDefaultFontSetting = $.extend({}, _defaultHeaderFontSetting);
            if (h === null || h === undefined) {
                _currentAggrFontSetting = _currentFontSetting = $.extend({}, _defaultHeaderFontSetting);
            }
            else {
                _currentAggrFontSetting = _currentFontSetting = {
                    "fontfamily": h.style['fontfamily'],
                    "fontsize": h.style['fontsize'],
                    "color": h.style['color'],
                    "backgroundcolor": h.style['backgroundcolor'],
                    "fontweight": h.style['fontweight'],
                    "fontstyle": h.style['fontstyle'],
                    "textdecorationline": h.style['textdecorationline'],
                    "applyToSrc": h['applyToSrc']
                };
            }

        }
        else if (srcId == 'ff_gridClumns') {
            var storedArr = _customState.customJqxState.format;
            _currentDefaultFontSetting = $.extend({}, _defaultFontSetting);
            var h;
            if (/*@cc_on!@*/false || !!document.documentMode) {
                h = storedArr.filter(function (newobj) { return newobj.elName === CustomJQX.columnheadercell; })[0];
            } else {
                h = storedArr.find(function (newobj) { return newobj.elName === CustomJQX.columnheadercell; });
            }
            if (h === null || h === undefined) {
                _currentAggrFontSetting = _currentFontSetting = $.extend({}, _defaultFontSetting);
            }
            else {
                _currentAggrFontSetting = _currentFontSetting = {
                    "fontfamily": h.style['fontfamily'],
                    "fontsize": h.style['fontsize'],
                    "color": h.style['color'],
                    "backgroundcolor": h.style['backgroundcolor'],
                    "fontweight": h.style['fontweight'],
                    "fontstyle": h.style['fontstyle'],
                    "textdecorationline": h.style['textdecorationline'],
                    "applyToSrc": h['applyToSrc']
                };
            }
        }
        else if (srcId == 'ff_conditionformatpreview') {
            _srcId = srcId
            if (param1 == '') {
                _currentAggrFontSetting = _currentFontSetting = $.extend({}, _defaultFontSetting);
            }
            else {
                if (param1 !== undefined) {
                    _currentAggrFontSetting = _currentFontSetting = {
                        "fontfamily": param1["fontfamily"],
                        "fontweight": param1["fontweight"],
                        "fontstyle": param1["fontstyle"],
                        "textdecorationline": param1["textdecorationline"],
                        "backgroundcolor": param1["backgroundcolor"],
                        "color": param1["color"],
                        "fontsize": param1["fontsize"],
                        "applyToSrc": '',
                    };
                }
            }
        }
        else if (srcId == 'ff_aggregateformat') {
            _srcId = srcId;
            _currentDefaultFontSetting = $.extend({}, _defaultAggFontSetting);
            if (param1 == '' || param1 == undefined) {
                _currentAggrFontSetting = _currentFontSetting = $.extend({}, _defaultAggFontSetting);
            }
            else {
                var h = param1;
                _currentAggrFontSetting = _currentFontSetting = {
                    "fontfamily": h.style['fontfamily'],
                    "fontweight": h.style['fontweight'],
                    "fontstyle": h.style['fontstyle'],
                    "textdecorationline": h.style['textdecorationline'],
                    "backgroundcolor": h.style['backgroundcolor'],
                    "color": h.style['color'],
                    "fontsize": h.style['fontsize'],
                    "applyToSrc": ''
                };
            }
        }
        ctrls.formatFontPopup.css('display', 'block');
        //Initialize component
        ctrls.ff_btntable.jqxRadioButton({ groupName: 'fontstyle', width: 120, height: 25 });
        ctrls.ff_btncolumn.jqxRadioButton({ groupName: 'fontstyle', width: 120, height: 25 });
        ctrls.ff_btnaggrtotal.jqxRadioButton({ groupName: 'fontstyle', width: 120, height: 25 });
        //   ctrls.ff_drpFont.jqxDropDownList({ source: sourcefontfamily, width: 150, height: 32 });
        //   ctrls.ff_drpsize.jqxDropDownList({ source: sourcefontsize, width: 150, height: 32 });
        if (srcId == 'ff_conditionformatpreview') {
            ctrls.ff_drpFont.jqxDropDownList({ source: sourcefontfamily, width: 150, height: 32, disabled: true });
            ctrls.ff_drpsize.jqxDropDownList({ source: sourcefontsize, width: 150, height: 32, disabled: true });
            $("#btnSetAutoFontName").addClass('disabledcondfont');
            $("#btnSetAutoFontSize").addClass('disabledcondfont');

        } else {
            ctrls.ff_drpFont.jqxDropDownList({ source: sourcefontfamily, width: 150, height: 32, disabled: false });
            ctrls.ff_drpsize.jqxDropDownList({ source: sourcefontsize, width: 150, height: 32, disabled: false });
            $("#btnSetAutoFontName").removeClass('disabledcondfont');
            $("#btnSetAutoFontSize").removeClass('disabledcondfont');
        }
        ctrls.ff_fontColor.jqxColorPicker({ colorMode: colorPickerColorMode, width: 180, height: 200 });
        ctrls.ff_backColor.jqxColorPicker({ colorMode: colorPickerColorMode, width: 180, height: 200 });
        ctrls.ff_drpFontBtn.jqxDropDownButton({ width: 150, height: 32 });
        ctrls.ff_drpFontBtn.jqxDropDownButton('setContent', _getTextElementByColor(_currentFontSetting['color'], 'f', ctrls));
        $('#dropDownButtonPopupfontdropDownButton').css('z-index', 5500);
        ctrls.ff_drpBackBtn.jqxDropDownButton({ width: 150, height: 32 });
        ctrls.ff_drpBackBtn.jqxDropDownButton('setContent', _getTextElementByColor(_currentFontSetting['backgroundcolor'], 'b', ctrls));
        ctrls.ff_backColor.jqxColorPicker({ colorMode: colorPickerColorMode, width: 180, height: 200 });
        $('#dropDownButtonPopupbackcdropDownButton').css('z-index', 5500);
        ctrls.ff_previewbox.css({
            "font-family": _currentFontSetting['fontfamily'],
            "font-size": _currentFontSetting['fontsize'],
            "color": _currentFontSetting['color'],
            "background-color": _currentFontSetting['backgroundcolor'] == "White/Gray" ? "white" : _currentFontSetting['backgroundcolor'],
            "font-weight": _currentFontSetting['fontweight'],
            "font-style": _currentFontSetting['fontstyle'],
            "text-decoration-line": _currentFontSetting['textdecorationline']
        });
        if (_currentFontSetting['fontweight'] != '' && _currentFontSetting['fontweight'] != 'normal') {
            ctrls.ff_bold.css('background-color', '#ff7130');
            ctrls.ff_bold.css('color', '#fff');
            popupboldcount = 1;
        } else {
            ctrls.ff_bold.css('background-color', '#fff');
            ctrls.ff_bold.css('color', '#333');
            popupboldcount = 0;
        }
        if (_currentFontSetting['fontstyle'] != '' && _currentFontSetting['fontstyle'] != 'normal') {
            ctrls.ff_italic.css('background-color', '#ff7130');
            ctrls.ff_italic.css('color', '#fff');
            popupItaliccount = 1;
        } else {
            ctrls.ff_italic.css('background-color', '#fff');
            ctrls.ff_italic.css('color', '#333');
            popupItaliccount = 0;
        }
        if (_currentFontSetting['textdecorationline'] != '' && _currentFontSetting['textdecorationline'] != 'none') {
            ctrls.ff_underline.css('background-color', '#ff7130');
            ctrls.ff_underline.css('color', '#fff');
            popupunderlinecount = 1;
        } else {
            ctrls.ff_underline.css('background-color', '#fff');
            ctrls.ff_underline.css('color', '#333');
            popupunderlinecount = 0;
        }
        ctrls.ff_btncolumn.jqxRadioButton({ checked: true });

        if (srcId == 'ff_gridHeader') {
            if (_currentFontSetting['fontfamily'] !== '') {
                ctrls.ff_drpFont.jqxDropDownList('selectItem', _currentFontSetting['fontfamily']);
            }
            else {
                ctrls.ff_drpFont.jqxDropDownList('selectItem', _defaultHeaderFontSetting['fontfamily']);
            }
            if (_currentFontSetting['fontsize'] !== '' && _currentFontSetting['fontsize'] !== 'inherit') {
                ctrls.ff_drpsize.jqxDropDownList('selectItem', _currentFontSetting['fontsize']);
            }
            else {
                ctrls.ff_drpsize.jqxDropDownList('selectItem', _defaultHeaderFontSetting['fontsize']);
            }
            if (_currentFontSetting['color'] !== '') {
                ctrls.ff_fontColor.jqxColorPicker('setColor', _currentFontSetting['color']);
            } else {
                ctrls.ff_fontColor.jqxColorPicker('setColor', _defaultHeaderFontSetting['color']);
            }
            if (_currentFontSetting['backgroundcolor'] !== '') {
                ctrls.ff_backColor.jqxColorPicker('setColor', _currentFontSetting['backgroundcolor'])
            } else {
                ctrls.ff_backColor.jqxColorPicker('setColor', _defaultHeaderFontSetting['backgroundcolor'])
            }
        }
        else if (srcId == 'ff_gridClumns') {
            if (_currentFontSetting['fontfamily'] !== '') {
                ctrls.ff_drpFont.jqxDropDownList('selectItem', _currentFontSetting['fontfamily']);
            }
            else {
                ctrls.ff_drpFont.jqxDropDownList('selectItem', _defaultFontSetting['fontfamily']);
            }
            if (_currentFontSetting['fontsize'] !== '' && _currentFontSetting['fontsize'] !== 'inherit') {
                ctrls.ff_drpsize.jqxDropDownList('selectItem', _currentFontSetting['fontsize']);
            }
            else {
                ctrls.ff_drpsize.jqxDropDownList('selectItem', _defaultFontSetting['fontsize']);
            }
            if (_currentFontSetting['color'] !== '') {
                ctrls.ff_fontColor.jqxColorPicker('setColor', _currentFontSetting['color']);
            } else {
                ctrls.ff_fontColor.jqxColorPicker('setColor', _defaultFontSetting['color']);
            }
            if (_currentFontSetting['backgroundcolor'] !== "White/Gray") {
                ctrls.ff_backColor.jqxColorPicker('setColor', _currentFontSetting['backgroundcolor']);
            } else {
                ctrls.ff_drpBackBtn.jqxDropDownButton('setContent', tCont);
            }
        }
        else if (srcId == 'ff_aggregateformat') {
            if (_currentFontSetting['fontfamily'] !== '') {
                ctrls.ff_drpFont.jqxDropDownList('selectItem', _currentFontSetting['fontfamily']);
            }
            else {
                ctrls.ff_drpFont.jqxDropDownList('selectItem', _defaultAggFontSetting['fontfamily']);
            }
            if (_currentFontSetting['fontsize'] !== '' && _currentFontSetting['fontsize'] !== 'inherit') {
                ctrls.ff_drpsize.jqxDropDownList('selectItem', _currentFontSetting['fontsize']);
            }
            else {
                ctrls.ff_drpsize.jqxDropDownList('selectItem', _defaultAggFontSetting['fontsize']);
            }
            if (_currentFontSetting['color'] !== '') {
                ctrls.ff_fontColor.jqxColorPicker('setColor', _currentFontSetting['color']);
            } else {
                ctrls.ff_fontColor.jqxColorPicker('setColor', _defaultAggFontSetting['color']);
            }
            if (_currentFontSetting['backgroundcolor'] !== '') {
                ctrls.ff_backColor.jqxColorPicker('setColor', _currentFontSetting['backgroundcolor'])
            } else {
                ctrls.ff_backColor.jqxColorPicker('setColor', _defaultAggFontSetting['backgroundcolor'])
            }
        }
        else {
            if (_currentFontSetting['fontfamily'] !== '') {
                ctrls.ff_drpFont.jqxDropDownList('selectItem', _currentFontSetting['fontfamily']);
            }
            else {
                ctrls.ff_drpFont.jqxDropDownList('selectItem', _defaultFontSetting['fontfamily']);
            }
            if (_currentFontSetting['fontsize'] !== '' && _currentFontSetting['fontsize'] !== 'inherit') {
                ctrls.ff_drpsize.jqxDropDownList('selectItem', _currentFontSetting['fontsize']);
            }
            else {
                ctrls.ff_drpsize.jqxDropDownList('selectItem', _defaultFontSetting['fontsize']);
            }
            if (_currentFontSetting['color'] !== '') {
                ctrls.ff_fontColor.jqxColorPicker('setColor', _currentFontSetting['color']);
            } else {
                ctrls.ff_fontColor.jqxColorPicker('setColor', _defaultFontSetting['color']);
            }
            if (_currentFontSetting['backgroundcolor'] !== '') {
                ctrls.ff_backColor.jqxColorPicker('setColor', _currentFontSetting['backgroundcolor'])
            } else {
                ctrls.ff_backColor.jqxColorPicker('setColor', _defaultFontSetting['backgroundcolor'])
            }
        }

        ctrls.applyToBox.css('display', 'block');

        if (srcId == 'ff_generalRows') {
            ctrls.applyToBox.css('display', 'none');
        }
        if (srcId == 'ff_conditionformatpreview') {
            ctrls.applyToBox.css('display', 'none');
        }
        if (srcId == 'ff_aggregateformat') {
            ctrls.applyToBox.css('display', 'none');
        }

        ctrls.ff_innerPopup.jqxWindow('open');
        //_createElementStyle(srcId, ctrls);        
    }

    var callFontStyleBox = function (ctrls) {
        _createElementStyle(ctrls);
        _addEventListenerStyle(ctrls);
    }

    var _createElementStyle = function (ctrls) {
        var jqxWidget = ctrls.formatFontPopup;

        var offset = jqxWidget.offset();
        ctrls.ff_innerPopup.jqxWindow({
            maxHeight: 400, maxWidth: 500, minHeight: 30, minWidth: 350, height: 390, width: 500,
            resizable: false, isModal: true, autoOpen: false, modalOpacity: 0.2,
            okButton: ctrls.ff_btnok, cancelButton: ctrls.ff_btncancel,
            initContent: function () {
                ctrls.ff_btnok.jqxButton({ width: '65px' });
                ctrls.ff_btncancel.jqxButton({ width: '65px' });
                ctrls.ff_bold.jqxButton({});
                ctrls.ff_italic.jqxButton({});
                ctrls.ff_underline.jqxButton({});
                ctrls.ff_btnok.focus();
            }
        });
    }

    var _addEventListenerStyle = function (ctrls) {
        //Closed event
        ctrls.ff_innerPopup.on('close', function (event) {

            setTimeout(function () {
                _displayEventStyle(event, ctrls);
            }, 20);

        });
        //Open event
        ctrls.ff_innerPopup.on('open', function (event) {
            //  _displayEventStyle(event);
        });
    }

    var _displayEventStyle = function (event, ctrls) {
        if (event.type === 'close') {
            if ($("#fontdropDownButton").jqxDropDownButton('isOpened') == true) {
                $("#fontdropDownButton").jqxDropDownButton('close');
            }
            if ($("#backcdropDownButton").jqxDropDownButton('isOpened') == true) {
                $("#backcdropDownButton").jqxDropDownButton('close');
            }
            if (event.args !== undefined) {
                if (event.args.dialogResult.OK) {

                    if (_srcId == "ff_generalRows") {

                        _applyReportHeaderTextChange();

                    } else if (_srcId == "ff_gridHeader") {

                        _applyToTableHeader();

                    } else if (_srcId == "ff_gridClumns") {

                        _applyToTableColumns(ctrls);
                        // subModuleG._applyconditionformat(ctrls, true); // commented on 17/04/2014 as it is duplicate
                    }
                    if (_srcId == "ff_conditionformatpreview") {
                        subModuleG.setconditionalformatsettings(_applyConditionalformatting());
                    }
                    if (_srcId == "ff_aggregateformat") {
                        _setAggregateStyle(ctrls);
                    }
                    ctrls.grid.jqxGrid('hideloadelement');
                    $('.modalbox').hide();
                } else if (event.args.dialogResult.Cancel) {
                    _headercontrol = "";
                    _currentFontSetting = {
                        "fontfamily": '',
                        "fontsize": '',
                        "color": '',
                        "backgroundcolor": '',
                        "fontweight": '',
                        "fontstyle": '',
                        "textdecorationline": '',
                        "applyToSrc": ''
                    }
                }

            }


        }
    }

    var _displayEventStyleGt = function (event, ctrls) {

        if (event.type === 'close') {
            if ($("#gt_fontdropDownButton").jqxDropDownButton('isOpened')) {
                $("#gt_fontdropDownButton").jqxDropDownButton('close');
            }
            if ($("#gt_backcdropDownButton").jqxDropDownButton('isOpened')) {
                $("#gt_backcdropDownButton").jqxDropDownButton('close');
            }
            if (event.args !== undefined) {
                if (event.args.dialogResult.OK) {

                    _applyToGrandTotalLabel();

                    ctrls.grid.jqxGrid('hideloadelement');
                    $('.modalbox').hide();
                } else if (event.args.dialogResult.Cancel) {
                    _currentGrandTotalFontSetting = {
                        "fontfamily": '',
                        "fontsize": '',
                        "color": '',
                        "backgroundcolor": '',
                        "fontweight": '',
                        "fontstyle": '',
                        "textdecorationline": '',
                        "applyToSrc": ''
                    }
                }

            }


        }
    }

    var _setCurrentGrandTotalConfig = function () {
        var _customState = CustomJQX.getCustomSaveStateObj();
        if (_customState.customJqxState.grandTotal) {
            _currentGrandTotalFontSetting = _customState.customJqxState.grandTotal.fontStyle;
            _currentGrandTotalText = _customState.customJqxState.grandTotal.text;
        }
    }

    var _applyToGrandTotalLabel = function (skipInitState) {
        var _customState = CustomJQX.getCustomSaveStateObj();
        if (!_customState.customJqxState.grandTotal && !skipInitState) {
            _customState.customJqxState.grandTotal = {};
        }
        var grandTotalConfig = _customState.customJqxState.grandTotal || {};
        grandTotalConfig.text = _currentGrandTotalText;
        grandTotalConfig.fontStyle = _currentGrandTotalFontSetting;

        var statusRowRef = $('#grid');
        if (!statusRowRef.length) {
            console.log('_applyToGrandTotalLabel: no target elemen found')
        }
        var styleRef = $('#grandtotalstyle');
        styleRef.remove();
        var s = grandTotalConfig.fontStyle;
        var styleHtml = [
            '<style id="grandtotalstyle">#statusrowgrid:before{',
            'font-family: ' + s.fontfamily + ';',
            'font-weight: ' + s.fontweight + ';',
            'font-style: ' + s.fontstyle + ';',
            'text-decoration-line: ' + s.textdecorationline + ';',
            'background-color: #' + s.backgroundcolor + ';',
            'color: #' + s.color + ';',
            'font-size: ' + s.fontsize + 'px;',
            'content: "' + grandTotalConfig.text + '"',
            '}</style>'
        ].join('');
        statusRowRef.append(styleHtml)
    }
    /* Set Style Bold Toggle Event */
    var _setBold = function (target, ctrls) {
        if (popupboldcount == "" || popupboldcount == undefined) {
            popupboldcount = 1;
            _currentFontSetting['fontweight'] = "bold";
            ctrls.ff_previewbox.css("font-weight", "bold");
            $(target).css('background-color', '#ff7130');
            $(target).css('color', '#fff');

        }
        else {
            popupboldcount = "";
            _currentFontSetting['fontweight'] = "normal";
            ctrls.ff_previewbox.css("font-weight", "normal");
            $(target).css('background-color', '#fff');
            $(target).css('color', '#333');
        }
    }
    var _setBoldGt = function (target, ctrls) {
        if (gtpopupboldcount == "" || gtpopupboldcount == undefined) {
            gtpopupboldcount = 1;
            _currentGrandTotalFontSetting['fontweight'] = "bold";
            ctrls.gt_previewbox.css("font-weight", "bold");
            $(target).css('background-color', '#ff7130');
            $(target).css('color', '#fff');

        }
        else {
            gtpopupboldcount = "";
            _currentGrandTotalFontSetting['fontweight'] = "normal";
            ctrls.gt_previewbox.css("font-weight", "normal");
            $(target).css('background-color', '#fff');
            $(target).css('color', '#333');
        }
    }
    /* Set Style Italic Toggle Event */
    var _setItalic = function (target, ctrls) {
        if (popupItaliccount == "" || popupItaliccount == undefined) {
            popupItaliccount = 1;
            _currentFontSetting['fontstyle'] = "italic";
            ctrls.ff_previewbox.css("font-style", "italic");
            $(target).css('background-color', '#ff7130');
            $(target).css('color', '#fff');
        }
        else {
            popupItaliccount = "";
            _currentFontSetting['fontstyle'] = "normal";
            ctrls.ff_previewbox.css("font-style", "normal");
            $(target).css('background-color', '#fff');
            $(target).css('color', '#333');
        }
    }
    var _setItalicGt = function (target, ctrls) {
        if (gtpopupItaliccount == "" || gtpopupItaliccount == undefined) {
            gtpopupItaliccount = 1;
            _currentGrandTotalFontSetting['fontstyle'] = "italic";
            ctrls.gt_previewbox.css("font-style", "italic");
            $(target).css('background-color', '#ff7130');
            $(target).css('color', '#fff');
        }
        else {
            gtpopupItaliccount = "";
            _currentGrandTotalFontSetting['fontstyle'] = "normal";
            ctrls.gt_previewbox.css("font-style", "normal");
            $(target).css('background-color', '#fff');
            $(target).css('color', '#333');
        }
    }
    /* Set Style Underline Toggle Event */
    var _setUnderline = function (target, ctrls) {
        if (popupunderlinecount == "" || popupunderlinecount == undefined) {
            popupunderlinecount = 1;
            _currentFontSetting['textdecorationline'] = "underline";
            ctrls.ff_previewbox.css("text-decoration-line", "underline");
            $(target).css('background-color', '#ff7130');
            $(target).css('color', '#fff');
        }
        else {
            popupunderlinecount = "";
            _currentFontSetting['textdecorationline'] = "none";
            ctrls.ff_previewbox.css("text-decoration-line", "none");
            $(target).css('background-color', '#fff');
            $(target).css('color', '#333');
        }
    }
    var _setUnderlineGt = function (target, ctrls) {
        if (gtpopupunderlinecount == "" || gtpopupunderlinecount == undefined) {
            gtpopupunderlinecount = 1;
            _currentGrandTotalFontSetting['textdecorationline'] = "underline";
            ctrls.gt_previewbox.css("text-decoration-line", "underline");
            $(target).css('background-color', '#ff7130');
            $(target).css('color', '#fff');
        }
        else {
            gtpopupunderlinecount = "";
            _currentGrandTotalFontSetting['textdecorationline'] = "none";
            ctrls.gt_previewbox.css("text-decoration-line", "none");
            $(target).css('background-color', '#fff');
            $(target).css('color', '#333');
        }
    }
    /* Set font-size and font-name to auto(Default State) */
    var _setToAuto = function (target, ctrls) {
        if (target == 'size') {
            ctrls.ff_drpsize.jqxDropDownList('selectItem', _defaultFontSetting['fontsize']);
            _currentFontSetting['fontsize'] = _defaultFontSetting['fontsize'];
            ctrls.ff_previewbox.css("font-size", _defaultFontSetting['fontsize']);
        } else if (target == 'fontname') {
            ctrls.ff_drpFont.jqxDropDownList('selectItem', _defaultFontSetting['fontfamily']);
            _currentFontSetting['fontfamily'] = _defaultFontSetting['fontfamily'];
            ctrls.ff_previewbox.css("font-family", _defaultFontSetting['fontfamily']);
        }
    }
    var _setToAutoGt = function (target, ctrls) {
        if (target == 'size') {
            ctrls.gt_drpsize.jqxDropDownList('selectItem', _defaultAggFontSetting['fontsize']);
            _currentFontSetting['fontsize'] = _defaultAggFontSetting['fontsize'];
            ctrls.gt_previewbox.css("font-size", _defaultAggFontSetting['fontsize']);

        } else if (target == 'fontname') {
            ctrls.gt_drpFont.jqxDropDownList('selectItem', _defaultAggFontSetting['fontfamily']);
            _currentFontSetting['fontfamily'] = _defaultAggFontSetting['fontfamily'];
            ctrls.gt_previewbox.css("font-family", _defaultAggFontSetting['fontfamily']);
        }
    }
    /* Set font-size and font-name*/
    var _setFontandSize = function (target, ctrls) {
        if (target == 'size') {
            var tempSize = ctrls.ff_drpsize.jqxDropDownList('getSelectedItem').value == 'Auto' ? _defaultFontSetting['size'] : ctrls.ff_drpsize.jqxDropDownList('getSelectedItem').value;
            _currentFontSetting['fontsize'] = tempSize;
            ctrls.ff_previewbox.css("font-size", tempSize + "px");
        } else if (target == 'fontname') {
            var tempFont = ctrls.ff_drpFont.jqxDropDownList('getSelectedItem').value == 'Auto' ? _defaultFontSetting['fontfamily'] : ctrls.ff_drpFont.jqxDropDownList('getSelectedItem').value;
            _currentFontSetting['fontfamily'] = tempFont;
            ctrls.ff_previewbox.css("font-family", tempFont);
        }
    }
    var _setFontandSizeGt = function (target, ctrls) {
        if (target == 'size') {
            var tempSize = ctrls.gt_drpsize.jqxDropDownList('getSelectedItem').value == 'Auto'
                ? _defaultAggFontSetting['size']
                : ctrls.gt_drpsize.jqxDropDownList('getSelectedItem').value;

            _currentGrandTotalFontSetting['fontsize'] = tempSize;
            ctrls.gt_previewbox.css("font-size", tempSize + "px");
        } else if (target == 'fontname') {
            var tempFont = ctrls.gt_drpFont.jqxDropDownList('getSelectedItem').value == 'Auto'
                ? _defaultAggFontSetting['fontfamily']
                : ctrls.gt_drpFont.jqxDropDownList('getSelectedItem').value;

            _currentGrandTotalFontSetting['fontfamily'] = tempFont;
            ctrls.gt_previewbox.css("font-family", tempFont);
        }
    }
    /* Set preview text content */
    var _setPreviewTextcontentGt = function (value, ctrls) {
        var grandTotalText = value.replace(/(<([^>]+)>)/ig, '');
        ctrls.gt_previewbox[0].textContent = grandTotalText;
        _currentGrandTotalText = grandTotalText;
    }
    /***** Copy Style Context Menu *****/
    var _copyStyle = function (ctrls) {
        var previousstyle = '';
        var _customState = CustomJQX.getCustomSaveStateObj();
        if (ctrls.copyStyle.html() == "Copy Font and Fill") {
            ctrls.copyStyle.html("Apply Font and Fill");
            _copiedFormat = {};
            var savedStyle = [];
            previousstyle = ctrls.grid.jqxGrid('getcolumnproperty', CustomJQX.columnheadercell, 'cellclassname');
            if (typeof previousstyle == "string") {
                previousstyle = previousstyle;
            }
            else {
                var customclassname = previousstyle();
                if (customclassname) {
                    previousstyle = customclassname;
                }
            }
            if (previousstyle) {
                savedStyle = _customState.customJqxState.format;
                $.each(savedStyle, function (index, value) {
                    if (previousstyle == value.className) {
                        _copiedFormat = {
                            'elName': value.elName,
                            'className': 'jqx-grid-column-' + value.elName,
                            'style': {
                                'fontfamily': value.style['fontfamily'],
                                'fontweight': value.style['fontweight'],
                                'fontstyle': value.style['fontstyle'],
                                'textdecorationline': value.style['textdecorationline'],
                                'color': value.style['color'],
                                'backgroundcolor': value.style['backgroundcolor'],
                                'fontsize': value.style['fontsize']
                            }
                        }
                    }
                });
            }
        }
        else {
            if (Object.keys(_copiedFormat).length > 0) {
                var _columnheadercell = CustomJQX.columnheadercell;
                _copiedFormat.elName = _columnheadercell;
                _copiedFormat.className = 'jqx-grid-column-' + _columnheadercell;
                var formatArr = _customState.customJqxState.format;
                var fIndex;
                if (/*@cc_on!@*/false || !!document.documentMode) {
                    fIndex = formatArr.indexOf(formatArr.filter(function (newobj) { return newobj.elName === CustomJQX.columnheadercell; })[0]);
                } else {
                    fIndex = formatArr.findIndex(function (newobj) { return newobj.elName === CustomJQX.columnheadercell; });
                }
                if (fIndex === -1) {
                    _customState.customJqxState.format.push(_copiedFormat);
                } else {
                    _customState.customJqxState.format.splice(fIndex, 1);
                    _customState.customJqxState.format.push(_copiedFormat);
                }

                CustomJQX.setCustomSaveStateObj(_customState);

                var sheetToBeRemoved = document.getElementById(_columnheadercell);
                if (sheetToBeRemoved !== null) {
                    var sheetParent = sheetToBeRemoved.parentNode;
                    sheetParent.removeChild(sheetToBeRemoved);
                }
                var style = document.createElement('style');
                style.type = 'text/css';
                style.id = _columnheadercell;
                style.innerHTML = ".jqx-grid-column-" + _columnheadercell + '{ font-family:' + _copiedFormat.style['fontfamily'] + ';font-weight: ' + _copiedFormat.style['fontweight'] + ';font-style:' + _copiedFormat.style['fontstyle'] + ';text-decoration-line:' + _copiedFormat.style['textdecorationline'] + ';background-color:#' + _copiedFormat.style['backgroundcolor'] + ';color:#' + _copiedFormat.style['color'] + ';font-size:' + _copiedFormat.style['fontsize'] + 'px;}';
                document.getElementsByTagName('head')[0].appendChild(style);
                ctrls.grid.jqxGrid('setcolumnproperty', _columnheadercell, 'cellclassname', 'jqx-grid-column-' + _columnheadercell);
                subModuleG.objfontcellclass = {};
                subModuleG.objfontcellclass["datafield"] = _columnheadercell;
                subModuleG.objfontcellclass["title"] = _columnheadercell;
                subModuleG.objfontcellclass["value"] = "";
                subModuleG.objfontcellclass["cellclassname"] = 'jqx-grid-column-' + _columnheadercell;
                subModuleG.objfontcellclass["chkcolumnstyleorconditionalstyle"] = true;
                subModuleG.arrytemprowcellclass = subModuleG._setFontcellclass(subModuleG.objfontcellclass, subModuleG.arrytemprowcellclass);
                subModuleG._applyconditionformat(ctrls, true);

            } else {
                ctrls.grid.jqxGrid('setcolumnproperty', _columnheadercell, 'cellclassname', null);
                subModuleG.objfontcellclass = {};
                subModuleG.objfontcellclass["datafield"] = _columnheadercell;
                subModuleG.objfontcellclass["title"] = _columnheadercell;
                subModuleG.objfontcellclass["value"] = "";
                subModuleG.objfontcellclass["cellclassname"] = "";
                subModuleG.objfontcellclass["chkcolumnstyleorconditionalstyle"] = true;
                subModuleG.arrytemprowcellclass = subModuleG._setFontcellclass(subModuleG.objfontcellclass, subModuleG.arrytemprowcellclass)
                subModuleG._applyconditionformat(ctrls, true);
            }
            checkDNRStatus(_columnheadercell, ctrls);
            ctrls.copyStyle.html("Copy Font and Fill");
            previousstyle = "";
        }
    }

    var _setDefaultFontAndFillStyle = function (ctrls) {
        ctrls.ff_drpFont.jqxDropDownList('selectItem', _defaultFontSetting['fontfamily']);
        ctrls.ff_drpsize.jqxDropDownList('selectItem', _defaultFontSetting['fontsize']);
        ctrls.ff_fontColor.jqxColorPicker('setColor', _defaultFontSetting['color']);
        tContent = "<div style='text-shadow: none; position: relative; padding-bottom: 2px; margin-top: 8px;'>" + _defaultFontSetting['backgroundcolor'] + "</div>";
        ctrls.ff_drpBackBtn.jqxDropDownButton('setContent', tContent);
        ctrls.ff_bold.css('background-color', '#fff');
        ctrls.ff_bold.css('color', '#333');
        popupboldcount = 0;
        ctrls.ff_italic.css('background-color', '#fff');
        ctrls.ff_italic.css('color', '#333');
        popupItaliccount = 0;
        ctrls.ff_underline.css('background-color', '#fff');
        ctrls.ff_underline.css('color', '#333');
        popupunderlinecount = 0;
        ctrls.ff_previewbox.css({
            "font-family": _defaultFontSetting['fontfamily'],
            "font-size": _defaultFontSetting['fontsize'],
            "color": _defaultFontSetting['color'],
            "background-color": _defaultFontSetting['backgroundcolor'] == "White/Gray" ? "white" : _defaultFontSetting['backgroundcolor'],
            "font-weight": _defaultFontSetting['fontweight'],
            "font-style": _defaultFontSetting['fontstyle'],
            "text-decoration-line": _defaultFontSetting['textdecorationline']
        });
    }

    var _setCustomFontAndFillStyle = function (ctrls, selectedFormat, applyToSrc) {
        ctrls.ff_drpFont.jqxDropDownList('selectItem', selectedFormat.style.fontfamily);
        ctrls.ff_drpsize.jqxDropDownList('selectItem', selectedFormat.style.fontsize);
        ctrls.ff_fontColor.jqxColorPicker('setColor', selectedFormat.style.color);
        if (selectedFormat.style.backgroundcolor !== "White/Gray") {
            ctrls.ff_backColor.jqxColorPicker('setColor', selectedFormat.style.backgroundcolor);
        } else {
            tContent = "<div style='text-shadow: none; position: relative; padding-bottom: 2px; margin-top: 8px;'>" + _currentDefaultFontSetting['backgroundcolor'] + "</div>";
            ctrls.ff_drpBackBtn.jqxDropDownButton('setContent', tContent);
        }
        if (selectedFormat.style.fontweight != '' && selectedFormat.style.fontweight != 'normal') {
            ctrls.ff_bold.css('background-color', '#ff7130');
            ctrls.ff_bold.css('color', '#fff');
            popupboldcount = 1;
        } else {
            ctrls.ff_bold.css('background-color', '#fff');
            ctrls.ff_bold.css('color', '#333');
            popupboldcount = 0;
        }
        if (selectedFormat.style.fontstyle != '' && selectedFormat.style.fontstyle != 'normal') {
            ctrls.ff_italic.css('background-color', '#ff7130');
            ctrls.ff_italic.css('color', '#fff');
            popupItaliccount = 1;
        } else {
            ctrls.ff_italic.css('background-color', '#fff');
            ctrls.ff_italic.css('color', '#333');
            popupItaliccount = 0;
        }
        if (selectedFormat.style.textdecorationline != '' && selectedFormat.style.textdecorationline != 'none') {
            ctrls.ff_underline.css('background-color', '#ff7130');
            ctrls.ff_underline.css('color', '#fff');
            popupunderlinecount = 1;
        } else {
            ctrls.ff_underline.css('background-color', '#fff');
            ctrls.ff_underline.css('color', '#333');
            popupunderlinecount = 0;
        }
        ctrls.ff_previewbox.css({
            "font-family": selectedFormat.style['fontfamily'],
            "font-size": selectedFormat.style['fontsize'],
            "color": selectedFormat.style['color'],
            "background-color": selectedFormat.style['backgroundcolor'] == "White/Gray" ? "white" : selectedFormat.style['backgroundcolor'],
            "font-weight": selectedFormat.style['fontweight'],
            "font-style": selectedFormat.style['fontstyle'],
            "text-decoration-line": selectedFormat.style['textdecorationline']
        });
        if (applyToSrc === 'aggrtotal') {
            _currentAggrFontSetting['fontfamily'] = selectedFormat.style['fontfamily'];
            _currentAggrFontSetting['fontsize'] = selectedFormat.style['fontsize'];
            _currentAggrFontSetting['fontfamily'] = selectedFormat.style['fontfamily'];
            _currentAggrFontSetting['fontstyle'] = selectedFormat.style['fontstyle'];
            _currentAggrFontSetting['fontweight'] = selectedFormat.style['fontweight'];
            _currentAggrFontSetting['color'] = selectedFormat.style['color'];
            _currentAggrFontSetting['backgroundcolor'] = selectedFormat.style['backgroundcolor'] == "White/Gray" ? "white" : selectedFormat.style['backgroundcolor'];
            _currentAggrFontSetting['textdecorationline'] = selectedFormat.style['textdecorationline'];
        } else {
            _currentFontSetting['fontfamily'] = selectedFormat.style['fontfamily'];
            _currentFontSetting['fontsize'] = selectedFormat.style['fontsize'];
            _currentFontSetting['fontfamily'] = selectedFormat.style['fontfamily'];
            _currentFontSetting['fontstyle'] = selectedFormat.style['fontstyle'];
            _currentFontSetting['fontweight'] = selectedFormat.style['fontweight'];
            _currentFontSetting['color'] = selectedFormat.style['color'];
            _currentFontSetting['backgroundcolor'] = selectedFormat.style['backgroundcolor'] == "White/Gray" ? "white" : selectedFormat.style['backgroundcolor'];
            _currentFontSetting['textdecorationline'] = selectedFormat.style['textdecorationline'];
        }
    }

    /***** Computed Column Context Menu *****/
    /* Set initial option for function names */
    var _functionNames = ['Select'];
    /* Get options for category names */
    var _getCategoryNames = function (srcArr, target) {
        var temp = [];
        temp = $.map(srcArr, function (value, index) {
            if (index === 0) {
                return "Select";
            } else {
                return value[target];
            }

        });
        return temp;
    }
    /* Get options for function names */
    var _getFunctionNames = function (srcArr, i) {
        var temp = [];
        temp = $.map(srcArr, function (value, index) {
            if (i === index) {
                return $.map(value.subFunc, function (value, index) {
                    return { 'name': value.funcName, 'value': value.formula }
                })
            }
        });
        return temp;
    }
    /* Get options for function names by category */
    var _getFunctionByCategory = function (srcArr, targ) {
        var temp = [];
        temp = $.map(srcArr, function (value, index) {
            if (targ === value.category) {
                return $.map(value.subFunc, function (value, index) {
                    return { 'name': value.funcName, 'value': value.formula }
                })
            }
        });
        return temp;
    }
    /* set computed column data type into variable */
    var _setDataType = function (srcArr, i) {
        computedDataType = '';
        $.each(srcArr, function (index, value) {
            if (i === index) {
                computedDataType = value.datatype;
            }
        });
    }
    // add events "OPEN/CLOSE" for Computed Column popupbox
    var _addEventListenerComputedColumn = function (ctrls) {
        //Closed event
        ctrls.createComputedColumns.on('close', function (event) {
            _displayEventComputedColumn(event);
        });
        //Open event
        ctrls.createComputedColumns.on('open', function (event) {
            //   _displayEventStyle(event);
        });
    }

    var _displayEventComputedColumn = function (event) {
        if (event.type === 'close') {
            if (event.args !== undefined) {
                if (event.args.dialogResult.OK) {
                    _validdateComputedColumns();
                } else if (event.args.dialogResult.Cancel) {
                    //$('#divstylepopup').jqxWindow('destroy');
                }
            }
        }
    }
    /* Call the created computed column box function and attach events */
    var callComputedColumnBox = function (ctrls) {
        _createElementComputedColumn(ctrls);
        _addEventListenerComputedColumn(ctrls);
    }
    /* Create computed column box */
    var _createElementComputedColumn = function (ctrls) {
        var _categoryNames = _getCategoryNames(computedCategory, 'category');
        columnVal = CustomJQX.getreportColumns();
        var jqxWidget = ctrls.computedColumnsPopup;
        var offset = jqxWidget.offset();
        ctrls.createComputedColumns.jqxWindow({
            maxWidth: 500, minHeight: 30, minWidth: 350, height: 'auto', width: 500,
            resizable: false, isModal: true, autoOpen: false, modalOpacity: 0.2,
            cancelButton: ctrls.cc_cancel,
            initContent: function () {
                ctrls.cc_ok.jqxButton({ width: '65px' });
                ctrls.cc_cancel.jqxButton({ width: '65px' });
                ctrls.cc_txtColumnLabel.jqxInput({ placeHolder: "Enter Column Label", height: 32, width: 217, minLength: 3 });
            }
        });
        ctrls.cc_drpCategory.jqxDropDownList({ source: _categoryNames, width: '100%', height: 32 });
        ctrls.cc_drpFunctions.jqxDropDownList({ source: _functionNames, displayMember: 'name', valueMember: 'value', width: '100%', height: 32 });
        ctrls.cc_drpCategory.jqxDropDownList('selectIndex', 0);
        ctrls.cc_drpFunctions.jqxDropDownList('selectIndex', 0);
        /* attach validator for form */
        $('#frmCC_post').jqxValidator({
            rules: [
                {
                    input: '#cc_txtColumnLabel', message: 'Column label is required!', action: 'keyup, blur', rule: 'required'
                },
                {
                    input: '#cc_txtColumnLabel', message: 'Duplicate column names not allowed', action: 'keyup, blur', rule: function (input, commit) {
                        if (input.val().length > 0) {
                            var currInput = input.val().toLowerCase();
                            var allCols = CustomJQX.getallreportColumns();
                            var colArrIndex;
                            if (/*@cc_on!@*/false || !!document.documentMode) {
                                colArrIndex = allCols.indexOf(allCols.filter(function (newobj) { return newobj.displaytext.toLowerCase() === currInput && inEditComputedMode !== true })[0]);
                            } else {
                                colArrIndex = allCols.findIndex(function (newobj) { return newobj.displaytext.toLowerCase() === currInput && inEditComputedMode !== true });
                            }
                            if (colArrIndex == -1) {
                                return true;
                            } else {
                                return false;
                            }
                        }
                    }
                },

                {
                    input: ctrls.cc_drpCategory, message: 'Select Category', action: 'change', rule: function (input, commit) {
                        if (input.val() === 'Select') {
                            return false;
                        }
                        return true;
                    }
                },
                {
                    input: ctrls.cc_drpFunctions, message: 'Select a function', action: 'change', rule: function (input, commit) {
                        if (input.val() === 'Select') {
                            return false;
                        }
                        return true;
                    }
                }
            ]
        });

        $("#frmCC_post").on('validationError', function () {
            return false;
        });
        $('#frmCC_post').on('validationSuccess', function (event) {
            // ctrls.grid.jqxGrid('showloadelement');
            $('.modalbox').show();
            var formula = '';
            var isedit = false;
            var existingSqlname = "";
            var c = ctrls.cc_drpCategory.jqxDropDownList('getSelectedItem').value;
            var t = ctrls.cc_drpFunctions.jqxDropDownList('getSelectedItem').value;
            var funclbl = ctrls.cc_drpFunctions.jqxDropDownList('getSelectedItem').label;

            if (t == 'Advanced' && $('#cc_txtadvancedTextArea').val() == '') {
                ctrls.grid.jqxGrid('hideloadelement');
                $('.modalbox').hide();
                Snackbar.danger('Invalid Expression.');
                return false;
            } else if (t == 'Advanced' && $('#cc_txtadvancedTextArea').val() !== '') {
                //formula = $('#cc_txtadvancedTextArea').val();
                var tempVal = $('#cc_txtadvancedTextArea').val();
                var chkformula = true;
                var startsqbracket = (tempVal.match(/[[]/g) || []).length;
                var endbsqracket = (tempVal.match(/]/g) || []).length;
                var startbracket = (tempVal.match(/[(]/g) || []).length;
                var endbracket = (tempVal.match(/[)]/g) || []).length;
                var startbrcount = tempVal.match(/"[(]*?"/g) !== null ? tempVal.match(/"[(]*?"/g).length : 0
                var endbrcount = tempVal.match(/"[)]*?"/g) !== null ? tempVal.match(/"[)]*?"/g).length : 0
                if (startsqbracket != endbsqracket) { chkformula = false; }
                if (startbracket - startbrcount != endbracket - endbrcount) { chkformula = false; }
                if (chkformula == false) {
                    ctrls.grid.jqxGrid('hideloadelement');
                    $('.modalbox').hide();
                    Snackbar.danger('Invalid Expression.');
                    return false;
                }
                formula = commonFunctions.sanitize(tempVal);
            } else {
                var chkValid = true;
                if ($(".ui-dform-text").parents("#frmComputeColumns").length == 1) {
                    // console.log($(".ui-dform-text").length)
                    if ($(".ui-dform-text").length > 0) {

                        $(".ui-dform-text").each(function () {
                            if ($.trim($(this).val()) == '') {
                                chkValid = false;
                            }
                        });

                        if (chkValid == false) {
                            $("#errtxtbox").html('All below fields are mandatory!').show();
                            ctrls.grid.jqxGrid('hideloadelement');
                            $('.modalbox').hide();
                            return false;
                        }
                    }
                }
                $("#errtxtbox").html('').hide();
                // $("#errtxtbox").html('').show();


                formula = t;
                var queryString = $('.ui-dform-form').serializeArray();
                for (var i = 0; i < queryString.length; i++) {
                    formula = formula.replace(new RegExp(queryString[i].name, "g"), queryString[i].value);
                }
            }
            var existingColumnNames;
            var _customState = CustomJQX.getCustomSaveStateObj();
            var editingColumn;
            var data;
            if (_customState != undefined && _customState.customJqxState.computedColumns != undefined) {

                _customState.customJqxState.computedColumns = _customState.customJqxState.computedColumns.map(function (x) {
                    x.IsEdit = false;
                    return x;
                });

                existingColumnNames = _customState.customJqxState.computedColumns.map(function (t) {
                    return t.SqlColumnName
                });
                if (/*@cc_on!@*/false || !!document.documentMode) {
                    editingColumn = _customState.customJqxState.computedColumns.filter(function (t) {
                        if (t.ColumnName == ctrls.cc_txtColumnLabel.val())
                            return t;
                    })[0];
                } else {
                    editingColumn = _customState.customJqxState.computedColumns.find(function (t) {
                        if (t.ColumnName == ctrls.cc_txtColumnLabel.val())
                            return t;
                    });
                }

            }
            if (editingColumn != undefined) {
                isedit = true;
                editingColumn.ColumnOrder = subModuleG.setcustomreorder();
                editingColumn.ColumnName = ctrls.cc_txtColumnLabel.val();
                editingColumn.CategoryName = c;
                editingColumn.FunctionName = t;
                editingColumn.FunctionLabel = funclbl;
                editingColumn.FormElem = queryString;
                editingColumn.Formula = formula;
                //editingColumn.ComputedColumnNames = existingColumnNames;
                //editingColumn.SqlColumnName = existingSqlname;
                editingColumn.IsEdit = isedit;

                data = editingColumn;


            } else {

                data = {
                    ColumnOrder: subModuleG.setcustomreorder(),
                    ColumnName: ctrls.cc_txtColumnLabel.val(),
                    CategoryName: c,
                    FunctionName: t,
                    FunctionLabel: funclbl,
                    FormElem: queryString,
                    Formula: formula,
                    // ComputedColumnNames: existingColumnNames,
                    SqlColumnName: existingSqlname,
                    posIndex: CustomJQX.columnheaderindex,
                    IsEdit: isedit
                };
                // for integration
                _customState.customJqxState.computedColumns.push(data);
            }


            interactiveReport.generateComputedColumn(data, ctrls);
            _customState.defaultJqxState = $("#grid").jqxGrid('savestate');
            localStorage.setItem("tempCustState", JSON.stringify(_customState));
            //CustomJQX.updateDataSource(ctrls, data); //commented for development
            // ctrls.createComputedColumns.jqxWindow('close');

        });
    }
    /* display the paraments for specific functions */
    var _showFuncForm = function (e) {
        var selectedCategory = $("#cc_drpCategory").jqxDropDownList('getSelectedItem');
        // console.log(selectedCategory)
        var selIndex = e.args.item.index;
        var temp = [];
        var tempHelp;
        temp = $.map(computedCategory, function (value, index) {
            if (_categorySet === index) {
                return $.map(value.subFunc, function (value, index) {
                    if (selIndex === index) {
                        tempHelp = value.helptext;
                        return value.formElements;
                    }
                })
            }
        });
        $("#helptxtbox").html(tempHelp).show();
        $("#frmComputeColumns").html('').show();
        $("#frmComputeColumns").html('');
        $("#frmComputeColumns").dform({
            html: temp
        });
        var vCol = CustomJQX.getallreportColumns();
        var selectOptions = $.map(vCol, function (v, k) {
            if (v.datafield != null) {
                var columnType = v.type;
                v.type === 'float' ? v.type = 'number' : v.type = v.type;
                if (v.datafield !== CustomJQX.columnheadercell || inEditComputedMode !== true) {
                    if (computedDataType === v.type || computedDataType == 'all') {
                        //var colDispName = v.text.replace(/<br *\/?>/gi, ' ');
                        var colDispName = v.text.replace(/<br *\/?>/gi, ' ') + ' (' + v.datafield.toUpperCase() + ')';
                        return $("<option>").val(v.datafield).text(colDispName);
                    }
                }
            }
        });

        var newArr = $.map(vCol, function (v, k) {
            if (v.datafield != null) {
                if (v.datafield !== CustomJQX.columnheadercell || inEditComputedMode !== true) {
                    // var colDispName = v.text.replace(/<br *\/?>/gi, ' ');
                    var colDispName = v.text.replace(/<br *\/?>/gi, ' ') + ' (' + v.datafield.toUpperCase() + ')';
                    var obj = { 'name': '[' + colDispName + ']', 'value': '[' + v.datafield + ']' }
                    return obj;
                }
            }
        });



        if ($(".columnbox").parents("#frmComputeColumns").length == 1) {
            $(".columnbox").append(selectOptions);
            $(".columnbox").jqxDropDownList({ width: '57%', height: 32 });
            //$(".columnbox").trigger('change');
            $(".columnbox").jqxDropDownList({ selectedIndex: 0 });
        }
        if ($(".columnbox_2").parents("#frmComputeColumns").length == 1) {
            $(".columnbox_2").jqxDropDownList({ width: '57%', height: 32 });
        }
        if ($(".columnbox_group").parents("#frmComputeColumns").length == 1) {
            var allGroups = $("#grid").jqxGrid('groups');
            allGroups.unshift("All Groups");
            var selectedgroup = $.map(allGroups, function (v, k) {
                if (inEditComputedMode !== true) {
                    var colDispName = v.replace(/<br *\/?>/gi, ' ');
                    return $("<option>").val(colDispName).text(colDispName);

                }
            });
            // var initselectedgroup = "<option>"
            $(".columnbox_group").append(selectedgroup);
            $(".columnbox_group").jqxDropDownList({ width: '57%', height: 32 });
            $(".columnbox_group").jqxDropDownList({ selectedIndex: 0 });
        }
        if ($(".ui-dform-text").parents("#frmComputeColumns").length == 1) {
            $(".ui-dform-text").jqxInput({ height: 32, minLength: 3 });
            if (selectedCategory.value.toLowerCase() === 'math') {
                $(".ui-dform-text").attr('type', 'number');
            }
            // console.log(selectedCategory.value.toLowerCase());
            if (selectedCategory.value.toLowerCase() === 'date &amp; time') {
                $(".ui-dform-text").attr('type', 'number');
            }
        }
        if ($(".ui-dform-textarea").parents("#frmComputeColumns").length == 1) {
            newArr = newArr.concat(customComputedFunctions);

            $(".cc_lnkValidate").on('click', function () {
                $('.modalbox').show();
                var d = {
                    ColumnName: "",
                    FunctionName: "",
                    Formula: $('#cc_txtadvancedTextArea').val()
                }
                interactiveReport.validateExpression(d);
            });
            AutoCompleteCC($(".ui-dform-textarea"), newArr);
        }

        $(".columnbox").off('select').on('select', function (event) {
            // console.log('IN IN IN');
            // console.log(event.args.item.value);
            var selectedCol = event.args.item.value;
            var _reportcolumns = CustomJQX.getreportColumns();
            var cc_ColumnType = '';

            $.each(_reportcolumns, function (i, l) {
                if (l.datafield === selectedCol) {
                    l.type === 'float' ? l.type = 'number' : l.type = l.type;
                    cc_ColumnType = l.type;
                }
            });
            if (cc_ColumnType === 'string') {
                cc_ColumnType = 'text';
            }
            if (cc_ColumnType === 'number') {
                $(".ui-dform-text").attr('pattern', '[-+]?[0-9]*[.,]?[0-9]+');
                $(".ui-dform-text").attr('step', 'any');
            }
            if (cc_ColumnType === 'date') {
                $(".ui-dform-text").attr('pattern', '(?:19|20)[0-9]{2}-(?:(?:0[1-9]|1[0-2])-(?:0[1-9]|1[0-9]|2[0-9])|(?:(?!02)(?:0[1-9]|1[0-2])-(?:30))|(?:(?:0[13578]|1[02])-31))');
            }

            if (selectedCategory.value.toLowerCase() === 'math' || selectedCategory.value.toLowerCase() === 'date &amp; time') {
                $(".ui-dform-text").attr('type', 'number');
            } else {
                $(".ui-dform-text").attr('type', cc_ColumnType);
            }



        });
        if (temp.length >= 3 && temp[1].id === 'cc_com_between_txtlower' && temp[2].id === 'cc_com_between_txtupper') {

            $('#frmCC_post').jqxValidator({
                rules: [
                    {
                        input: '#cc_com_between_txtupper',
                        message: 'Upper bound should be higher than lower bound.',
                        action: 'change',
                        rule: function (input, commit) {
                            $('#frmCC_post').jqxValidator('hide');
                            if ($('#cc_com_between_txtupper').val() === '')
                                return true;
                            if (input[0].type === 'number')
                                return Number($('#cc_com_between_txtupper').val()) >= Number($('#cc_com_between_txtlower').val());
                            if (input[0].type === 'date')
                                return new Date($('#cc_com_between_txtupper').val()) >= new Date($('#cc_com_between_txtlower').val());
                            if (input[0].type === 'text')
                                return $('#cc_com_between_txtupper').val() >= $('#cc_com_between_txtlower').val();
                        }
                    },
                    {
                        input: '#cc_com_between_txtlower',
                        message: 'Lower bound should be lower than higher bound.',
                        action: 'change',
                        rule: function (input, commit) {
                            $('#frmCC_post').jqxValidator('hide');
                            if ($('#cc_com_between_txtupper').val() === '')
                                return true;
                            if (input[0].type === 'number')
                                return Number($('#cc_com_between_txtupper').val()) >= Number($('#cc_com_between_txtlower').val());
                            if (input[0].type === 'date')
                                return new Date($('#cc_com_between_txtupper').val()) >= new Date($('#cc_com_between_txtlower').val());
                            if (input[0].type === 'text')
                                return $('#cc_com_between_txtupper').val() >= $('#cc_com_between_txtlower').val();
                        }
                    },
                    {
                        input: '#cc_com_between_drpColumn',
                        action: 'change',
                        rule: function (input, commit) {
                            if ($('#cc_com_between_txtupper').val() === '' && $('#cc_com_between_txtlower').val() === '')
                                $('#frmCC_post').jqxValidator('hide');
                            return true;
                        }
                    }
                ]
            });
        }
            



    }
    /* Call the created Format Data box function and attach events */
    var callFormatDataBox = function (ctrls) {
        _createElementFormatData(ctrls);
        // _addEventListenerFormatData(ctrls);
    }
    /* Create computed column box */
    var _createElementFormatData = function (ctrls) {
        var jqxWidget = ctrls.formatDataPopup;
        var offset = jqxWidget.offset();
        ctrls.createFormatData.jqxWindow({
            maxHeight: 400, maxWidth: 500, minHeight: 30, minWidth: 350, height: 350, width: 470,
            resizable: false, isModal: true, autoOpen: false, modalOpacity: 0.2,
            cancelButton: ctrls.fd_cancel,
            initContent: function () {
                ctrls.fd_ok.jqxButton({ width: '65px' });
                ctrls.fd_cancel.jqxButton({ width: '65px' });
                // ctrls.fd_txtFormatCode.jqxInput({ placeHolder: "Enter format code", height: 26, width: '100%', minLength: 3 });
                ctrls.fd_drpFormat.jqxDropDownList({ width: '100%', height: 32 });
            }
        });


    }
    /* Open FormatData Window */
    var _openFormatDataWindow = function (ctrls) {
        var _customState = CustomJQX.getCustomSaveStateObj();
        var _reportcolumns = CustomJQX.getreportColumns();
        var columnType = ''
        $.each(_reportcolumns, function (i, l) {
            if (l.datafield === CustomJQX.columnheadercell) {
                columnType = l.type;
            }
        });
        columnType === 'float' ? columnType = 'number' : columnType = columnType;
        // set to global 'TYPE' parameter
        columnDataType = columnType;
        var _formatType = formatData[columnType];
        // console.log(_formatType)
        ctrls.fd_drpFormat.jqxDropDownList({ source: _formatType, displayMember: 'format', valueMember: 'value', width: '100%', height: 32 });
        var h;
        if (/*@cc_on!@*/false || !!document.documentMode) {
            h = _customState.customJqxState.formatData.filter(function (newobj) { return newobj.elName === CustomJQX.columnheadercell; })[0];
        } else {
            h = _customState.customJqxState.formatData.find(function (newobj) { return newobj.elName === CustomJQX.columnheadercell; });
        }
        if (h === null || h === undefined) {
            // console.log(_currentFormatDataSetting)
            _currentFormatDataSetting = {};
            ctrls.fd_drpFormat.jqxDropDownList('selectIndex', 0);
            var temp = formatData[columnType][0].formElements;
            ctrls.fd_formatTypeParam.html('');
            ctrls.fd_formatTypeParam.dform({
                html: temp
            });
            var customCodeArr = formatData[columnType][0].formatCode;
            // console.log(customCodeArr)
            $("#fd_txtCustomCode").jqxInput({ source: customCodeArr, height: 32, width: '57%', minLength: 1, searchMode: 'contains' });
            $("#fd_txtCustomCode").attr('autocomplete', 'off');
            $('#fd_helphtml').html(formatData[columnType][0].dispHTML);
        } else {
            _currentFormatDataSetting = h;

            ctrls.fd_drpFormat.jqxDropDownList('selectItem', _currentFormatDataSetting.formatType);
            //var itemSelected = ctrls.fd_drpFormat.jqxDropDownList('getSelectedItem'); 
            setTimeout(function () {
                _renderState(_currentFormatDataSetting, ctrls)
            }, 10)

        }
        $("#errformattxt").html('').hide();
        ctrls.createFormatData.jqxWindow({ title: subModuleG.capitaliseFirstLetter(columnType) + ' Column Format' });
        ctrls.createFormatData.jqxWindow('open');

    }
    /* Render the format data popup based on the column selected */
    var _renderState = function (currObj, ctrls) {
        if ($(".columnbox").parents("#frm_formattype").length == 1) {
            $(".columnbox").jqxDropDownList({ width: '57%', height: 32 });
        }
        if ($(".ui-dform-text").parents("#frm_formattype").length == 1) {
            $(".ui-dform-text").jqxInput({ height: 32, width: '57%', minLength: 3 });
        }
        switch (currObj.formatType) {
            case "uppercase":
                break;
            case "lowercase":
                break;
            case "stringUnformatted":
                break;
            case "MMMM DD, YYYY":
                break;
            case "MMM DD, YYYY":
                break;
            case "m/dd/yy":
                break;
            case "generalNumber":
                break;
            case "currency":
                $('#fd_drpSymbol').jqxDropDownList('selectItem', currObj.formValues.fd_drpSymbol);
                $('#fd_drpSymbolPosition').jqxDropDownList('selectItem', currObj.formValues.fd_drpSymbolPosition);
                $('#fd_drpDecimal').jqxDropDownList('selectItem', currObj.formValues.fd_drpDecimal);
                $('#fd_drpNegative').jqxDropDownList('selectItem', currObj.formValues.fd_drpNegative);
                if (currObj.formValues.fd_thousandsSeparator && currObj.formValues.fd_thousandsSeparator == "thousands") {
                    $('#fd_thousandsSeparator > input').prop("checked", true);
                } else {
                    $('#fd_thousandsSeparator > input').prop("checked", false);
                }

                break;
            case "fixed":
                $('#fd_drpDecimal').jqxDropDownList('selectItem', currObj.formValues.fd_drpDecimal);
                $('#fd_drpNegative').jqxDropDownList('selectItem', currObj.formValues.fd_drpNegative);
                if (currObj.formValues.fd_thousandsSeparator && currObj.formValues.fd_thousandsSeparator == "thousands") {
                    $('#fd_thousandsSeparator > input').prop("checked", true);
                } else {
                    $('#fd_thousandsSeparator > input').prop("checked", false);
                }
                break;
            case "percentage":
                $('#fd_drpSymbolPosition').jqxDropDownList('selectItem', currObj.formValues.fd_drpSymbolPosition);
                $('#fd_drpDecimal').jqxDropDownList('selectItem', currObj.formValues.fd_drpDecimal);
                $('#fd_drpNegative').jqxDropDownList('selectItem', currObj.formValues.fd_drpNegative);
                if (currObj.formValues.fd_thousandsSeparator && currObj.formValues.fd_thousandsSeparator == "thousands") {
                    $('#fd_thousandsSeparator > input').prop("checked", true);
                } else {
                    $('#fd_thousandsSeparator > input').prop("checked", false);
                }
                break;
            case "scientific":
                $('#fd_drpDecimal').jqxDropDownList('selectItem', currObj.formValues.fd_drpDecimal);
                break;
            case "dateUnformated":
                break;
            case "numberUnformatted":
                break;
            case "dateCustom":
                $("#fd_txtCustomCode").val(currObj.custCode);
                $("#fd_txtCustomCode").attr('autocomplete', 'off');
                break;
            case "stringCustom":
                $("#fd_txtCustomCode").val(currObj.custCode);
                $("#fd_txtCustomCode").attr('autocomplete', 'off');
                break;
            case "numberCustom":
                $("#fd_txtCustomCode").val(currObj.custCode);
                $("#fd_txtCustomCode").attr('autocomplete', 'off');
                break;
        }
    }

    // var _getFormatType = function (columnType) {
    //     var temp = [];
    //     return temp = $.map(formatData[columnType], function (value, index) {
    //         return value.format;
    //     });
    // }

    /* Sets the Format Data Column with the selected format type */
    var _setFormattedColumn = function (ctrls, col) {
        var ft = _currentFormatDataSetting.formatType;
        var fv = _currentFormatDataSetting.formValues !== '' ? _currentFormatDataSetting.formValues : '';
        switch (ft) {
            case "uppercase":
                ctrls.grid.jqxGrid('setcolumnproperty', col, 'cellsrenderer', function (row, columnfield, value, defaulthtml, columnproperties, rowdata) {
                    value = value.toUpperCase();
                    return customCellRenderer(value, columnproperties);
                });
                break;
            case "lowercase":
                ctrls.grid.jqxGrid('setcolumnproperty', col, 'cellsrenderer', function (row, columnfield, value, defaulthtml, columnproperties, rowdata) {
                    value = value.toLowerCase();
                    return customCellRenderer(value, columnproperties);
                });
                break;
            case "stringUnformatted":
                ctrls.grid.jqxGrid('setcolumnproperty', col, 'cellsrenderer', function (row, columnfield, value, defaulthtml, columnproperties, rowdata) {
                    return customCellRenderer(value, columnproperties);
                });
                break;
            case "MMMM dd, YYYY":
                ctrls.grid.jqxGrid('setcolumnproperty', col, 'cellsformat', 'MMMM dd, yyyy');
                break;
            case "MMM dd, yyyy":
                ctrls.grid.jqxGrid('setcolumnproperty', col, 'cellsformat', 'MMM dd, yyyy');
                break;
            case "MM/dd/yyyy":
                ctrls.grid.jqxGrid('setcolumnproperty', col, 'cellsformat', 'MM/dd/yyyy');
                break;
            case "m/dd/yy":
                ctrls.grid.jqxGrid('setcolumnproperty', col, 'cellsformat', 'M/dd/yy');
                break;
            case "m/d/yyyy":
                ctrls.grid.jqxGrid('setcolumnproperty', col, 'cellsformat', 'M/d/yyyy');
                break;
            case "mm/dd/yy":
                ctrls.grid.jqxGrid('setcolumnproperty', col, 'cellsformat', 'MM/dd/yy');
                break;
            case "m/d/yy":
                ctrls.grid.jqxGrid('setcolumnproperty', col, 'cellsformat', 'M/d/yy');
                break;
            case "dd MMMM YYYY":
                ctrls.grid.jqxGrid('setcolumnproperty', col, 'cellsformat', 'dd MMMM yyyy');
                break;
            case "d MMMM YYYY":
                ctrls.grid.jqxGrid('setcolumnproperty', col, 'cellsformat', 'd MMMM yyyy');
                break;
            case "d MMMM YY":
                ctrls.grid.jqxGrid('setcolumnproperty', col, 'cellsformat', 'd MMMM yy');
                break;
            case "dd MMMM YY":
                ctrls.grid.jqxGrid('setcolumnproperty', col, 'cellsformat', 'dd MMMM yy');
                break;
            case "dd MMM YY":
                ctrls.grid.jqxGrid('setcolumnproperty', col, 'cellsformat', 'dd MMM yy');
                break;
            case "d MMM YY":
                ctrls.grid.jqxGrid('setcolumnproperty', col, 'cellsformat', 'd MMM yy');
                break;
            case "d/m/yy":
                ctrls.grid.jqxGrid('setcolumnproperty', col, 'cellsformat', 'd/M/yy');
                break;
            case "d/m/yyyy":
                ctrls.grid.jqxGrid('setcolumnproperty', col, 'cellsformat', 'd/M/yyyy');
                break;
            case "dd/mm/yyyy":
                ctrls.grid.jqxGrid('setcolumnproperty', col, 'cellsformat', 'dd/MM/yyyy');
                break;
            case "dd/mm/yy":
                ctrls.grid.jqxGrid('setcolumnproperty', col, 'cellsformat', 'dd/MM/yy');
                break;
            case "generalNumber":
                //ctrls.grid.jqxGrid('setcolumnproperty', col, 'cellsformat', 'n');                
                _setGeneralNumber(ctrls, col);
                break;
            case "currency":
                _setCurrency(ctrls, col, fv);
                break;
            case "fixed":
                _setFixed(ctrls, col, fv);
                break;
            case "percentage":
                _setPercent(ctrls, col, fv);
                break;
            case "scientific":
                _setScientific(ctrls, col, fv);
                break;
            case "dateUnformated":
                ctrls.grid.jqxGrid('setcolumnproperty', col, 'cellsformat', 'MM/dd/yyyy');
                break;
            case "numberUnformatted":
                var column = $("#grid").jqxGrid('getcolumn', col);
                ctrls.grid.jqxGrid('setcolumnproperty', col, 'cellsrenderer', function (row, columnfield, value, defaulthtml, columnproperties, rowdata) {
                    var editedval;
                    if (row == -1) {
                        editedval = value;
                    } else {
                        if (value !== '') {
                            editedval = $.jqx.dataFormat.formatnumber(value, columnproperties.cellsformat);
                        } else {
                            editedval = value;
                        }
                    }
                    return customCellRenderer(editedval, columnproperties);
                });
                break;
            case "dateCustom":
                var fcode = _currentFormatDataSetting.custCode;
                var fresultcode = _setCustomDateFormat(fcode);
                ctrls.grid.jqxGrid('setcolumnproperty', col, 'cellsformat', fresultcode);
                break;
            case "stringCustom":
                var fcode = _currentFormatDataSetting.custCode;
                _setCustomString(ctrls, col, fv);
                break;
            case "numberCustom":
                var fcode = _currentFormatDataSetting.custCode;
                _setCustomNumber(ctrls, col, fv);
                break;

        }
    }
    /* Sets the aggregated column with the selected column format type */
    var _setFormattedAggrData = function (ctrls, col, value, coltype) {

        var customState = CustomJQX.getCustomSaveStateObj();
        var fdArr = customState.customJqxState.formatData;
        var fdArrIndex;
        if (/*@cc_on!@*/false || !!document.documentMode) {
            fdArrIndex = fdArr.indexOf(fdArr.filter(function (newobj) { return newobj.elName === col; })[0]);
        } else {
            fdArrIndex = fdArr.findIndex(function (newobj) {
                return newobj.elName === col;
            });
        }
        if (fdArrIndex > -1) {

            var ft = fdArr[fdArrIndex].formatType;
            var fv = fdArr[fdArrIndex].formValues !== '' ? fdArr[fdArrIndex].formValues : '';

            switch (ft) {
                case "uppercase":
                    value = value.toUpperCase();
                    return value;
                    break;
                case "lowercase":
                    value = value.toLowerCase();
                    return value;
                    break;
                case "stringUnformatted":
                    return value;
                    break;
                case "MMMM dd, YYYY":
                    return $.jqx.dataFormat.formatdate(value, "MMMM dd, yyyy");
                    break;
                case "MMM dd, yyyy":
                    return $.jqx.dataFormat.formatdate(value, "MMM dd, yyyy");
                    break;
                case "MM/dd/yyyy":
                    return $.jqx.dataFormat.formatdate(value, "MM/dd/yyyy");
                    break;
                case "mm/dd/yy":
                    return $.jqx.dataFormat.formatdate(value, "MM/dd/yy");
                    break;
                case "m/dd/yy":
                    return $.jqx.dataFormat.formatdate(value, "M/dd/yy");
                    break;
                case "generalNumber":
                    value = commonFunctions.setGeneralNumber(value);
                    return value;
                    break;
                case "currency":
                    value = commonFunctions.setCurrency(fv, value);
                    return value;
                    break;
                case "fixed":
                    value = commonFunctions.setFixed(fv, value);
                    return value;
                    break;
                case "percentage":
                    value = commonFunctions.setPercent(fv, value);
                    return value;
                    break;
                case "scientific":
                    value = commonFunctions.setScientific(fv, value);
                    return value;
                    break;
                case "dateUnformated":
                    return $.jqx.dataFormat.formatdate(value, "MM/dd/yyyy");
                    break;
                case "numberUnformatted":
                    if (coltype == 'weightedavg') {
                        value = value.toFixed('2');
                    }
                    return value;
                    break;
                case "dateCustom":
                    var tDate = fv.fd_txtCustomCode;
                    var tResultDate = _setCustomDateFormat(tDate);
                    return $.jqx.dataFormat.formatdate(value, tResultDate);
                    break;
                case "stringCustom":
                    value = commonFunctions.setCustomString(fv, value);
                    return value;
                    break;
                case "numberCustom":
                    value = commonFunctions.setCustomNumber(fv, value);
                    return value;
                    break;
            }
        } else {
            if (coltype == 'date') {
                var validDate = Date.parse(value);
                if (validDate) {
                    value = $.jqx.dataFormat.formatdate(value, "MM/dd/yyyy");
                } else {
                    value = '';
                }

            }
            else if (coltype == 'number') {
                if (typeof value !== 'string') {
                    if ((value - Math.floor(value)) !== 0) {
                        value = value.toFixed('2');
                    }
                } else {
                    return value;
                }

            }
            return value;
        }
    };

    var _getaggregateType = function (col, aggr_index) {
        var aggr = _getAggregateByCol(col);
        return aggr && aggr.aggregateBy && aggr.aggregateBy[aggr_index] ? aggr.aggregateBy[aggr_index].func : null;
    };

    var _isCustomAggregateColumn = function (col) {
        var aggr = _getAggregateByCol(col);
        return aggr ? aggr.mode === "custom" : null;
    }

    var _getAggregateState = function (col, aggr_index) {
        var aggr = _getAggregateByCol(col);
        return aggr && aggr.aggregateBy && aggr.aggregateBy[aggr_index] ? aggr.aggregateBy[aggr_index] : null;
    };

    var _getAggregateByCol = function (col) {
        var customState = CustomJQX.getCustomSaveStateObj();
        var aggArr = customState.customJqxState.aggregation;
        var aggArrIndex;
        if (/*@cc_on!@*/false || !!document.documentMode) {
            aggArrIndex = aggArr.indexOf(aggArr.filter(function (newobj) {
                return newobj.elName === col;
            })[0]);
        } else {
            aggArrIndex = aggArr.findIndex(function (newobj) {
                return newobj.elName === col;
            });
        }
        return aggArrIndex > -1 ? aggArr[aggArrIndex] : null;
    }

    var _getGroupAggStatus = function () {
        var retobj = {};
        var customState = CustomJQX.getCustomSaveStateObj();
        var aggArr = customState.customJqxState.aggregation;
        var hiddenColumns = customState.customJqxState.hiddencolumn;
        var onGrpHeaderCount = 0;
        var onGrpFooterCount = 0;
        retobj.onGrpHeaderMax = 0;
        retobj.onGrpFooterMax = 0;
        var visibleAggArr = aggArr.filter(function (value) {
            if (value.aggregateBy.length > 0) {
                var currEl;
                if (/*@cc_on!@*/false || !!document.documentMode) {
                    currEl = hiddenColumns.filter(function (element) {
                        return element.id == value.elName;
                    })[0];
                } else {
                    currEl = hiddenColumns.find(function (element) {
                        return element.id == value.elName;
                    });
                }
                if (!currEl)
                    return value;
            }
        });
        visibleAggArr.forEach(function (value) {
            value.aggregateBy.forEach(function (currAggBy, index) {
                if (currAggBy.onGrp) {
                    retobj.onGrp = true;
                    if (currAggBy.onGrpFooterPos) {
                        onGrpFooterCount += 1;
                    }
                    else {
                        onGrpHeaderCount += 1;
                    }
                }
            });
            if (retobj.onGrpHeaderMax < onGrpHeaderCount) {
                retobj.onGrpHeaderMax = onGrpHeaderCount;
            }
            if (retobj.onGrpFooterMax < onGrpFooterCount) {
                retobj.onGrpFooterMax = onGrpFooterCount;
            }
            onGrpHeaderCount = 0;
            onGrpFooterCount = 0;
        });
        if (retobj.onGrpHeaderMax > retobj.onGrpFooterMax)
            retobj.onGrpFooterMax = retobj.onGrpHeaderMax;
        retobj.onGrpHeaderMax = 0; // For footer agg total only
        return retobj
    }
    var _setClassAggr = function (col, aggr_index, onGrpHeaderFlag) {
        var retClass;
        var customState = CustomJQX.getCustomSaveStateObj();
        var aggArr = customState.customJqxState.aggregation;
        var aggArrIndex;
        if (/*@cc_on!@*/false || !!document.documentMode) {
            aggArrIndex = aggArr.indexOf(aggArr.filter(function (newobj) {
                return newobj.elName === col;
            })[0]);
        } else {
            aggArrIndex = aggArr.findIndex(function (newobj) {
                return newobj.elName === col;
            });
        }
        if (aggArrIndex > -1) {
            if (aggArr[aggArrIndex].aggregateBy[aggr_index].onGrp) {
                if (aggArr[aggArrIndex].aggregateBy[aggr_index].onGrpFooterPos && !onGrpHeaderFlag) {
                    retClass = 'foot';
                }
                else if (!aggArr[aggArrIndex].aggregateBy[aggr_index].onGrpFooterPos && onGrpHeaderFlag) {
                    //retClass = 'head'; ///Changed for footer agg total only
                    retClass = 'foot';
                }
                else {
                    retClass = 'foot';
                }
            }
            else {
                retClass = 'none';
            }
            return retClass;

        }
        else {
            return ' ';
        }

    }
    var _setStyleFormatAggr = function (ctrls, col, aggr_index) {
        var retObj = {};
        var customState = CustomJQX.getCustomSaveStateObj();
        var aggArr = customState.customJqxState.aggregation;
        var aggArrIndex;
        if (/*@cc_on!@*/false || !!document.documentMode) {
            aggArrIndex = aggArr.indexOf(aggArr.filter(function (newobj) {
                return newobj.elName === col;
            })[0]);
        } else {
            aggArrIndex = aggArr.findIndex(function (newobj) {
                return newobj.elName === col;
            });
        }
        if (aggArrIndex > -1) {
            retObj['lbl'] = aggArr[aggArrIndex].aggregateBy[aggr_index].func;
            if (aggArr[aggArrIndex].aggregateBy[aggr_index].format) {
                var styleObj = aggArr[aggArrIndex].aggregateBy[aggr_index].format.style;
                //console.log('background-color:#' + styleObj.backgroundcolor + '; color:#' + styleObj.color + '; font-family:' + styleObj.fontfamily + '; font-size:' + styleObj.fontsize + 'px; font-style:' + styleObj.fontstyle + '; font-weight :' + styleObj.fontweight + '; text-decoration:' + styleObj.textdecorationline + ';');
                retObj['stylecontent'] = 'background-color:#' + styleObj.backgroundcolor + '; color:#' + styleObj.color + '; font-family:' + styleObj.fontfamily + '; font-size:' + styleObj.fontsize + 'px; font-style:' + styleObj.fontstyle + '; font-weight :' + styleObj.fontweight + '; text-decoration:' + styleObj.textdecorationline + ';';
            }
            return retObj;
        } else {
            return ' ';
        }
    }


    /* Sets the custom number format */
    var _setCustomNumber = function (ctrls, col, formValues) {
        //var newObj = formValues; // changes made for extra 0 issue
        var newObj = $.extend({}, formValues); // changes made for extra 0 issue
        var eVal = newObj.fd_txtCustomCode;
        var eValLen = parseInt(eVal.length - 1);
        var hashIndex = eVal.indexOf('#');
        var lastHashIndex = eVal.lastIndexOf('#');
        var lastZeroIndex = eVal.lastIndexOf('0');
        var commaIndex = eVal.indexOf(',');
        if (hashIndex !== 0) {
            var prependVal = eVal.split('#');
            newObj.fd_drpSymbol = prependVal[0];
            newObj.fd_drpSymbolPosition = 'before';
        } else {
            if (lastHashIndex !== eValLen) {
                if (eVal.indexOf('.') == -1) {
                    var s = eVal.split('#');
                    if (lastZeroIndex !== eValLen) {
                        newObj.fd_drpSymbol = s[s.length - 1];
                        newObj.fd_drpSymbolPosition = 'after';
                    }
                }
            }
        }
        if (lastHashIndex !== eValLen) {
            if (eVal.indexOf('.') !== -1) {
                newObj.fd_drpDecimal = commonFunctions.countDecimals(eVal);
                var appendVal = eVal.split('.');
                var afZero = appendVal[appendVal.length - 1];
                var tInd = afZero.lastIndexOf('0');
                if (tInd == -1 && afZero.length == 0) {
                    newObj.fd_drpSymbol = '.';
                    newObj.fd_drpSymbolPosition = 'after';
                } else {
                    if (tInd !== afZero.length - 1) {
                        var symb = afZero.replace(/\./g, "").replace(/[0]/g, "");
                        newObj.fd_drpSymbol = symb;
                        newObj.fd_drpSymbolPosition = 'after';
                    }
                }


            }
        }
        if (lastZeroIndex == eValLen) {
            newObj.ZeroLast = true;
        }
        if (commaIndex !== -1) {
            newObj.fd_thousandsSeparator = 'thousands';
        }
        ctrls.grid.jqxGrid('setcolumnproperty', col, 'cellsrenderer', function (row, columnfield, value, defaulthtml, columnproperties, rowdata) {
            if (value !== '') {
                if (row == -1) {
                    return customCellRenderer(value, columnproperties);
                } else {
                    if (newObj.fd_drpDecimal) {
                        var edVal = $.jqx.dataFormat.formatnumber(value, 'd' + newObj.fd_drpDecimal);
                    } else {
                        if (value !== 0) {
                            var edVal = $.jqx.dataFormat.formatnumber(value, 'd' + 0);
                        } else {
                            if (newObj.ZeroLast == true) {
                                var edVal = value;
                            } else {
                                if (newObj.fd_drpSymbol === undefined) {
                                    return '';
                                } else {
                                    var edVal = value;
                                }
                            }
                        }
                    }
                }
                if (!newObj.fd_thousandsSeparator || newObj.fd_thousandsSeparator !== "thousands") {
                    edVal = commonFunctions.numberWithOutCommas(edVal);
                } else {
                    edVal = commonFunctions.numberWithCommas(edVal);
                }
                if ((value ? value < 0 ? -1 : 1 : 0) < 0 && newObj.fd_drpNegative === 'withoutSign') {
                    edVal = '(' + commonFunctions.numberWithOutNegSign(edVal) + ')';
                }
                if (newObj.fd_drpSymbolPosition === 'before') {
                    edVal = newObj.fd_drpSymbol + edVal;
                    return customCellRenderer(edVal, columnproperties);
                } else if (newObj.fd_drpSymbolPosition === 'after') {
                    //edVal = edVal + newObj.fd_drpSymbol;
                    return customCellRenderer(edVal, columnproperties);
                } else {
                    return customCellRenderer(edVal, columnproperties);
                }

            }

        });
    }
    /* Sets the custom string format */
    var _setCustomString = function (ctrls, col, formValues) {
        var newObj = formValues;
        var eVal = newObj.fd_txtCustomCode;
        if (eVal.indexOf('@') !== -1) {
            eVal = eVal.split("").reverse().join("");
        }

        ctrls.grid.jqxGrid('setcolumnproperty', col, 'cellsrenderer', function (row, columnfield, value, defaulthtml, columnproperties, rowdata) {
            var valLen = value.length;

            if (eVal.indexOf('@') !== -1) {
                var value = value.split("").reverse().join("");
                var ix = 0;
                var newVal = eVal.replace(/@/g, function () {
                    var newRep = value[ix++];
                    if (ix == 0) ix = 0;
                    return (newRep ? newRep : '');
                });
                newVal = newVal.split("").reverse().join("");
                return customCellRenderer(newVal, columnproperties);
            } else {
                if (eVal === '>') {
                    value = value.toUpperCase();
                    return customCellRenderer(value, columnproperties);
                } else if (eVal === '<') {
                    value = value.toLowerCase();
                    return customCellRenderer(value, columnproperties);
                } else {
                    return customCellRenderer(value, columnproperties);
                }
            }


            /*
            var edVal = $.jqx.dataFormat.formatnumber(value, 'd' + newObj.fd_drpDecimal);
            if (!newObj.fd_thousandsSeparator || newObj.fd_thousandsSeparator !== "thousands") {
                edVal = numberWithOutCommas(edVal);
            }
            if (Math.sign(value) < 0 && newObj.fd_drpNegative === 'withoutSign') {
                edVal = '(' + numberWithOutNegSign(edVal) + ')';
            }


            if (newObj.fd_drpSymbolPosition === 'before') {
                return newObj.fd_drpSymbol + edVal;
            } else if (newObj.fd_drpSymbolPosition === 'after') {
                return edVal + newObj.fd_drpSymbol;
            } else {
                return edVal;
            }*/
        });
    }

    var _setLowerCase = function (ctrls, col) {
        var rows = ctrls.grid.jqxGrid('getrows');
        var rowCount = rows.length;
        for (var i = 0; i < rows.length; i++) {
            var value = ctrls.grid.jqxGrid('getcellvalue', i, col);
            if (value) {
                value = value.toLowerCase();
            }
            ctrls.grid.jqxGrid('setcellvalue', i, col, value);
        }
    }
    var _setGeneralNumber = function (ctrls, col) {
        ctrls.grid.jqxGrid('setcolumnproperty', col, 'cellsrenderer', function (row, columnfield, value, defaulthtml, columnproperties, rowdata) {
            var editedval = value;
            return customCellRenderer(editedval, columnproperties);
        });

    };

    var _setCurrency = function (ctrls, col, formValues) {
        var newObj = formValues;
        var column = $("#grid").jqxGrid('getcolumn', col);
        ctrls.grid.jqxGrid('setcolumnproperty', col, 'cellsrenderer', function (row, columnfield, value, defaulthtml, columnproperties, rowdata) {
            if (value !== '') {
                if (row == -1) {
                    return customCellRenderer(value, columnproperties);
                } else {
                    var edVal = $.jqx.dataFormat.formatnumber(value, 'd' + newObj.fd_drpDecimal);
                }

            } else {
                return customCellRenderer(value, columnproperties);
            }

            if (!newObj.fd_thousandsSeparator || newObj.fd_thousandsSeparator !== "thousands") {
                edVal = commonFunctions.numberWithOutCommas(edVal);
            } else {
                edVal = commonFunctions.numberWithCommas(edVal);
            }
            if ((value ? value < 0 ? -1 : 1 : 0) < 0 && newObj.fd_drpNegative === 'withoutSign') {
                edVal = '(' + commonFunctions.numberWithOutNegSign(edVal) + ')';
            }

            if (newObj.fd_drpSymbolPosition === 'before') {
                edVal = newObj.fd_drpSymbol + edVal;
                return customCellRenderer(edVal, columnproperties);
            } else {
                edVal = edVal + newObj.fd_drpSymbol;
                return customCellRenderer(edVal, columnproperties);
            }
        });

    };

    var _setFixed = function (ctrls, col, formValues) {
        var newObj = formValues;
        ctrls.grid.jqxGrid('setcolumnproperty', col, 'cellsrenderer', function (row, columnfield, value, defaulthtml, columnproperties, rowdata) {
            if (value !== '') {

                if (row == -1) {
                    return customCellRenderer(value, columnproperties);
                } else {
                    var edVal = $.jqx.dataFormat.formatnumber(value, 'd' + newObj.fd_drpDecimal);
                }


            } else {
                return customCellRenderer(value, columnproperties);
            }

            if (!newObj.fd_thousandsSeparator || newObj.fd_thousandsSeparator !== "thousands") {
                edVal = commonFunctions.numberWithOutCommas(edVal);
            } else {
                edVal = commonFunctions.numberWithCommas(edVal);
            }
            if ((value ? value < 0 ? -1 : 1 : 0) < 0 && newObj.fd_drpNegative === 'withoutSign') {
                edVal = '(' + commonFunctions.numberWithOutNegSign(edVal) + ')';
            }
            return customCellRenderer(edVal, columnproperties);
        });

    };

    var _setPercent = function (ctrls, col, formValues) {
        var newObj = formValues;
        var column = $("#grid").jqxGrid('getcolumn', col);

        ctrls.grid.jqxGrid('setcolumnproperty', col, 'cellsrenderer', function (row, columnfield, value, defaulthtml, columnproperties, rowdata) {

            if (value !== '') {

                if (row == -1) {
                    return customCellRenderer(value, columnproperties);
                } else {
                    value = (value * 100);
                    var edVal = $.jqx.dataFormat.formatnumber(value, 'd' + newObj.fd_drpDecimal);
                }


            } else {
                return customCellRenderer(value, columnproperties);
            }

            if (!newObj.fd_thousandsSeparator || newObj.fd_thousandsSeparator !== "thousands") {
                edVal = commonFunctions.numberWithOutCommas(edVal);
            } else {
                edVal = commonFunctions.numberWithCommas(edVal);
            }

            if ((value ? value < 0 ? -1 : 1 : 0) < 0 && newObj.fd_drpNegative === 'withoutSign') {
                edVal = '(' + commonFunctions.numberWithOutNegSign(edVal) + ')';
            }

            if (newObj.fd_drpSymbolPosition === 'before') {
                edVal = '%' + edVal;
                return customCellRenderer(edVal, columnproperties);
            } else {
                edVal = edVal + '%';
                return customCellRenderer(edVal, columnproperties);
            }

        });
    };

    var _setScientific = function (ctrls, col, formValues) {
        var newObj = formValues;
        var column = $("#grid").jqxGrid('getcolumn', col);

        ctrls.grid.jqxGrid('setcolumnproperty', col, 'cellsrenderer', function (row, columnfield, value, defaulthtml, columnproperties, rowdata) {
            var v;
            if (value !== '') {
                if (row == -1) {
                    return customCellRenderer(value, columnproperties);
                } else {
                    if ($.isNumeric(value)) {
                        v = value.toExponential(newObj.fd_drpDecimal);
                        //v = value.toFixed(newObj.fd_drpDecimal);
                        //v = v * 1;
                    } else {
                        v = value ? parseFloat(value.replace(/,/g, '')) : '';
                        v = v.toExponential(newObj.fd_drpDecimal);
                    }
                }
            } else {
                return customCellRenderer(value, columnproperties);
            }
            var edVal = v;
            return customCellRenderer(edVal, columnproperties);
        });
    };

    var _setFormatDataObj = function (ctrls) {
        _currentFormatDataSetting.elName = CustomJQX.columnheadercell;
        _currentFormatDataSetting.formatType = ctrls.fd_drpFormat.jqxDropDownList('getSelectedItem').value;
        if (ctrls.fd_formatTypeParam !== '') {
            _currentFormatDataSetting.formValues = _getFormKV(ctrls.fd_formatTypeParam);
        }
        if ($(".ui-dform-text").parents("#frm_formattype").length == 1) {
            var tempVal = $('#fd_txtCustomCode').val();
            if (tempVal !== undefined) {
                _currentFormatDataSetting.custCode = commonFunctions.sanitize(tempVal);
            }

        }
        if (ctrls.fd_txtFormatCode.parents("#row_customCode").length == 1) {
            var tempVal = $('#fd_txtCustomCode').val();
            if (tempVal !== undefined) {
                _currentFormatDataSetting.custCode = commonFunctions.sanitize(tempVal);
            }
        }
        if ($(".ui-dform-text").parents("#frm_formattype").length < 1 && ctrls.fd_txtFormatCode.parents("#row_customCode").length < 1) {
            delete _currentFormatDataSetting.custCode;
        }

    }
    /* Sets the custom state object for format data column */
    var _saveFormatDataCustomState = function (targetColumn) {
        var customState = CustomJQX.getCustomSaveStateObj();
        var fdArr = customState.customJqxState.formatData;
        var hIndex;
        if (/*@cc_on!@*/false || !!document.documentMode) {
            hIndex = fdArr.indexOf(fdArr.filter(function (newobj) { return newobj.elName === targetColumn; })[0]);
        } else {
            hIndex = fdArr.findIndex(function (newobj) { return newobj.elName === targetColumn; });
        }
        if (hIndex === -1) {
            _currentFormatDataSetting.elName = targetColumn;
            customState.customJqxState.formatData.push(_currentFormatDataSetting);
        } else {
            if (_currentFormatDataSetting['formatType'] === 'numberUnformatted' || _currentFormatDataSetting['formatType'] === 'dateUnformatted' || _currentFormatDataSetting['formatType'] === 'stringUnformatted') {
                customState.customJqxState.formatData.splice($.inArray(fdArr[hIndex], fdArr), 1);
            } else {
                fdArr[hIndex].formatType = _currentFormatDataSetting.formatType;
                fdArr[hIndex].formValues = _currentFormatDataSetting.formValues;
                if (_currentFormatDataSetting.custCode !== undefined) {
                    fdArr[hIndex].custCode = _currentFormatDataSetting.custCode;
                }
            }

        }
        _currentFormatDataSetting = {};
        CustomJQX.setCustomSaveStateObj(customState);


    }

    var _setCustomDateFormat = function (format) {
        format = format.replace(/m/g, 'M');
        format = format.replace(/:mm/i, ":mm");
        format = format.replace(/:m/i, ":m");
        format = format.replace(/D/g, 'd');
        var result = format.replace(/Y/g, 'y');
        return result;
    }

    var _setMomentDateFormat = function (format) {
        format = format.replace(/m/g, 'M');
        // format = format.replace(/d/g, 'D');
        format = format.replace(/tt/ig, 'A');
        var result = format.replace(/y/g, 'Y');
        return result;
    }

    var _getFormKV = function (frm) {
        var dataObj = frm.serializeArray();
        var newObj = dataObj.reduce(function (obj, item) {
            obj[item.name] = item.value; return obj;
        }, {});
        return newObj;
    }

    var setFormattedData = function (ctrls, arr) {
        ctrls.grid.jqxGrid('beginupdate');
        $.each(arr, function (index, value) {
            _currentFormatDataSetting = {};
            _currentFormatDataSetting = value;
            _setFormattedColumn(ctrls, _currentFormatDataSetting.elName);

        });
        ctrls.grid.jqxGrid('endupdate');
    };

    /* Call the copy Format Data box function and attach events */
    var callCopyFormatBox = function (ctrls) {
        _createElementCopyFormat(ctrls);
        // _addEventListenerFormatData(ctrls);
    }
    /* Create copy format box */
    var _createElementCopyFormat = function (ctrls) {
        var jqxWidget = ctrls.copyFormatPopup;
        var offset = jqxWidget.offset();
        ctrls.createCopyFormat.jqxWindow({
            maxHeight: 400, maxWidth: 300, minHeight: 30, minWidth: 300, height: 300, width: 300,
            resizable: false, isModal: true, autoOpen: false, modalOpacity: 0.2,
            cancelButton: ctrls.cf_cancel,
            initContent: function () {
                ctrls.cf_ok.jqxButton({
                    width: '65px'
                });
                ctrls.cf_cancel.jqxButton({
                    width: '65px'
                });
                ctrls.cf_listcolumns.jqxListBox({
                    valueMember: "id", width: '200px', height: '170px'
                });

            }
        });

    }
    /* Open CopyFormat Window */
    var _openCopyFormatWindow = function (ctrls) {
        var _reportcolumns = CustomJQX.getreportColumns();
        var customState = CustomJQX.getCustomSaveStateObj();
        var columnType = '';

        $.each(_reportcolumns, function (i, l) {
            if (l.datafield === CustomJQX.columnheadercell) {
                l.type === 'float' ? l.type = 'number' : l.type = l.type;
                columnType = l.type;
            }
        });
        var targetColList = $.map(_reportcolumns, function (value, index) {
            value.type === 'float' ? value.type = 'number' : value.type = value.type;
            if (value.type == columnType) {
                if (value.datafield !== CustomJQX.columnheadercell) {
                    var fIndex;
                    if (/*@cc_on!@*/false || !!document.documentMode) {
                        fIndex = customState.customJqxState.deletecolumns.indexOf(customState.customJqxState.deletecolumns.filter(function (t) { return t.datafield === value.datafield; })[0]);
                    } else {
                        fIndex = customState.customJqxState.deletecolumns.findIndex(function (t) { return t.datafield === value.datafield; });
                    }
                    if (fIndex == -1) {
                        return value;
                    }
                }

            }
        });
        ctrls.cf_listcolumns.jqxListBox({
            source: targetColList, displayMember: 'displaytext', valueMember: "datafield", multipleextended: "true", width: '200px', height: '170px'
        });
        ctrls.createCopyFormat.jqxWindow('open');
    }

    var _copyFormat = function (ctrls) {
        var targetColumns = ctrls.cf_listcolumns.jqxListBox('getSelectedItems');
        var srcColumn = CustomJQX.columnheadercell;
        var _customState = CustomJQX.getCustomSaveStateObj();
        var formatDataArr = _customState.customJqxState.formatData;
        var hIndex;
        if (/*@cc_on!@*/false || !!document.documentMode) {
            hIndex = formatDataArr.indexOf(formatDataArr.filter(function (newobj) { return newobj.elName === srcColumn; })[0]);
        } else {
            hIndex = formatDataArr.findIndex(function (newobj) { return newobj.elName === srcColumn; });
        }
        if (hIndex !== -1) {
            _currentFormatDataSetting = {};
            for (var index = 0; index < targetColumns.length; index++) {
                _currentFormatDataSetting.formatType = formatDataArr[hIndex].formatType;
                _currentFormatDataSetting.formValues = formatDataArr[hIndex].formValues;
                _currentFormatDataSetting.custCode = formatDataArr[hIndex].custCode;
                let newTargetCol = $.extend({}, _currentFormatDataSetting);
                newTargetCol.elName = targetColumns[index].originalItem.datafield;
                _setFormattedColumn(ctrls, newTargetCol.elName);
                _saveFormatDataCustomState(newTargetCol.elName);
            }
        }
    }

    var validateFD = function (ctrls) {
        var status = true;
        if ($('#fd_txtCustomCode').parents("#frm_formattype").length == 1) {
            var valCustomCode = $('#fd_txtCustomCode').val();
            if (valCustomCode !== '') {
                var dt = columnDataType;
                switch (dt) {
                    case 'date':
                        status = _customDateValidator(dt, valCustomCode);
                        break;
                    case 'number':
                        status = _customNumberValidator(dt, valCustomCode);
                        break;
                    case 'string':
                        status = _customStringValidator(dt, valCustomCode);
                        break;
                }
                if (status == false) {
                    $('#errformattxt').html('Enter correct format!').show();
                } else {
                    $('#errformattxt').html('').hide();
                }
                return status;
            } else {
                $('#errformattxt').html('All fields are mandatory.').show();
                return false;
            }
        } else {
            $('#errformattxt').html('').hide();
            return true;
        }
    }

    var _customDateValidator = function (dt, val) {
        dateRegx = /[^mdyhmst:,\/ ]/i;
        var isSplChar = dateRegx.test(val);
        if (!isSplChar) {
            return true;
        } else {
            return false;
        }
    }

    var _customStringValidator = function (dt, val) {
        stringRegx = /[^@)(><-]/i;
        var isSplChar = stringRegx.test(val);
        if (!isSplChar) {
            return true;
        } else {
            return false;
        }
    }

    var _customNumberValidator = function (dt, val) {
        numRegx = /[^#$\.0,]/i;
        var isSplChar = numRegx.test(val);
        if (!isSplChar) {
            return true;
        } else {
            return false;
        }
    }

    var setDoNotRepeat = function (ctrls, arr, groupArr) {
        $.each(arr, function (index, value) {
            var gArrIndex;
            if (/*@cc_on!@*/false || !!document.documentMode) {
                gArrIndex = groupArr.indexOf(groupArr.filter(function (newobj) { return newobj.title === value.elName; })[0]);
            } else {
                gArrIndex = groupArr.findIndex(function (newobj) { return newobj.title === value.elName; });
            }

            if (gArrIndex == -1) {
                _setUnsetDNRV(ctrls, value.elName, value.notRepeat);
            }
        });
    }

    var _doNotRepeatValues = function (ctrls) {

        var rows = ctrls.grid.jqxGrid('getrows');
        var rowCount = rows.length;

        var selectedColumn = CustomJQX.columnheadercell;
        var customState = CustomJQX.getCustomSaveStateObj();
        var DNRArr = customState.customJqxState.doNotRepeat;
        var DNRIndex;
        if (/*@cc_on!@*/false || !!document.documentMode) {
            DNRIndex = DNRArr.indexOf(DNRArr.filter(function (newobj) { return newobj.elName === selectedColumn; })[0]);
        } else {
            DNRIndex = DNRArr.findIndex(function (newobj) { return newobj.elName === selectedColumn; });
        }
        var obj = {};
        if (DNRIndex == -1) {
            _setUnsetDNRV(ctrls, selectedColumn, true);
            ctrls.lnkDoNotRepeat.html('Repeat Values')
            obj.elName = CustomJQX.columnheadercell;
            obj.notRepeat = true;
            customState.customJqxState.doNotRepeat.push(obj);
        }
        else {
            if (DNRArr[DNRIndex].notRepeat === true) {
                _setUnsetDNRV(ctrls, selectedColumn, false);
                ctrls.lnkDoNotRepeat.html('Do Not Repeat Values');
                DNRArr[DNRIndex].notRepeat = false;
            } else {
                _setUnsetDNRV(ctrls, selectedColumn, true);
                ctrls.lnkDoNotRepeat.html('Repeat Values')
                DNRArr[DNRIndex].notRepeat = true;
            }
        }
        CustomJQX.setCustomSaveStateObj(customState);
    }

    /**
     * Enables or disables do-not-repeat for a column
     * @param {any} ctrls Controls
     * @param {string} col datafield
     * @param {bool} flg true to enable do-not-releat, false to disable
     */
    var _setUnsetDNRV = function (ctrls, col, flg) {
        var preValue = '';
        var custClass, existingClass = '';
        var _reportcolumns = CustomJQX.getreportColumns();
        var columnType = ''
        $.each(_reportcolumns, function (i, l) {
            if (l.datafield === col) {
                columnType = l.type;
            }
        });
        var _customState = CustomJQX.getCustomSaveStateObj();
        var colFormat = _customState.customJqxState.format;
        var colFormatIndex;
        if (/*@cc_on!@*/false || !!document.documentMode) {
            colFormatIndex = colFormat.indexOf(colFormat.filter(function (newobj) { return newobj.elName === col; })[0]);
        } else {
            colFormatIndex = colFormat.findIndex(function (newobj) { return newobj.elName === col; });
        }
        if (colFormatIndex !== -1) {
            existingClass = colFormat[colFormatIndex].className;
        }
        // console.log(existingClass);
        if (flg == true) {
            // ctrls.grid.jqxGrid('setcolumnproperty', col, 'cellsrenderer', function (row, columnfield, value, defaulthtml, columnproperties,rowdata) {

            ctrls.grid.jqxGrid('setcolumnproperty', col, 'cellclassname', function (row, columnfield, value, columnproperties, rowdata) {
                if (columnType === 'date') {
                    value = subModuleG.getFormattedDate(value)
                }
                if (preValue === value && row !== -1) {
                    subModuleG.objfontcellclass = {};
                    subModuleG.objfontcellclass["datafield"] = col;
                    subModuleG.objfontcellclass["title"] = col;
                    subModuleG.objfontcellclass["value"] = value;
                    subModuleG.objfontcellclass["valuebydatafield"] = value;
                    custClass = subModuleG._getFontcellclass(subModuleG.objfontcellclass, true, rowdata);
                    if (custClass !== undefined) {
                        custClass = " hideRepeat " + custClass;
                    } else {
                        custClass = " hideRepeat " + existingClass;
                    }


                } else {

                    preValue = value;
                    subModuleG.objfontcellclass = {};
                    subModuleG.objfontcellclass["datafield"] = col;
                    subModuleG.objfontcellclass["title"] = col;
                    subModuleG.objfontcellclass["value"] = value;
                    subModuleG.objfontcellclass["valuebydatafield"] = value;
                    custClass = subModuleG._getFontcellclass(subModuleG.objfontcellclass, true, rowdata);
                    if (custClass === undefined) {
                        custClass = existingClass;
                    }
                }
                return custClass;

            });

            preValue = '';
        } else {
            ctrls.grid.jqxGrid('setcolumnproperty', col, 'cellclassname', function (row, columnfield, value, columnproperties, rowdata, defaulthtml) {
                if (columnType === 'date') {
                    value = subModuleG.getFormattedDate(value)
                }

                subModuleG.objfontcellclass = {};
                subModuleG.objfontcellclass["datafield"] = col;
                subModuleG.objfontcellclass["title"] = col;
                subModuleG.objfontcellclass["value"] = value;
                subModuleG.objfontcellclass["valuebydatafield"] = value;
                custClass = subModuleG._getFontcellclass(subModuleG.objfontcellclass, true, rowdata);
                if (custClass !== undefined) {
                    custClass = custClass.replace("hideRepeat", "");
                } else {
                    custClass = existingClass || '';
                }
                return custClass;
            });
        }

        //  subModuleG._applyconditionformat(ctrls);
    }

    /* Call the created page break box function and attach events */
    var callPageBreakBox = function (ctrls) {
        _createElementPageBreak(ctrls);
    }
    /* Create Page Break box */
    var _createElementPageBreak = function (ctrls) {
        var jqxWidget = ctrls.pagebreakPopup;
        var offset = jqxWidget.offset();
        ctrls.pagebreak_innerPopup.jqxWindow({
            maxHeight: 400, maxWidth: 350, minHeight: 100, height: 'auto', width: 350,
            resizable: false, isModal: true, autoOpen: false, modalOpacity: 0.2,
            cancelButton: ctrls.pb_btncancel,
            initContent: function () {
                ctrls.pb_btnok.jqxButton({ width: '65px' });
                ctrls.pb_btncancel.jqxButton({ width: '65px' });
                ctrls.pb_txtpagebreak.jqxInput({ placeHolder: "Enter Value", height: 32, width: 150, minLength: 1, maxLength: 3 });
            }
        });


    }
    /* Open Page Break Window */
    var _openPageBreakWindow = function (ctrls) {
        var _customState = CustomJQX.getCustomSaveStateObj();
        ctrls.pagebreak_innerPopup.jqxWindow('open');
        $('#errmsg_pb').html('').hide();
        ctrls.pb_txtpagebreak.val('');
        var pgbreak = _customState.customJqxState.pageBreak;
        if (pgbreak !== '') {
            ctrls.pb_txtpagebreak.val(pgbreak)
        }
    }

    var _applyPageBreak = function (ctrls) {

        ctrls.grid.jqxGrid('cleargroups');
        var pagebreakval = ctrls.pb_txtpagebreak.jqxInput('val');
        var _customState = CustomJQX.getCustomSaveStateObj();
        if ($.isNumeric(pagebreakval)) {
            if (pagebreakval !== '' && pagebreakval !== '0') {
                _customState.customJqxState.pageBreak = pagebreakval;
            } else {
                var pagesize = CustomJQX.getBasePageSize()
                _customState.customJqxState.pageBreak = pagesize;
            }

        }
        subModuleG.applyfilterconditions(ctrls);
        ctrls.grid.jqxGrid('updatepagerdetails');
        subModuleJ.setTableHeaderAggr();
        ctrls.grid.jqxGrid('hideloadelement');
    }

    ///// Aggregation ///////
    var _addEventListenersaggregation = function (ctrls) {
        //Close event
        ctrls.ag_popup.on('close', function (event) {
            displayEventaggregate(event, ctrls);
        });
        //Dragstarted event
        ctrls.ag_popup.on('moved', function (event) {
            displayEventaggregate(event, ctrls);
        });
        //Open event
        ctrls.ag_popup.on('open', function (event) {
            displayEventaggregate(event, ctrls);
        });
    }

    var displayEventaggregate = function (event, ctrls) {

        if (event.type === 'moved') {
        }
        if (event.type === 'close') {
            if (event.args.dialogResult.OK) {

            } else if (event.args.dialogResult.Cancel) {
            } else {
            }
        }
    }

    var _createaggregationelements = function (ctrls) {
        var _customState = CustomJQX.getCustomSaveStateObj();
        var aggrArr = _customState.customJqxState.aggregation;
        var aggIndex;
        if (/*@cc_on!@*/false || !!document.documentMode) {
            aggIndex = aggrArr.indexOf(aggrArr.filter(function (newobj) { return newobj.elName === CustomJQX.columnheadercell; })[0]);
        } else {
            aggIndex = aggrArr.findIndex(function (newobj) { return newobj.elName === CustomJQX.columnheadercell; });
        }

        if (aggIndex == -1) {
            $("#divagRuntimecontrols").html('');
            _agcountelements.push(0);
            _createaghtml(0, ctrls);
        } else {
            $("#divagRuntimecontrols").html('');
            var aggregateBy = aggrArr[aggIndex].aggregateBy;
            $.each(aggregateBy, function (index, value) {
                _agcountelements.push(index);
                _createaghtml(index, ctrls, value);
            });
        }
        $('#agpopuperrormessage').hide().html('');
        ctrls.ag_popup.jqxWindow({ position: 'center' });
    };

    var _createaghtml = function (id, ctrls, value) {
        var _reportcolumns = CustomJQX.getreportColumns();
        var columnType = ''
        var weightedCol = [];
        var currColName = '';
        $.each(_reportcolumns, function (i, l) {
            if (l.datafield === CustomJQX.columnheadercell) {
                columnType = l.type;
                currColName = l.displaytext;
            }
            if (l.type === 'number' || l.type === 'float') {
                weightedCol.push(l);
            }
        });

        var agruntimediv = $("#divagRuntimecontrols");
        $("#divagcloumnname").html('<strong>' + currColName + '<strong>');
        var straghtml = "";
        straghtml = '<div class="block-aggregation-' + id + '"><div class="deleteAggrRow"><a data-id="' + id + '" href="javascript:void(0)" id="hrefdeletaggregate' + id + '">Delete Aggregation</a></div>';
        straghtml += '<div style="margin-top:5px;">';
        straghtml += '<div class="cdf_height" id="divselectfunction' + id + '">';
        //        straghtml += '<div class="ag_borderclass" style="padding:10px 5px;"><div class="cdf_floatleft" style="width:120px;"><label class="lbl_controls">Select Function:</label></div><div style="float:left;" id="jqxagfunctiondropdown' + id + '"></div><div style="float:left;width:100px;padding-left:10px;"><label class="lbl_controls">Sort Direction:</label></div><div class="drp-sort" style="float:left;" id="jqxagsortdropdown' + id + '"></div><div id="divweightedavg' + id + '" style="padding-top:5px; clear:both; display:none"><div class="cdf_floatleft" style="width:120px;"><label class="lbl_controls">Select Column:</label></div><div style="float:left;" id="jqxagwavgdropdown' + id + '"></div></div><div id="divquartile' + id + '" style="padding-top:5px; clear:both; display:none"><div class="cdf_floatleft" style="width:120px;">Select Quartile:</div><div style="float:left;" id="jqxagquartiledropdown' + id + '"></div></div></div></div>';
        straghtml += '<div class="ag_borderclass" style="padding:10px 5px;"><div class="cdf_floatleft" style="width:120px;"><label class="lbl_controls">Select Function:</label></div><div style="float:left;" id="jqxagfunctiondropdown' + id + '"></div><div id="divweightedavg' + id + '" style="padding-top:5px; clear:both; display:none"><div class="cdf_floatleft" style="width:120px;"><label class="lbl_controls">Select Weight:</label></div><div style="float:left;" id="jqxagwavgdropdown' + id + '"></div></div><div id="divquartile' + id + '" style="padding-top:5px; clear:both; display:none"><div class="cdf_floatleft" style="width:120px;">Select Quartile:</div><div style="float:left;" id="jqxagquartiledropdown' + id + '"></div></div></div></div>';
        //straghtml += '<div class="cdf_height ag_borderclass" style="height: 100px; margin-top:10px;padding:0px 5px;" id="divaggregateon' + id + '"><label class="lbl_controls">Aggregate on:</label><div><div><div id="jqxagchktable' + id + '" style="float:left">table level</div><div><div id="jqxagtableheader' + id + '" style="float:left">header</div><div id="jqxagtablefooter' + id + '">footer</div></div></div>';
        straghtml += '<div class="cdf_height ag_borderclass" style="height: 75px; margin-top:10px;padding:0px 5px;" id="divaggregateon' + id + '"><label class="lbl_controls">Aggregate on:</label><div><div><div id="jqxagchktable' + id + '" style="float:left">table level</div><div id="jqxagtableheader' + id + '" style="float:left; display:none">header</div><div style="display:none" id="jqxagtablefooter' + id + '" >footer</div></div>';
        straghtml += '<div><div id="jqxagchkgroup' + id + '"  style="float:left">group level</div><div id="jqxaggroupdropdown' + id + '" style="float:left; display:none"></div><div id="jqxaggroupheader' + id + '" style="float:left; display:none">header</div><div style="display:none" id="jqxaggroupfooter' + id + '" >footer</div></div></div></div>';
        straghtml += '<div class="cdf_height ag_borderclass" id="divagsum' + id + '" style="margin-top:10px;padding:5px 5px;" ><div class="cdf_floatleft" style="padding-left:5px;" id="divagtotalsum' + id + '"></div><div class="cdf_floatleft" id="divagtotalsumvalue' + id + '"></div>';
        straghtml += '<div style="float:right; width:60%"><div style="float:left;padding-top:6px;margin-left: 40px;" class="lbl_controls"> Enter Label:</div><div style="float:left; padding-left:5px;"> <input class="label_txt" id="jqxaginputlabel' + id + '"/></div><div style="margin-top:10px"><a style="margin-left:5px;" href="javascript:void(0);" id="hrefagformat' + id + '" class="aggrformat">Format</a></div></div></div>';
        straghtml += '</div></div>';
        agruntimediv.append(straghtml);



        columnType = columnType === 'float' ? 'number' : columnType;

        var funcArr = _aggrFunction[columnType];
        $('#jqxagfunctiondropdown' + id).jqxDropDownList({
            selectedIndex: 0, height: 32, source: funcArr, displayMember: "name", valueMember: "expression", width: 160
        });
        //$('#jqxagsortdropdown' + id).jqxDropDownList({
        //    selectedIndex: 0, height: 32, source: _agsortdirection, displayMember: "Title", valueMember: "Id", width: 98
        //});
        $('#jqxagquartiledropdown' + id).jqxDropDownList({
            selectedIndex: 0, height: 32, source: _agQuartile, displayMember: "label", valueMember: "value", width: 160, disabled: true
        });
        $('#jqxagwavgdropdown' + id).jqxDropDownList({
            selectedIndex: 0, height: 32, source: weightedCol, displayMember: "displaytext", valueMember: "datafield", width: 160, disabled: true
        });

        // create checkbox table level
        $('#jqxagchktable' + id).jqxCheckBox({ width: 120, height: 25, checked: true });
        // create jqxRadioButton.
        //  $('#jqxagtableheader' + id).jqxRadioButton({ groupName: "table" + id, width: 70, height: 25 });
        //    $('#jqxagtablefooter' + id).jqxRadioButton({ groupName: "table" + id, width: 70, height: 25, checked: true });
        // create jqxCheckBox.
        $('#jqxagchkgroup' + id).jqxCheckBox({ checked: false, width: 120, height: 25 });

        $('#jqxaggroupdropdown' + id).jqxDropDownList({
            selectedIndex: 0, source: _agsortdirection, displayMember: "Title", valueMember: "Id", height: 32, width: 98
            //selectedIndex: 0, source: _aggrouplevel, displayMember: "Title", valueMember: "Id", height: 32, width: 98
        });
        // create jqxRadioButton.
        $('#jqxaggroupheader' + id).jqxRadioButton({ groupName: "group" + id, width: 70, height: 25 });
        $('#jqxaggroupfooter' + id).jqxRadioButton({ groupName: "group" + id, width: 70, height: 25, checked: true });
        $('#jqxagtableheader' + id).jqxRadioButton({ groupName: "table" + id, width: 70, height: 25 });
        $('#jqxagtablefooter' + id).jqxRadioButton({ groupName: "table" + id, width: 70, height: 25, checked: true });

        $('#divagtotalsumvalue' + id).html('');
        $("#jqxaginputlabel" + id).jqxInput({ width: '150px', height: 32 });
        $("#jqxaginputlabel" + id).val($('#jqxagfunctiondropdown' + id).jqxDropDownList('getSelectedItem').value);
        // If values present in object
        if (value) {
            $('#jqxagfunctiondropdown' + id).jqxDropDownList('val', value.func);
            //$('#jqxagsortdropdown' + id).jqxDropDownList('val', value.sorting);
            //$('#jqxagsortdropdown' + id).jqxDropDownList('disabled', value.sortDisabled);
            if (value.quartile && value.quartile !== '') {
                $('#divquartile' + id).show();
                $('#jqxagquartiledropdown' + id).jqxDropDownList({ disabled: false });
                $('#jqxagquartiledropdown' + id).jqxDropDownList('val', value.quartile);
            }
            if (value.avgCompareColumn && value.avgCompareColumn !== '') {
                $('#divweightedavg' + id).show();
                $('#jqxagwavgdropdown' + id).jqxDropDownList({ disabled: false });
                $('#jqxagwavgdropdown' + id).jqxDropDownList('val', value.avgCompareColumn);
            }
            // create checkbox table level
            $('#jqxagchktable' + id).jqxCheckBox({ checked: value.onTbl });
            // create jqxRadioButton.
            //    $('#jqxagtableheader' + id).jqxRadioButton({ checked: !value.onTblFooterPos });
            //   $('#jqxagtablefooter' + id).jqxRadioButton({ checked: value.onTblFooterPos });
            // create jqxCheckBox.
            $('#jqxagchkgroup' + id).jqxCheckBox({ checked: value.onGrp });
            $('#jqxaggroupdropdown' + id).jqxDropDownList();
            // create jqxRadioButton.
            $('#jqxaggroupheader' + id).jqxRadioButton({ checked: !value.onGrpFooterPos });
            $('#jqxaggroupfooter' + id).jqxRadioButton({ checked: value.onGrpFooterPos });

            $('#jqxagtableheader' + id).jqxRadioButton({ checked: !value.onTblFooterPos });
            $('#jqxagtablefooter' + id).jqxRadioButton({ checked: value.onTblFooterPos });

            $('#divagtotalsumvalue' + id).html('');
            $("#jqxaginputlabel" + id).val(value.label);
            if (value.format && value.format !== null) {
                aggrStyle[id] = {
                    'style': {
                        'fontfamily': value.format.style['fontfamily'],
                        'fontweight': value.format.style['fontweight'],
                        'fontstyle': value.format.style['fontstyle'],
                        'textdecorationline': value.format.style['textdecorationline'],
                        'color': value.format.style['color'],
                        'backgroundcolor': value.format.style['backgroundcolor'],
                        'fontsize': value.format.style['fontsize']
                    },
                    'applyToSrc': ''
                }
            }
            else {
                aggrStyle[id] = {
                    'style': {
                        'fontfamily': _defaultAggFontSetting['fontfamily'],
                        'fontweight': _defaultAggFontSetting['fontweight'],
                        'fontstyle': _defaultAggFontSetting['fontstyle'],
                        'textdecorationline': _defaultAggFontSetting['textdecorationline'],
                        'color': _defaultAggFontSetting['color'],
                        'backgroundcolor': _defaultAggFontSetting['backgroundcolor'],
                        'fontsize': _defaultAggFontSetting['fontsize']
                    },
                    'applyToSrc': ''
                }
            }
        }

        var tempcustomState = CustomJQX.getCustomSaveStateObj();
        var groupingArr = tempcustomState.customJqxState.sortinggrouping;
        var isGroupIndex;
        if (/*@cc_on!@*/false || !!document.documentMode) {
            isGroupIndex = groupingArr.indexOf(groupingArr.filter(function (newobj) { return newobj.isgroup === true; })[0]);
        } else {
            isGroupIndex = groupingArr.findIndex(function (newobj) { return newobj.isgroup === true; });
        }
        if (isGroupIndex !== -1) {
            //    $('#jqxagsortdropdown' + id).jqxDropDownList({ disabled: false });
            $('#jqxagchkgroup' + id).jqxCheckBox({ disabled: false });
        } else {
            //  $('#jqxagsortdropdown' + id).jqxDropDownList({ disabled: true });
            $('#jqxagchkgroup' + id).jqxCheckBox({ disabled: true });
        }


        $('#jqxagfunctiondropdown' + id).on('select', function (event) {
            //var args = event.args;
            var item = $('#jqxagfunctiondropdown' + id).jqxDropDownList('getSelectedItem').value;
            $("#jqxaginputlabel" + id).val(item);
            //var t = item + '(' + CustomJQX.columnheadercell + ')';
            //$('#divagtotalsum' + id).html(t);
            if (item == 'quartile') {
                $('#divquartile' + id).show();
                $('#jqxagquartiledropdown' + id).jqxDropDownList({ disabled: false });
            } else {
                $('#divquartile' + id).hide();
                $('#jqxagquartiledropdown' + id).jqxDropDownList({ disabled: true });
            }
            if (item == 'weightedavg') {
                $('#divweightedavg' + id).show();
                $('#jqxagwavgdropdown' + id).jqxDropDownList({ disabled: false });
            } else {
                $('#divweightedavg' + id).hide();
                $('#jqxagwavgdropdown' + id).jqxDropDownList({ disabled: true });
            }

        });

        //$('#jqxagquartiledropdown' + id).on('select', function (event) {
        //    var funcName = $('#jqxagfunctiondropdown' + id).jqxDropDownList('getSelectedItem').value;
        //    var q = $('#jqxagquartiledropdown' + id).jqxDropDownList('getSelectedItem').value;
        //    var t = funcName + '(' + CustomJQX.columnheadercell + ',' + q + ')';
        //    $('#divagtotalsum' + id).html(t);

        //});

        $('#jqxagwavgdropdown' + id).on('select', function (event) {
            var funcName = $('#jqxagfunctiondropdown' + id).jqxDropDownList('getSelectedItem').value;
            var q = $('#jqxagwavgdropdown' + id).jqxDropDownList('getSelectedItem').value;
            var t = funcName + '(' + CustomJQX.columnheadercell + ',' + q + ')';
            $('#divagtotalsum' + id).html(t);

        });

        //$('#jqxagsortdropdown' + id).on('select', function (event) {
        //    var args = event.args;
        //    var item = $('#jqxagsortdropdown' + id).jqxDropDownList('getSelectedItem').value;
        //    if (item == 'none') {
        //        $('.drp-sort').jqxDropDownList({ disabled: false });
        //        _agSortFlag = true;
        //    } else {
        //        $('.drp-sort').jqxDropDownList({ disabled: true });
        //        $('#jqxagsortdropdown' + id).jqxDropDownList({ disabled: false });
        //        _agSortFlag = false;
        //    }
        //});
        ///////////////////////////Table level
        // create jqxCheckBox.

        // bind to change event.
        $('#jqxagchkgroup' + id).bind('change', function (event) {
            var checked = event.args.checked;
            if (checked) {
                if (_agSortFlag == false) {
                    //  var currIndex = $('#jqxagsortdropdown' + id).jqxDropDownList('getSelectedIndex');
                    if (currIndex !== 0) {
                        ///    $('#jqxagsortdropdown' + id).jqxDropDownList({ disabled: false });
                    }
                } else {
                    //   $('#jqxagsortdropdown' + id).jqxDropDownList({ disabled: false });

                }
            }
            else {
                //    $('#jqxagsortdropdown' + id).jqxDropDownList({ disabled: true });
            }
        });

        $('#jqxaggroupdropdown' + id).on('select', function (event) {
            var args = event.args;
            var item = $('#jqxaggroupdropdown' + id).jqxDropDownList('getItem', args.index);
        });

        if (_agcountelements.length < 3) {
            ctrls.ag_addAggregation.show();
        } else {
            ctrls.ag_addAggregation.hide();
        }

        ////////////////// Format Style Popup/////////////
        $('#hrefagformat' + id).on('click', function (event) {
            $(this).data('clicked', true);
            _aggrStyleIndex = id;
            if (aggrStyle && aggrStyle[_aggrStyleIndex]) {
                _formatStyle("ff_aggregateformat", ctrls, aggrStyle[_aggrStyleIndex]);
            } else {
                _formatStyle("ff_aggregateformat", ctrls);
            }

        });
        ///////////////////////Delete Aggregate//////////////////
        $('#hrefdeletaggregate' + id).on('click', function (event) {
            //subModuleJ.formatStyle("ff_aggregateformat", ctrls, '');
            ctrls.ag_addAggregation.show();
            for (var i = 0; i < _agcountelements.length; i++) {
                if (_agcountelements[i] === id) {
                    _agcountelements.splice(i, 1);
                }
            }
            $('.block-aggregation-' + id).remove();
        });
    };

    var _applyAggregation = function (ctrls) {
        var aggrObj = {};
        var _customState = CustomJQX.getCustomSaveStateObj();
        var aggrArr = _customState.customJqxState.aggregation;
        var agIndex;
        if (/*@cc_on!@*/false || !!document.documentMode) {
            agIndex = aggrArr.indexOf(aggrArr.filter(function (newobj) { return newobj.elName === CustomJQX.columnheadercell; })[0]);
        } else {
            agIndex = aggrArr.findIndex(function (newobj) { return newobj.elName === CustomJQX.columnheadercell; });
        }
        if (agIndex == -1) {
            var temp = {};
            temp.elName = CustomJQX.columnheadercell;
            temp.aggregateBy = [];
            aggrObj = _getAggregateloop(temp);
            aggrObj.mode = 'custom';
            aggrArr.push(aggrObj); // saved to local custom object
        }
        else {
            aggrArr[agIndex].aggregateBy = [];
            aggrArr[agIndex] = _getAggregateloop(aggrArr[agIndex]);
            aggrObj = aggrArr[agIndex];
            aggrObj.mode = 'custom';
        }

        var tobj = {};
        tobj.elName = CustomJQX.columnheadercell;
        CustomJQX.setCustomSaveStateObj(_customState);
        _setAggregateGrid(ctrls, aggrObj);

        ctrls.grid.jqxGrid({ showstatusbar: true });
        ctrls.grid.jqxGrid('refreshdata');
        ctrls.grid.jqxGrid('renderaggregates');
        setTableHeaderAggr();
    };

    var _deleteAggregation = function (ctrls) {
        $('.modalbox').show();

        setTimeout(function () {
            var _customState = CustomJQX.getCustomSaveStateObj();
            var aggrArr = _customState.customJqxState.aggregation;

            for (var i = 0; i < aggrArr.length; i++) {
                aggrObj = aggrArr[i];
                aggrObj.aggregateBy = [];
                aggrObj = _getAggregateloop(aggrObj);
                aggrObj.mode = 'custom';
                CustomJQX.setCustomSaveStateObj(_customState);
                _setAggregateGrid(ctrls, aggrObj);
            }

            aggrArr.length = 0;

            ctrls.grid.jqxGrid('refreshdata');
            ctrls.grid.jqxGrid('renderaggregates');
            setTableHeaderAggr();
            $('.modalbox').hide();
        });
    };

    var _editGrandTotal = function (ctrls) {

        var _customState = CustomJQX.getCustomSaveStateObj();
        var grandTotalConfig = _customState.customJqxState.grandTotal || {};
        var grandTotalName = (grandTotalConfig.text === undefined || grandTotalConfig.text === null) ? 'Grand Total' : grandTotalConfig.text;
        var grandTotalFontStyle = grandTotalConfig.fontStyle;

        _currentDefaultFontSetting = $.extend({}, _defaultAggFontSetting);
        if (grandTotalFontStyle) {
            var h = grandTotalFontStyle;
            _currentGrandTotalFontSetting = {
                "fontfamily": h['fontfamily'],
                "fontweight": h['fontweight'],
                "fontstyle": h['fontstyle'],
                "textdecorationline": h['textdecorationline'],
                "backgroundcolor": h['backgroundcolor'],
                "color": h['color'],
                "fontsize": h['fontsize'],
                "applyToSrc": ''
            };
        }
        else {
            _currentGrandTotalFontSetting = $.extend({}, _defaultAggFontSetting);
        }
        ctrls.editGrandTotalPopup.css('display', 'block');
        //Initialize component
        ctrls.gt_name.jqxInput({ width: '190px', height: 32, value: grandTotalName });
        ctrls.gt_drpFont.jqxDropDownList({ source: sourcefontfamily, width: 150, height: 32, disabled: false });
        ctrls.gt_drpsize.jqxDropDownList({ source: sourcefontsize, width: 150, height: 32, disabled: false });
        $("#gt_btnSetAutoFontName").removeClass('disabledcondfont');
        $("#gt_btnSetAutoFontSize").removeClass('disabledcondfont');

        ctrls.gt_fontColor.jqxColorPicker({ colorMode: colorPickerColorMode, width: 180, height: 200 });
        ctrls.gt_backColor.jqxColorPicker({ colorMode: colorPickerColorMode, width: 180, height: 200 });
        setTimeout(function () {
            $('#dropDownButtonPopupgt_fontdropDownButton').css('z-index', 5500);
            $('#dropDownButtonPopupgt_backcdropDownButton').css('z-index', 5500);
        }, 100);
        ctrls.gt_drpFontBtn.jqxDropDownButton({ width: 150, height: 32 });
        ctrls.gt_drpFontBtn.jqxDropDownButton('setContent', _getTextElementByColor(_currentGrandTotalFontSetting['color'], 'f', ctrls));
        ctrls.gt_drpBackBtn.jqxDropDownButton({ width: 150, height: 32 });
        ctrls.gt_drpBackBtn.jqxDropDownButton('setContent', _getTextElementByColor(_currentGrandTotalFontSetting['backgroundcolor'], 'b', ctrls));
        ctrls.gt_previewbox.css({
            "font-family": _currentGrandTotalFontSetting['fontfamily'],
            "font-size": _currentGrandTotalFontSetting['fontsize'],
            "color": _currentGrandTotalFontSetting['color'],
            "background-color": _currentGrandTotalFontSetting['backgroundcolor'] == "White/Gray" ? "white" : _currentGrandTotalFontSetting['backgroundcolor'],
            "font-weight": _currentGrandTotalFontSetting['fontweight'],
            "font-style": _currentGrandTotalFontSetting['fontstyle'],
            "text-decoration-line": _currentGrandTotalFontSetting['textdecorationline']
        });
        ctrls.gt_previewbox[0].textContent = grandTotalName;

        if (_currentGrandTotalFontSetting['fontweight'] != '' && _currentGrandTotalFontSetting['fontweight'] != 'normal') {
            ctrls.gt_bold.css('background-color', '#ff7130');
            ctrls.gt_bold.css('color', '#fff');
            gtpopupboldcount = 1;
        } else {
            ctrls.gt_bold.css('background-color', '#fff');
            ctrls.gt_bold.css('color', '#333');
            gtpopupboldcount = 0;
        }

        if (_currentGrandTotalFontSetting['fontstyle'] != '' && _currentGrandTotalFontSetting['fontstyle'] != 'normal') {
            ctrls.gt_italic.css('background-color', '#ff7130');
            ctrls.gt_italic.css('color', '#fff');
            gtpopupItaliccount = 1;
        } else {
            ctrls.gt_italic.css('background-color', '#fff');
            ctrls.gt_italic.css('color', '#333');
            gtpopupItaliccount = 0;
        }

        if (_currentGrandTotalFontSetting['textdecorationline'] != '' && _currentGrandTotalFontSetting['textdecorationline'] != 'none') {
            ctrls.gt_underline.css('background-color', '#ff7130');
            ctrls.gt_underline.css('color', '#fff');
            gtpopupunderlinecount = 1;
        } else {
            ctrls.gt_underline.css('background-color', '#fff');
            ctrls.gt_underline.css('color', '#333');
            gtpopupunderlinecount = 0;
        }

        if (_currentGrandTotalFontSetting['fontfamily'] !== '') {
            ctrls.gt_drpFont.jqxDropDownList('selectItem', _currentGrandTotalFontSetting['fontfamily']);
        } else {
            ctrls.gt_drpFont.jqxDropDownList('selectItem', _defaultAggFontSetting['fontfamily']);
        }

        if (_currentGrandTotalFontSetting['fontsize'] !== '' && _currentGrandTotalFontSetting['fontsize'] !== 'inherit') {
            ctrls.gt_drpsize.jqxDropDownList('selectItem', _currentGrandTotalFontSetting['fontsize']);
        } else {
            ctrls.gt_drpsize.jqxDropDownList('selectItem', _defaultAggFontSetting['fontsize']);
        }

        if (_currentGrandTotalFontSetting['color'] !== '') {
            ctrls.gt_fontColor.jqxColorPicker('setColor', _currentGrandTotalFontSetting['color']);
        } else {
            ctrls.gt_fontColor.jqxColorPicker('setColor', _defaultAggFontSetting['color']);
        }

        if (_currentGrandTotalFontSetting['backgroundcolor'] !== '') {
            ctrls.gt_backColor.jqxColorPicker('setColor', _currentGrandTotalFontSetting['backgroundcolor'])
        } else {
            ctrls.gt_backColor.jqxColorPicker('setColor', _defaultAggFontSetting['backgroundcolor'])
        }

        ctrls.gt_innerPopup.jqxWindow('open');
    }

    var callGrandTotalBox = function (ctrls) {
        _createElementStyleGt(ctrls);
        _addEventListenerStyleGt(ctrls);
    }

    var _createElementStyleGt = function (ctrls) {
        var jqxWidget = ctrls.editGrandTotalPopup;

        var offset = jqxWidget.offset();
        ctrls.gt_innerPopup.jqxWindow({
            maxHeight: 400, maxWidth: 500, minHeight: 30, minWidth: 350, height: 390, width: 500,
            resizable: false, isModal: true, autoOpen: false, modalOpacity: 0.2,
            okButton: ctrls.gt_btnok, cancelButton: ctrls.gt_btncancel,
            initContent: function () {
                ctrls.gt_btnok.jqxButton({ width: '65px' });
                ctrls.gt_btncancel.jqxButton({ width: '65px' });
                ctrls.gt_bold.jqxButton({});
                ctrls.gt_italic.jqxButton({});
                ctrls.gt_underline.jqxButton({});
                ctrls.gt_btnok.focus();
            }
        });
    }

    var _addEventListenerStyleGt = function (ctrls) {
        //Closed event
        ctrls.gt_innerPopup.on('close', function (event) {

            setTimeout(function () {
                _displayEventStyleGt(event, ctrls);
            }, 100);

        });
        //Open event
        ctrls.gt_innerPopup.on('open', function (event) {
            //  _displayEventStyle(event);
        });
    }

    var _getAggregateloop = function (temp) {

        for (var counter = 0; counter < _agcountelements.length; counter++) {
            var intemp = {}
            var i = _agcountelements[counter];
            intemp.func = $('#jqxagfunctiondropdown' + i).jqxDropDownList('getSelectedItem').value;
            intemp.sortDisabled = false;//$('#jqxagsortdropdown' + i).jqxDropDownList('disabled');
            intemp.sorting = "none";//$('#jqxagsortdropdown' + i).jqxDropDownList('getSelectedItem').value;
            intemp.onTbl = $('#jqxagchktable' + i).jqxCheckBox('checked');
            intemp.onGrp = $('#jqxagchkgroup' + i).jqxCheckBox('checked');
            intemp.onTblFooterPos = $('#jqxagtablefooter' + i).jqxRadioButton('checked');
            intemp.onGrpFooterPos = $('#jqxaggroupfooter' + i).jqxRadioButton('checked');
            intemp.label = $('#jqxaginputlabel' + i).jqxInput('val');
            if (aggrStyle !== '' && aggrStyle[i]) {
                intemp.format = aggrStyle[i];
            }

            var onGrp = $('#jqxagchkgroup' + i).jqxCheckBox('checked');
            if (onGrp) {
                $("#grid").jqxGrid({ showgroupaggregates: true });
            } else {
                $("#grid").jqxGrid({ showgroupaggregates: false });
            }

            var groupfooter = $('#jqxaggroupfooter' + i).jqxRadioButton('checked');
            if (!groupfooter) {
                $("#grid").jqxGrid({ showgroupaggregatesheader: true });
            } else {
                $("#grid").jqxGrid({ showgroupaggregatesheader: false });
            }
            var q = $('#jqxagquartiledropdown' + i).jqxDropDownList('disabled');
            if (!q) {
                intemp.quartile = $('#jqxagquartiledropdown' + i).jqxDropDownList('getSelectedItem').value;
            } else {
                intemp.quartile = '';
            }

            var w = $('#jqxagwavgdropdown' + i).jqxDropDownList('disabled');
            if (!w) {
                intemp.avgCompareColumn = $('#jqxagwavgdropdown' + i).jqxDropDownList('getSelectedItem').value;;
            } else {
                intemp.avgCompareColumn = '';
            }
            temp.aggregateBy.push(intemp);

            //if ($('#jqxagsortdropdown' + i).jqxDropDownList('disabled') == false) {
            //    temp.sorting = $('#jqxagsortdropdown' + i).jqxDropDownList('getSelectedItem').value
            //}

        }

        return temp;

    }

    var _setAggregateGrid = function (ctrls, obj) {
        var currColType = CustomJQX.getreportColumnsType(obj.elName);
        var aggrValues = $.map(obj.aggregateBy, function (elem, index) {
            return _calcAggr(ctrls, elem, obj.elName);
        });
        ctrls.grid.jqxGrid('setcolumnproperty', obj.elName, 'aggregates', aggrValues);

        ctrls.grid.jqxGrid('setcolumnproperty', obj.elName, 'aggregatesrenderer', function (aggregates) {
            var renderstring = "";
            var i = 0;
            var aggrposition = '';

            $.each(aggregates, function (key, value) {
                if (obj && obj.aggregateBy && obj.aggregateBy.length > 0 && obj.aggregateBy[i]) {

                    var name = obj.aggregateBy[i].label !== '' ? obj.aggregateBy[i].label + ': ' : '';
                    if (obj.mode) {
                        if (obj.mode == 'default') {
                            name = '';
                        }
                    }
                    var f = obj.aggregateBy[i].format;
                    if (obj.aggregateBy[i].onTbl) {
                        if (obj.aggregateBy[i].onTblFooterPos) {
                            aggrposition = 'foot';
                        } else {
                            // aggrposition = 'head'; /// For footer agg total only
                            aggrposition = 'foot';
                        }
                    }
                    else {
                        aggrposition = 'none';
                    }
                    if (f) {
                        var StyleClass = 'style="font-family:' + f.style["fontfamily"] + '; font-size:' + f.style["fontsize"] + 'px ; font-style:' + f.style["fontstyle"] + '; font-weight:' + f.style["fontweight"] + '; color:#' + f.style["color"] + '; background-color:#' + f.style["backgroundcolor"] + '; text-decoration-line:' + f.style["textdecorationline"] + '; position: relative; height:auto; padding:1px; margin: 2px; overflow: hidden;"';
                    } else {
                        StyleClass = 'style="position: relative; height:auto; font-weight:bold; padding:1px; margin: 2px; overflow: hidden;"'
                    }
                    if (obj.aggregateBy[i].func == 'sum') {
                        if (value != null && value != undefined && !(typeof (value) === 'number' && isNaN(value))) {
                            value = _setFormattedAggrData(ctrls, obj.elName, value, currColType);
                        }
                        renderstring = '<div data-func="sum" class="' + aggrposition + '" ' + StyleClass + ' ><span class="lblaggr">' + name + '</span> ' + value + '</div>' + renderstring;
                    } else if (obj.aggregateBy[i].func == 'count' || obj.aggregateBy[i].func == 'countdistinct') {
                        renderstring = renderstring + '<div class="' + aggrposition + '" ' + StyleClass + ' ><span class="lblaggr">' + name + '</span> ' + parseInt(value) + '</div>';
                    } else {
                        if (obj.aggregateBy[i].func == 'mode' && !value) {
                            value = 'N/A';
                        } else {
                            value = _setFormattedAggrData(ctrls, obj.elName, value, currColType);
                        }
                        renderstring = renderstring + '<div class="' + aggrposition + '" ' + StyleClass + ' ><span class="lblaggr">' + name + '</span> ' + value + '</div>';
                    }
                }

                i++;
            });
            if (renderstring.indexOf('data-func="sum"') == -1) {
                renderstring = renderstring + '<div class="emptydiv"></div>';
            }
            return renderstring;
        });
    };

    var calcColWidth = function () {
        console.time('calcColWidth');

        var collength;
        var _reportcolumnsLen = CustomJQX.getreportColumnsLength();
        var visibleCols = subModuleG.getVisibleobj();
        var deletedCols = subModuleG.getDeletedColumns();
        var groups = $('#grid').jqxGrid('groups');
        if (visibleCols.length > 0) {
            collength = parseInt(_reportcolumnsLen - visibleCols.length);
        } else {
            collength = _reportcolumnsLen;
        }

        // if (deletedCols.length > 0) {
        //     collength = parseInt(collength - deletedCols.length);
        // }
        var GridWidth = $(window).width() - 30;
        if (groups.length > 0) {
            GridWidth = GridWidth - (15 * groups.length);
        }
        var colWidth = parseInt((GridWidth / parseInt(collength)));

        $('#grid').jqxGrid({ width: '99%' })
        $('#grid').jqxGrid('refresh');
        var rData = CustomJQX.getRptData();
        if (rData != undefined) {

            $("#grid").jqxGrid('beginupdate');
            $.each(rData.ColumnInformation, function (i, l) {
                var _nextwidth = colWidth;
                var cLen = parseInt(collength);
                if (cLen >= 20) {
                    _nextwidth = parseInt(colWidth) + 20;
                }
                else if (cLen < 20 && cLen > 10) {
                    if ((l.ColumnWidth * 4) > colWidth) {
                        _nextwidth = l.ColumnWidth * 2.5;
                    } else {
                        _nextwidth = parseInt(colWidth) - 1;
                    }
                }
                else if (cLen <= 10) {
                    if ((l.ColumnWidth * 4) > colWidth) {
                        _nextwidth = l.ColumnWidth * 4;
                    } else {
                        _nextwidth = parseInt(colWidth) - 3;
                    }
                }
                $('#grid').jqxGrid('setcolumnproperty', l.SqlColumnName.toLowerCase(), 'width', _nextwidth);
            });
            $("#grid").jqxGrid('endupdate');
        }

        CustomJQX.getNewColumnHeight();

        console.timeEnd('calcColWidth');
    };

    var setTableHeaderAggr = function () {
        console.time('setTableHeaderAggr');

        var currPage = $('#grid').jqxGrid('dataview').pagenum + 1;
        var lastPage = Math.ceil($('#grid').jqxGrid('dataview').totalrecords / $('#grid').jqxGrid('pagesize'));
        var sizePBStr = Object.size($('#grid').jqxGrid('pbstructure'));
        if (sizePBStr > 0) {
            lastPage = sizePBStr;
        }

        $('#grid').jqxGrid({ 'showstatusbartop': false });
        $('.jqx-grid-statusbar-top').remove();

        var footlen = $('#statusrowgrid').find('.foot').length;

        if (footlen > 0 && currPage == lastPage) {
            $('#grid').jqxGrid({ 'showstatusbar': true });
        }
        else {
            $('#grid').jqxGrid({ 'showstatusbar': false });
        }

        console.timeEnd('setTableHeaderAggr');
    };

    var _calcAggr = function (ctrls, elem, col) {
        var _reportcolumns = CustomJQX.getreportColumns();
        var columnType = '';
        $.each(_reportcolumns, function (i, l) {
            if (l.datafield === CustomJQX.columnheadercell) {
                columnType = l.type;
            }
        });
        var type = elem.func;
        var lbl = elem.label;
        var agVal, tObj = {};
        switch (type) {
            case 'min':
                if (columnType == 'date') {
                    tObj[lbl] = function (aggregatedValue, currentValue, column, record, level, outputArr) {
                        if (currentValue !== null && currentValue !== '')
                            aggregatedValue = commonFunctions.minDate(outputArr);
                        return aggregatedValue;
                    }
                    return tObj;
                }
                else if (columnType == 'string') {
                    tObj[lbl] = function (aggregatedValue, currentValue, column, record, level, outputArr) {
                        if (currentValue) {
                            currentValue = currentValue.toString();
                            return currentValue;
                        }
                    }
                    return tObj;
                } else {
                    tObj[lbl] = function (aggregatedValue, currentValue, column, record, level, outputArr) {
                        if (currentValue !== null && currentValue !== '')
                            aggregatedValue = commonFunctions.minnumber(outputArr);
                        return aggregatedValue;
                    }
                    return tObj;
                }
                break;
            case 'max':
                if (columnType == 'date') {
                    tObj[lbl] = function (aggregatedValue, currentValue, column, record, level, outputArr) {
                        if (currentValue !== null && currentValue !== '') {
                            aggregatedValue = commonFunctions.maxDate(outputArr);
                        }
                        return aggregatedValue;
                    }
                    return tObj;
                }
                else if (columnType == 'string') {
                    tObj[lbl] = function (aggregatedValue, currentValue) {
                        if (currentValue !== null && currentValue !== '') {
                            currentValue = currentValue.toString();
                            return currentValue;
                        }
                    }
                    return tObj;
                } else {
                    tObj[lbl] = function (aggregatedValue, currentValue, column, record, level, outputArr) {
                        if (currentValue !== null && currentValue !== '')
                            aggregatedValue = commonFunctions.maxnumber(outputArr);
                        return aggregatedValue;
                    }
                    return tObj;
                }
                break;
            case 'var':
                tObj[lbl] = function (aggregatedValue, currentValue, column, record, level, outputArr) {
                    if (currentValue !== null && currentValue !== '') {
                        currentValue = commonFunctions.variance(outputArr);
                        return currentValue;
                    }
                }
                return tObj;
                break;
            case 'stdev':
                var outputArr = [];
                tObj[lbl] = function (aggregatedValue, currentValue, column, record, level, outputArr) {
                    if (currentValue !== null && currentValue !== '')
                        aggregatedValue = commonFunctions.stdDev(outputArr);
                    return aggregatedValue;
                }
                return tObj;
                break;
            case 'count':
                tObj[lbl] = function (aggregatedValue, currentValue, column, record, level, outputArr) {
                    if (currentValue !== null && currentValue !== '') {
                        aggregatedValue++;
                    }
                    return parseInt(aggregatedValue);
                }
                return tObj;
                break;
            case 'avg':
                var outputArr = [];
                tObj[lbl] = function (aggregatedValue, currentValue, column, record, level, outputArr) {
                    if (currentValue !== null && currentValue !== '') {
                        aggregatedValue = commonFunctions.average(outputArr);
                    }
                    return aggregatedValue;
                }
                return tObj;
                break;
            case 'sum':
                tObj[lbl] = function (aggregatedValue, currentValue, column, record) {
                    if (currentValue !== null && currentValue !== '')
                        aggregatedValue += parseFloat(currentValue);
                    return parseFloat(aggregatedValue);
                }
                return tObj;
                break;
            case 'first':
                tObj[lbl] = function (aggregatedValue, currentValue, column, record, level, outputArr) {
                    if (currentValue !== null && currentValue !== '') {
                        aggregatedValue = outputArr[0];
                    }
                    return aggregatedValue;
                }
                return tObj;
                break;
            case 'last':
                tObj[lbl] = function (aggregatedValue, currentValue, column, record, level, outputArr) {
                    if (currentValue !== null && currentValue !== '') {
                        aggregatedValue = currentValue
                    }
                    return aggregatedValue;
                }
                return tObj;
                break;
            case 'countdistinct':
                tObj[lbl] = function (aggregatedValue, currentValue, column, record, level, outputArr) {

                    aggregatedValue = outputArr.reduce(function (item, e1) {

                        var matches = item.filter(function (e2) {
                            if (columnType == 'date') {
                                return e1.toString() == e2.toString();
                            } else {
                                return e1 == e2;
                            }

                        });

                        if (matches.length == 0 && e1 !== '') {
                            item.push(e1);
                        }

                        return item;
                    }, []);
                    return aggregatedValue.length;
                }
                return tObj;
                break;
            case 'median':
                tObj[lbl] = function (aggregatedValue, currentValue, column, record, level, outputArr) {
                    if (currentValue !== null && currentValue !== '')
                        aggregatedValue = commonFunctions.median(outputArr);
                    return aggregatedValue;
                }
                return tObj;
                break;
            case 'mode':
                tObj[lbl] = function (aggregatedValue, currentValue, column, record, level, outputArr) {
                    if (currentValue !== null && currentValue !== '')
                        aggregatedValue = commonFunctions.mode(outputArr);
                    return aggregatedValue;
                }
                return tObj;
                break;
            case 'quartile':
                tObj[lbl] = function (aggregatedValue, currentValue, column, record, level, outputArr) {
                    if (currentValue !== null && currentValue !== '') {
                        aggregatedValue = commonFunctions.Quartile(outputArr, elem.quartile);
                    }
                    return aggregatedValue;
                }
                return tObj;
                break;
            case 'weightedavg':
                tObj[lbl] = function (aggregatedValue, currentValue, column, record, level, outputArr, recordArr) {
                    if (currentValue !== null && currentValue !== '') {
                        aggregatedValue = commonFunctions.WeightedAvg(currentValue, elem, column, ctrls, outputArr, recordArr);
                    }
                    return aggregatedValue;
                }
                return tObj;
                break;
        }
    };

    var setSavedAggregation = function (ctrls, arr) {
        console.time('setSavedAggregation');

        ctrls.grid.jqxGrid('beginupdate');
        $.each(arr, function (index, value) {
            _setAggregateGrid(ctrls, value);
        });
        ctrls.grid.jqxGrid('endupdate');

        console.timeEnd('setSavedAggregation');
    };

    var openEditComputedColumn = function (ctrls) {
        var currcol = CustomJQX.columnheadercell;
        var customState = CustomJQX.getCustomSaveStateObj();
        inEditComputedMode = true;
        var currCCData = '';
        // Below code is only for testing edit computed column
        //var tempData = {
        //    ColumnName: 'Edited Column',
        //    CategoryName: 'Text',
        //    FunctionName: 'LEFT (cc_left_drpColumn, cc_left_txtLength)',
        //    FormElem: [{ "name": "cc_left_drpColumn", "value": "descr" }, { "name": "cc_left_txtLength", "value": "10" }],
        //    Formula: 'LEFT (cc_left_drpColumn, cc_left_txtLength)',
        //    ComputedColumnNames: [],
        //    SqlColumnName: currcol
        //}
        //customState.customJqxState.computedColumns.push(tempData);
        //CustomJQX.setCustomSaveStateObj(customState);
        // Above code is only for testing edit computed column


        var ccArr = customState.customJqxState.computedColumns;

        if (customState != undefined && ccArr != undefined) {
            var ccIndex;
            if (/*@cc_on!@*/false || !!document.documentMode) {
                ccIndex = ccArr.indexOf(ccArr.filter(function (newobj) { return newobj.SqlColumnName === currcol; })[0]);
            } else {
                ccIndex = ccArr.findIndex(function (newobj) { return newobj.SqlColumnName === currcol; });
            }
            if (ccIndex !== -1) {
                // var currCCData = ccArr[ccIndex];
                currCCData = $.extend({}, ccArr[ccIndex]);
            }
        }

        var _categoryNames = _getCategoryNames(computedCategory, 'category');

        ctrls.createComputedColumns.jqxWindow({ title: 'Edit Computed Column' });
        ctrls.createComputedColumns.jqxWindow('open');
        ctrls.cc_txtColumnLabel.attr('readOnly', true);
        ctrls.cc_txtColumnLabel.css('background', '#cccccc');
        if (currCCData !== undefined) {
            ctrls.cc_txtColumnLabel.val(currCCData.ColumnName)
            var preFunc = _getFunctionByCategory(computedCategory, currCCData.CategoryName)
            ctrls.cc_drpFunctions.jqxDropDownList({ source: preFunc, displayMember: 'name', valueMember: 'value', width: '100%', height: 32 });
            ctrls.cc_drpCategory.jqxDropDownList('selectItem', currCCData.CategoryName);
            ctrls.cc_drpFunctions.jqxDropDownList('selectItem', currCCData.FunctionName);

            $.each(currCCData.FormElem, function (i, el) {
                $('#' + el.name).val(el.value);
            });

            if (currCCData.FunctionName == 'Advanced') {
                $('#cc_txtadvancedTextArea').val(currCCData.Formula)
            }

        }
    }

    var commonFunctions = {
        average: function (values) {
            var sum = values.reduce(function (a, b) { return a + b; }, 0);
            var avg = sum / values.length;
            return avg;
        },
        firstvalue: function (all_values) {
            var first_val;
            all_values.forEach(function (v, index) {
                if (v !== null && v !== '') {
                    if (first_val === undefined) {
                        first_val = v;
                    }

                }
            });
            return first_val;
        },
        maxnumber: function (all_values) {
            var max_val;
            all_values.forEach(function (v, index) {
                if (v !== null && v !== '') {
                    if (max_val === undefined) {
                        max_val = v;
                    } else {
                        if (v > max_val) {
                            max_val = v;
                        }
                    }

                }
            });
            return max_val;
        },
        minnumber: function (all_values) {
            var min_val;
            all_values.forEach(function (v, index) {
                if (v !== null && v !== '') {
                    if (min_val === undefined) {
                        min_val = v;
                    } else {
                        if (v < min_val) {
                            min_val = v;
                        }
                    }
                }
            });
            return min_val;
        },
        countdistinct: function (currV, arr) {
            if ((jQuery.inArray(currV, arr)) == -1) {
                aggregatedValue += 1;
            }
            return avg;
        },
        maxDate: function (all_dates) {
            var max_dt, max_dtObj;
            all_dates.forEach(function (dt, index) {
                if (dt !== null && dt !== '') {
                    // max_dt = all_dates[index],
                    // max_dtObj = new Date(all_dates[index]);
                    if (max_dtObj === undefined) {
                        max_dt = dt;
                        max_dtObj = new Date(dt);
                    } else {
                        if (new Date(dt) > max_dtObj) {
                            max_dt = dt;
                            max_dtObj = new Date(dt);
                        }
                    }

                }
            });
            return max_dt;
        },
        minDate: function (all_dates) {
            var min_dt, min_dtObj;
            all_dates.forEach(function (dt, index) {
                if (dt !== null && dt !== '') {
                    if (min_dtObj === undefined) {
                        min_dt = dt;
                        min_dtObj = new Date(dt);
                    } else {
                        if (new Date(dt) < min_dtObj) {
                            min_dt = dt;
                            min_dtObj = new Date(dt);
                        }
                    }
                }
            });
            return min_dt;
        },

        WeightedAvg: function (currVal, w, column, ctrls, all_values, recordArr) {
            var sumCol1xCol2 = 0;
            var sumCol2 = 0;
            recordArr.forEach(function (v, index) {
                if (v !== null && v !== '') {
                    sumCol1xCol2 = sumCol1xCol2 + (v[w.avgCompareColumn] * v[column]);
                    sumCol2 += v[w.avgCompareColumn];
                }
            });

            var weightedAverage = sumCol1xCol2 / sumCol2;
            return weightedAverage;
        },

        Quartile: function (data, q) {
            data = commonFunctions.Array_Sort_Numbers(data);
            var pos = ((data.length) - 1) * q / 100;
            var base = Math.floor(pos);
            var rest = pos - base;
            if ((data[base + 1] !== undefined)) {
                return data[base] + rest * (data[base + 1] - data[base]);
            } else {
                return data[base];
            }
        },

        Array_Sort_Numbers: function (inputarray) {
            return inputarray.sort(function (a, b) {
                return a - b;
            });
        },

        median: function (values) {
            values.sort(function (a, b) {
                return a - b;
            });
            var half = Math.floor(values.length / 2);

            if (values.length % 2)
                return values[half];
            else
                return (values[half - 1] + values[half]) / 2.0;
        },
        sum: function (array) {
            var num = 0;
            for (var i = 0, l = array.length; i < l; i++) num += array[i];
            return num;
        },
        mean: function (array) {
            return commonFunctions.sum(array) / array.length;
        },
        mode: function (numbers) {
            // as result can be bimodal or multi-modal,
            // the returned result is provided as an array
            // mode of [3, 5, 4, 4, 1, 1, 2, 3] = [1, 3, 4]
            var modes = [], count = [], i, number, maxIndex = 0;
            for (i = 0; i < numbers.length; i += 1) {
                number = numbers[i];
                count[number] = (count[number] || 0) + 1;
                if (count[number] > maxIndex) {
                    maxIndex = count[number];
                }
            }

            for (i in count)
                if (count.hasOwnProperty(i)) {
                    if (count[i] === maxIndex) {
                        modes.push(Number(i));
                    }
                }
            return modes;
        },
        variance: function (array) {
            var mean = commonFunctions.mean(array);
            return commonFunctions.mean(array.map(function (num) {
                return Math.pow(num - mean, 2);
            })) * array.length / (array.length - 1);
        },
        stdDev: function (numbersArr) {
            //--CALCULATE AVAREGE--
            var total = 0;
            for (var key in numbersArr)
                total += numbersArr[key];
            var meanVal = total / numbersArr.length;
            //--CALCULATE AVAREGE--

            //--CALCULATE STANDARD DEVIATION--
            var SDprep = 0;
            for (var key in numbersArr)
                SDprep += Math.pow((parseFloat(numbersArr[key]) - meanVal), 2);
            var SDresult = Math.sqrt(SDprep / (numbersArr.length - 1));
            //--CALCULATE STANDARD DEVIATION--
            return SDresult;
        },
        countDecimals: function (value) {
            if (Math.floor(value) === value) return 0;
            //return value.toString().split(".")[1].length || 0;
            var v = value.toString().split(".")[1];
            return v.slice(0, v.lastIndexOf('0') + 1).length || 0;
        },

        numberWithOutCommas: function (number) {
            var parts = number.toString().split(".");
            parts[0] = parts[0].replace(/\,/g, "");
            return parts.join(".");
        },

        numberWithOutNegSign: function (number) {
            var parts = number.toString().split(".");
            parts[0] = parts[0].replace(/\-/g, "");
            return parts.join(".");
        },

        numberWithCommas: function (number) {
            var parts = number.toString().split(".");
            parts[0] = parts[0].replace(/\B(?=(\d{3})+(?!\d))/g, ",");
            return parts.join(".");
        },
        setcustomcellclassforcell: function (clmnname, tempformat, align) {
            var obj = {};
            var cellname = ""
            var jqxgridcell = "";
            var getselectedrows = $("#grid").jqxGrid('getrows');
            for (var v = 0; v < getselectedrows.length; v++) {
                cellname = clmnname + "-" + getselectedrows[v].uid; //getselectedrows[v].uid; //v;
                jqxgridcell = "[role='gridcell'][data-col='" + cellname + "'] div";
                if (tempformat !== undefined) {
                    if (/*@cc_on!@*/false || !!document.documentMode) {
                        objindex = tempformat.indexOf(tempformat.filter(function (newobj) { return newobj.cellname === cellname && newobj.datafield === clmnname; })[0]);
                    } else {
                        objindex = tempformat.findIndex(function (newobj) { return newobj.cellname === cellname && newobj.datafield === clmnname; });
                    }

                    if ($(jqxgridcell)[0] !== undefined) {
                        if (objindex !== -1) {
                            tempformat[objindex].classname = $(jqxgridcell)[0].className;
                            tempformat[objindex].value = $(jqxgridcell)[0].innerHTML;
                            if (align === undefined) {
                                tempformat[objindex].style = $(jqxgridcell)[0].attributes["style"].nodeValue;
                            }
                            else {
                                $(jqxgridcell)[0].style["text-align"] = align;
                                tempformat[objindex].style = $(jqxgridcell)[0].attributes["style"].nodeValue;
                            }
                        }
                        else {
                            obj = {};
                            obj["datafield"] = clmnname;
                            obj["cellname"] = cellname;
                            if (align === undefined) {
                                obj["style"] = $(jqxgridcell)[0].attributes["style"].nodeValue;
                            }
                            else {
                                $(jqxgridcell)[0].style["text-align"] = align;
                                obj["style"] = $(jqxgridcell)[0].attributes["style"].nodeValue;
                            }
                            obj["classname"] = $(jqxgridcell)[0].className;
                            obj["value"] = $(jqxgridcell)[0].innerHTML;
                            obj["html"] = $(jqxgridcell)[0];
                            tempformat.push(obj);
                        }
                    }
                }
                else {
                    obj = {};
                    tempformat = [];
                    obj["datafield"] = clmnname;
                    obj["cellname"] = cellname;
                    if (align === undefined)
                        obj["style"] = $(jqxgridcell)[0].attributes["style"].nodeValue;
                    else {
                        $(jqxgridcell)[0].style["text-align"] = align;
                        obj["style"] = $(jqxgridcell)[0].attributes["style"].nodeValue;
                    }
                    obj["classname"] = $(jqxgridcell)[0].className;
                    obj["value"] = $(jqxgridcell)[0].innerHTML;
                    obj["html"] = $(jqxgridcell)[0];
                    tempformat.push(obj);
                }
            }
            return tempformat;
        },
        setGeneralNumber: function (value) {
            if (value !== '') {
                var edVal;
                if ($.isNumeric(value)) {
                    edVal = $.jqx.dataFormat.formatnumber(value, 'd' + 0);
                } else {
                    edVal = value ? value.replace(/,/g, '') : '';
                    edVal = edVal ? parseFloat(edVal.replace(/\$/g, '')) : '';
                    // edVal = $.jqx.dataFormat.formatnumber(edVal, 'd' + 0);
                }
                return Math.floor(edVal * 10000) / 10000;
            } else {
                return value;
            }
        },
        setCurrency: function (formValues, value) {
            var newObj = formValues;
            if (value !== '') {
                var edVal;
                if ($.isNumeric(value)) {
                    edVal = $.jqx.dataFormat.formatnumber(value, 'd' + newObj.fd_drpDecimal);
                } else {
                    edVal = value ? parseFloat(value.replace(/,/g, '')) : '';
                    edVal = $.jqx.dataFormat.formatnumber(edVal, 'd' + newObj.fd_drpDecimal);
                }
            } else {
                return value;
            }

            if (newObj.fd_thousandsSeparator || newObj.fd_thousandsSeparator == "thousands") {
                edVal = commonFunctions.numberWithCommas(edVal);
            } else {
                edVal = commonFunctions.numberWithOutCommas(edVal);
            }
            if ((value ? value < 0 ? -1 : 1 : 0) < 0 && newObj.fd_drpNegative === 'withoutSign') {
                edVal = '(' + commonFunctions.numberWithOutNegSign(edVal) + ')';
            }

            if (newObj.fd_drpSymbolPosition === 'before') {
                edVal = newObj.fd_drpSymbol + edVal;
                return edVal;
            } else {
                edVal = edVal + newObj.fd_drpSymbol;
                return edVal;
            }

        },
        setFixed: function (formValues, value) {
            var newObj = formValues;
            if (value !== '') {
                var edVal;
                if ($.isNumeric(value)) {
                    edVal = $.jqx.dataFormat.formatnumber(value, 'd' + newObj.fd_drpDecimal);
                } else {
                    edVal = value ? parseFloat(value.replace(/,/g, '')) : '';
                    edVal = $.jqx.dataFormat.formatnumber(edVal, 'd' + newObj.fd_drpDecimal);
                }
            } else {
                return value;
            }


            if (newObj.fd_thousandsSeparator || newObj.fd_thousandsSeparator == "thousands") {
                edVal = commonFunctions.numberWithCommas(edVal);
            } else {
                edVal = commonFunctions.numberWithOutCommas(edVal);
            }
            if ((value ? value < 0 ? -1 : 1 : 0) < 0 && newObj.fd_drpNegative === 'withoutSign') {
                edVal = '(' + commonFunctions.numberWithOutNegSign(edVal) + ')';
            }
            return edVal;

        },
        setPercent: function (formValues, value) {
            var newObj = formValues;

            if (value !== '') {
                var edVal;
                if ($.isNumeric(value)) {
                    value = (value * 100);
                    edVal = $.jqx.dataFormat.formatnumber(value, 'd' + newObj.fd_drpDecimal);
                } else {
                    edVal = value ? parseFloat(value.replace(/,/g, '')) : '';
                    edVal = (edVal * 100);
                    edVal = $.jqx.dataFormat.formatnumber(edVal, 'd' + newObj.fd_drpDecimal);
                }
            } else {
                return value;
            }

            if (newObj.fd_thousandsSeparator || newObj.fd_thousandsSeparator == "thousands") {
                edVal = commonFunctions.numberWithCommas(edVal);
            } else {
                edVal = commonFunctions.numberWithOutCommas(edVal);
            }

            if ((value ? value < 0 ? -1 : 1 : 0) < 0 && newObj.fd_drpNegative === 'withoutSign') {
                edVal = '(' + commonFunctions.numberWithOutNegSign(edVal) + ')';
            }

            if (newObj.fd_drpSymbolPosition === 'before') {
                edVal = '%' + edVal;
                return edVal;
            } else {
                edVal = edVal + '%';
                return edVal;
            }
        },
        setScientific: function (formValues, value) {
            var newObj = formValues;
            if (value !== '') {
                var v, edVal;
                if ($.isNumeric(value)) {
                    v = parseFloat(value, 10);
                    edVal = v.toExponential(newObj.fd_drpDecimal);
                } else {
                    v = value ? parseFloat(value.replace(/,/g, '')) : 0;
                    edVal = v.toExponential(newObj.fd_drpDecimal);
                }
            } else {
                return value;
            }

            // var edVal = v.toExponential();
            return edVal;
        },
        setCustomString: function (formValues, value) {
            // var newObj = formValues;
            var newObj = $.extend({}, formValues); // changes made for extra 0 issue
            var eVal = newObj.fd_txtCustomCode;
            if (eVal.indexOf('@') !== -1) {
                eVal = eVal.split("").reverse().join("");
            }

            if (eVal.indexOf('@') !== -1) {
                var value = value.split("").reverse().join("");
                var ix = 0;
                var newVal = eVal.replace(/@/g, function () {
                    var newRep = value[ix++];
                    if (ix == 0) ix = 0;
                    return (newRep ? newRep : '');
                });
                newVal = newVal.split("").reverse().join("");
                return newVal;
            } else {
                if (eVal === '>') {
                    value = value.toUpperCase();
                    return value;
                } else if (eVal === '<') {
                    value = value.toLowerCase();
                    return value;
                } else {
                    return value;
                }
            }

        },
        setCustomNumber: function (formValues, value) {
            // var newObj = formValues; // changes made for extra 0 issue
            var newObj = $.extend({}, formValues); // changes made for extra 0 issue
            var eVal = newObj.fd_txtCustomCode;
            var eValLen = parseInt(eVal.length - 1);
            var hashIndex = eVal.indexOf('#');
            var lastHashIndex = eVal.lastIndexOf('#');
            var lastZeroIndex = eVal.lastIndexOf('0');
            var commaIndex = eVal.indexOf(',');
            if (hashIndex !== 0) {
                var prependVal = eVal.split('#');
                newObj.fd_drpSymbol = prependVal[0];
                newObj.fd_drpSymbolPosition = 'before';
            } else {
                if (lastHashIndex !== eValLen) {
                    if (eVal.indexOf('.') == -1) {
                        var s = eVal.split('#');
                        if (lastZeroIndex !== eValLen) {
                            newObj.fd_drpSymbol = s[s.length - 1];
                            newObj.fd_drpSymbolPosition = 'after';
                        }
                    }
                }
            }
            if (lastHashIndex !== eValLen) {
                if (eVal.indexOf('.') !== -1) {
                    newObj.fd_drpDecimal = commonFunctions.countDecimals(eVal);
                    var appendVal = eVal.split('.');
                    var afZero = appendVal[appendVal.length - 1];
                    var tInd = afZero.lastIndexOf('0');
                    if (tInd !== afZero.length - 1) {
                        var symb = afZero.replace(/\./g, "").replace(/[0]/g, "");
                        newObj.fd_drpSymbol = symb;
                        newObj.fd_drpSymbolPosition = 'after';
                    }
                }
            }
            if (lastZeroIndex == eValLen) {
                newObj.ZeroLast = true;
            }
            if (commaIndex !== -1) {
                newObj.fd_thousandsSeparator = 'thousands';
            }
            if (value !== '') {
                if (newObj.fd_drpDecimal === undefined) {
                    newObj.fd_drpDecimal = 0;
                }
                var edVal;
                if ($.isNumeric(value)) {
                    edVal = $.jqx.dataFormat.formatnumber(value, 'd' + newObj.fd_drpDecimal);
                } else {
                    edVal = value ? parseFloat(value.replace(/[$,]/g, '')) : '';
                    edVal = $.jqx.dataFormat.formatnumber(edVal, 'd' + newObj.fd_drpDecimal);
                }

                if (newObj.fd_thousandsSeparator || newObj.fd_thousandsSeparator == "thousands") {
                    edVal = commonFunctions.numberWithCommas(edVal);
                } else {
                    edVal = commonFunctions.numberWithOutCommas(edVal);
                }
                if ((value ? value < 0 ? -1 : 1 : 0) < 0 && newObj.fd_drpNegative === 'withoutSign') {
                    edVal = '(' + commonFunctions.numberWithOutNegSign(edVal) + ')';
                }
                if (edVal == 0 && lastZeroIndex == -1) {
                    edVal = '';
                }

                if (newObj.fd_drpSymbolPosition === 'before') {
                    edVal = newObj.fd_drpSymbol + edVal;
                    return edVal;
                } else if (newObj.fd_drpSymbolPosition === 'after') {
                    //edVal = edVal + newObj.fd_drpSymbol;
                    return edVal;
                } else {
                    return edVal;
                }
            } else {
                return value;
            }

        },
        sanitize: function (input) {
            var output = input.replace(/<script[^>]*?>.*?<\/script>/gi, '').
                //replace(/<[\/\!]*?[^<>]*?>/gi, ''). // '<>' is not equal to sign therefore it is to be allowed
                replace(/<style[^>]*?>.*?<\/style>/gi, '').
                replace(/<![\s\S]*?--[ \t\n\r]*>/gi, '');
            return output;
        }
    };


    /* Bind context menu */
    var bindContextMenu = function (ctrls) {

        ctrls.formatFont.off('click').on('click', function (e) {
            _srcId = this.id;
            _formatStyle(_srcId, ctrls);
        });
        ctrls.ff_btnok.off('click').on('click', function (e) {
            $('.modalbox').show();
        });
        ctrls.lnkComputedColumns.off('click').on('click', function (e) {
            inEditComputedMode = false;
            ctrls.cc_txtColumnLabel.jqxInput('val', '');
            ctrls.cc_txtColumnLabel.removeAttr('readOnly');
            ctrls.cc_txtColumnLabel.css('background', '');
            $("#frmComputeColumns").hide();
            ctrls.cc_drpCategory.jqxDropDownList('selectIndex', 0);
            ctrls.cc_drpFunctions.jqxDropDownList('selectIndex', 0);
            ctrls.createComputedColumns.jqxWindow({ title: 'New Computed Column' });
            ctrls.createComputedColumns.jqxWindow('open');
        });
        ctrls.lnkEditComputedColumns.off('click').on('click', function (e) {
            openEditComputedColumn(ctrls);

        });
        ctrls.lnkFormatData.off('click').on('click', function (e) {
            _openFormatDataWindow(ctrls);
        });
        ctrls.fd_drpFormat.off('change').on('change', function (e) {
            if (e.args.item.index == 0) {
                ctrls.fd_rowCustomCode.show();
                $('#fd_helphtml').html(formatData[columnDataType][0].dispHTML);
            } else {
                ctrls.fd_rowCustomCode.hide();
                $('#fd_helphtml').html('')
            }
            var selectedVal = e.args.item.value;
            var temp = [];
            temp = $.map(formatData[columnDataType], function (value, index) {
                if (selectedVal === value.value) {
                    return value.formElements;
                }
            });
            ctrls.fd_formatTypeParam.html('');
            ctrls.fd_formatTypeParam.dform({
                html: temp
            });

            if ($(".columnbox").parents("#frm_formattype").length == 1) {
                $(".columnbox").jqxDropDownList({ width: '57%', height: 32 });
            }
            if ($(".ui-dform-text").parents("#frm_formattype").length == 1) {
                var customCodeArr = formatData[columnDataType][0].formatCode;
                $(".ui-dform-text").attr('autocomplete', 'off');
                $(".ui-dform-text").jqxInput({ source: customCodeArr, height: 32, width: '57%', minLength: 1, searchMode: 'contains' });


            }
            if (selectedVal === 'currency') {
                $('#fd_drpDecimal').jqxDropDownList('selectItem', '2');
            }


        });
        ctrls.fd_ok.off('click').on('click', function (e) {
            var validstatus = validateFD(ctrls);
            if (validstatus) {
                _setFormatDataObj(ctrls);
                _setFormattedColumn(ctrls, CustomJQX.columnheadercell);
                _saveFormatDataCustomState(CustomJQX.columnheadercell);
                ctrls.grid.jqxGrid('refreshdata');
                setTableHeaderAggr();
                ctrls.createFormatData.jqxWindow('close');
            }
        });
        ctrls.cf_ok.off('click').on('click', function (e) {
            _copyFormat(ctrls);
            ctrls.createCopyFormat.jqxWindow('close');
        });
        ctrls.cc_drpCategory.off('select').on('select', function (event) {
            _categorySet = event.args.item.index;
            _setDataType(computedCategory, event.args.item.index);
            _functionNames = _getFunctionNames(computedCategory, event.args.item.index);
            ctrls.cc_drpFunctions.jqxDropDownList({ selectedIndex: 0, source: _functionNames, displayMember: 'name', valueMember: 'value', width: '100%', height: 32 });
        });
        ctrls.cc_drpFunctions.off('select').on('select', function (event) {
            _showFuncForm(event);

        });
        ctrls.lnkCopyFormat.off('click').on('click', function (e) {
            _openCopyFormatWindow(ctrls);
        });
        ctrls.cc_ok.off('click').on('click', function (event) {
            $('#frmCC_post').jqxValidator('validate');
        });
        ctrls.ff_drpFont.off('change').on('change', function (event) {
            _setFontandSize('fontname', ctrls);
        });
        ctrls.ff_drpsize.off('change').on('change', function (event) {
            _setFontandSize('size', ctrls);
        });
        ctrls.ff_fontColor.off('colorchange').on('colorchange', function (event) {
            _getTextElementByColor(event.args.color.hex, 'f', ctrls);
        });
        ctrls.ff_backColor.off('colorchange').on('colorchange', function (event) {
            _getTextElementByColor(event.args.color.hex, 'b', ctrls);
        });
        ctrls.ff_bold.off('click').on('click', function () {
            _setBold(this, ctrls);
        });
        ctrls.ff_italic.off('click').on('click', function () {
            _setItalic(this, ctrls);
        });
        ctrls.ff_underline.off('click').on('click', function () {
            _setUnderline(this, ctrls);
        });
        ctrls.ff_SetAutoFontColor.on('click', function () {
            _getTextElementByColor('', 'f', ctrls);
        });
        ctrls.ff_SetAutoBackColor.on('click', function () {
            _getTextElementByColor('', 'b', ctrls);
        });
        ctrls.ff_SetAutoFontName.on('click', function () {
            _setToAuto('fontname', ctrls);
        });
        ctrls.ff_SetAutoFontSize.on('click', function () {
            _setToAuto('size', ctrls);
        });
        ctrls.ff_btntable.off('change').on('change', function (event) {
            if (event.args.checked) {
                _currentFontSetting.applyToSrc = "table";
                setCurrentFontSetting(ctrls, "table");
            }
        });
        ctrls.ff_btncolumn.off('change').on('change', function (event) {
            if (event.args.checked) {
                _currentFontSetting.applyToSrc = "column";
                isAggrFormat = false;
                if ($(".aggrformat")) {
                    for (let id = 0; id < $(".aggrformat").length; id++) {
                        if ($('#hrefagformat' + id).data("clicked")) {
                            isAggrFormat = true;
                            $('#hrefagformat' + id).data("clicked", false);
                            break;
                        }
                    }
                }
                if (!isAggrFormat)
                    setCurrentFontSetting(ctrls, "column");
            }
        });
        ctrls.ff_btnaggrtotal.off('change').on('change', function (event) {
            if (event.args.checked) {
                _currentFontSetting.applyToSrc = "aggrtotal";
                setCurrentFontSetting(ctrls, "aggrtotal");
            }
        });
        ctrls.ff_innerPopup.on('click', function () {
            if (ctrls.ff_drpFontBtn.jqxDropDownButton('isOpened') == true) {
                ctrls.ff_drpFontBtn.jqxDropDownButton('close');
            }
            if (ctrls.ff_drpBackBtn.jqxDropDownButton('isOpened') == true) {
                ctrls.ff_drpBackBtn.jqxDropDownButton('close');
            }
        });

        ctrls.gt_innerPopup.on('click', function () {
            if (ctrls.gt_drpFontBtn.jqxDropDownButton('isOpened')) {
                ctrls.gt_drpFontBtn.jqxDropDownButton('close');
            }
            if (ctrls.gt_drpBackBtn.jqxDropDownButton('isOpened')) {
                ctrls.gt_drpBackBtn.jqxDropDownButton('close');
            }
        });
        ctrls.gt_name.off('change').on('change', function (event) {
            _setPreviewTextcontentGt(event.target.value, ctrls);
        });
        ctrls.gt_drpFont.off('change').on('change', function (event) {
            _setFontandSizeGt('fontname', ctrls);
        });
        ctrls.gt_drpsize.off('change').on('change', function (event) {
            _setFontandSizeGt('size', ctrls);
        });
        ctrls.gt_fontColor.off('colorchange').on('colorchange', function (event) {
            _getTextElementByColorGt(event.args.color.hex, 'f', ctrls);
        });
        ctrls.gt_backColor.off('colorchange').on('colorchange', function (event) {
            _getTextElementByColorGt(event.args.color.hex, 'b', ctrls);
        });
        ctrls.gt_bold.off('click').on('click', function () {
            _setBoldGt(this, ctrls);
        });
        ctrls.gt_italic.off('click').on('click', function () {
            _setItalicGt(this, ctrls);
        });
        ctrls.gt_underline.off('click').on('click', function () {
            _setUnderlineGt(this, ctrls);
        });
        ctrls.gt_SetAutoFontColor.on('click', function () {
            _getTextElementByColorGt('', 'f', ctrls);
        });
        ctrls.gt_SetAutoBackColor.on('click', function () {
            _getTextElementByColorGt('', 'b', ctrls);
        });
        ctrls.gt_SetAutoFontName.on('click', function () {
            _setToAutoGt('fontname', ctrls);
        });
        ctrls.gt_SetAutoFontSize.on('click', function () {
            _setToAutoGt('size', ctrls);
        });
        ctrls.gt_innerPopup.on('click', function () {
            if (ctrls.gt_drpFontBtn.jqxDropDownButton('isOpened') == true) {
                ctrls.gt_drpFontBtn.jqxDropDownButton('close');
            }
            if (ctrls.gt_drpBackBtn.jqxDropDownButton('isOpened') == true) {
                ctrls.gt_drpBackBtn.jqxDropDownButton('close');
            }
        });

        ctrls.copyStyle.on('click', function () {
            _copyStyle(ctrls);
        });

        ctrls.lnkDoNotRepeat.on('click', function () {
            _doNotRepeatValues(ctrls);
        });
        ctrls.lnkPageBreak.off('click').on('click', function (e) {
            _openPageBreakWindow(ctrls);
        });
        ctrls.pb_btnok.off('click').on('click', function (e) {
            var pbVal = ctrls.pb_txtpagebreak.jqxInput('val');
            $('#errmsg_pb').html('').hide();
            if ($.isNumeric(pbVal) && (pbVal > 0) && (pbVal < 1000)) {
                ctrls.pagebreak_innerPopup.jqxWindow('close');
                ctrls.grid.jqxGrid('showloadelement');
                setTimeout(function () {
                    _applyPageBreak(ctrls);
                }, 10);
            } else if (pbVal > 999) {
                $('#errmsg_pb').html('Maximum value can be 999').show();
            }
            else {
                $('#errmsg_pb').html('Enter valid data').show();
            }

        });
        ctrls.ag_menu.off('click').on('click', function () {
            _createaggregationelements(ctrls);
            ctrls.ag_popup.jqxWindow('open');
        });
        ctrls.ag_delete_menu.off('click').on('click', function () {
            _deleteAggregation(ctrls);
        });
        ctrls.ag_edit_grand_total.off('click').on('click', function () {
            _editGrandTotal(ctrls);
        });
        ctrls.ag_addAggregation.off('click').on('click', function () {
            var windowHeight = $(window).height();
            var ar = [0, 1, 2];
            var emptyvals = ar.filter(function (a) {
                return _agcountelements.indexOf(a) === -1;
            });
            if (_agcountelements.length < 3) {

                _agcountelements.push(emptyvals[0]);
                _createaghtml(emptyvals[0], ctrls);
                if (_agcountelements.length == 3) {
                    ctrls.ag_addAggregation.hide();
                } else {
                    ctrls.ag_addAggregation.show();
                }
            }

            var top = windowHeight - ctrls.ag_popup.height() - 2;
            var position = ctrls.ag_popup.position();
            if (position.top > top) {
                ctrls.ag_popup.jqxWindow('move', position.left, top);
            }
        });

        ctrls.ag_popup.on('close', function (event) {
            $('#agpopuperrormessage').hide().html('');
            if (event.args.dialogResult.OK) {
                ctrls.grid.jqxGrid('showloadelement');
                setTimeout(function () {
                    _applyAggregation(ctrls);
                    _agcountelements = [];
                    aggrStyle = {};
                    ctrls.grid.jqxGrid('hideloadelement');
                });
            } else {
                _agcountelements = [];
            }
        });

        $('#changeData').on('click', function () {
            CustomJQX.generateGridData(newLoadData);
            CustomJQX.initJQXGrid(newLoadData, true);
        });
    };

    function setCurrentFontSetting(ctrls, applyToSrc) {
        var customState = CustomJQX.getCustomSaveStateObj();
        var arr = customState.customJqxState.format;
        var findex;
        if (applyToSrc !== "aggrtotal") {
            findex = arr.findIndex(function (t) { return t.elName === CustomJQX.columnheadercell; });
        }
        else {
            findex = arr.findIndex(function (t) { return t.elName === 'aggr-cell'; });
        }
        if (findex != -1) {
            _setCustomFontAndFillStyle(ctrls, arr[findex], applyToSrc);
        }
        else {
            _setDefaultFontAndFillStyle(ctrls);
        }
    }

    /* Common Functions */

    function customCellRenderer(v, opt, updatehtml, customClass) {
        var cc = customClass !== undefined ? customClass : '';
        return '<div style="margin-left: 4px; margin-right: 2px; margin-top: 4.5px; text-align: ' + opt.cellsalign + '; " class="' + cc + '">' + v + '</div>';
    }
    function _setAggregateStyle(ctrls) {
        var customState = CustomJQX.getCustomSaveStateObj();
        var StyleObj = {};
        aggrStyle[_aggrStyleIndex] = {
            'style': {
                'fontfamily': _currentFontSetting['fontfamily'],
                'fontweight': _currentFontSetting['fontweight'],
                'fontstyle': _currentFontSetting['fontstyle'],
                'textdecorationline': _currentFontSetting['textdecorationline'],
                'color': _currentFontSetting['color'],
                'backgroundcolor': _currentFontSetting['backgroundcolor'],
                'fontsize': _currentFontSetting['fontsize']
            },
            'applyToSrc': ''
        }
    }

    function _applyToTableHeader() {
        var setFont = '', setBack = '';
        var setFontCol = '', setBackCol = '';
        var customState = CustomJQX.getCustomSaveStateObj();
        var _reportcolumns = CustomJQX.getreportColumns();
        var tempFormat_table = {
            'elName': '',
            'className': '',
            'style': {
                'fontfamily': _currentFontSetting['fontfamily'],
                'fontweight': _currentFontSetting['fontweight'],
                'fontstyle': _currentFontSetting['fontstyle'],
                'textdecorationline': _currentFontSetting['textdecorationline'],
                'color': _currentFontSetting['color'],
                'backgroundcolor': _currentFontSetting['backgroundcolor'],
                'fontsize': _currentFontSetting['fontsize']
            },
            'applyToSrc': ''
        }

        if (_currentFontSetting.applyToSrc == "table") {
            tempFormat_table.applyToSrc = 'table';
            customState.customJqxState.headformat = [];

            if (tempFormat_table.style['color'] == '') {
                setFont = '';
            } else {
                setFont = 'color:#' + tempFormat_table.style['color'];
            }
            if (tempFormat_table.style['backgroundcolor'] == '') {
                setBack = '';
            } else {
                setBack = 'background-color:#' + tempFormat_table.style['backgroundcolor'];
            }
            $("#grid").jqxGrid('beginupdate');
            for (var index = 0; index < _reportcolumns.length; index++) {
                var headerStyle = document.getElementById('header' + _reportcolumns[index].datafield);
                if (headerStyle !== null) {
                    var sheetParent = headerStyle.parentNode;
                    sheetParent.removeChild(headerStyle);
                }

                let newObjHeader = $.extend({}, tempFormat_table);
                newObjHeader['elName'] = _reportcolumns[index].datafield;
                //newObjHeader['className'] = 'jqx-grid-column-header';
                newObjHeader['className'] = 'jqx-grid-column-header-' + _reportcolumns[index].datafield;
                customState.customJqxState.headformat.push(newObjHeader);

                var style = document.createElement('style');
                style.type = 'text/css';
                style.id = 'header' + _reportcolumns[index].datafield;
                style.innerHTML = ".jqx-grid-column-header-" + _reportcolumns[index].datafield + "{ font-family:" + tempFormat_table.style['fontfamily'] + ";font-weight: " + tempFormat_table.style['fontweight'] + ";font-style:" + tempFormat_table.style['fontstyle'] + ";text-decoration-line:" + tempFormat_table.style['textdecorationline'] + ";" + setBack + "; " + setFont + ";font-size:" + tempFormat_table.style['fontsize'] + "px;}";
                document.getElementsByTagName('head')[0].appendChild(style);
                $('#grid').jqxGrid('setcolumnproperty', _reportcolumns[index].datafield, 'classname', 'jqx-grid-column-header-' + _reportcolumns[index].datafield);
            }
            $("#grid").jqxGrid('endupdate');
            CustomJQX.setCustomSaveStateObj(customState);



        } else {

            if (tempFormat_table.style['color'] == '') {
                setFontCol = '';
            } else {
                setFontCol = 'color:#' + tempFormat_table.style['color'];
            }
            if (tempFormat_table.style['backgroundcolor'] == '') {
                setBackCol = '';
            } else {
                setBackCol = 'background-color:#' + tempFormat_table.style['backgroundcolor'];
            }
            tempFormat_table.applyToSrc = 'column';
            tempFormat_table.elName = CustomJQX.columnheadercell;
            tempFormat_table.className = 'jqx-grid-column-header-' + CustomJQX.columnheadercell;

            var sheetToBeRemoved = document.getElementById('header' + CustomJQX.columnheadercell);
            if (sheetToBeRemoved !== null) {
                var sheetParent = sheetToBeRemoved.parentNode;
                sheetParent.removeChild(sheetToBeRemoved);
            }

            var style = document.createElement('style');
            style.type = 'text/css';
            style.id = 'header' + CustomJQX.columnheadercell;
            style.innerHTML = ".jqx-grid-column-header-" + CustomJQX.columnheadercell + '{ font-family:' + tempFormat_table.style['fontfamily'] + ';font-weight: ' + tempFormat_table.style['fontweight'] + ';font-style:' + tempFormat_table.style['fontstyle'] + ';text-decoration-line:' + tempFormat_table.style['textdecorationline'] + ';' + setBackCol + '; ' + setFontCol + ';font-size:' + tempFormat_table.style['fontsize'] + 'px;}';
            document.getElementsByTagName('head')[0].appendChild(style);
            $('#grid').jqxGrid('setcolumnproperty', CustomJQX.columnheadercell, 'classname', 'jqx-grid-column-header-' + CustomJQX.columnheadercell);
            //$('.jqx-grid-column-header:eq(' + CustomJQX.columnheaderindex + ')').addClass('jqx-grid-column-header-' + CustomJQX.columnheadercell);
            var arr = customState.customJqxState.headformat;
            var findex;
            if (/*@cc_on!@*/false || !!document.documentMode) {
                findex = arr.indexOf(arr.filter(function (t) { return t.elName === CustomJQX.columnheadercell; })[0]);
            } else {
                findex = arr.findIndex(function (t) { return t.elName === CustomJQX.columnheadercell; });
            }
            var h = {};
            if (findex == -1) {
                arr.push(tempFormat_table);
            } else {
                //arr[findex].style = {};                
                h.style = {};
                arr[findex].className = 'jqx-grid-column-header-' + CustomJQX.columnheadercell;
                h.style.fontfamily = tempFormat_table.style.fontfamily;
                h.style.fontweight = tempFormat_table.style.fontweight;
                h.style.fontstyle = tempFormat_table.style.fontstyle;
                h.style.textdecorationline = tempFormat_table.style.textdecorationline;
                h.style.color = tempFormat_table.style.color;
                h.style.backgroundcolor = tempFormat_table.style.backgroundcolor;
                h.style.fontsize = tempFormat_table.style.fontsize;
                $('.jqx-grid-column-header:eq(' + CustomJQX.columnheaderindex + ')').addClass('jqx-grid-column-header-' + CustomJQX.columnheadercell);
                arr[findex].applyToSrc = 'column';
                arr[findex].style = h.style;
            }

            CustomJQX.setCustomSaveStateObj(customState);

        }
        CustomJQX.getNewColumnHeight();
    }

    function _applyToTableColumns(ctrls) {

        var setFont = '', setBack = '';
        var setFontCol = '', setBackCol = '';
        var customState = CustomJQX.getCustomSaveStateObj();
        var _reportcolumns = CustomJQX.getreportColumns();
        var classname = '';
        var preValue = '';
        var currentFontSetting = _currentFontSetting.applyToSrc === "aggrtotal" ? _currentAggrFontSetting : _currentFontSetting;
        var tempFormat_table = {
            'elName': '',
            'className': '',
            'style': {
                'fontfamily': currentFontSetting['fontfamily'],
                'fontweight': currentFontSetting['fontweight'],
                'fontstyle': currentFontSetting['fontstyle'],
                'textdecorationline': currentFontSetting['textdecorationline'],
                'color': currentFontSetting['color'],
                'backgroundcolor': currentFontSetting['backgroundcolor'],
                'fontsize': currentFontSetting['fontsize']
            },
            'applyToSrc': ''
        }

        //save to storage
        if (_currentFontSetting.applyToSrc == "table") {
            tempFormat_table.applyToSrc = 'table';

            if (tempFormat_table.style['color'] == '') {
                setFont = '';
            } else {
                setFont = 'color:#' + tempFormat_table.style['color'];
            }
            if (tempFormat_table.style['backgroundcolor'] == 'White/Gray') {
                setBack = '';
            } else {
                setBack = 'background-color:#' + tempFormat_table.style['backgroundcolor'];
            }

            customState.customJqxState.format = [];
            $("#grid").jqxGrid('beginupdate');
            for (var index = 0; index < _reportcolumns.length; index++) {
                let newObj = $.extend({}, tempFormat_table);
                newObj['elName'] = _reportcolumns[index].datafield;
                newObj['className'] = 'jqx-grid-column-' + _reportcolumns[index].datafield;
                customState.customJqxState.format.push(newObj);

                var sheetToBeRemoved = document.getElementById(_reportcolumns[index].datafield);
                if (sheetToBeRemoved !== null) {
                    var sheetParent = sheetToBeRemoved.parentNode;
                    if (sheetParent.parentNode.classList.contains("generalbox") == false) {
                        sheetParent.removeChild(sheetToBeRemoved);
                    }
                }

                var style = document.createElement('style');
                style.type = 'text/css';
                style.id = _reportcolumns[index].datafield;
                style.innerHTML = ".jqx-grid-column-" + _reportcolumns[index].datafield + "{ font-family:" + tempFormat_table.style['fontfamily'] + ";font-weight:" + tempFormat_table.style['fontweight'] + ";font-style:" + tempFormat_table.style['fontstyle'] + ";text-decoration-line:" + tempFormat_table.style['textdecorationline'] + ";" + setBack + "; " + setFont + ";font-size:" + tempFormat_table.style['fontsize'] + "px;}";
                document.getElementsByTagName('head')[0].appendChild(style);
                $('#grid').jqxGrid('setcolumnproperty', _reportcolumns[index].datafield, 'cellclassname', 'jqx-grid-column-' + _reportcolumns[index].datafield);
                checkDNRStatus(_reportcolumns[index].datafield, ctrls);
            }
            $("#grid").jqxGrid('endupdate');
            CustomJQX.setCustomSaveStateObj(customState);

        } else if (_currentFontSetting.applyToSrc == "column") {

            if (tempFormat_table.style['color'] == '') {
                setFontCol = '';
            } else {
                setFontCol = 'color:#' + tempFormat_table.style['color'];
            }
            if (tempFormat_table.style['backgroundcolor'] == '') {
                setBackCol = '';
            } else {
                setBackCol = 'background-color:#' + tempFormat_table.style['backgroundcolor'];
            }

            tempFormat_table.applyToSrc = 'column';
            tempFormat_table.elName = CustomJQX.columnheadercell;
            tempFormat_table.className = 'jqx-grid-column-' + CustomJQX.columnheadercell;

            var sheetToBeRemoved = document.getElementById(CustomJQX.columnheadercell);
            if (sheetToBeRemoved !== null) {
                var sheetParent = sheetToBeRemoved.parentNode;
                sheetParent.removeChild(sheetToBeRemoved);
            }

            var style = document.createElement('style');
            style.type = 'text/css';
            style.id = CustomJQX.columnheadercell;
            style.innerHTML = ".jqx-grid-column-" + CustomJQX.columnheadercell + '{ font-family:' + tempFormat_table.style['fontfamily'] + ';font-weight: ' + tempFormat_table.style['fontweight'] + ';font-style:' + tempFormat_table.style['fontstyle'] + ';text-decoration-line:' + tempFormat_table.style['textdecorationline'] + ';' + setBackCol + '; ' + setFontCol + ';font-size:' + tempFormat_table.style['fontsize'] + 'px;}';
            document.getElementsByTagName('head')[0].appendChild(style);

            subModuleG.objfontcellclass = {};
            subModuleG.objfontcellclass["datafield"] = CustomJQX.columnheadercell;
            subModuleG.objfontcellclass["title"] = CustomJQX.columnheadercell;
            subModuleG.objfontcellclass["value"] = "";
            subModuleG.objfontcellclass["cellclassname"] = 'jqx-grid-column-' + CustomJQX.columnheadercell;
            subModuleG.objfontcellclass["chkcolumnstyleorconditionalstyle"] = true;
            subModuleG.arrytemprowcellclass = subModuleG._setFontcellclass(subModuleG.objfontcellclass, subModuleG.arrytemprowcellclass);
            ctrls.grid.jqxGrid('setcolumnproperty', CustomJQX.columnheadercell, 'cellclassname', 'jqx-grid-column-' + CustomJQX.columnheadercell);

            var arr = customState.customJqxState.format;
            var findex;
            if (/*@cc_on!@*/false || !!document.documentMode) {
                findex = arr.indexOf(arr.filter(function (t) { return t.elName === CustomJQX.columnheadercell; })[0]);
            } else {
                findex = arr.findIndex(function (t) { return t.elName === CustomJQX.columnheadercell; });
            }
            var h = {}
            if (findex == -1) {
                arr.push(tempFormat_table);
            }
            else {
                h.style = {};
                h.style.fontfamily = tempFormat_table.style.fontfamily;
                h.style.fontweight = tempFormat_table.style.fontweight;
                h.style.fontstyle = tempFormat_table.style.fontstyle;
                h.style.textdecorationline = tempFormat_table.style.textdecorationline;
                h.style.color = tempFormat_table.style.color;
                h.style.backgroundcolor = tempFormat_table.style.backgroundcolor;
                h.style.fontsize = tempFormat_table.style.fontsize;
                arr[findex].className = 'jqx-grid-column-' + CustomJQX.columnheadercell;
                arr[findex].applyToSrc = 'column';
                arr[findex].style = h.style;
            }
            CustomJQX.setCustomSaveStateObj(customState);
            checkDNRStatus(CustomJQX.columnheadercell, ctrls);

        }
        else {
            tempFormat_table.applyToSrc = 'aggrtotal';

            if (tempFormat_table.style['color'] == '') {
                setFontCol = '';
            } else {
                setFontCol = 'color:#' + tempFormat_table.style['color'].replace('#', '') + ' !important';
            }
            if (tempFormat_table.style['backgroundcolor'] == '') {
                setBackCol = '';
            } else if (tempFormat_table.style['backgroundcolor'] == 'White/Gray') {
                setBackCol = 'background-color:#e8e8e8 !important';
            } else {
                setBackCol = 'background-color:#' + tempFormat_table.style['backgroundcolor'] + ' !important';
            }

            $("#grid").jqxGrid('beginupdate');
            tempFormat_table.elName = 'aggr-cell';
            tempFormat_table.className = 'jqx-grid-aggr-cell';
            var style = document.createElement('style');
            style.type = 'text/css';
            style.innerHTML = ".jqx-grid-aggr-cell" + '{ font-family:' + tempFormat_table.style['fontfamily'] + ' !important;font-weight: ' + tempFormat_table.style['fontweight'] + ' !important;font-style:' + tempFormat_table.style['fontstyle'] + '!important;text-decoration-line:' + tempFormat_table.style['textdecorationline'] + '!important;' + setBackCol + '; ' + setFontCol + ';font-size:' + tempFormat_table.style['fontsize'] + 'px !important;}';
            document.getElementsByTagName('head')[0].appendChild(style);
            var arr = customState.customJqxState.format;
            var findex;
            if (/*@cc_on!@*/false || !!document.documentMode) {
                findex = arr.indexOf(arr.filter(function (t) { return t.elName === 'aggr-cell'; })[0]);
            } else {
                findex = arr.findIndex(function (t) { return t.elName === 'aggr-cell'; });
            }
            var h = {}
            if (findex == -1) {
                arr.push(tempFormat_table);
            }
            else {
                h.style = {};
                h.style.fontfamily = tempFormat_table.style.fontfamily;
                h.style.fontweight = tempFormat_table.style.fontweight;
                h.style.fontstyle = tempFormat_table.style.fontstyle;
                h.style.textdecorationline = tempFormat_table.style.textdecorationline;
                h.style.color = tempFormat_table.style.color;
                h.style.backgroundcolor = tempFormat_table.style.backgroundcolor;
                h.style.fontsize = tempFormat_table.style.fontsize;
                arr[findex].className = 'jqx-grid-aggr-cell';
                arr[findex].applyToSrc = 'aggrtotal';
                arr[findex].style = h.style;
            }
            $('#grid').jqxGrid('setcolumnproperty', 'aggr-cell', 'cellclassname', 'jqx-grid-aggr-cell');
            $("#grid").jqxGrid('endupdate');
            CustomJQX.setCustomSaveStateObj(customState);
            checkDNRStatus('aggr-cell', ctrls);
        }
        subModuleG._applyconditionformat(ctrls, true);
        ctrls.grid.jqxGrid('hideloadelement');

    }

    function _getTextElementByColor(color, fontorback, ctrls) {
        var tContent, setfontColor, setbackColor;
        if (color == 'transparent' || color == "" || color == "White/Gray") {
            if (fontorback == 'f') {
                tContent = "<div style='text-shadow: none; position: relative; background:" + _currentDefaultFontSetting['color'] + "; padding-bottom: 2px; margin-top: 8px;'>" + _currentDefaultFontSetting['color'] + "</div>";
                _currentFontSetting['color'] = _currentDefaultFontSetting['color'];
                ctrls.ff_previewbox.css("color", _currentDefaultFontSetting['color']);
                ctrls.ff_drpFontBtn.jqxDropDownButton('setContent', tContent);
            }
            else if (fontorback == 'b') {
                tContent = "<div style='text-shadow: none; position: relative; padding-bottom: 2px; margin-top: 8px;'>" + _currentDefaultFontSetting['backgroundcolor'] + "</div>";
                _currentFontSetting['backgroundcolor'] = _currentDefaultFontSetting['backgroundcolor'];
                ctrls.ff_previewbox.css("background-color", _currentDefaultFontSetting['backgroundcolor'] == _defaultFontSetting['backgroundcolor'] ? "white" : _currentDefaultFontSetting['backgroundcolor']);
                ctrls.ff_drpBackBtn.jqxDropDownButton('setContent', tContent);
            }
            return;
        } else {
            color = color.replace("#", "");
            tContent = "<div class='jqx-rc-all' style='text-shadow: none; background:#" + color + "; position: relative; padding-bottom: 2px; margin-top: 6px;'>#" + color + "</div>";
            if (fontorback == 'f') {
                setfontColor = "#" + color;
                _currentFontSetting['color'] = color;
                ctrls.ff_previewbox.css("color", setfontColor);
                ctrls.ff_drpFontBtn.jqxDropDownButton('setContent', tContent);
            }
            else if (fontorback == 'b') {
                setbackColor = "#" + color;
                _currentFontSetting['backgroundcolor'] = color;
                ctrls.ff_previewbox.css("background-color", setbackColor);
                ctrls.ff_drpBackBtn.jqxDropDownButton('setContent', tContent);
            }
            return;
        }

    }

    function _getTextElementByColorGt(color, fontorback, ctrls) {
        var tContent, setfontColor, setbackColor;
        if (color == 'transparent' || color == "" || color == "White/Gray") {
            if (fontorback == 'f') {
                tContent = "<div style='text-shadow: none; position: relative; background:" + _currentDefaultFontSetting['color'] + "; padding-bottom: 2px; margin-top: 8px;'>" + _currentDefaultFontSetting['color'] + "</div>";
                _currentGrandTotalFontSetting['color'] = _currentDefaultFontSetting['color'];
                ctrls.gt_previewbox.css("color", _currentDefaultFontSetting['color']);
                ctrls.gt_drpFontBtn.jqxDropDownButton('setContent', tContent);
            }
            else if (fontorback == 'b') {
                tContent = "<div style='text-shadow: none; position: relative; padding-bottom: 2px; margin-top: 8px;'>" + _currentDefaultFontSetting['backgroundcolor'] + "</div>";
                _currentGrandTotalFontSetting['backgroundcolor'] = _currentDefaultFontSetting['backgroundcolor'];
                ctrls.gt_previewbox.css("background-color", _currentDefaultFontSetting['backgroundcolor'] == _defaultAggFontSetting['backgroundcolor'] ? "white" : _currentDefaultFontSetting['backgroundcolor']);
                ctrls.gt_drpBackBtn.jqxDropDownButton('setContent', tContent);
            }
            return;
        } else {
            color = color.replace("#", "");
            tContent = "<div class='jqx-rc-all' style='text-shadow: none; background:#" + color + "; position: relative; padding-bottom: 2px; margin-top: 6px;'>#" + color + "</div>";
            if (fontorback == 'f') {
                setfontColor = "#" + color;
                _currentGrandTotalFontSetting['color'] = color;
                ctrls.gt_previewbox.css("color", setfontColor);
                ctrls.gt_drpFontBtn.jqxDropDownButton('setContent', tContent);
            }
            else if (fontorback == 'b') {
                setbackColor = "#" + color;
                _currentGrandTotalFontSetting['backgroundcolor'] = color;
                ctrls.gt_previewbox.css("background-color", setbackColor);
                ctrls.gt_drpBackBtn.jqxDropDownButton('setContent', tContent);
            }
            return;
        }

    }

    function _applyReportHeaderTextChange() {
        var customState = CustomJQX.getCustomSaveStateObj();
        var tempArr = [];
        tempArr = customState.reportHeader[_headercontrol[0].id];
        tempArr.text = $(_headercontrol)[0].textContent;
        tempArr.style['fontfamily'] = _currentFontSetting['fontfamily'];
        tempArr.style['fontweight'] = _currentFontSetting['fontweight'];
        tempArr.style['fontstyle'] = _currentFontSetting['fontstyle'];
        tempArr.style['textdecorationline'] = _currentFontSetting['textdecorationline'];
        tempArr.style['backgroundcolor'] = _currentFontSetting['backgroundcolor'];
        tempArr.style['color'] = _currentFontSetting['color'];
        tempArr.style['fontsize'] = _currentFontSetting['fontsize'];

        $(_headercontrol).css("font-family", _currentFontSetting['fontfamily']);
        $(_headercontrol).css("font-weight", _currentFontSetting['fontweight']);
        $(_headercontrol).css("font-style", _currentFontSetting['fontstyle']);
        $(_headercontrol).css("text-decoration-line", _currentFontSetting['textdecorationline']);
        $(_headercontrol).css("background-color", '#' + _currentFontSetting['backgroundcolor']);
        $(_headercontrol).css("color", '#' + _currentFontSetting['color']);
        $(_headercontrol).css("font-size", _currentFontSetting['fontsize'] + 'px');
        if (_currentFontSetting['backgroundcolor'] == '') {
            $(_headercontrol).css("background-color", '');
        }
        if (_currentFontSetting['color'] == '') {
            $(_headercontrol).css("color", '');
        }

    }

    function _applyConditionalformatting() {
        $(_cdfpreviewcontrol).css("font-family", _currentFontSetting['fontfamily']);
        $(_cdfpreviewcontrol).css("font-weight", _currentFontSetting['fontweight']);
        $(_cdfpreviewcontrol).css("font-style", _currentFontSetting['fontstyle']);
        $(_cdfpreviewcontrol).css("text-decoration-line", _currentFontSetting['textdecorationline']);
        $(_cdfpreviewcontrol).css("background-color", '#' + _currentFontSetting['backgroundcolor']);
        $(_cdfpreviewcontrol).css("color", '#' + _currentFontSetting['color']);
        if (_currentFontSetting['fontsize'] != '') {
            $(_cdfpreviewcontrol).css("font-size", _currentFontSetting['fontsize'] + 'px');
        }
        else
            $(_cdfpreviewcontrol).css("font-size", "");
        if (_currentFontSetting['backgroundcolor'] == '') {
            $(_cdfpreviewcontrol).css("background-color", '');
        }
        if (_currentFontSetting['color'] == '') {
            $(_cdfpreviewcontrol).css("color", '');
        }
        var styleformat = "font-family:" + _currentFontSetting['fontfamily'] + ";font-weight:" + _currentFontSetting['fontweight'] + ";font-style:" + _currentFontSetting['fontstyle'] + ";text-decoration-line:" + _currentFontSetting['textdecorationline'] + ";background-color:" + '#' + _currentFontSetting['backgroundcolor'] + ";color:" + '#' + _currentFontSetting['color'] + ";font-size:" + _currentFontSetting['fontsize'] + 'px;';
        return _currentFontSetting;
    }

    function serializeForm(form) {
        var kvpairs = [];
        for (var i = 0; i < form.elements.length; i++) {
            var e = form.elements[i];
            if (!e.name || !e.value) continue; // Shortcut, may not be suitable for values = 0 (considered as false)
            switch (e.type) {
                case 'text':
                case 'textarea':
                case 'password':
                case 'hidden':
                    kvpairs.push(encodeURIComponent(e.name) + "=" + encodeURIComponent(e.value));
                    break;
                case 'radio':
                case 'checkbox':
                    if (e.checked) kvpairs.push(encodeURIComponent(e.name) + "=" + encodeURIComponent(e.value));
                    break;
            }
        }
        return kvpairs.join("&");
    }

    function AutoCompleteCC(el, newArr) {

        var filterString = '';
        var pos = '';
        var curstrg = '';
        el.jqxTextArea({
            placeHolder: "Enter your expression", height: 80, width: '100%', displayMember: 'name', items: 100, valueMember: 'value', source: newArr, searchMode: 'startswithignorecase',
            renderer: function (itemValue, inputValue) {
                var txtvalue = inputValue;
                var trimStr = txtvalue.substring(0, pos - filterString.length);
                txtvalue = trimStr + itemValue + txtvalue.substring(pos, txtvalue.length);
                curstrg = '';
                return txtvalue;
            }
        });

        el.on('input', function (event) {

            if (!event) /* For IE. */ {
                event = window.event;
            }
            var currChar = event.originalEvent.data;

            pos = el.getCursorPosition();
            if (currChar !== null) {
                curstrg += currChar;
            }

            if (curstrg.lastIndexOf('(') !== -1) {
                curstrg = curstrg.substr(curstrg.lastIndexOf('(') + 1, pos - 2);
            }
            if (curstrg.lastIndexOf(')') !== -1) {
                if (curstrg.lastIndexOf(')') == (curstrg.length - 1)) {
                    curstrg = curstrg.replace(')', '');
                }
            }
            if (currChar !== null) {
                filterString = curstrg;
            } else {
                filterString = ' ';
            }
            if (event.originalEvent.inputType == 'deleteContentBackward') {
                const start = el.selectionStart - 1;
                if (currChar == null) {
                    curstrg = curstrg.substring(0, curstrg.length - 1);
                    if (curstrg == '') {
                        filterString = ' ';
                    } else {
                        filterString = curstrg;
                    }
                }
            }
            var regex = /^[0-9-+()]*$/;
            var isValid = regex.test(curstrg);
            if (isValid) {
                filterString = ' ';
                curstrg = '';
            }
            if (currChar == '[') {
                filterString = '[';
                curstrg = '['
            } else if (currChar == ' ') {
                filterString = ' ';
                curstrg = ''
            }
            el.jqxTextArea({
                source: function (query, response) {
                    el.jqxTextArea({ query: filterString });
                    response(newArr);
                }, displayMember: 'name', valueMember: 'value' // added for solving display issue
            });
        });

        el.on('keydown', function (event) {
            var key = event.keyCode || event.charCode;
            if (key == 46) {
                filterString = '';
                curstrg = ''
            }
            if (key == 13) {
                //filterString = ' ';
                curstrg = '';
            }
        });
    }

    function checkDNRStatus(col, ctrls) {
        var customState = CustomJQX.getCustomSaveStateObj();
        var arr = customState.customJqxState.doNotRepeat;
        var ecIndex;
        if (/*@cc_on!@*/false || !!document.documentMode) {
            ecIndex = arr.indexOf(arr.filter(function (newobj) { return newobj.elName === col; })[0]);
        } else {
            ecIndex = arr.findIndex(function (newobj) { return newobj.elName === col; });
        }
        if (ecIndex > -1) {
            if (arr[ecIndex].notRepeat === true) {
                _setUnsetDNRV(ctrls, arr[ecIndex].elName, true);
            }

        }
    }

    function removeDNR(col, ctrls) {
        var customState = CustomJQX.getCustomSaveStateObj();
        var arr = customState.customJqxState.doNotRepeat;
        var ecIndex;
        if (/*@cc_on!@*/false || !!document.documentMode) {
            ecIndex = arr.indexOf(arr.filter(function (newobj) { return newobj.elName === col; })[0]);
        } else {
            ecIndex = arr.findIndex(function (newobj) { return newobj.elName === col; });
        }
        if (ecIndex > -1) {
            if (arr[ecIndex].notRepeat === true) {
                _setUnsetDNRV(ctrls, arr[ecIndex].elName, false);
                arr.splice(ecIndex, 1);
                CustomJQX.setCustomSaveStateObj(customState);
            }
        }
    }

    /**
     * Toggles do-not-repeat
     * @param {any} ctrls Controls
     * @param {boolean} repeatstate true to turn on do-not-repeat, false otherwize
     */
    function toggleTempDNR(ctrls, repeatstate) {
        var customState = CustomJQX.getCustomSaveStateObj();
        var arr = customState.customJqxState.doNotRepeat;
        $.each(arr, function (i, l) {
            if (l.notRepeat === true) {
                _setUnsetDNRV(ctrls, l.elName, repeatstate);
            }
        });
    }


    function showhideLoader(status) {
        if (status == 'show') {
            $('.modalbox').show();
        } else {
            $('.modalbox').hide();
        }
    }

    function initGrandTotalConfig() {
        console.time('initGrandTotalConfig');

        _setCurrentGrandTotalConfig();
        _applyToGrandTotalLabel(true);

        console.timeEnd('initGrandTotalConfig');
    };

    /* returns object */
    jQuery.fn.extend({
        setCursorPosition: function (position) {
            if (this.length == 0) return this;
            return $(this).setSelection(position, position);
        },
        putCursorAtEnd: function () {
            return this.each(function () {
                // Cache references
                var $el = $(this),
                    el = this;

                // Only focus if input isn't already
                if (!$el.is(":focus")) {
                    $el.focus();
                }

                // If this function exists... (IE 9+)
                if (el.setSelectionRange) {

                    // Double the length because Opera is inconsistent about whether a carriage return is one character or two.
                    var len = $el.val().length * 2;

                    // Timeout seems to be required for Blink
                    setTimeout(function () {
                        el.setSelectionRange(len, len);
                    }, 1);

                } else {

                    // As a fallback, replace the contents with itself
                    // Doesn't work in Chrome, but Chrome supports setSelectionRange
                    $el.val($el.val());

                }

                // Scroll to the bottom, in case we're in a tall textarea
                // (Necessary for Firefox and Chrome)
                this.scrollTop = 999999;

            });
        },

        setSelection: function (selectionStart, selectionEnd) {
            if (this.length == 0) return this;
            input = this[0];

            if (input.createTextRange) {
                var range = input.createTextRange();
                range.collapse(true);
                range.moveEnd('character', selectionEnd);
                range.moveStart('character', selectionStart);
                range.select();
            } else if (input.setSelectionRange) {
                input.focus();
                input.setSelectionRange(selectionStart, selectionEnd);
            }

            return this;
        },

        focusEnd: function () {
            this.setCursorPosition(this.val().length);
            return this;
        },

        getCursorPosition: function () {
            var el = $(this).get(0);
            var pos = 0;
            if ('selectionStart' in el) {
                pos = el.selectionStart;
            } else if ('selection' in document) {
                el.focus();
                var Sel = document.selection.createRange();
                var SelLength = document.selection.createRange().text.length;
                Sel.moveStart('character', -el.value.length);
                pos = Sel.text.length - SelLength;
            }
            return pos;
        },

        insertAtCursor: function (myValue) {
            return this.each(function (i) {
                if (document.selection) {
                    //For browsers like Internet Explorer
                    this.focus();
                    sel = document.selection.createRange();
                    sel.text = myValue;
                    this.focus();
                }
                else if (this.selectionStart || this.selectionStart == '0') {
                    //For browsers like Firefox and Webkit based
                    var startPos = this.selectionStart;
                    var endPos = this.selectionEnd;
                    var scrollTop = this.scrollTop;
                    this.value = this.value.substring(0, startPos) + myValue +
                        this.value.substring(endPos, this.value.length);
                    this.focus();
                    this.selectionStart = startPos + myValue.length;
                    this.selectionEnd = startPos + myValue.length;
                    this.scrollTop = scrollTop;
                } else {
                    this.value += myValue;
                    this.focus();
                }
            })
        }
    });
    return {
        bindContextMenu: bindContextMenu,
        callComputedColumnBox: callComputedColumnBox,
        callFontStyleBox: callFontStyleBox,
        callGrandTotalBox: callGrandTotalBox,
        callFormatDataBox: callFormatDataBox,
        callCopyFormatBox: callCopyFormatBox,
        callPageBreakBox: callPageBreakBox,
        setFormattedData: setFormattedData,
        setSavedAggregation: setSavedAggregation,
        setDoNotRepeat: setDoNotRepeat,
        formatStyle: _formatStyle,
        customCellRenderer: customCellRenderer,
        setcustomcellclassforcell: commonFunctions.setcustomcellclassforcell,
        checkDNRStatus: checkDNRStatus,
        removeDNR: removeDNR,
        toggleTempDNR: toggleTempDNR,
        setTableHeaderAggr: setTableHeaderAggr,
        applyAggregation: _applyAggregation,
        calcColWidth: calcColWidth,
        showhideLoader: showhideLoader,
        setFormattedAggrData: _setFormattedAggrData,
        setStyleFormatAggr: _setStyleFormatAggr,
        getaggregateType: _getaggregateType,
        getAggregateState: _getAggregateState,
        isCustomAggregateColumn: _isCustomAggregateColumn,
        setClassAggr: _setClassAggr,
        getGroupAggStatus: _getGroupAggStatus,
        initGrandTotalConfig: initGrandTotalConfig
    };

})(jqxGrid, window);

var CustomJQX = (function ($, subModuleG, subModuleJ) {

    /**
     * @type {ReportResult} 
     */
    var _rptDefination = {};

    /**
     * @type {ReportColumn[]}
     */
    var _reportcolumns;

    /**
     * @type {String}
     */
    var _reportdata;
    var _reportsource;
    var _UIControls;
    var _iscolumngroup = "";

    /**
     * Custom Save State Object
     * @type {CustomSaveState}
     */
    var _customSaveState = {
        reportHeader: {
            companyName: {
                text: '',
                style: {
                    "fontfamily": '',
                    "fontweight": '',
                    "fontstyle": '',
                    "textdecorationline": '',
                    "backgroundcolor": '',
                    "color": '',
                    "fontsize": '',
                    "applyToSrc": ''
                }
            },
            title: {
                text: '',
                style: {
                    "fontfamily": '',
                    "fontweight": '',
                    "fontstyle": '',
                    "textdecorationline": '',
                    "backgroundcolor": '',
                    "color": '',
                    "fontsize": '',
                    "applyToSrc": ''
                }
            },
            dateRange: {
                text: '',
                style: {
                    "fontfamily": '',
                    "fontweight": '',
                    "fontstyle": '',
                    "textdecorationline": '',
                    "backgroundcolor": '',
                    "color": '',
                    "fontsize": '',
                    "applyToSrc": ''
                }
            },
            reportCode: {
                text: '',
                style: {
                    "fontfamily": '',
                    "fontweight": '',
                    "fontstyle": '',
                    "textdecorationline": '',
                    "backgroundcolor": '',
                    "color": '',
                    "fontsize": '',
                    "applyToSrc": ''
                }
            }
        },
        customJqxState: {
            headformat: [],
            alignment: [],
            format: [],
            hiddencolumn: [],
            formatData: [],
            doNotRepeat: [],
            computedColumns: [],
            sortinggrouping: [],
            conditionalformatting: [],
            filtercondition: [],
            headertext: [],
            aggregation: [],
            pageBreak: '',
            sortOrder: [],
            deletecolumns: [],
            columnreorder: [],
            columnwidth: []
        },
        overideDefault: true
    };
    var _maxHeaderTextLength = 40;
    var _localstate;
    var _isReloaded = window.localStorage["isReloaded"];
    var jqxGenMenu;
    var jqxGridMenu;

    /** selected datafield
     * @type {string}
     * */
    var columnheadercell;

    /** selected column header text
     * @type {string}
     */
    var columnheadertext;

    /** selected column index
    * @type {number}
    */
    var columnheaderindex;

    var colWidth; // TODO remove?
    var tempreportdata = [];
    var tempjsonreportdata = [];

    /**
     * Default page size
     * @const {number}
     */
    var basepagesize = 86;

    /**
     * Returns default page size
     * @deprecated getBasePageSize is deprecated. Use getPageSize() instead
     * @returns {number} default page size
     */
    var getBasePageSize = function () {
        return basepagesize;
    };

    /**
     * Returns the page size saved for this report, or a default page size value
     * @returns {number} A numnber of rows per page
     */
    var getPageSize = function () {
        return parseInt(getCustomSaveStateObj().customJqxState.pageBreak) || basepagesize;
    };

    /**
     * @returns {ReportResult} ReportResult
     */
    var getRptData = function () {
        return _rptDefination;
    };

    /**
     * @param {ReportResult} newdata ReportResult
     */
    var setRptData = function (newdata) {
        _rptDefination = newdata;
    };

    /**
     * @returns {ReportColumn[]} An array of ReportColumns for this report
     */
    var getreportColumns = function () {
        return _reportcolumns;
    };

    /**
     * @returns {number} Number of columns in this report
     */
    var getreportColumnsLength = function () {
        return _reportcolumns.length;
    };

    /**
     * @returns {ReportColumn[]} An array of ReportColumns for this report
     */
    var getallreportColumns = function () {
        return _reportallcolumns;
    };

    /**
     * @param {ReportColumn[]} newObj An array of ReportColumns
     */
    var setreportColumns = function (newObj) {
        _reportcolumns = newObj;
    };

    /**
     * @param {string} tar datafield
     */
    var removereportColumns = function (tar) {
        var colIndex;
        if (/*@cc_on!@*/false || !!document.documentMode) {
            colIndex = _reportcolumns.indexOf(_reportcolumns.filter(function (obj) { return obj.datafield === tar; })[0]);
        } else {
            colIndex = _reportcolumns.findIndex(function (obj) { return obj.datafield === tar; });
        }
        if (colIndex !== -1) {
            _reportcolumns.splice(colIndex, 1);
        }
    };

    /**
     * @param {string} tar datafield
     */
    var removeallreportColumns = function (tar) {
        var colIndex;
        if (/*@cc_on!@*/false || !!document.documentMode) {
            colIndex = _reportallcolumns.indexOf(_reportallcolumns.filter(function (obj) { return obj.datafield === tar; })[0]);
        } else {
            colIndex = _reportallcolumns.findIndex(function (obj) { return obj.datafield === tar; });
        }
        if (colIndex !== -1) {
            _reportallcolumns.splice(colIndex, 1);
        }
    };

    var renameColNames = function (arrObj) {
        var i;
        var arrLen = arrObj.length;
        for (i = 0; i < arrLen; i++) {
            const colIndex = _reportcolumns.findIndex(function (obj) { return obj.datafield === arrObj[i].elName; });
            if (colIndex !== -1) {
                _reportcolumns[colIndex].displaytext = arrObj[i].textValue.replace(/(\r\n|\n|\r)/gm, " ");
                _reportcolumns[colIndex].text = arrObj[i].textValue;
            }
            const allColIndex = _reportallcolumns.findIndex(function (obj) { return obj.datafield === arrObj[i].elName; });
            if (allColIndex !== -1) {
                _reportallcolumns[allColIndex].displaytext = arrObj[i].textValue.replace(/(\r\n|\n|\r)/gm, " ");
                _reportallcolumns[allColIndex].text = arrObj[i].textValue;
            }
        }
    };

    var renameColName = function (arrObj) {
        var colIndex;
        if (/*@cc_on!@*/false || !!document.documentMode) {
            colIndex = _reportcolumns.indexOf(_reportcolumns.filter(function (obj) { return obj.datafield === arrObj.elName; })[0]);
        } else {
            colIndex = _reportcolumns.findIndex(function (obj) { return obj.datafield === arrObj.elName; });
        }
        if (colIndex !== -1) {
            _reportcolumns[colIndex].displaytext = arrObj.textValue.replace(/(\r\n|\n|\r)/gm, " ");
            _reportcolumns[colIndex].text = arrObj.textValue;
        }
        var allColIndex;
        if (/*@cc_on!@*/false || !!document.documentMode) {
            allColIndex = _reportallcolumns.indexOf(_reportallcolumns.filter(function (obj) { return obj.datafield === arrObj.elName; })[0]);
        } else {
            allColIndex = _reportallcolumns.findIndex(function (obj) { return obj.datafield === arrObj.elName; });
        }
        if (allColIndex !== -1) {
            _reportallcolumns[allColIndex].displaytext = arrObj.textValue.replace(/(\r\n|\n|\r)/gm, " ");
            _reportallcolumns[allColIndex].text = arrObj.textValue;
        }
    };

    /**
     * @param {string} colname datafield
     * @returns {('string'|'date'|'number')} column type
     */
    var getreportColumnsType = function (colname) {
        var columnType = '';
        $.each(_reportcolumns, function (i, l) {
            if (l.datafield === colname) {
                columnType = l.type;
                columnType === 'float' ? columnType = 'number' : columnType = columnType;
            }
        });
        return columnType;
    };

    /**
     * @returns {CustomSaveState} CustomJqxState
     */
    var getCustomSaveStateObj = function () {
        return _customSaveState;
    };

    /**
     * @param {CustomSaveState} newCustObj A CustomSaveState object
     */
    var setCustomSaveStateObj = function (newCustObj) {
        _customSaveState = newCustObj;
    };

    /**
     * @returns {CustomJqxState} CustomJqxState
     */
    var getState = function () {
        return getCustomSaveStateObj().customJqxState;
    };

    /**
     * Saves given column as hidden
     * @param {string} id Column ID aka datafield
     * @param {string} title Column display text
     */
    var hideColumn = function (id, title) {
        var state = getState();
        if (!Array.isArray(state.hiddencolumn)) {
            state.hiddencolumn = [];
        }
        var column = state.hiddencolumn.filter(function (x) { return x.id === id; })[0];
        if (!column) {
            var item = { id: id, title: title, isshowcol: false };
            state.hiddencolumn.push(item);
        }
    };

    /**
     * Returns the value indicating whether given column is hidden
     * @param {string} id Column ID aka datafield
     * @returns {boolean} The value is true if the column is hidden, false otherwise
     */
    var isColumnHidden = function (id) {
        var hiddencolumn = getCustomSaveStateObj().customJqxState.hiddencolumn || [];
        return hiddencolumn.some(function (x) {
            return x.id === id;
        });
    };

    /**
     * Returns the value indicating whether given column is deleted
     * @param {string} id Column ID aka datafield
     * @returns {boolean} The value is true if the column is deleted, false otherwise
     */
    var isColumnDeleted = function (id) {
        var deletecolumns = getCustomSaveStateObj().customJqxState.deletecolumns || [];
        return deletecolumns.some(function (x) {
            return x.id === id;
        });
    };

    /**
     * Returns the value indicating whether given column is computed
     * @param {string} datafield Column ID aka datafield
     * @returns {boolean} The value is true if the column is computed, false otherwise
     */
    var isColumnComputed = function (datafield) {
        var columns = getCustomSaveStateObj().customJqxState.computedColumns || [];
        var id = datafield.toLowerCase();
        return columns.some(function (x) {
            return x.SqlColumnName.toLowerCase() === id;
        });
    };

    /**
     * Returns the value indicating whether do-not-repeat is enabled for given column
     * @param {string} datafield Column ID aka datafield
     * @returns {boolean} The value is true if do-not-repeat is enabled, false otherwise
     */
    var isColumnNotRepeat = function (datafield) {
        var columns = getCustomSaveStateObj().customJqxState.doNotRepeat || [];
        return columns.some(function (x) {
            return x.elName === datafield && x.notRepeat;
        });
    };

    /**
    * Returns the value indicating whether given column is neither hidden nor deleted
    * @param {string} datafield Column ID aka datafield
    * @returns {boolean} The value is true if the column is displayed, false otherwise
    */
    var isColumnDisplayed = function (datafield) {
        return !isColumnHidden(datafield) && !isColumnDeleted(datafield);
    };

    /**
     * Returns the list of dispalyed columns saved for current report.
     * Column is displayed if it is not hidden and not deleted.
     * @returns {ReportColumn[]} An array of dispalyed report columns
     */
    var getDisplayedColumns = function () {
        var self = this;
        return getreportColumns().filter(function (x) {
            return !self.isColumnHidden(x.datafield) && !self.isColumnDeleted(x.datafield);
        });
    };

    /**
     * Returns the list of hidden columns saved for current report
     * @returns {ReportColumn[]} An array of hidden report columns
     */
    var getHiddenColumns = function () {
        var self = this;
        return getreportColumns().filter(function (x) {
            return self.isColumnHidden(x.datafield);
        });
    };

    /**
     * Saves column width
     * @param {string} id Column ID aka datafield
     * @param {number} width Column width in pixels
     */
    var setColumnWidth = function (id, width) {
        var state = getCustomSaveStateObj().customJqxState;
        if (!Array.isArray(state.columnwidth)) {
            state.columnwidth = [];
        }
        var column = state.columnwidth.filter(function (x) { return x.id === id; })[0];
        if (column) {
            column.width = width;
        } else {
            var item = { id: id, width: width };
            state.columnwidth.push(item);
        }
    };

    /**
     * Returns the width of given column if it was previously saved, or undefined otherwise
     * @param {string} id Column ID aka datafield
     * @returns {number|undefined} Column width
     */
    var getColumnWidth = function (id) {
        var columnwidth = getCustomSaveStateObj().customJqxState.columnwidth || [];
        var column = columnwidth.filter(function (x) { return x.id === id; })[0];
        return column ? column.width : undefined;
    };

    /**
     * Returns the sorted list of groups saved for current report
     * @returns {string[]} sorted array of groups
     */
    var getGroups = function () {
        var sortinggrouping = getCustomSaveStateObj().customJqxState.sortinggrouping || [];
        return sortinggrouping.filter(function (x) {
            return x.isgroup;
        }).sort(function (a, b) {
            return a.position - b.position;
        }).map(function (x) {
            return x.title;
        });
    };

    /**
     * Returns the list of sortinggrouping data saved for current report sorted by {position}
     * @returns {SortingGroupingItem[]} A sorted array of sorting and grouping data
     */
    var getSortingGrouping = function () {
        var sortinggrouping = getCustomSaveStateObj().customJqxState.sortinggrouping || [];
        return sortinggrouping.sort(function (a, b) {
            return a.position - b.position;
        });
    };

    /**
     * Return the value indicating whether this report is standard or user defined
     * @returns {boolean} True when the report is standard, false otherwise
     * */
    var isStandardReport = function () {
        var rptData = CustomJQX.getRptData();
        return rptData && rptData.Report && rptData.Report.StandardReport;
    };

    // Create the general report information block
    var createGeneralDOMElements = function () {
        var _appendHTML = '';
        _appendHTML = "<div class='container-fluid generalbox'><div class='col-2'><h6 class='title-date report-table-header-inner-div' id='txtReportRunDate'>Report Run: 09/21/2018</h6></div><div class='col-8'><h3 class='modal-title company report-table-header-inner-div' id='companyName'></h3><h3 class='modal-title company report-table-header-inner-div' id='title'></h3><h6 class='modal-title title-parameters report-table-header-inner-div' id='dateRange'></h6></div><div class='col-2'><h6 class='modal-title title-report-code report-table-header-inner-div' id='reportCode'></h6></div></div>";
        $('#grid').before(_appendHTML);
    };

    var createfontformatpopup = function () {
        var _appendHTML = '';
        _appendHTML = '<div style="display: none;" id="jqxstylepopup"><div id="divstylepopup"><div> <!--img width="14" height="14" src="./styles/images/help.png" alt="" /--> Font and Fill</div><div class="sty_popbox"><div id="div3"><div class="sty_font_size" id="div4"><div class="sty_font_label"><div>Font:</div><div><div id="jqxfontdropdown" style="float:left;"></div><div style="float:left;"> <input type="button" class="secButton rightButton" id="btnSetAutoFontName" value="Default" /></div></div></div><div class="sty_font_ctrl"><div>Size:</div><div><div id="jqxsizedropdown" style="float:left;"></div><div style="float:left;"> <input type="button" class="secButton rightButton" id="btnSetAutoFontSize" value="Default" /></div></div></div></div><div class="sty_font_size" id="div1"><div class="sty_colorpicker"><div>Font Color:</div><div><div id="fontdropDownButton" style="float:left;"><div style="padding: 3px;z-index:3500;"><div id="jqxfontcolor"></div></div></div><div style="float:left;"> <input type="button" class="secButton rightButton" id="btnSetAutoFontColor" value="Default" /></div></div></div><div class="sty_colorpicker side_r"><div>Background Color:</div><div><div id="backcdropDownButton" style="float:left;"><div style="padding: 3px;z-index:3500;"><div id="jqxbackgroundcolor"></div></div></div><div style="float:left;"> <input type="button" class="secButton rightButton" id="btnSetAutoBackColor" value="Default" /></div></div></div></div><div class="sty_font_size"><div class="sty_bold_box"><div> <input type="button" class="btnSquare" id="btnBold" value="B" /> <input type="button" class="btnSquare" id="btnItalic" value="I" /> <input type="button" class="btnSquare" id="btnunderline" value="U" /></div></div><div class="sty_applyto"><div><div class="sty_col" id="jqxrbntable"> Apply to Table</div><div class="sty_col" id="jqxrbncolumn"> Apply to Column</div><div class="sty_col" id="jqxrbnaggrtotal"> Apply to Aggregation total</div></div></div></div><div class="sty_font_size"><div class="sty_preview_box"><div><div id="divpreviewtext">Preview</div></div></div></div><div class="sty_font_size"><div style="float:right; margin-top:10px; margin-bottom:10px;"><div> <input type="button" id="btnokstyle" value="OK" style="margin-right: 10px" /> <input type="button" id="btncancelstyle" value="Cancel" /></div></div></div></div></div></div></div>';
        $('body').append(_appendHTML);
    };

    var createdeleteconfirmpopup = function () {
        var _appendHTML = '';
        _appendHTML = '<div id="jqxDeleteColumnconfirm" style="display:none"><div>Delete Column</div><div style="text-align:center; padding-top:10px;"><div id="deleteboxcontent"><h3 class="customh3">Are you sure?</h3><div style="margin-top: 30px; margin-bottom: 30px;"><input type="button" id="btndeleteok" value="Yes" style="margin-right: 10px" /><input type="button" id="btndeletecancel" value="No" /></div></div><div id="nodeletecontent"><p>This column is a referenced column. Kindly first delete this column from formulas.</p><div style="margin-top: 30px;"><input type="button" id="btnnodeleteok" value="OK" style="margin-right: 10px" /></div></div></div></div>';
        $('body').append(_appendHTML);
    };

    var createcomputedcolumnpopup = function () {
        var _appendHTML = '';
        _appendHTML = '<div style="display: none;" id="jqxComputedColumnpopup"><div id="newComputedColumn"><div> <!--img width="14" height="14" src="styles/images/help.png" alt="" /-->New Computed Column</div><div><form id="frmCC_post"><div class="cc_form"><div class="row"> <label>Column Label</label><div class="control"> <input id="cc_txtColumnLabel" type="text" /></div></div><div class="row"><div class="inline"> <label>Select Category</label><div class="control"><div id="cc_drpCategory"></div></div></div><div class="inline"> <label>Select Functions</label><div class="control"><div id="cc_drpFunctions"></div> <span class="lbl_help"></span></div></div></div><div id="helptxtbox"></div><div class="customerrormsg" id="errtxtbox"></div><div class="frmComputeColumns" id="frmComputeColumns"></div></div></form><div><div style="float: right; margin-top: 15px; margin-bottom: 15px;"> <input type="button" id="cc_ok" value="OK" style="margin-right: 10px" /> <input type="button" id="cc_cancel" value="Cancel" /></div></div></div></div></div>';
        $('body').append(_appendHTML);
    };

    var createformatdatapopup = function () {
        var _appendHTML = '';
        _appendHTML = '<div style="display: none;" id="jqxFormatDataPopup"><div id="formatDataWindow"><div> <!--img width="14" height="14" src="styles/images/help.png" alt="" /-->String Column Format</div><div><div class="inline-form"><div class="customerrormsg" id="errformattxt"></div><div class="row"> <label>Format <span class="fd_lbl_dataType"></span> As</label><div class="control"><div id="fd_drpFormat"></div></div></div><form id="frm_formattype"></form><div class="helptxt" id="fd_helphtml"></div></div><div><div style="float: right; margin-top: 15px; margin-bottom: 15px;"> <input type="button" id="fd_ok" value="OK" style="margin-right: 10px" /> <input type="button" id="fd_cancel" value="Cancel" /></div></div></div></div></div>';
        $('body').append(_appendHTML);
    };

    var createcopyformatpopup = function () {
        var _appendHTML = '';
        _appendHTML = '<div style="display: none;" id="jqxCopyFormatPopup"><div id="copyFormatDataWindow"><div> <!--img width="14" height="14" src="styles/images/help.png" alt="" /-->Copy Number Format</div><div><div style="margin-top: 10px" class="inline-form"><label>Select target column to apply formatting</label><div style="margin-top: 5px" id="cf_listcolumns"></div></div><div><div style="float: right; margin: 10px 0px;"> <input type="button" id="cf_ok" value="OK" style="margin-right: 10px" /> <input type="button" id="cf_cancel" value="Cancel" /></div></div></div></div></div>';
        $('body').append(_appendHTML);
    };

    var createconditionformatpopup = function () {
        var _appendHTML = '';
        _appendHTML = '<div id=jqxconditformatpopup style=display:none><div id=divconditformatpopup style=z-index:1801!important><div>Conditional Formatting</div><div class=window-content><div id=divrcdfuntimecontrols><div id=cdfpopuperrormessage style=display:none></div><div id="cdferrormsg" class="customerrormsg">All Fields are mandatory.</div><div id=divcdfstatictimecontrols class=clearAll></div><div class=cdf_addrule><a href=# id=hrefcdfaddrule>Add Rule</a></div><div class=cdf_floatright><div><input id=btnconditformatOk type=button value=OK style=margin-right:10px> <input id=btnconditformatCancel type=button value=Cancel></div></div></div></div></div></div>';
        $('body').append(_appendHTML);
    };

    var createselectvaluespopup = function () {
        var _appendHTML = '';
        _appendHTML = '<div id=jqxSelectvaluetPopup style=display:none><div id=selectvaluetPopup><div>Select Values</div><div class=window-content><div><div><div class=cdfsv_specify id=jqxrblspecify>Specify literal value</div><div class=cdfsv_datafield id=jqxrbldatafield>Use value from data field</div></div></div><div class=clearAll style=margin-top:50px><div class=cdf_height id=divselectedvalues1><div class="ctrl-label lbl_controls">Value:</div><div class="ctrl-box cdfsv_input"style=margin-left:0><input id=jqxcdfinputselectvalue></div><div class=ctrl-misc style=padding-top:8px><a class=cdfsv_linkselectvalue href=javascript:void(0); id=hrefcdfselectValue style=margin-left:0>Select Values</a></div></div><div class="cdfsv_selectedvalues2 ctrl-long"id=divselectedvalues2><div id=jqxdrpselectedvalues></div></div><div id=divcdfselectvalues style=display:none><div class=cdf_height><div class=ctrl-label><label class=lbl_controls>Find Value:</label></div><div class=ctrl-box><input id=jqxcdffindinput> <input id=btncdffind type=button value=Find class=secButton><div class=clearAll><div id=jqxlistcondtformat style=margin-top:-5px></div></div></div></div></div></div><div class=clearAll><div class=cdfsv_button style="margin:15px 0"><input id=cfdsv_ok type=button value=OK> <input id=cfdsv_cancel type=button value=Cancel></div></div></div></div></div>';
        $('body').append(_appendHTML);
    };

    var createfilterpopup = function () {
        var _appendHTML = '';
        _appendHTML = '<div id=jqxfilterpopup style=display:none><div id=divfilterpopup><div>Filter</div><div class=window-content><div class=clearAll><div id="fberrormsg" class="customerrormsg">All Fields are mandatory.</div><div class=ctrl-label><label class=lbl_controls>Filter By:</label></div><div class=ctrl-box><div class=lbl_controls id=jqxfbfilterbyropdown></div></div></div><div class="clearAll cdf_height"><div class="lbl_controls ctrl-label">Condition:</div><div class=ctrl-box><div id=jqxfbconditionropdown></div></div></div><div class=clearAll><div class="clearAll cdf_height"id=divfbcond1><div class=ctrl-label><label class=lbl_controls>Value 1:</label></div><div class=ctrl-box id=divfbinputvalue><input id=jqxfbinputselectvalue></div><div class=ctrl-box id=jqxfblistIncondition></div><div class=ctrl-misc style=padding-top:10px><a href=javascript:void(0); id=hreffbselectvalue style=margin-left:5px>Select Values</a> &nbsp;<a style="margin-left:3px; display:block" href="javascript:void(0);" id="hreffbclearselectedvalues">Clear Selected Values</a></div><div class=ctrl-misc id=divfbclearvalues style=padding-top:10px><a href=javascript:void(0); id=hreffbINclearvalues style=margin-left:5px>Clear Values</a></div></div><div class="clearAll cdf_height"id=divfbcond2 style=display:none><div class=ctrl-label><label class=lbl_controls>Value 2:</label></div><div class=ctrl-box><input id=jqxfbinputselectvalue2></div><div style=padding-top:8px><a href=javascript:void(0); id=hreffbselectvalue2 style=margin-left:5px>Select Values</a></div></div></div><div class=clearAll id=divfilterselectedvalues style=display:block;margin-top:8px><div class=clearAll><div class=ctrl-label><label class=lbl_controls>Find Value:</label></div><div class=ctrl-box><input id=jqxfbfinputfindvalue> <input id=btnfbfind type=button value=Find class=secButton><div class=clearAll><div id=jqxfblistselectvalues></div></div></div></div></div><div class=clearAll style=margin-top:10px;text-align:center><a href=javascript:void(0); id=hrefadvancefilter class=poplink>Advance filter</a> <a href=javascript:void(0); id=hrefclearfilter class=poplink>Clear filter</a></div><div class="clearAll cdfsv_margin20"><div style=float:right;margin-top:15px><input id=btnfilterOk type=button value=OK style=margin-right:10px> <input id=btnfilterCancel type=button value=Cancel></div></div></div></div></div>';

        $('body').append(_appendHTML);
    };

    var createadvancefilterpopup = function () {
        var _appendHTML = '';
        _appendHTML = '<div id=jqxadvancefilterpopup style=display:none><div id=divadvancefilterpopup><div>Advance Filter</div><div class=window-content><div id="afberrormsg" class="customerrormsg">All Fields are mandatory.</div><div class=cdf_height><div class=ctrl-label><label class=lbl_controls>Filter By:</label></div><div class=ctrl-box id=jqxaffilterbyropdown></div></div><div class=cdf_height><div class=ctrl-label><label class=lbl_controls>Condition:</label></div><div class=ctrl-box><div id=jqxafconditionropdown></div></div></div><div id=divconditioncontrols><div class=clearAll id=divcond1 style=display:none><div class=ctrl-long id=divafselectcontrols style=margin-top:5px;margin-bottom:5px><div id=jqxafrblspecify1 style=float:left>Specify literal value</div><div id=jqxafrbldatafield1>Use value from data field</div></div><div id=divafselectcontrols2><div id=divafselectedvalues1><div class=ctrl-label><label class=lbl_controls>Value:</label></div><div class=ctrl-box id=divafselectinputvalue1><input id=jqxaffinputselectvalue1></div><div class=ctrl-box id=jqxafInCondition></div><div class=ctrl-misc style=padding-top:10px><a href=javascript:void(0); id=hrefafselectValue1 style=margin-left:5px>Select Values</a>&nbsp;<a style="margin-left:3px; display:block" href="javascript:void(0);" id="hrefafbclearselectedvalues">Clear Selected Values</a></div><div class=ctrl-misc id=divafclearvalues><a href=javascript:void(0); id=hrefafclearvalues style=margin-left:5px>Clear Values</a></div></div><div id=divafselectedvalues12><div class=ctrl-long id=jqxdrpafselectedvalues1></div></div></div></div><div class=clearAll id=divcond2 style=display:none><div class=ctrl-long style=margin-top:10px><div id=jqxafrblspecify2 style=float:left>Specify literal value</div><div id=jqxafrbldatafield2>Use value from data field</div></div><div id=divafselectedvalues2><div class=ctrl-label><label class=lbl_controls>Value:</label></div><div class=ctrl-box><input id=jqxaffinputselectvalue2></div><div class=ctrl-misc style=padding-top:10px><a href=javascript:void(0); id=hrefafselectValue2 style=margin-left:5px>Select Values</a></div></div><div id=divafselectedvalues22><div class=ctrl-long id=jqxdrpafselectedvalues2></div></div></div><div class=clearAll id=divaffilterselectedvalues style=display:none><div class=clearAll><div class=ctrl-label><label class=lbl_controls>Find Value:</label></div><div class=ctrl-box><input id=jqxaffinputfindvalue> <input id=btnaffind type=button value=Find class=secButton><div class=clearAll><div id=jqxaflistselectvalues></div></div></div></div></div></div><div id=divafaddcondition style=margin-top:50px;margin-left:100px><div style=float:left><a href=javascript:void(0); id=hrefaddcondition>Add Condition</a></div><div style=float:left;margin-left:20px><a href=javascript:void(0); id=hrefchangecondition>Change Condition</a></div></div><div class="clearAll cdfsv_margin50"id=divaffilterbox><div>Filter</div><div style="border:1px solid;border-color:#ffd0ba;height:125px;padding:5px"><div id=jqxconditiontextarea style="width:80%;float:left;border:1px solid;border-color:#ffd0ba"></div><div style=width:25%;float:right><input id=btnafand type=button value=and class=secButton-small style=margin-right:10px> <input id=btnafor type=button value=or class=secButton-small> <input id=btnafnot type=button value=not class=secButton-small style=margin-right:10px> <input id=btnafright type=button value=( class=secButton-small> <input id=btnafleft type=button value=) class=secButton-small style=margin-right:10px> <input id=btnafdelete type=button value=Delete class=secButton-small> <input id=btnvalidate type=button value=Validate.. class=secButton-small style=width:100%></div></div></div><div class=cdfsv_margin20><div style=float:right;margin-top:15px><input id=btnadvancefilterOk type=button value=OK style=margin-right:10px> <input id=btnadvancefilterCancel type=button value=Cancel></div></div></div></div></div>';
        $('body').append(_appendHTML);
    };

    var createaggregatepopup = function () {
        var _appendHTML = '';
        _appendHTML = '<div style="display: none;" id="jqxaggregatepopup"><div id="divaggregatepopup"><div> <!--img width="14" height="14" src="styles/images/help.png" alt="" /--> Aggregation</div><div class="window-content"><div class="aggregationbox"><div style="display: none;" class="cdferrormessage" id="agpopuperrormessage"></div><div class="ag_controls"><div class="cdf_height"><div style="float: left;"> <label class="lbl_controls">Selected Column:<label></div><div style="float: left;margin-left: 10px;" class="lbl_controls" id="divagcloumnname"></div></div><div class="divagRuntimecontrols" id="divagRuntimecontrols"></div></div><div class="cdf_addrule"> <a id="hrefaddaggregate" href="javascript:void(0);">Add Aggregation</a></div><div><div class="cdf_floatright" style="margin-top:10px; margin-bottom:10px;"><div> <input type="button" id="btnagOk" value="OK" style="margin-right: 10px" /> <input type="button" id="btnagCancel" value="Cancel" /></div></div></div></div></div></div></div>';
        $('body').append(_appendHTML);
    };

    var createpagebreakpopup = function () {
        var _appendHTML = '';
        _appendHTML = '<div style="display: none;" id="jqxpagebreakpopup"> <div id="divpagebreakpopup"> <div> <!--img width="14" height="14" src="styles/images/help.png" alt="" /-->Page Break </div> <div> <div class="customerrormsg" id="errmsg_pb"></div><div> <label>Interval</label> <input type="number" min="1" max="999" id="txtpagebreak" name="txtpagebreak" /> <div class="clearAll" style="margin:20px 0px;"><div class="cdf_floatright"> <div> <input type="button" id="btnPB_Ok" value="OK" style="margin-right: 10px" /> <input type="button" id="btnPB_Cancel" value="Cancel" /> </div> </div> </div> </div> </div> </div> </div>';
        $('body').append(_appendHTML);
    };

    var createAdvTextareaBox = function () {
        var _appendHTML = '';
        _appendHTML = '<div class="advancedpopup-textarea"></div>';
        $('body').append(_appendHTML);
    };

    /**
     * Bind the DOM elements
     * @returns {Object.<any, JQuery<HTMLElement>>} Controls
     */
    var bindUI = function () {
        var self = {};
        self.default = $('.defaultgrid');
        self.generalLabels = $('#jqxWidget .modal-title');
        self.genCompanyName = $('#companyName');
        self.genReportTitle = $('#title');
        self.genDateRange = $('#dateRange');
        self.genReportRunDate = $('#txtReportRunDate');
        self.genReportCode = $('#reportCode');
        self.genChangeText = $('.genMenu_text');
        self.genChangeStyle = $('.genMenu_style');
        self.grid = $('#grid');
        self.gridheader = $('#ghchangetext');
        self.formatFont = $('.formatFont');
        self.showCol = $('#divShow');
        self.hideCol = $('#divHide');
        self.deleteCol = $('#divDeleteCol');

        // Customize Columns (Display Columns) window
        self.dc_window = $("#dc_window");

        self.lnkDoNotRepeat = $('#divDNRV');
        self.menuFilter = $('#menuFilter');
        self.deleteConfirmpopup = $('#jqxDeleteColumnconfirm');
        self.deleteConfirmOk = $('#btndeleteok');
        self.sortAsc = $('#divAsc');
        self.sortDesc = $('#divDesc');
        self.sortRemove = $('#divRemoveSort');
        self.alignLeft = $("#leftbutton");
        self.alignRight = $("#rightbutton");
        self.alignCenter = $("#centerbutton");
        self.alignHLeft = $("#hleftbutton");
        self.alignHCenter = $("#hcenterbutton");
        self.alignHRight = $("#hrightbutton");
        self.copyStyle = $("#divCopyStyle");
        self.btnSaveState = $("#saveState");
        self.btnLoadState = $("#loadState");
        self.formatFontPopup = $("#jqxstylepopup");
        self.ff_innerPopup = $('#divstylepopup');
        self.ff_btnok = $('#btnokstyle');
        self.ff_btncancel = $('#btncancelstyle');
        self.ff_bold = $('#btnBold');
        self.ff_italic = $('#btnItalic');
        self.ff_underline = $('#btnunderline');
        self.ff_previewbox = $("#divpreviewtext");
        self.ff_btntable = $("#jqxrbntable");
        self.ff_btncolumn = $("#jqxrbncolumn");
        self.ff_btnaggrtotal = $("#jqxrbnaggrtotal");
        self.ff_drpFont = $('#jqxfontdropdown');
        self.ff_drpsize = $('#jqxsizedropdown');
        self.ff_drpFontBtn = $("#fontdropDownButton");
        self.ff_fontColor = $("#jqxfontcolor");
        self.ff_drpFontBtn_popup = $('#dropDownButtonPopupfontdropDownButton');
        self.ff_drpBackBtn = $("#backcdropDownButton");
        self.ff_backColor = $("#jqxbackgroundcolor");
        self.ff_drpBackBtn_popup = $('#dropDownButtonPopupbackcdropDownButton');
        self.ff_SetAutoFontColor = $("#btnSetAutoFontColor");
        self.ff_SetAutoBackColor = $("#btnSetAutoBackColor");
        self.ff_SetAutoFontName = $("#btnSetAutoFontName");
        self.ff_SetAutoFontSize = $("#btnSetAutoFontSize");
        self.applyToBox = $(".sty_applyto");

        self.editGrandTotalPopup = $("#jqxgrandtotalpopup");
        self.gt_btnok = $('#gt_btnokstyle');
        self.gt_btncancel = $('#gt_btncancelstyle');
        self.gt_innerPopup = $('#gt_divstylepopup');
        self.gt_btnok = $('#gt_btnokstyle');
        self.gt_btncancel = $('#gt_btncancelstyle');
        self.gt_name = $("#gt_name_input");
        self.gt_bold = $('#gt_btnBold');
        self.gt_italic = $('#gt_btnItalic');
        self.gt_underline = $('#gt_btnunderline');
        self.gt_previewbox = $("#gt_divpreviewtext");
        self.gt_drpFont = $('#gt_jqxfontdropdown');
        self.gt_drpsize = $('#gt_jqxsizedropdown');
        self.gt_drpFontBtn = $("#gt_fontdropDownButton");
        self.gt_fontColor = $("#gt_jqxfontcolor");
        self.gt_drpFontBtn_popup = $('#dropDownButtonPopupgt_fontdropDownButton');
        self.gt_drpBackBtn = $("#gt_backcdropDownButton");
        self.gt_backColor = $("#gt_jqxbackgroundcolor");
        self.gt_drpBackBtn_popup = $('#dropDownButtonPopupgt_backcdropDownButton');
        self.gt_SetAutoFontColor = $("#gt_btnSetAutoFontColor");
        self.gt_SetAutoBackColor = $("#gt_btnSetAutoBackColor");
        self.gt_SetAutoFontName = $("#gt_btnSetAutoFontName");
        self.gt_SetAutoFontSize = $("#gt_btnSetAutoFontSize");

        self.lnkComputedColumns = $('#divComputedColumn');
        self.lnkEditComputedColumns = $('#divEditComputedColumn');
        self.computedColumnsPopup = $('#jqxComputedColumnpopup');
        self.createComputedColumns = $('#newComputedColumn');
        self.cc_txtColumnLabel = $('#cc_txtColumnLabel');
        self.cc_drpCategory = $('#cc_drpCategory');
        self.cc_drpFunctions = $('#cc_drpFunctions');
        self.cc_ok = $('#cc_ok');
        self.cc_cancel = $('#cc_cancel');
        self.sg_menushowdetails = $('#divShowDetails');
        self.sg_menuhidedetails = $('#divHideDetails');
        self.sg_menusortgroup = $('#divSortGroup');

        // Sorting & Grouping window
        self.sg_popup = $('#divsortingpopup');

        self.lnkFormatData = $('#lnk_FormatData');
        self.formatDataPopup = $('#formatDataPopup');
        self.createFormatData = $('#formatDataWindow');
        self.fd_txtFormatCode = $('#fd_txtFormatCode');
        self.fd_drpFormat = $('#fd_drpFormat');
        self.fd_ok = $('#fd_ok');
        self.fd_cancel = $('#fd_cancel');
        self.fd_rowCustomCode = $('#row_customCode');
        self.fd_formatTypeParam = $("#frm_formattype");
        self.lnkCopyFormat = $("#lnk_CopyFormat");
        self.copyFormatPopup = $('#jqxCopyFormatPopup');
        self.createCopyFormat = $('#copyFormatDataWindow');
        self.cf_ok = $('#cf_ok');
        self.cf_cancel = $('#cf_cancel');
        self.cf_listcolumns = $('#cf_listcolumns');
        self.cdf_condtformat = $("#cdf_condtformat");
        self.cdf_btnok = $("#btnconditformatOk");
        self.cdf_btncancel = $("#btnconditformatCancel");
        self.cdf_mainpopup = $('#jqxconditformatpopup');
        self.cdf_popup = $('#divconditformatpopup');
        self.cdf_addrule = $('#hrefcdfaddrule');
        self.cfdsv_ok = $('#cfdsv_ok');
        self.cfdsv_cancel = $('#cfdsv_cancel');
        self.cdfsv_popup = $('#selectvaluetPopup');
        self.cdfsv_rblspecify = $('#jqxrblspecify');
        self.cdfsv_rbldatafield = $('#jqxrbldatafield');
        self.cdfsv_selectvalue = $('#jqxcdfinputselectvalue');
        self.cdfsv_selectvalue1 = $('#divselectedvalues1');
        self.cdfsv_selectvalue2 = $('#divselectedvalues2');
        self.cdfsv_datafield = $('#jqxdrpselectedvalues');
        self.fb_filter = $("#divFilter");
        self.fb_btnok = $("#btnfilterOk");
        self.fb_btncancel = $("#btnfilterCancel");
        self.fb_mainpopup = $("#jqxfilterpopup");
        self.fb_popup = $("#divfilterpopup");
        self.afhrefadvancefilter = $('#hrefadvancefilter');
        self.fbselecvalues = $('#hreffbselectvalue');
        self.fbdeletevalues = $('#hreffbclearselectedvalues');
        self.fbselecvalues2 = $('#hreffbselectvalue2');
        self.fbdisplayselecvalues = $('#divfilterselectedvalues');
        self.fblistboxCols = $('#jqxfblistselectvalues');
        self.fbclearfilters = $('#hrefclearfilter');

        self.fbINclearfilters = $('#hreffbINclearvalues');
        self.af_btnok = $("#btnadvancefilterOk");
        self.af_btncancel = $("#btnadvancefilterCancel");
        self.af_mainpopup = $("#jqxadvancefilterpopup");
        self.af_popup = $("#divadvancefilterpopup");
        self.afhrefadvancefilter = $('#hrefadvancefilter');
        self.afselecvalues1 = $("#hrefafselectValue1");
        self.afbdeletevalues1 = $('#hrefafbclearselectedvalues');
        self.afselecvalues2 = $("#hrefafselectValue2");
        self.aflistboxCols = $("#jqxaflistselectvalues");
        self.afdisplayselecvalues = $('#divaffilterselectedvalues');
        self.af_filterdrp = $('#jqxaffilterbyropdown');
        self.af_conditiondrp = $('#jqxafconditionropdown');
        self.af_conditionctrls = $('#divconditioncontrols');
        self.af_rbl1 = $("#jqxafrblspecify1");
        self.af_rbl2 = $("#jqxafrbldatafield1");
        self.af_divselect1 = $("#divafselectedvalues1");
        self.af_divselect2 = $("#divafselectedvalues12");
        self.af_drp1 = $("#jqxdrpafselectedvalues1");

        self.af_rbl21 = $("#jqxafrblspecify2");
        self.af_rbl22 = $("#jqxafrbldatafield2");
        self.af_divselect21 = $("#divafselectedvalues2");
        self.af_divselect22 = $("#divafselectedvalues22");
        self.af_drp2 = $("#jqxdrpafselectedvalues2");
        self.af_txtarea = $("#jqxconditiontextarea");
        self.af_addcondition = $("#hrefaddcondition");
        self.af_changecondition = $("#hrefchangecondition");
        self.af_and = $("#btnafand");
        self.af_or = $("#btnafor");
        self.af_not = $("#btnafnot");
        self.af_right = $("#btnafright");
        self.af_left = $("#btnafleft");
        self.af_delete = $("#btnafdelete");
        self.af_validate = $("#btnvalidate");
        self.af_clearvalues = $("#hrefafclearvalues");
        //Aggregation
        self.ag_menu = $("#ag_gridaggregate");
        self.ag_delete_menu = $("#ag_grid_delete_aggregate");
        self.ag_edit_grand_total = $("#ag_grid_edit_grand_total");
        self.ag_btnok = $("#btnagOk");
        self.ag_btncancel = $("#btnagCancel");
        self.ag_mainpopup = $("#jqxaggregatepopup");
        self.ag_popup = $("#divaggregatepopup");
        self.ag_addAggregation = $("#hrefaddaggregate");
        //pagebreak
        self.lnkPageBreak = $('#divPageBreak');
        self.pagebreakPopup = $("#jqxpagebreakpopup");
        self.pagebreak_innerPopup = $('#divpagebreakpopup');
        self.pb_btnok = $("#btnPB_Ok");
        self.pb_btncancel = $('#btnPB_Cancel');
        self.pb_txtpagebreak = $('#txtpagebreak');

        return self;
    };

    /** Fill the general report information data
     * @param {ReportResult} data ReportResult
     */
    var _fillGenericData = function (data) {
        //  var _ccustomState = getCustomSaveStateObj();
        _UIControls.genCompanyName.text(data.Report.CompanyName);
        // _ccustomState.reportHeader.companyName.text = data.Report.CompanyName;
        if (data.Report.InteractiveData !== null) {
            _UIControls.genReportTitle.text(JSON.parse(data.Report.InteractiveData).reportHeader.title.text);
        }
        else {
            _UIControls.genReportTitle.text(data.Report.Title);
        }

        //  _ccustomState.reportHeader.title.text = data.Report.Title;
        _UIControls.genDateRange.text('Report Date Range: ' + data.Report.ReportFromDate + '-' + data.Report.ReportToDate);
        // _ccustomState.reportHeader.dateRange.text = data.Report.ReportFromDate + '-' + data.Report.ReportToDate;
        _UIControls.genReportRunDate.text('Report Run: ' + getDate());
        _UIControls.genReportCode.text('Report Nbr: ' + data.Report.ReportCode);
        //  _ccustomState.reportHeader.reportCode.text = data.Report.ReportCode;
        // setCustomSaveStateObj(_ccustomState);
    };

    /** 
     * Fill the grid data
     * @param {ReportResult} data ReportResult
     */
    var _generateGridData = function (data) {
        _reportcolumns = (data.ColumnInformation).map(function (o) {
            return ({
                displaytext: o.ColumnHeading.replace(/<br *\/?>/gi, ' '),
                text: o.ColumnHeading,
                datafield: o.SqlColumnName.toLowerCase(),
                type: getDataType(o.ColumnTypeCode),
                displaycolumn: "Y",
                iscomputed: o.IsComputedColumn,
                showonreport: o.ShowOnReport
            });
        });
        _reportallcolumns = data.ColumnInformation.map(function (o) {
            return ({
                displaytext: o.ColumnHeading.replace(/<br *\/?>/gi, ' '),
                text: o.ColumnHeading,
                datafield: o.SqlColumnName.toLowerCase(),
                type: getDataType(o.ColumnTypeCode),
                displaycolumn: "Y",
                iscomputed: o.IsComputedColumn,
                showonreport: o.ShowOnReport
            });
        });
        _reportdata = data.StringData;
        var tempjsonreportdata = JSON.parse(_reportdata);
        $.each(tempjsonreportdata, function (k, v) {
            tempreportdata = v;
        });
        _reportsource =
            {
                datatype: "json",
                datafields: data.ColumnInformation.map(function (o) {
                    return ({ name: o.SqlColumnName.toLowerCase(), type: getDataType(o.ColumnTypeCode), showGroupAggregates: o.ShowGroupAggregates == 'Y' });
                }),
                id: 'ProductID',
                localdata: _reportdata,
                totalrecords: tempreportdata.length
            };
    };

    // TODO callservice not used anywhere, remove?
    var callservice = function (url, requestType, successCallback, errorCallback, postdata) {
        $.support.cors = true;
        var self = this;
        $.ajax({
            type: requestType,
            url: url,
            crossDomain: true,
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            data: (typeof postdata === 'undefined') ? '' : JSON.stringify(postdata),
            success: function (data, status) {
                var str = $.trim(JSON.stringify(data));
                if (str != '') {
                    if (typeof successCallback === "function") {
                        successCallback(postdata, data, status);
                    }
                } else {
                    errorCallback(postdata, {}, 'No response found');
                }
            },
            error: function (e) {
                var str = $.trim(JSON.stringify(e));
                if (str != '') {
                    var status = e.status;
                    var errMsg = e.statusText;
                    if (typeof errorCallback === "function") {
                        errorCallback(postdata, e, errMsg);
                    }
                } else {
                    errorCallback(postdata, {}, 'No response found');
                }
            }
        });
    };

    /**
     * Initialize the JQXgrid plugin and configuration
     * @param {ReportResult} data ReportResult data
     * @param {boolean} isfirstload A value indicating is this the first call to this method
     */
    var _initJQXGrid = function (data, isfirstload) {
        var dataAdapter = new $.jqx.dataAdapter(_reportsource);

        subModuleG.setLoadState(data);

        var gridWidth = $('#jqxWidget').width() - 30;
        var colWidth = gridWidth / CustomJQX.getDisplayedColumns().length;

        var cellsrenderer = function (row, column, value, defaulthtml, columnproperties) {
            if (column != null && typeof column != 'object' && value != null) {
                var _targetCol;

                if (/*@cc_on!@*/false || !!document.documentMode) {
                    _targetCol = data.ColumnInformation.filter(function (o) { return o.SqlColumnName.toUpperCase() === column.toUpperCase(); })[0];
                } else {
                    _targetCol = data.ColumnInformation.find(function (o) { return o.SqlColumnName.toUpperCase() === column.toUpperCase(); });
                }

                if (_targetCol.ColumnWidth == undefined) {
                    _targetCol.ColumnWidth = value.length;
                }
                else {
                    if (_targetCol.ColumnWidth < value.length)
                        _targetCol.ColumnWidth = value.length;
                }
            }
        };

        var rendered = function (header, headeralign, headerheight, column, columnindex) {
            var _customState = CustomJQX.getCustomSaveStateObj();
            var headerTextArr = _customState.customJqxState.headertext;

            if (header[0] !== undefined) {
                var textchangeid = "gridheader-" + column;
                header[0].className = 'gridheader-column';
                header[0].id = textchangeid;
                header[0].style.fontWeight = "bold";
                header[0].style.zIndex = "99999";
                header[0].oncontextmenu = function (event) {
                    CustomJQX.columnheadercell = column;
                    CustomJQX.columnheadertext = header[0].innerHTML;
                    CustomJQX.columnheaderindex = columnindex;
                    subModuleG._selectgridcell(column);
                    subModuleG._displayContextGridMenu(event, "headercontext");
                };
                var h;
                if (/*@cc_on!@*/false || !!document.documentMode) {
                    h = headerTextArr.filter(function (newobj) { return newobj.refName === textchangeid; })[0];
                } else {
                    h = headerTextArr.find(function (newobj) { return newobj.refName === textchangeid; });
                }
                if (h !== undefined) {
                    header[0].textContent = h.textValue;
                }

            }
        };

        var groupsrenderer = function (text, group, expanded, data) {
            group = group === undefined ? data.group : group;
            return "<div class='groupsheaderbar'>" + group + "</div>";
        };

        var columns = data.ColumnInformation.map(function (o) {
            var columnId = o.SqlColumnName.toLowerCase();
            return {
                text: _getupdatecolumngeader(columnId, o.ColumnHeading),
                datafield: o.SqlColumnName.toLowerCase(),
                cellsrenderer: cellsrenderer,
                rendered: rendered,
                cellsformat: getCellformat(o.ColumnTypeCode),
                cellsalign: getAlignment(o),
                align: getAlignment(o),
                width: CustomJQX.getColumnWidth(columnId) || colWidth,
                menu: false,
                hidden: CustomJQX.isColumnHidden(columnId) || CustomJQX.isColumnDeleted(columnId),

                // TODO for performance reason, custom cell formatting, aggregates and filters
                // must be set here, at grid initialization
                //cellsformat: '',
                //cellsrenderer: function (row, columnfield, value, defaulthtml, columnproperties) { },
                //aggregates: [],
                //aggregatesrenderer: function (aggregates) { },
                //filter: $.jqx.filter object
            };
        });

        var gridOptions = isfirstload ?
            {
                width: '99%',
                autowidth: true, //autowidth: false
                rowsheight: 22,
                columnsheight: 40,
                columnsresize: true, // added for resizing columns width
                autoheight: false,//autoheight: false
                autoshowloadelement: true,
                altrows: true,
                source: dataAdapter,
                pageable: true,
                pagesize: getBasePageSize(),
                enablehover: false,
                keyboardnavigation: false,
                groupable: true,
                groupsrenderer: groupsrenderer,
                showaggregates: true,
                showgroupaggregates: true,
                groupsexpandedbydefault: true,
                groupindentwidth: 10,
                sortMode: "many",
                filterable: true,
                columnsreorder: true,
                autoshowfiltericon: true,
                selectionmode: 'multiplecells',
                showemptyrow: true,
                showcolumnheaderlines: true,
                showrowlines: true,
                showsortcolumnbackground: false,
                showfiltercolumnbackground: false,
                enableellipsis: false,
                showstatusbar: false,
                statusbarheight: 70,
                columns: columns,
                groups: CustomJQX.getGroups(),
                ready: function () {
                }
            } :
            {
                autorowheight: false,
                autoheight: false,
                source: dataAdapter,
                columns: columns,
                groups: CustomJQX.getGroups()
            };

        // initialize jqxGrid
        console.time('jqxGrid.ctor');
        _UIControls.grid.jqxGrid(gridOptions);
        console.timeEnd('jqxGrid.ctor');

        $("#grid div[title='previous']").jqxButton({ disabled: true });

        _UIControls.grid.jqxGrid('showloadelement');
        setTimeout(function () {
            console.time('Total Report Customization');

            subModuleG.customFormatting(_UIControls);
            subModuleG._applyPBbygroup(_UIControls);

            console.time('autoheight');
            _UIControls.grid.jqxGrid({ autorowheight: true, autoheight: true });
            console.timeEnd('autoheight');

            subModuleG.checkShowHideDetails(_UIControls);
            subModuleJ.initGrandTotalConfig();

            console.time('Set columns width');
            $.each(CustomJQX.getCustomSaveStateObj().customJqxState.columnwidth, function (i, x) {
                _UIControls.grid.jqxGrid('setcolumnproperty', x.id, 'width', x.width);
            });
            console.timeEnd('Set columns width');

            _UIControls.grid.jqxGrid('hideloadelement');

            unsavedHandler.init();

            console.timeEnd('Total Report Customization');
        });

        _UIControls.grid.on("columnresized", function (event) {
            // save column width
            CustomJQX.setColumnWidth(event.args.datafield, event.args.newwidth);
        });
    };

    var setDefaultState = function () {
        subModuleG.setDefaultState();
    };

    /**
     * @param {ReportResult} newData ReportResult
     * @param {any} ctrls Controls
     */
    var updateDataSource = function (newData, ctrls) {

        // for integration
        CustomJQX.setRptData(newData);
        var tempState = localStorage.getItem('tempCustState');
        if (tempState !== null) {
            tempState = JSON.parse(tempState);

            var targetCompColumn = {};

            if (tempState.customJqxState.computedColumns != undefined) {
                targetCompColumn = tempState.customJqxState.computedColumns.filter(function (c) {
                    if (c.SqlColumnName == '')
                        return c;
                });

                if (targetCompColumn.length == 0) {
                    targetCompColumn = tempState.customJqxState.computedColumns.filter(function (c) {
                        if (c.IsEdit == true)
                            return c;
                    });
                }


                targetCompColumn = targetCompColumn[0];

                if (newData != 'failed' && typeof (newData) == 'object') {

                    ctrls.createComputedColumns.jqxWindow('close');

                    var actualCompColumn = newData.ColumnInformation.filter(function (t) {
                        if (t.ColumnHeading == targetCompColumn.ColumnName)
                            return t;
                    });

                    actualCompColumn = actualCompColumn[0];


                    if (targetCompColumn != undefined && actualCompColumn != undefined) {
                        targetCompColumn.SqlColumnName = actualCompColumn.SqlColumnName;
                        targetCompColumn.ColumnAlignmentCode = actualCompColumn.ColumnAlignmentCode;
                        targetCompColumn.ColumnTypeCode = actualCompColumn.ColumnTypeCode;
                        targetCompColumn.ColumnOrder = null;
                    }

                    localStorage.setItem("tempCustState", JSON.stringify(tempState));
                    console.log('Grid initiation Started from computed Column' + new Date().toLocaleString());
                    CustomJQX.generateGridData(newData);
                    CustomJQX.initJQXGrid(newData, false);

                }
                else {
                    var delIndex;
                    if (/*@cc_on!@*/false || !!document.documentMode) {
                        delIndex = tempState.customJqxState.computedColumns.indexOf(tempState.customJqxState.computedColumns.filter(function (c) {
                            if (c.SqlColumnName == '')
                                return c;
                        })[0]);
                    } else {
                        delIndex = tempState.customJqxState.computedColumns.findIndex(function (c) {
                            if (c.SqlColumnName == '')
                                return c;
                        });
                    }
                    tempState.customJqxState.computedColumns.splice(delIndex, 1);
                    localStorage.setItem("tempCustState", JSON.stringify(tempState));
                    //  $('#grid').jqxGrid('hideloadelement');
                    $('.modalbox').hide();
                }
            }
        }
    };

    var callDeleteAction = function (ctrls, delStatus, isComputed) {
        ctrls.deleteConfirmpopup.jqxWindow('close');
        if (delStatus == 'success') {
            subModuleG.deleteFormatting(ctrls);
            ctrls.grid.jqxGrid('setcolumnproperty', CustomJQX.columnheadercell, 'hidden', true);
            CustomJQX.removereportColumns(CustomJQX.columnheadercell);
            subModuleJ.calcColWidth();
            subModuleJ.setTableHeaderAggr();
            if (isComputed === true) {
                var _customState = CustomJQX.getCustomSaveStateObj();
                var _computedclm = _customState.customJqxState.computedColumns;
                for (var i = 0; i < _computedclm.length; i++) {
                    if (_computedclm[i].SqlColumnName == CustomJQX.columnheadercell) {
                        _computedclm.splice(i, 1);
                        break;
                    }
                }
                CustomJQX.setCustomSaveStateObj(_customState);
                CustomJQX.removeallreportColumns(CustomJQX.columnheadercell);
            }
            $('.modalbox').hide();
        } else {
            $('.modalbox').hide();
        }
    };

    /**
     * @param {string} datafield Column ID aka datafield
     * @param {string} ColumnHeading column header text
     * @returns {string} Custom column header text
     */
    var _getupdatecolumngeader = function (datafield, ColumnHeading) {
        var _customState = CustomJQX.getCustomSaveStateObj();
        var headerTextArr = _customState.customJqxState.headertext;
        var gridtext = "gridheader-" + datafield;
        var h;
        if (/*@cc_on!@*/false || !!document.documentMode) {
            h = headerTextArr.filter(function (newobj) {
                return newobj.elName === gridtext;
            })[0];
        } else {
            h = headerTextArr.find(function (newobj) { return newobj.elName === gridtext; });
        }

        if (h !== undefined) {
            gridtext = h.textValue;
        } else {
            gridtext = ColumnHeading;
        }
        return gridtext;
    };

    /**
    * Auto adjust column header height and width based on its content
    */
    var getNewColumnHeight = function () {
        console.time('getNewColumnHeight');

        var grid = $("#grid");
        var headers = $('div[role=columnheader]:visible');
        var height = 40;

        grid.jqxGrid('beginupdate');
        headers.each(function () {
            var gridheader = $(this).find(".gridheader-column");
            var outerHeight = gridheader.outerHeight();
            var outerWidth = gridheader.outerWidth();

            if (outerHeight > height) {
                height = outerHeight;
            }

            var id = gridheader.attr('id');
            if (id !== undefined) {
                var datafield = id.replace('gridheader-', '');
                grid.jqxGrid('setcolumnproperty', datafield, 'width', outerWidth);
            }
        });
        grid.jqxGrid('endupdate');

        if (grid.jqxGrid('columnsheight') !== height) {
            // setting columnsheight inside the beginupdate/endupdate block rises an error as of jqxGrid v6.0.6
            grid.jqxGrid({ columnsheight: height });
        }

        console.timeEnd('getNewColumnHeight');
    };

    /**
     * Initialize the report
     * @param {{data:ReportResult}} options Interactive report data
     */
    var initReport = function (options) {
        //localStorage.removeItem('tempCustState');
        // for integration
        localStorage.removeItem('localstate');
        localStorage.removeItem('customSaveState');
        localStorage.removeItem('jqxGridgrid');
        if (options) {
            _rptDefination = options.data;
        }
        var _rDef = _rptDefination;
        // create general DOM elements
        createGeneralDOMElements();
        // create format font popup
        createfontformatpopup();
        // create delete conformation window
        createdeleteconfirmpopup();
        // create computed column popup
        createcomputedcolumnpopup();
        // create format data popup
        createformatdatapopup();
        // create copy format popup
        createcopyformatpopup();
        //create conditional formatting
        createconditionformatpopup();
        //create conditional formatting - Select values
        createselectvaluespopup();
        //generate filter
        createfilterpopup();
        //generate advance filter
        createadvancefilterpopup();
        //generate aggreagate popup
        createaggregatepopup();
        // generate page break popup
        createpagebreakpopup();
        // generate advanced textarea box for scroll issue
        createAdvTextareaBox();
        // generate general menu
        subModuleG.generateMenu('general');
        // generate grid menu
        subModuleG.generateMenu('grid');
        // generate empty grid menu
        subModuleG.generateMenu('emptygrid');
        // call the bind UI method
        _UIControls = bindUI();
        // bind events from submodule
        subModuleG.bindContextMenu(_UIControls);
        // bind events from submodule
        subModuleJ.bindContextMenu(_UIControls);
        // call General report data method
        _fillGenericData(_rDef);
        // call the generate data method
        _generateGridData(_rDef);
        //updatecolumngeader();
        // call the initialize grid method
        _initJQXGrid(_rDef, true);


        $("#grid").jqxGrid('showgroupsheader', false);
        // instantiate computed column jqxwindow
        subModuleJ.callFontStyleBox(_UIControls);
        subModuleJ.callGrandTotalBox(_UIControls);
        subModuleJ.callComputedColumnBox(_UIControls);
        subModuleJ.callFormatDataBox(_UIControls);
        subModuleG.callgroupingsortingBox(_UIControls);
        subModuleJ.callCopyFormatBox(_UIControls);
        subModuleJ.callPageBreakBox(_UIControls);
        subModuleG.callshowhidepopup(_UIControls);
        subModuleG.callconditformatBox(_UIControls);
        subModuleG.callselectvaluesBox(_UIControls);
        subModuleG.callfilterBox(_UIControls);
        subModuleG.calladvancefilterBox(_UIControls);
        subModuleG.callaggregationBox(_UIControls);
        subModuleG.callDeleteBox(_UIControls);
    };

    // return object
    return {
        initReport: initReport,
        getCustomSaveStateObj: getCustomSaveStateObj,
        setCustomSaveStateObj: setCustomSaveStateObj,
        columnheadercell: columnheadercell,
        columnheadertext: columnheadertext,
        columnheaderindex: columnheaderindex,
        getreportColumns: getreportColumns,
        getreportColumnsLength: getreportColumnsLength,
        getallreportColumns: getallreportColumns,
        getreportColumnsType: getreportColumnsType,
        setreportColumns: setreportColumns,
        getBasePageSize: getBasePageSize,
        getPageSize: getPageSize,
        getRptData: getRptData,
        setRptData: setRptData,
        setDefaultState: setDefaultState,
        callservice: callservice, // TODO callservice is not used, remove?
        generateGridData: _generateGridData,
        initJQXGrid: _initJQXGrid,
        updateDataSource: updateDataSource,
        colWidth: colWidth, // TODO colWidth not used anywhere, remove?
        getNewColumnHeight: getNewColumnHeight,
        callDeleteAction: callDeleteAction,
        removereportColumns: removereportColumns,
        removeallreportColumns: removeallreportColumns,
        renameColNames: renameColNames,
        renameColName: renameColName,
        isColumnNotRepeat: isColumnNotRepeat,
        isColumnComputed: isColumnComputed,
        isColumnDisplayed: isColumnDisplayed,
        isColumnHidden: isColumnHidden,
        isColumnDeleted: isColumnDeleted,
        getDisplayedColumns: getDisplayedColumns,
        getHiddenColumns: getHiddenColumns,
        setColumnWidth: setColumnWidth,
        getColumnWidth: getColumnWidth,
        hideColumn: hideColumn,
        getGroups: getGroups,
        getSortingGrouping: getSortingGrouping,
        isStandardReport: isStandardReport,
        getState: getState
    };


}(jQuery, subModuleG, subModuleJ));
