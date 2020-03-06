/**
 * Create computed column window
 * @param {any} ctrls UI controls
 * @returns {{open:Function}} ComputedColumnWindow object
 */
var ComputedColumnWindow = function (ctrls) {

    /**@type {ComputedCategoryDefinition[]} */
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
                            "type": "label",
                            "html": "&nbsp;",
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
                            "type": "label",
                            "html": "&nbsp;",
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
                            "type": "label",
                            "html": "&nbsp;",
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
                                "5": "5 to get the abbreviated weekday name, for example, Wed. The result is locale-specific."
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
                            "type": "label",
                            "html": "&nbsp;",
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
                            "type": "label",
                            "html": "&nbsp;",
                            "class": 'cc_lnkValidate'
                        }
                    ],
                    formula: "Advanced"
                },
                {
                    funcName: 'BETWEEN',
                    helptext: '<h4>BETWEEN, BETWEEN( value, upperBound, lowerBound )</h4><p>Tests if a value is between two specified values (Including upper bound & lower bound).</p>',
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

    var newComputedColumn = $('#newComputedColumn');
    var frmCC_post = $('#frmCC_post');
    var cc_txtColumnLabel = $('#cc_txtColumnLabel');
    var cc_drpCategory = $('#cc_drpCategory');
    var cc_drpFunctions = $('#cc_drpFunctions');
    var cc_ok = $('#cc_ok');
    var cc_cancel = $('#cc_cancel');

    /**@type {number} */
    var currentCategoryIndex;

    /**@type {ComputedCategoryDefinition} */
    var currentComputedCategory;

    /**@type {ComputedCategoryDataType} */
    var currentDataType;

    /**@type {{name:string, value:string}[]} */
    var autocompleteSource;

    /**@type {string} */
    var datafield;

    /**@type {XMLHttpRequest} */
    var xhr;

    /**@type {number} */
    var timeoutId;

    /**@type {string} */
    var validatedFormula;

    newComputedColumn.jqxWindow({
        maxWidth: 500, minHeight: 30, minWidth: 350, height: 'auto', width: 500,
        resizable: false, isModal: true, autoOpen: false, modalOpacity: 0.2,
        cancelButton: cc_cancel, /*okButton: cc_ok,*/
        initContent: function () {
            cc_ok.jqxButton({ width: '65px' });
            cc_cancel.jqxButton({ width: '65px' });

            cc_txtColumnLabel.jqxInput({
                placeHolder: "Enter Column Label",
                height: 32,
                width: 217,
                minLength: 3
            });

            cc_drpCategory.jqxDropDownList({
                source: computedCategory,
                displayMember: 'category',
                valueMember: 'category',
                width: '100%',
                height: 32,
                selectedIndex: 0
            });

            cc_drpFunctions.jqxDropDownList({
                source: ['Select'],
                width: '100%',
                height: 32,
                selectedIndex: 0
            });

            frmCC_post.jqxValidator({
                animation: 'none',
                rules: getValidationRules()
            });
        }
    });

    newComputedColumn.on('open', function (event) {
        if (datafield) {
            newComputedColumn.jqxWindow({ title: 'Edit Computed Column' });
            cc_txtColumnLabel.attr('readOnly', true);
            cc_txtColumnLabel.css('background', '#cccccc');

            var column = CustomJQX.getComputedColumn(datafield);
            if (column) {
                cc_txtColumnLabel.val(column.ColumnName);

                cc_drpCategory.jqxDropDownList('selectItem', column.CategoryName);
                cc_drpFunctions.jqxDropDownList('selectItem', column.FunctionName);

                $.each(column.FormElem, function (i, el) {
                    $('#' + el.name).val(el.value);
                });

                if (column.FunctionName === 'Advanced') {
                    $('#cc_txtadvancedTextArea').val(column.Formula);
                }
            } else {
                cc_drpCategory.jqxDropDownList('selectIndex', 0);
                cc_drpFunctions.jqxDropDownList('selectIndex', 0);
            }
        } else {
            newComputedColumn.jqxWindow({ title: 'New Computed Column' });
            cc_txtColumnLabel.jqxInput('val', '');
            cc_txtColumnLabel.attr('readOnly', false);
            cc_txtColumnLabel.css('background', '');
            cc_drpCategory.jqxDropDownList('selectIndex', 0);
            cc_drpFunctions.jqxDropDownList('selectIndex', 0);
        }
    });

    newComputedColumn.on('moving close', function (event) {
        frmCC_post.jqxValidator('hide');

        var cc_txtadvancedTextArea = $('#cc_txtadvancedTextArea');
        if (cc_txtadvancedTextArea.length) {
            cc_txtadvancedTextArea.jqxTextArea('close');
        }
    });

    cc_ok.on('click', function (event) {
        if (!frmCC_post.jqxValidator('validate')) {
            return;
        }

        newComputedColumn.jqxWindow('close');
        ctrls.grid.jqxGrid('showloadelement');

        var columnLabel = cc_txtColumnLabel.val();
        var selectedCategory = cc_drpCategory.jqxDropDownList('getSelectedItem').value;
        var selectedFunction = cc_drpFunctions.jqxDropDownList('getSelectedItem').value;
        var selectedFunctionLabel = cc_drpFunctions.jqxDropDownList('getSelectedItem').label;

        var formula = selectedFunction;
        var queryString = $('.ui-dform-form').serializeArray();
        if (selectedFunction === 'Advanced') {
            var advancedFormula = $('#cc_txtadvancedTextArea').val();
            formula = commonFunctions.sanitize(advancedFormula);
        } else {
            for (var i = 0; i < queryString.length; i++) {
                formula = formula.replace(new RegExp(queryString[i].name, "g"), queryString[i].value);
            }
        }

        var computedColumn = CustomJQX.getComputedColumn(columnLabel);

        if (computedColumn) {
            computedColumn.ColumnOrder = subModuleG.setcustomreorder();
            computedColumn.ColumnName = columnLabel;
            computedColumn.CategoryName = selectedCategory;
            computedColumn.FunctionName = selectedFunction;
            computedColumn.FunctionLabel = selectedFunctionLabel;
            computedColumn.FormElem = queryString;
            computedColumn.Formula = formula;
            computedColumn.IsEdit = true;
        } else {
            computedColumn = {
                ColumnOrder: subModuleG.setcustomreorder(),
                ColumnName: columnLabel,
                CategoryName: selectedCategory,
                FunctionName: selectedFunction,
                FunctionLabel: selectedFunctionLabel,
                FormElem: queryString,
                Formula: formula,
                SqlColumnName: '',
                posIndex: CustomJQX.columnheaderindex,
                IsEdit: false
            };

            CustomJQX.addOrUpdateComputedColumn(computedColumn);
        }

        interactiveReport.generateComputedColumn(computedColumn, ctrls);

        var state = CustomJQX.getCustomSaveStateObj();
        state.defaultJqxState = ctrls.grid.jqxGrid('savestate');
        localStorage.setItem("tempCustState", JSON.stringify(state));
    });

    cc_drpCategory.on('select', function (event) {
        currentCategoryIndex = event.args.item.index;
        currentComputedCategory = computedCategory[currentCategoryIndex];
        currentDataType = currentComputedCategory.datatype;

        cc_drpFunctions.jqxDropDownList({
            source: currentComputedCategory.subFunc,
            displayMember: 'funcName',
            valueMember: 'formula',
            selectedIndex: 0
        });
    });

    cc_drpFunctions.on('select', function (event) {
        var currentFunctionIndex = event.args.item.index;
        var currentFunction = currentComputedCategory.subFunc[currentFunctionIndex];

        $("#helptxtbox").html(currentFunction.helptext).show();
        $("#frmComputeColumns").html('').show().dform({
            html: currentFunction.formElements
        });

        var vCol = CustomJQX.getallreportColumns();
        var selectOptions = $.map(vCol, function (v, k) {
            if (v.datafield !== null) {
                v.type === 'float' ? v.type = 'number' : v.type = v.type;
                if (v.datafield !== CustomJQX.columnheadercell || !datafield) {
                    if (currentDataType === v.type || currentDataType === 'all') {
                        var colDispName = v.text.replace(/<br *\/?>/gi, ' ') + ' (' + v.datafield.toUpperCase() + ')';
                        return $("<option>").val(v.datafield).text(colDispName);
                    }
                }
            }
        });

        var selectedCategory = cc_drpCategory.jqxDropDownList('getSelectedItem');

        if ($(".columnbox").parents("#frmComputeColumns").length === 1) {
            $(".columnbox").append(selectOptions);
            $(".columnbox").jqxDropDownList({ width: '57%', height: 32, selectedIndex: 0 });
        }

        if ($(".columnbox_2").parents("#frmComputeColumns").length === 1) {
            $(".columnbox_2").jqxDropDownList({ width: '57%', height: 32 });
        }

        if ($(".columnbox_group").parents("#frmComputeColumns").length === 1) {
            var groups = ctrls.grid.jqxGrid('groups').slice();
            groups.unshift("All Groups");
            var selectedgroup = $.map(groups, function (v, k) {
                if (inEditComputedMode !== true) {
                    var colDispName = v.replace(/<br *\/?>/gi, ' ');
                    return $("<option>").val(colDispName).text(colDispName);
                }
            });
            $(".columnbox_group").append(selectedgroup);
            $(".columnbox_group").jqxDropDownList({ width: '57%', height: 32, selectedIndex: 0 });
        }

        if ($(".ui-dform-text").parents("#frmComputeColumns").length === 1) {
            $(".ui-dform-text").jqxInput({ height: 32, minLength: 3 });
            if (selectedCategory.value.toLowerCase() === 'math') {
                $(".ui-dform-text").attr('type', 'number');
            }
            if (selectedCategory.value.toLowerCase() === 'date &amp; time') {
                $(".ui-dform-text").attr('type', 'number');
            }
        }

        // Expression text area
        var textArea = $(".ui-dform-textarea");
        if (textArea.parents("#frmComputeColumns").length === 1) {
            AutoCompleteCC(textArea);
        }

        $(".columnbox").off('select').on('select', function (event) {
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

            frmCC_post.jqxValidator('hide');
        });

        frmCC_post.jqxValidator('hide');
        frmCC_post.jqxValidator({ rules: getValidationRules() });
    });

    /**
     * Schedule formula validation after given delay and cancel the previous validation request if exist
     * @param {string} formula An expression to validate
     * @param {number} delay A delay in milliseconds until validation starts
     */
    var scheduleValidateExpression = function (formula, delay) {
        if (formula !== validatedFormula) {
            validatedFormula = formula;

            clearTimeout(timeoutId);

            if (xhr) {
                xhr.abort();
            }

            timeoutId = setTimeout(function () {
                xhr = validateExpression(formula);
            }, delay);
        }
    };

    /**
     * 
     * @param {string} formula An expression to validate
     * @returns {XMLHttpRequest} An XMLHttpRequest instance
     */
    var validateExpression = function (formula) {
        var cc_lnkValidate = $('#cc_lnkValidate');

        var handleInvalidExpression = function () {
            cc_lnkValidate.attr("class", "cc_lnkValidate cc_lnkValidate-invalid");
            cc_lnkValidate.text('Invalid expression');
        };

        var handleValidExpression = function () {
            cc_lnkValidate.attr("class", "cc_lnkValidate cc_lnkValidate-valid");
            cc_lnkValidate.text('Valid expression');
        };

        var handleValidationError = function (error) {
            cc_lnkValidate.attr("class", "cc_lnkValidate cc_lnkValidate-unknown");
            cc_lnkValidate.html('&nbsp');
        };

        if (!validateExpressionOffline(formula)) {
            handleInvalidExpression();
            return;
        }

        var success = function (data) {
            var isValid = data.toLowerCase().indexOf('true') > -1;

            if (isValid) {
                handleValidExpression();
            }
            else {
                handleInvalidExpression();
            }
        };

        cc_lnkValidate.attr("class", "cc_lnkValidate cc_lnkValidate-unknown");
        cc_lnkValidate.text('Validating...');
        return interactiveReport.validateExpression(formula, success, handleValidationError);
    };

    /**
     * @param {string} formula An expression to validate
     * @returns {boolean} A value indicating whether given formula successfully passed offline validation
     */
    var validateExpressionOffline = function (formula) {
        if (!formula || typeof formula !== 'string' || !formula.trim()) {
            return false;
        }

        if (formula.indexOf('=') === 0) {
            return false;
        }

        var startsqbracket = (formula.match(/[[]/g) || []).length;
        var endbsqracket = (formula.match(/]/g) || []).length;
        var startbracket = (formula.match(/[(]/g) || []).length;
        var endbracket = (formula.match(/[)]/g) || []).length;
        var startbrcount = formula.match(/"[(]*?"/g) !== null ? formula.match(/"[(]*?"/g).length : 0;
        var endbrcount = formula.match(/"[)]*?"/g) !== null ? formula.match(/"[)]*?"/g).length : 0;

        return startsqbracket === endbsqracket && startbracket - startbrcount === endbracket - endbrcount;
    };

    /**
     * @returns {{name:string, value:string}[]} An array of autocomplete suggestions
     * */
    var getExpressionAutocompleteSource = function () {
        var columns = CustomJQX.getallreportColumns();

        var result = columns.map(function (x) {
            var datafield = x.datafield ? x.datafield.toUpperCase() : '';
            var name = '[' + x.displaytext + ' (' + datafield + ')' + ']';
            var value = '[' + x.datafield + ']';
            return { name: name, value: value };
        });

        return customComputedFunctions.concat(result);
    };

    /**
     * Create validation rules for visible inputs
     * @returns {{input:(string|JQuery<HTMLElement>), message:string, action:string, rule:(string|Function)}} Validation rules
     */
    var getValidationRules = function () {
        var rules = [
            {
                input: cc_txtColumnLabel,
                message: 'Column label is required',
                action: 'keyup, blur',
                rule: 'required'
            },
            {
                input: cc_txtColumnLabel,
                message: 'Duplicate column names not allowed',
                action: 'keyup, blur',
                rule: function (input, commit) {
                    if ($(input).jqxInput('disabled') || $(input).attr('readOnly')) {
                        return true;
                    }

                    var currInput = input.val().toLowerCase();
                    return !CustomJQX.getreportColumns().some(function (x) {
                        return x.displaytext.toLowerCase() === currInput;
                    });
                }
            },
            {
                input: cc_drpCategory,
                message: 'Select category',
                action: 'change',
                rule: function (input, commit) {
                    return input.val() !== 'Select';
                }
            }
        ];

        var cc_com_between_txtlower = $('#cc_com_between_txtlower');
        var cc_com_between_txtupper = $('#cc_com_between_txtupper');

        if (cc_com_between_txtlower.is(':visible') && cc_com_between_txtupper.is(':visible')) {
            var validateHandler = function (event) {
                frmCC_post.jqxValidator('validateInput', '#cc_com_between_txtlower');
                frmCC_post.jqxValidator('validateInput', '#cc_com_between_txtupper');
            };

            var hideHintHandler = function (event) {
                frmCC_post.jqxValidator('hideHint', '#cc_com_between_txtlower');
                frmCC_post.jqxValidator('hideHint', '#cc_com_between_txtupper');
            };

            cc_com_between_txtlower.on('blur', validateHandler);
            cc_com_between_txtupper.on('blur', validateHandler);
            cc_com_between_txtlower.on('keyup', hideHintHandler);
            cc_com_between_txtupper.on('keyup', hideHintHandler);

            var ruleFunc = function () {
                var lowerBound = cc_com_between_txtlower.val();
                var upperBound = cc_com_between_txtupper.val();

                switch (cc_com_between_txtlower.attr('type')) {
                    case 'number':
                        return parseFloat(lowerBound) <= parseFloat(upperBound);
                    case 'date':
                        return Date.parse(lowerBound) <= Date.parse(upperBound);
                    case 'text':
                        return true; // TODO find out what how we would like to compare text
                    default:
                        return true;
                }
            };

            var lowerBoundRule = {
                input: '#cc_com_between_txtlower',
                message: 'Lower bound should be not greater than upper bound',
                action: 'keyup, valuechanged, blur, change',
                rule: ruleFunc
            };

            var upperBoundRule = {
                input: '#cc_com_between_txtupper',
                message: 'Upper bound should be not less than lower bound',
                action: 'keyup, valuechanged, blur, change',
                rule: ruleFunc
            };

            rules.push(lowerBoundRule);
            rules.push(upperBoundRule);
        } else {
            var inputs = $(".ui-dform-text");
            if (inputs.parents("#frmComputeColumns").length === 1 && inputs.length) {
                inputs.each(function (i, e) {
                    var rule = {
                        input: $(e),
                        message: 'Field is mandatory',
                        action: 'keyup, blur',
                        rule: 'required'
                    };

                    rules.push(rule);
                });

                inputs.on('focus', function (event) {
                    frmCC_post.jqxValidator('hideHint', $(event.target));
                });
            }
        }

        return rules;
    };

    /**
     * 
     * @param {JQuery<HTMLElement>} textArea A TextArea element
     * @param {{name:string, value:string}[]} source Autocomplete list
     */
    var AutoCompleteCC = function (textArea) {
        autocompleteSource = autocompleteSource || getExpressionAutocompleteSource();

        /**@type {string} */
        var filterString = '';

        /**@type {number} */
        var pos = '';

        /**@type {string} */
        var curstrg = '';

        /**@type {string} */
        var lastKeyPressed;

        textArea.jqxTextArea({
            placeHolder: "Enter your expression",
            height: 80,
            width: '100%',
            displayMember: 'name',
            items: 100,
            valueMember: 'value',
            source: autocompleteSource, // As of jqxTextArea 6.0.6, source must be an instance of Array
            searchMode: 'startswithignorecase',
            renderer: function (itemValue, inputValue) {
                var txtvalue = inputValue;
                var trimStr = txtvalue.substring(0, pos - filterString.length);
                txtvalue = trimStr + itemValue + txtvalue.substring(pos, txtvalue.length);
                curstrg = '';
                return txtvalue;
            }
        });

        textArea.on('input', function (event) {

            if (!event) /* For IE. */ {
                event = window.event;
            }
            var currChar = event.originalEvent.data;

            if (typeof currChar === 'undefined') {
                currChar = lastKeyPressed;
            }

            pos = textArea.getCursorPosition();
            if (currChar !== null) {
                curstrg += currChar;
            }

            if (curstrg.lastIndexOf('(') !== -1) {
                curstrg = curstrg.substr(curstrg.lastIndexOf('(') + 1, pos - 2);
            }
            if (curstrg.lastIndexOf(')') !== -1) {
                if (curstrg.lastIndexOf(')') === curstrg.length - 1) {
                    curstrg = curstrg.replace(')', '');
                }
            }
            if (currChar !== null) {
                filterString = curstrg;
            } else {
                filterString = ' ';
            }
            if (event.originalEvent.inputType === 'deleteContentBackward') {
                const start = textArea.selectionStart - 1;
                if (currChar === null) {
                    curstrg = curstrg.substring(0, curstrg.length - 1);
                    if (curstrg === '') {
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
            if (currChar === '[') {
                filterString = '[';
                curstrg = '[';
            } else if (currChar === ' ') {
                filterString = ' ';
                curstrg = '';
            }

            textArea.jqxTextArea({
                source: function (query, response) {
                    textArea.jqxTextArea({ query: filterString });
                    response(autocompleteSource);
                }
            });
        });

        textArea.on('keydown', function (event) {
            lastKeyPressed = String.fromCharCode(event.key);
            var key = event.keyCode || event.charCode;

            // Delete
            if (key === 46) {
                filterString = '';
                curstrg = '';
            }

            // Enter
            if (key === 13) {
                curstrg = '';
            }
        });

        textArea.on('keyup input propertychange change select', function (event) {
            var formula = event.target.value;
            scheduleValidateExpression(formula, 500);
        });

        textArea.on('open', function (event) {
            $('.advancedpopup-textarea').css('width', '');
        });

        textArea.on('close', function (event) {
            setTimeout(function () {
                $('.advancedpopup-textarea').css('width', 0);
            });
        });
    };

    return {
        /**
         * Open Computed Column window
         * @param {string} [column] Datafield (optional)
         */
        open: function (column) {
            datafield = column;
            newComputedColumn.jqxWindow('open');
        }
    };
};
