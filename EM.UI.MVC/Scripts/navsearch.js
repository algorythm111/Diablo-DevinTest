

$().ready(function () {
    $("#horizontalNav").append('<div id="NaviSearchWrapper"><img src="/sys/images/search.jpg" alt="search" /><input type="text" id="NaviSearch" autocomplete="off"; /></div>');

    $('#NaviSearchWrapper').show();
    var cache = {};
    $('#NaviSearch').autocomplete({
        position: { my: "right top", at: "right bottom", of: "#NaviSearchWrapper" },
        minLength: 1,
        delay: 500, // milliseconds
        cacheLength: 0,
        source: function (request, response) {
            var term = request.term.toLowerCase(),
	                                              element = this.element,
	                                              cache = this.element.data('autocompleteCache') || {},
	                                              foundInCache = false;
            $.each(cache, function (key, data) {
                if (term == key && data.length > 0) {
                    response(data);
                    foundInCache = true;
                    return;
                }
            });
            if (foundInCache) return;
            var theSuid = sessionStorage['ngStorage-suid'];
            $.ajax({
                type: "POST",
                url: "/sys/webservice.asmx/GetNavLinksHref",
                data: "{'prefixText': '" + $('#NaviSearch').val() + "', 'count':'50', 'contextKey': '" + theSuid + "' }",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    var parsedData = $.map(data.d, function (item) {
                        var obj = $.parseJSON(item);
                        // This will separate the Title from the items found, highlighting the Search Text (but not highlighting matching text in the title)
                        obj.First = obj.First.substring(0, obj.First.indexOf(':')) +
						                                                        obj.First.substr(obj.First.indexOf(':'), obj.First.length).replace(new RegExp("(?![^&;]+;)(?!<[^<>]*)(" + $.ui.autocomplete.escapeRegex(request.term) + ")(?![^<>]*>)(?![^&;]+;)", "gi"), "<span style=color:grey;>$1</span>");
                        return { label: obj.First, value: obj.Second };
                    }
						                                                  ); // map function
                    cache[term] = parsedData;
                    element.data('autocompleteCache', cache);

                    response(parsedData); //response
                } // success function
                                         ,
                error: AjaxFailed
            }); // ajax							
        } //source

	                       , select: function (event, ui) {
	                           $('#NaviSearch').attr('disabled', true);
	                           ui.item ? self.location.href = ui.item.value : $('#NaviSearch').val('');
	                       }

        // This open function will create an alternating background color scheme.
        // reference: http://forum.jquery.com/topic/alternating-style-on-autocomplete
		                    , open: function (event, ui) {
		                        $(this).autocomplete("widget")
                                                            .find("ui-menu-item-alternate")
                                                            .removeClass("ui-menu-item-alternate")
                                                            .end()
                                                            .find("li.ui-menu-item:odd a")
                                                            .addClass("ui-menu-item-alternate");
		                    }
                            , change: function (event, ui) {
                                $('#NaviSearch').val('');
                            }
                            , close: function (event, ui) {
                                ($('#NaviSearch').attr('disabled')) ? $('#NaviSearch').val('Loading...  Please wait....') : $('#NaviSearch').val('');
                            }

    }) // end of NaviSearch, now append data parsing for nice formatting (tried in map function above, but it just comes out as encoded html.
    // Reference: http://view.jqueryui.com/master/demos/autocomplete/custom-data.html
		                    .data("ui-autocomplete")._renderItem = function (ul, item) {
		                        return $('<li style="padding:4px"></li>')
				                    .data("ui-autocomplete-item", item)
		                        //.append( "<a>" + item.label + "<br>" + item.value + "</a>" )
				                    .append('<a><span style="font-size:1em;font-weight:bold;color:#666">' +
				                                item.label.substring(0, item.label.indexOf(':')) + '</span><br/><span style="font-size:1em">'
				                                + item.label.substr(item.label.indexOf(':') + 1, item.label.length)
				                                + '</span></a>')
				                    .appendTo(ul);
		                    }

    ; // navisearch
});       // ready


function AjaxFailed(x, e) {
    alert('We\'re sorry.  You\'re request has encountered a problem.');
}
