$.jqx.theme = 'light';

function getDate() {
    var today = new Date();
    var dd = today.getDate();
    var mm = today.getMonth() + 1; //January is 0!
    var yyyy = today.getFullYear();

    if (dd < 10) {
        dd = '0' + dd;
    }

    if (mm < 10) {
        mm = '0' + mm;
    }

    today = mm + '/' + dd + '/' + yyyy;
    return today;
}

function getDataType(_dtype) {
    switch (_dtype.substring(0, 3)) {
        case 'txt':
            return 'string';
        case 'dat':
            return 'date';
        case 'dec':
            return 'number';
        case 'cur':
            return 'float';
        default:
            return 'string';
    }
}

function getAlignment(_col) {
    var _dtype = _col.ColumnTypeCode;
    var _taligncode = _col.ColumnAlignmentCode;

    var _ralign = 'left';
    switch (_dtype) {
        case 'tex':
            _ralign = 'left';
            break;
        case 'dat':
            _ralign = 'right';
            break;
        case 'dec':
            _ralign = 'right';
            break;
        case 'cur':
            _ralign = 'right';
            break;
    }

    switch (_taligncode) {
        case 'L':
            _ralign = 'left';
            break;
        case 'R':
            _ralign = 'right';
            break;
        case 'C':
            _ralign = 'center';
            break;
    }
    return _ralign;
}

function getCellformat(_dtype) {
    switch (_dtype.substring(0, 3)) {
        case 'txt':
            return '';
        case 'tex':
            return 'string';
        case 'dat':
            return 'MM/dd/yyyy';
        case 'tim':
            return 'MM/dd/yyyy hh:mm:ss.s';
        case 'dec':
            {
                return 'd' + _dtype.substring(3, 4);
            }
        case 'cur':
            {
                return 'c' + _dtype.substring(3, 4);
            }
        case 'int':
            return 'n';
        case 'num':
            return 'n';
        default:
            return 'left';
    }
}