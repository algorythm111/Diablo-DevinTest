// custom jquery used by certain clients for custom keyboard mappings 
// intended to be used globally
$(document).ready(function () {

    shortcut.add("Shift+E", function(evt) {
        window.location = '/sys/plan_admin/option_exercise_list.aspx?suid=' + SUID;
        evt.stopPropagation();
        evt.preventDefault();
        return false;
    }, { "disable_in_input": true, "propogate": false });
    shortcut.add("Shift+O", function(evt) {
        window.location = '/sys/plan_admin/option_grant_list.aspx?suid=' + SUID;
        evt.stopPropagation();
        evt.preventDefault();
        return false;
    }, { "disable_in_input": true, "propogate": false });
    shortcut.add("Shift+P", function(evt) {
        window.location = '/sys/plan_admin/equityholder_list.aspx?suid=' + SUID;
        evt.stopPropagation();
        evt.preventDefault();
        return false;
    }, { "disable_in_input": true, "propogate": false });
    shortcut.add("Shift+S", function(evt) {
        window.location = '/sys/plan_admin/security_transaction_list.aspx?suid=' + SUID;
        evt.stopPropagation();
        evt.preventDefault();
        return false;
    }, { "disable_in_input": true, "propogate": false });
    shortcut.add("Shift+A", function(evt) {
        window.location = '/sys/plan_admin/rs_award_list.aspx?suid=' + SUID;
        evt.stopPropagation();
        evt.preventDefault();
        return false;
    }, { "disable_in_input": true, "propogate": false });
    shortcut.add("Shift+R", function(evt) {
        window.location = '/sys/reports/ems_reports_launch_page.aspx?suid=' + SUID;
        evt.stopPropagation();
        evt.preventDefault();
        return false;
    }, { "disable_in_input": true, "propogate": false });
    shortcut.add("Alt+Ctrl+D", function(evt) {
        var targetElement = null;
        if (typeof evt.target != 'undefined') {
            targetElement = evt.target;
        } else {
            targetElement = evt.srcElement;
        }
        if ($(targetElement).is(":input[type='text']")) {
            var d = new Date();
            var curr_date = d.getDate();
            var curr_month = d.getMonth() + 1; //Months are zero based
            var curr_year = d.getFullYear();
            var ds = FT_DATE_FORMAT;
            ds = ds.replace('M', curr_month);
            ds = ds.replace('d', curr_date);
            ds = ds.replace('yyyy', curr_year);
            ds = ds.replace('yy', curr_year); // safety if full year is not used
            targetElement.value = ds;
        }
        (evt.stopPropagation) ? evt.stopPropagation() : evt.returnValue = false;
        (evt.preventDefault) ? evt.preventDefault() : evt.returnValue = false;
        return false;
    }, { "disable_in_input": false, "propogate": false });

});