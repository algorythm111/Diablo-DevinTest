// The script generates a test playlist containing all failed tests from a TFS test run
//
// Usage:
// 1. Open the test run page on TFS
// 2. Copy this script to the browser console and execute
// 3. Wait a few seconds until the playlist file starts downloading

var runId = location.search.match(/runId=(\d+)/)[1];
var projectPath = location.pathname.match(/(\/[\w\d%]+\/[\w\d%]+)(\/[\w\d%\/]+)?\/_testManagement\/runs/i)[1];
var url = projectPath + "/_apis/test/Runs/" + runId + "/results";

var results = [];

var queryResults = function (skip) {
    $.get(url, {
        $skip: skip || 0
    }, processResults, 'json');
};

var processResults = function (response, status) {
    console.log(results.length, response, status);
    if (response.count == 0) {
        finishProcessingResults();
    } else {
        results = results.concat(response.value);
        queryResults(results.length);
    }
};

var finishProcessingResults = function () {
    var testNames = results.filter(r => r.outcome == "Failed").map(r => r.automatedTestName);
    testNames = testNames.map(n => n.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;').replace(/"/g, '&quot;').replace(/'/g, '&apos;'));
    var playlist = '<Playlist Version="1.0">\r\n' + testNames.map(n => '  <Add Test="' + n + '" />').join('\r\n') + '\r\n</Playlist>';
    downloadFile(runId + ".playlist", playlist);
};

var downloadFile = function (filename, data) {
    var blob = new Blob([data], {
        type: 'text/xml;charset=utf-8;'
    });
    var tempDowloadLink = document.createElement('a');
    tempDowloadLink.href = URL.createObjectURL(blob);
    tempDowloadLink.download = filename;
    document.body.appendChild(tempDowloadLink);
    tempDowloadLink.click();
    document.body.removeChild(tempDowloadLink);
};

queryResults();
