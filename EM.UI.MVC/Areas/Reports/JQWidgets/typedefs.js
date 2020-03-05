/**
 * Response from POST reports/interactive
 * @typedef {Object} ReportResult
 * @property {ReportColumnInformation[]} ColumnInformation
 * @property {string[]} Errors
 * @property {string[]} Messages
 * @property {Report} Report
 * @property {String} ReportData
 * @property {String} StringData
 * @property {Boolean} Successful
 * @property {string[]} Warnings
 */

/**
 *
 * @typedef {Object} Report
 * @property {string} Category
 * @property {String} CcsvFileName
 * @property {String} CompanyName
 * @property {String} CsvFileName
 * @property {string} Description
 * @property {string} InteractiveData A JSON object represending custom user report.
 * @property {String} Name
 * @property {string} PdfFileName
 * @property {String} ReportCode
 * @property {String} ReportFromDate
 * @property {String} ReportToDate
 * @property {Number} Role
 * @property {Boolean} StandardReport
 * @property {String} SubCategory
 * @property {String} Title
 * @property {String} TxtFileName
 */

/**
 *
 * @typedef {Object} ReportColumnInformation
 * @property {String} AutoAdjustDecimalPlaces
 * @property {('L'|'R'|'C')} ColumnAlignmentCode
 * @property {String} ColumnHeading
 * @property {Number} ColumnOrder
 * @property {String} ColumnTypeCode
 * @property {Number} CompanyId
 * @property {Null} ComputedColumnData
 * @property {Number} Context
 * @property {Number} ControlBreakLevel
 * @property {String} CreateSubTotalOnChange
 * @property {Number} DecimalPrecision
 * @property {Boolean} DisplayInHeader
 * @property {Boolean} DontPrintRepeatingValues
 * @property {number} DontPrintRepeatingValuesKey
 * @property {string} Formula
 * @property {string} FunctionName
 * @property {Number} Id
 * @property {Boolean} IsComputedColumn
 * @property {Boolean} IsSelected
 * @property {String} LinkUrl
 * @property {String} LinkUrlParam
 * @property {String} LinkUrlXmlParam
 * @property {Number} OrderIndex
 * @property {String} PageBreak
 * @property {String} PageBreakBeforeValue
 * @property {String} ReportCode
 * @property {Number} RoleId
 * @property {Boolean} ShowOnReport
 * @property {String} SortOrder
 * @property {String} SqlColumnName
 * @property {('Y'|'N')} SubTotalFlag
 * @property {String} UseFractionalSharePrecision
 * @property {Number} UserId
 */

/**
 * @typedef {Object} CustomSaveState
 * @property {ReportHeader} reportHeader
 * @property {CustomJqxState} customJqxState
 */

/**
 * @typedef {Object} ReportHeader
 * @property {ReportHeaderDefinition} companyName
 * @property {ReportHeaderDefinition} title
 * @property {ReportHeaderDefinition} dateRange
 * @property {ReportHeaderDefinition} reportCode
 */

/**
 * @typedef {Object} ReportHeaderDefinition
 * @property {string} text
 * @property {Style} style
 */

/**
 * @typedef {Object} Style
 * @property {string} fontfamily
 * @property {string} fontweight
 * @property {string} fontstyle
 * @property {string} textdecorationline
 * @property {string} backgroundcolor
 * @property {string} color
 * @property {string} fontsize
 * @property {FormatAppliance} applyToSrc this property should be removed from here
 */

/**
 * Custom JQX State object
 * @typedef {Object} CustomJqxState
 * @property {AggregationItem[]} aggregation
 * @property {AlligmentItem[]} alignment
 * @property {ColumnReorderItem[]} columnreorder
 * @property {ColumnWidthItem[]} columnwidth
 * @property {ComputedColumnItem[]} computedColumns
 * @property {ConditionalFormattingItem[]} conditionalformatting
 * @property {DeletedColumnItem[]} deletecolumns
 * @property {DoNotRepeatItem[]} doNotRepeat
 * @property {FilterConditionItem[]} filtercondition
 * @property {FormatItem[]} format Column cell format
 * @property {FormatDataItem[]} formatData
 * @property {HeaderTextItem[]} headertext
 * @property {FormatItem[]} headformat Column header format
 * @property {HiddenColumnItem[]} hiddencolumn
 * @property {String} pageBreak Number of rows per page saved as a string (TODO should refactor and change type to number?).
 * @property {Array} sortOrder
 * @property {SortingGroupingItem[]} sortinggrouping
 */

/**
 * Format
 * @typedef {Object} FormatItem
 * @property {string} elName datafield
 * @property {string} className
 * @property {Style} style
 * @property {FormatAppliance} applyToSrc
 */

/**
 * Conditional Formatting
 * @typedef {Object} ConditionalFormattingItem
 * @property {number} elementid
 * @property {string} id
 * @property {string} title
 * @property {string} datafield
 * @property {string} columnname
 * @property {ColumnType} columntype
 * @property {Condition} condition
 * @property {string} changevalue1
 * @property {string} changevalue2
 * @property {('Add'|'Remove')} chkremoveoradd
 * @property {string} css
 * @property {Style} style
 */

/**
 * Conditional Formatting
 * @typedef {Object} FilterConditionItem
 * @property {string} datafield
 * @property {string} datatype
 * @property {string} filtervalue1
 * @property {string} filtervalue2
 * @property {Condition} filtercondition
 * @property {number} filter_or_operator
 * @property {('Add'|'Remove')} chkremoveoradd
 * @property {number} advancefiltercondition
 * @property {string} notcond
 * @property {string} rightcond
 * @property {string} leftcond
 * @property {string} afcondition
 * @property {number} chkdatafield1
 * @property {number} chkdatafield2
 */

/**
 *
 * @typedef {Object} ColumnReorderItem
 * @property {bool} isHidden Value indicating whether the column is hidden or not
 * @property {string} elName datafield
 * @property {number} elIndex order index
 */

/**
 * Custom column headers
 * @typedef {Object} HeaderTextItem
 * @property {string} elName datafield
 * @property {string} textValue
 * @property {string} refName A string starting with 'gridheader-' folowed by [textValue] without spaces
 */

/**
 * Computed Column
 * @typedef {Object} ComputedColumnItem
 * @property {any} ColumnOrder
 * @property {string} ColumnName
 * @property {string} CategoryName
 * @property {string} FunctionName
 * @property {string} FunctionLabel
 * @property {{name:string, value:string}[]} FormElem
 * @property {string} Formula
 * @property {string} SqlColumnName
 * @property {number} posIndex
 * @property {boolean} IsEdit
 * @property {string} ReportCode
 * @property {('L'|'R'|'C')} ColumnAlignmentCode
 * @property {('txt'|'dat'|'dec'|'cur')} ColumnTypeCode
 */

/**
 * Cell alligment
 * @typedef {Object} AlligmentItem
 * @property {string} elName datafield aka SqlColumnName in lowercase.
 * @property {('left'|'center'|'right')} cellsalign
 */

/**
 * @typedef {Object} ColumnWidthItem
 * @property {string} id datafield aka SqlColumnName in lowercase.
 * @property {number} width Column width in pixels.
 */

/**
 * Hidden column
 * @typedef {Object} HiddenColumnItem
 * @property {String} id datafield aka SqlColumnName in lowercase.
 * @property {Boolean} isshowcol
 * @property {String} title
 */

/**
 * Deleted column
 * @typedef {Object} DeletedColumnItem
 * @property {String} ReportCode
 * @property {String} datafield
 * @property {String} SqlColumnName
 * @property {('yes')} status
 */

/**
 * Aggregation
 * @typedef {Object} AggregationItem
 * @property {AggregateByItem[]} aggregateBy
 * @property {String} elName datafield aka SqlColumnName in lowercase.
 * @property {String} mode
 * @property {SortOrder} sorting
 */

/**
 * AggregateBy item
 * @typedef {Object} AggregateByItem
 * @property {('min'|'max'|'sum'|'count'|'countdistinct'|'mode'|'var'|'stdev'|'avg'|'first'|'last'|'median'|'quartile'|'weightedavg')} func
 * @property {boolean} sortDisabled
 * @property {string} sorting
 * @property {boolean} onTbl
 * @property {boolean} onGrp
 * @property {boolean} onTblFooterPos
 * @property {boolean} onGrpFooterPos
 * @property {string} label
 * @property {AggregateByItemFormat} format
 * @property {string} quartile
 * @property {string} avgCompareColumn
 */

/**
 * @typedef {Object} AggregateByItemFormat
 * @property {Style} style
 * @property {FormatAppliance} applyToSrc
 */

/**
 * @typedef {Object} DoNotRepeatItem
 * @property {String} elName
 * @property {Boolean} notRepeat
 */

/**
 * @typedef {Object} FormatDataItem
 * @property {String} elName
 * @property {FormValues} formValues
 * @property {FormatType} formatType
 */

/**
 * @typedef {Object} FormValues
 * @property {number} fd_drpDecimal
 * @property {('withSign'|'withoutSign')} fd_drpNegative
 */

/**
 * @typedef {('table'|'column'|'aggrtotal')} FormatAppliance
 */

/**
 * @typedef {('uppercase'|'lowercase'|'stringUnformatted'|'MMMM dd, YYYY'|'...')} FormatType
 */


/**
 * @typedef {('string'|'date'|'number'|'float')} ColumnType
 */

/**
 * @typedef {('equal'|'not_equal'|'less_than'|'less_than_or_equal'|'greater_than'|'greater_than_or_equal'|'between'|'not between'|'null'|'not_null'|'In'|'Not In'|'Is True'|'Is False'|'No_Condition')} Condition
 */

/**
 * Sort order
 * @typedef {('asc'|'desc'|'none')} SortOrder
 */

/**
 * Sorting and grouping information for a column
 * @typedef {Object} SortingGroupingItem
 * @property {string} title Columns ID aka datafield aka SqlColumnName in lowercase.
 * @property {('Add'|'Remove')} chkremoveoradd deprecated flag
 * @property {boolean} isshowcol deprecated flag
 * @property {boolean} isgroup Indicates whether this sorting is a group.
 * @property {string} displayname Column display name.
 * @property {number} position Sort position.
 * @property {SortOrder} sorting Sorting direction.
 * @property {boolean} ispagebreak Indicates whether a page break should be inserted after this group.
 */

/**
 * Report column mapped from ColumnInformation.
 * @typedef {Object} ReportColumn
 * @property {string} displaytext Column header text without line breaks (mapped from ColumnHeading removing <br>'s).
 * @property {string} text Column header text, (mapped from ColumnHeading).
 * @property {string} datafield Column ID aka datafield aka SqlColumnName in lowercase.
 * @property {ColumnType} type Column data type.
 * @property {('Y'|'N')} displaycolumn
 * @property {Boolean} iscomputed (mapped from IsComputedColumn).
 * @property {Boolean} showonreport (mapped from ShowOnReport).
 */

/**
 *
 * @typedef {Object} ComputedCategoryDefinition
 * @property {string} category Category
 * @property {ComputedCategoryDataType} datatype
 * @property {SubFunc[]} subFunc
 */

/**
 * @typedef {('all'|'number'|'string'|'date')} ComputedCategoryDataType
 */

/**
 *
 * @typedef {Object} SubFunc
 * @property {string} funcName Function name
 * @property {string} helptext HTML piece of help text
 * @property {Object.<string, string>} formElements
 * @property {string} formula Formula
 */
