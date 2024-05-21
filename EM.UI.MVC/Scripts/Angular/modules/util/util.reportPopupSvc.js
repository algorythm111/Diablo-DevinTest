(function () {
	angular.module("util").factory('reportPopupSvc', printPopupSvcFunc);
    var meta = document.querySelector('meta[name="CSP_NONCE"]');
	var nonce = meta && meta.content;
	function printPopupSvcFunc() {
		return {
			popUpPrint: function (data, standardLaunchUrl, reportName, scripts) {
			    var target = "_blank";
				var w = window.open(standardLaunchUrl,
					target,
					"top=20,status=no,resizable=yes,scrollbars=yes,menubar=yes,toolbar=no");

				var scriptText = "var textFile = null; " +
					"var createTextFile = function(text){ " +
					"    var textData = text.replace(/\\n/g, '\\r\\n');" +
					"    var data = new Blob([textData], { type: 'text/plain' } ); " +
					"    if(textFile !== null){ " +
					"       window.URL.revokeObjectURL(textFile); " +
					"    } " +
					"    textFile = window.URL.createObjectURL(data); " +
					"    return textFile; " +
					"}; " +
					"var msgLink = document.getElementById('viewErrors'); " +
                    "if(msgLink && errors){" + 
					"var errors = document.getElementById('errorMsgs');" +
					"msgLink.href = createTextFile(errors.innerText); " +
					"msgLink.style.display = 'block'; }";

				var ie = navigator.userAgent.indexOf("Trident") >= 0;

				// elements to load
				var div = w.document.createElement("div");
				div.innerHTML = data.data ? data.data : data;

				var script = w.document.createElement("script");
				script.setAttribute("type", "text/javascript");
				script.text = scriptText;
				if (nonce) script.setAttribute("nonce", nonce);

				if (ie) {
					w.onload = new function () {
					    var doc = w.document;
					    doc.title = reportName;
						// It keeps checking if doc state is ready and then appendChild. 
						// Sometimes doc.body is null for some reason, so using timeInterval to solve the problem for now.
						var tid = setInterval(function () {
							if (doc.readyState !== 'complete') return;
							doc.body.appendChild(div);
							doc.body.appendChild(script);

							if (scripts && scripts.length > 0) {
							    scripts.forEach(function (oneScript) {
							        var bodyScript = w.document.createElement("script");
							        bodyScript.setAttribute("type", "text/javascript");
							        bodyScript.text = oneScript;
							        doc.body.appendChild(bodyScript);
							    });
							}
							clearInterval(tid);
						}, 1000);
					}
				}
				else {
					w.onload = function () {
						var doc = w.document;
						doc.title = reportName;
						doc.body.appendChild(div);
						doc.body.appendChild(script);

						if (scripts && scripts.length > 0) {
						    scripts.forEach(function (oneScript) {
						        var bodyScript = w.document.createElement("script");
						        bodyScript.setAttribute("type", "text/javascript");
								if (nonce) bodyScript.setAttribute("nonce", nonce);
						        bodyScript.text = oneScript;
						        doc.body.appendChild(bodyScript);
						    });
						}
					};
				}
				w.focus();
			}
		};
	}


})();

