function dummyArray() {
    return function () {
        return {
            then: function (callback) {
                return callback([{ id: 1 }, { id: 2 }, { id: 3 }]);
            }
        }
    }
}

function dummyArrayPromise($q) {
    var deferredValue = $q.defer();
    var dummyArray = [{ id: 1 }, { id: 2 }, { id: 3 }];
    deferredValue.resolve(dummyArray);
    return deferredValue.promise;
}

function dummyObject() {
    return function () {
        return {
            then: function (callback) {
                return callback({ id: 1 });
            }
        }
    }
}