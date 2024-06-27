/*!
 * Customized ui.grid.exporter module; 
 * see defaultExporterFieldCallback function (~line 1696) for 
 * customized and (commented-out) original.
 * 
 * ui-grid - v4.12.2 - 2023-01-23
 * http://ui-grid.info/
 * Copyright (c) 2023 ; License: MIT 
 */

uic.uicModule.config(['$provide', ($provide: ng.auto.IProvideService) => {
    $provide.decorator('GridOptions', ($delegate) => {
        const gridOptions = angular.copy($delegate);
        gridOptions.initialize = function (options) {
            const initOptions = $delegate.initialize(options) as uiGrid.IGridOptions;
            initOptions.exporterFieldCallback = (grid, row, col, value) => value;
            return initOptions;
        };
        return gridOptions;
    });
}]);