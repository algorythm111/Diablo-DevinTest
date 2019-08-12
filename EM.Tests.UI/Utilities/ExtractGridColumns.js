$('.ui-grid-contents-wrapper').each((i, grid) => {
    var columns = $(grid).scope().uiGrid.columnDefs;
    var columnClassDefinition = "public static class Column\n{\n";
    var rowClassDefinition = "public class Row : UiGrid.UiGridRow\n{\n";
    columns.forEach(c => {
        var name = pascalCase(c.displayName.replace(/%/g, 'Percent').replace(/\(.*\)/g, ''));
        var type = c.type == 'number' ? 'decimal?' : c.type == 'date' ? 'DateTime?' : 'string';
        var cellProperty = c.type == 'number' ? 'AsDecimal' : c.type == 'date' ? 'AsDate' : 'AsString';
        columnClassDefinition += "    public static readonly string " + name + " = \"" + c.displayName + "\";\n"
        rowClassDefinition += "    public " + type + " " + name + " => Cell(\"" + c.displayName + "\")." + cellProperty + ";\n"
    }
    )
    columnClassDefinition += "}\n";
    rowClassDefinition += "\n";
    rowClassDefinition += "    public Row(IEnumerable<string> headers, IWebElement element)\n";
    rowClassDefinition += "        : base(headers, element) { }\n";
    rowClassDefinition += "}\n";

    console.log(columnClassDefinition);
    console.log(rowClassDefinition);

    function pascalCase(s) {
        var words = s.split(' ').filter(w => w);
        return words.map(w => w[0].toUpperCase() + w.substring(1).toLowerCase()).join('').replace(/\W+/g, '');
    }
});
