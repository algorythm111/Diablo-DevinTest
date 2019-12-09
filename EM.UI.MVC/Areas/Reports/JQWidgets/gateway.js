var gateway = (function () {

    var actions;

    var defaultResourceActions = function (token) {
        var defaults = {
            query: defaultAction(token)
        };
        return defaults;
    };

    var defaultAction = function (token) {
        return {
            method: "GET",
            isArray: false,
            headers: defaultHeaderAuth(token)
        };
    };

    var defaultHeaderAuth = function (token) {
        return { "Authorization": defaultHeaderAuthStr(token), "Content-type":"application/json;charset=UTF-8"};
    };

    var defaultHeaderAuthStr = function (token) {
        return "Bearer " + token;
    };

    var _createResource = function (endpointUrl, token) {

        actions = defaultResourceActions(token);

        actions.set = defaultAction(token);
        actions.set.method = "POST";

        actions.update = defaultAction(token);
        actions.update.method = "PUT";

        actions.delete = defaultAction(token);
        actions.delete.method = "DELETE";

        actions.endpointUrl = endpointUrl;

        return actions;
    };

    var _get = function (data, success, error) {

        var request = new XMLHttpRequest();
        request.open(actions.query.method, actions.endpointUrl, true);
        for (var item in actions.query.headers) {
            request.setRequestHeader(item, actions.query.headers[item]);
        }   
        if (data == '')
            request.send();
        else
            request.send(JSON.stringify(data));
        request.onreadystatechange = function () {
            if (this.readyState == 4) {
                if (this.status == 200 || this.status == 204) {
                    success(this.responseText);
                }
                else {
                    error(this.statusText);
                }
            }
        };

        return request;
    };

    var _set = function (data, success, error) {

        var request = new XMLHttpRequest();
        request.open(actions.set.method, actions.endpointUrl, true);
        for (var item in actions.set.headers) {
            request.setRequestHeader(item, actions.set.headers[item]);
        }   
        if (data == '')
            request.send();
        else
            request.send(JSON.stringify(data));
        request.onreadystatechange = function () {
            if (this.readyState == 4) {
                if (this.status == 200 || this.status == 204) {
                    success(this.responseText);
                }
                else {
                    error(this.statusText);
                }
            }
        };

        return request;
    };

    var _update = function (data, success, error) {

        var request = new XMLHttpRequest();
        request.open(actions.update.method, actions.endpointUrl, true);
        for (var item in actions.update.headers) {
            request.setRequestHeader(item, actions.update.headers[item]);
        }        
        if (data == '')
            request.send();
        else
            request.send(JSON.stringify(data));
        request.onreadystatechange = function () {
            if (this.readyState == 4) {
                if (this.status == 200 || this.status == 204) {
                    success(this.responseText);
                }
                else {
                    error(this.statusText);
                }
            }
        };

        return request;
    };

    var _delete =  function (data, success, error) {

        var request = new XMLHttpRequest();
        request.open(actions.delete.method, actions.endpointUrl, true);
        for (var item in actions.delete.headers) {
            request.setRequestHeader(item, actions.delete.headers[item]);
        }   
        if (data == '')
            request.send();
        else 
            request.send(JSON.stringify(data));
        request.onreadystatechange = function () {
            if (this.readyState == 4) {
                if (this.status == 200 || this.status == 204) {
                    success(this.responseText);
                }
                else {
                    error(this.statusText);
                }
            }
        };

        return request;
    };

    return {
        CreateResource: _createResource,
        Get: _get,
        Set: _set,
        Update: _update,
        Delete: _delete
    };

});