// The script generates a test playlist containing all failed tests from a TFS test run
//
// Usage:
// 1. Open the test run page on TFS
// 2. Copy this script to the browser console and execute
// 3. Wait a few seconds until the playlist file starts downloading

var projectPath = location.pathname.match(/(\/[\w\d%]+\/[\w\d%]+)(\/[\w\d%\/]+)?\/_/i)[1];

var downloadPlaylistFromTestRunPage = function () {
    var runId = location.search.match(/runId=(\d+)/)[1];
    queryAllTestRunResults(runId);
}

var downloadPlaylistFromReleasePage = function () {
    var releaseId = location.search.match(/releaseId=(\d+)/)[1];
    $.get(projectPath + "/_apis/test/ResultDetailsByRelease", {
        releaseId: releaseId,
        releaseEnvId: 0,
        publishContext: "CD",
        groupBy: "TestRun",
        $filter: "Outcome eq Failed"
    }, processResultDetailsByRelease, 'json');
}

var processResultDetailsByRelease = function (response, status) {
    console.log(response, status);
    var testRunIds = response.resultsForGroup.map(a => a.groupByValue.id);
    testRunIds.forEach(runId => queryAllTestRunResults(runId))
}

var downloadFile = function (filename, data) {
    var blob = new Blob([data], {
        type: 'text/xml;charset=utf-8;'
    });
    var tempDownloadLink = document.createElement('a');
    tempDownloadLink.href = URL.createObjectURL(blob);
    tempDownloadLink.download = filename;
    document.body.appendChild(tempDownloadLink);
    tempDownloadLink.click();
    document.body.removeChild(tempDownloadLink);
};

var queryTestRunResults = function (runId, skip, results) {
    var finishProcessingTestRunResults = function () {
        var testNames = results.filter(r => r.outcome == "Failed").map(r => r.automatedTestName);
        testNames = testNames.map(n => n.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;').replace(/"/g, '&quot;').replace(/'/g, '&apos;'));
        var playlist = '<Playlist Version="1.0">\r\n' + testNames.map(n => '  <Add Test="' + n + '" />').join('\r\n') + '\r\n</Playlist>';
        downloadFile(runId + ".playlist", playlist);
    };

    var processTestRunResults = function (response, status) {
        console.log(results.length, response, status);
        if (response.count == 0) {
            finishProcessingTestRunResults();
        } else {
            results = results.concat(response.value);
            queryTestRunResults(runId, results.length, results);
        }
    };

    var url = projectPath + "/_apis/test/Runs/" + runId + "/results";
    $.get(url, {
        $skip: skip || 0
    }, processTestRunResults, 'json');
};

var queryAllTestRunResults = function (runId) {
    var results = [];
    queryTestRunResults(runId, 0, results);
    return results;
}

if (location.pathname.match(/\/_release/i) && location.search.match(/releaseId=/i))
    downloadPlaylistFromReleasePage();
else if (location.pathname.match(/\/_TestManagement\/Runs/i))
    downloadPlaylistFromTestRunPage();
else
    console.error("This script must be executed either on a test run page or a test release page");
