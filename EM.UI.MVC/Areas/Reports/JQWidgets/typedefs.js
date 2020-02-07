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
 * @property {string} InteractiveData A JSON object represending custom user report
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
 * @property {String} ColumnAlignmentCode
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
 * @property {Null} Formula
 * @property {Null} FunctionName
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
 * @property {String} SubTotalFlag
 * @property {String} UseFractionalSharePrecision
 * @property {Number} UserId
 */

/**
 * @typedef {Object} CustomSaveState
 * @property {Object} reportHeader
 * @property {CustomJqxState} customJqxState
 */ 

/**
 * Custom JQX State object
 * @typedef {Object} CustomJqxState
 * @property {AggregationItem[]} aggregation
 * @property {AlligmentItem[]} alignment
 * @property {Array} columnreorder
 * @property {ColumnWidthItem[]} columnwidth
 * @property {Array} computedColumns
 * @property {Array} conditionalformatting
 * @property {Array} deletecolumns
 * @property {DoNotRepeatItem[]} doNotRepeat
 * @property {Array} filtercondition
 * @property {Array} format
 * @property {FormatDataItem[]} formatData
 * @property {Array} headertext
 * @property {Array} headformat
 * @property {HiddenColumnItem[]} hiddencolumn
 * @property {String} pageBreak number of rows per page saved as a string for some reason
 * @property {Array} sortOrder
 * @property {SortingGroupingItem[]} sortinggrouping
 */

/**
 * Cell alligment
 * @typedef {Object} AlligmentItem
 * @property {Array} elName datafield aka SqlColumnName in lowercase
 * @property {('left'|'center'|'right')} cellsalign
 */ 

/**
 * @typedef {Object} ColumnWidthItem
 * @property {string} id datafield aka SqlColumnName in lowercase
 * @property {number} width Column width in pixels
 */ 

/**
 * Hidden column
 * @typedef {Object} HiddenColumnItem
 * @property {String} id datafield aka SqlColumnName in lowercase
 * @property {Boolean} isshowcol
 * @property {String} title
 */

/** 
 * Aggregation 
 * @typedef {Object} AggregationItem
 * @property {Array} aggregateBy
 * @property {String} elName datafield aka SqlColumnName in lowercase
 * @property {String} mode
 * @property {SortOrder} sorting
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
 * @property {String} fd_drpDecimal
 * @property {('withSign'|'withoutSign')} fd_drpNegative
 */

/**
 * @typedef {('uppercase'|'lowercase'|'stringUnformatted'|'MMMM dd, YYYY'|'...')} FormatType
 */


/**
 * @typedef {('string'|'date'|'number'|'float')} ColumnType
 */

/** 
 * Sort order
 * @typedef {('asc'|'desc')} SortOrder
 */

/**
 * A Sorting-grouping Item
 * @typedef {Object} SortingGroupingItem
 * @property {string} title - Columns ID aka datafield aka SqlColumnName in lowercase.
 * @property {string} displayname - Column display name.
 * @property {number} position - Indicates whether this is a group.
 * @property {boolean} isgroup - Indicates whether this is a group.
 * @property {boolean} ispagebreak - Indicates whether this should insert a page break after this group.
 * @property {SortOrder} sorting - Indicates sorting order, ascendign or descending.
 */

/**
 * Report column mapped from ColumnInformation
 * @typedef {Object} ReportColumn
 * @property {string} displaytext column heading, mapped from ColumnHeading and removed <br>
 * @property {string} text column heading, same as displaytext but may include <br>'s, mapped from ColumnHeading
 * @property {string} datafield - Column ID aka SqlColumnName in lowercase
 * @property {ColumnType} type Column data type
 * @property {('Y'|'N')} displaycolumn
 * @property {Boolean} iscomputed mapped from IsComputedColumn
 * @property {Boolean} showonreport mapped from ShowOnReport
 */
