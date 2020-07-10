interface PaginatedDataResponse<TData> {
    data: TData[];
    page: number;
    pageSize: number;
    returnedResults: number;
    statusCode: number;
    timestamp: Date | string;
    totalResults: number;
}

interface LongShareLot {
    availableshares: number;
    costbasis: number;
    equityholdercode: string;
    grantpricepaymentmethod: string; // "STC"
    granttype: string; // "NQSO"
    lotdate: Date | string; "7/8/2020"
    lotid: number;
    name: string;
    numberofshares: number;
    securityname: string; // "Common Stock"
    sharessold: number;
    sourceevent: string; //"OptionExercise"
    sourceid: string;
    status: string; // "Created"
    taxpaymentmethod: string //"STC"
}

declare type ListPageColumnType = "boolean" | "date" | "number" | "numberStr" | "object" | "string";

/**
 * Definition / configuration of an individual ui-grid/list-page column.
 * @see http://ui-grid.info/docs/#!/api/ui.grid.class:GridOptions.columnDef
 */
interface ListPageColumnDef {
    /**
     * cellClass can be a string specifying the class to append to a cell or it can be a
     * function(grid, row, col, rowRenderIndex, colRenderIndex) that returns a class name
     */
    cellClass?: string | ((grid: any, row: any, col: any, rowRenderIndex: number, colRenderIndex: number) => string);
    /** filter to apply to the content of each cell */
    cellFilter?: string; // type/union alias i.e. "date", "number", etc.
    /**
     * Column name that will be shown in the header. If displayName is not provided then
     * one is generated using the name.
     */
    displayName?: string;
    /**
     * turn off filtering for an individual column, where you've turned on filtering for
     * the overall grid
     */
    enableFiltering?: boolean;
    /**
     * True by default. When set to false, this setting prevents a user from hiding the
     * column using the column menu or the grid menu.
     */
    enableHiding?: boolean;
    /**
     * True by default. When enabled, this setting adds sort widgets to the column header,
     * allowing sorting of the data in the individual column.
     */
    enableSorting?: boolean;
    /**  */
    field?: string|(() => string);
    filter?: any;
    /**
     * False by default. When true uiGrid will apply the cellFilter before applying
     * "search" filters.
     */
    filterCellFiltered?: boolean;
    /**
     * a string specifying the class to append to a cell or it can be a function
     * (grid, row, col, rowRenderIndex, colRenderIndex) that returns a class name
     */
    headerCellClass?: string | ((grid: any, row: any, col: any, rowRenderIndex: number, colRenderIndex: number) => string);
    /**
     * Each column should have a name, although for backward compatibility with 2.x name
     * can be omitted if field is present.
     *
     * Important - This must be unique to each column a web page since it can be used as a
     * key for retrieving information such as custom sort algorithms.
     */
    name: string;
    /**
     * The type of the column, used in sorting. If not provided then the grid will guess
     * the type.
     *
     * Add this only if the grid guessing is not to your satisfaction.
     */
    type?: ListPageColumnType;
    /** Sets whether or not the column is visible. Default is true. */
    visible?: boolean;
    /** Sets the column width. Can be either a number or a percentage, or an * for auto. */
    width?: number | string;
}
