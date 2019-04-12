using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;
using OpenQA.Selenium;
using OpenQA.Selenium.Remote;
using System.Collections.Generic;
using System.Reflection;

namespace EM.Tests.UI.TestBase
{
    /// <summary>
    /// https://chromedevtools.github.io/devtools-protocol/
    /// </summary>
    public class ChromeDevTools
    {
        private readonly RemoteWebDriver driver;
        private bool sendCommandInitialized;

        public ChromeDevTools(RemoteWebDriver driver)
        {
            this.driver = driver;
        }

        public enum DownloadBehavior
        {
            Deny,
            Allow,
            Default
        }

        public enum ImageFormat
        {
            Jpeg,
            Png,
        }

        public struct Viewport
        {
            /// <summary>
            /// X offset in CSS pixels.
            /// </summary>
            public decimal X;

            /// <summary>
            /// Y offset in CSS pixels
            /// </summary>
            public decimal Y;

            /// <summary>
            /// Rectangle width in CSS pixels
            /// </summary>
            public decimal Width;

            /// <summary>
            /// Rectangle height in CSS pixels
            /// </summary>
            public decimal Height;

            /// <summary>
            /// Page scale factor.
            /// </summary>
            public decimal Scale;
        }

        /// <summary>
        /// Orientation type. portraitPrimary, portraitSecondary, landscapePrimary, landscapeSecondary
        /// </summary>
        public enum OrientationType
        {
            PortraitPrimary,
            PortraitSecondary,
            LandscapePrimary,
            LandscapeSecondary,
        }

        /// <summary>
        /// Screen orientation.
        /// </summary>
        public struct ScreenOrientation
        {
            /// <summary>
            /// Orientation type. portraitPrimary, portraitSecondary, landscapePrimary, landscapeSecondary
            /// </summary>
            public OrientationType OrientationType;

            /// <summary>
            /// Orientation angle.
            /// </summary>
            public int Angle;
        }

        public struct CaptureScreenshotRequest
        {
            public ImageFormat? Format;
            public int? Quality;
            public Viewport? Viewport;
            public bool? FromSurface;
        }

        public struct CaptureScreenshotResponse
        {
            public string Data;
        }

        public struct SetDeviceMetricsOverrideRequest
        {
            public int Width;
            public int Height;
            public decimal DeviceScaleFactor;
            public bool Mobile;
            public decimal? Scale;
            public int? ScreenWidth;
            public int? ScreenHeight;
            public int? PositionX;
            public int? PositionY;
            public bool? DontSetVisibleSize;
            public ScreenOrientation? screenOrientation;
            public Viewport? Viewport;
        }

        public struct SetDownloadBehaviorRequest
        {
            public DownloadBehavior Behavior;
            public string DownloadPath;
        }

        public struct StartScreencastParams
        {
            public ImageFormat format;
            public int Quality;
            public int MaxWidth;
            public int MaxHeight;
            public int EveryNthFrame;
        }

        public struct GetVersionResponse
        {
            public string Protocolversion;
            public string Product;
            public string Revision;
            public string UserAgent;
            public string JsVersion;
        }

        public struct EvaluateRequest
        {
            public string Expression;
            public string ObjectGroup;
            public bool? IncludeCommandLineAPI;
            public bool? Silent;
            // ...
            public bool? ReturnByValue;
        }

        public struct EvaluateResponse
        {
            public RemoteObject Result;
            public ExceptionDetails ExceptionDetails;
        }

        public struct RemoteObject
        {
            public string Type;
            public string Subtype;
            public string ClassName;
            public object Value;
            public string UnserializableValue;
            public string Description;
            public string RemoteObjectId;
            public CustomPreview CustomPreview;
        }

        public struct ExceptionDetails
        {
            public int exceptionId;
            public string text;
            public int lineNumber;
            public int columnNumber;
            // ...
            public string url;
            // ...
        }

        public struct CustomPreview
        {
            public string Header;
            public bool HasBody;
            public string formatterObjectId;
            public string bindRemoteObjectFunctionId;
            public string configObjectId;
        }


        public struct GetBrowserCommandLineResponse
        {
            public string[] Arguments;
        }

        public struct SetIgnoreCertificateErrorsRequest
        {
            public bool Ignore;
        }



        public GetVersionResponse BrowserGetVersion()
        {
            return SendCommand<GetVersionResponse>("Browser.getVersion");
        }

        public GetBrowserCommandLineResponse GetBrowserCommandLine()
        {
            return SendCommand<GetBrowserCommandLineResponse>("Browser.getBrowserCommandLine");
        }

        /// <summary>
        /// Clears the overriden device metrics.
        /// </summary>
        public void ClearDeviceMetricsOverride()
        {
            SendCommand("Emulation.clearDeviceMetricsOverride");
        }

        /// <summary>
        /// Overrides the values of device screen dimensions (window.screen.width, window.screen.height, window.innerWidth, window.innerHeight, and "device-width"/"device-height"-related CSS media query results).
        /// </summary>
        /// <param name="width">Overriding width value in pixels (minimum 0, maximum 10000000). 0 disables the override.</param>
        /// <param name="height">Overriding height value in pixels (minimum 0, maximum 10000000). 0 disables the override.</param>
        /// <param name="deviceScaleFactor">Overriding device scale factor value. 0 disables the override.</param>
        /// <param name="mobile">Whether to emulate mobile device. This includes viewport meta tag, overlay scrollbars, text autosizing and more.</param>
        /// <param name="scale">Scale to apply to resulting view image. EXPERIMENTAL</param>
        /// <param name="screenWidth">Overriding screen width value in pixels (minimum 0, maximum 10000000). EXPERIMENTAL</param>
        /// <param name="screenHeight">Overriding screen height value in pixels (minimum 0, maximum 10000000). EXPERIMENTAL</param>
        /// <param name="positionX">Overriding view X position on screen in pixels (minimum 0, maximum 10000000). EXPERIMENTAL</param>
        /// <param name="positionY">Overriding view Y position on screen in pixels (minimum 0, maximum 10000000). EXPERIMENTAL</param>
        /// <param name="dontSetVisibleSize">Do not set visible view size, rely upon explicit setVisibleSize call. EXPERIMENTAL</param>
        /// <param name="screenOrientation">Screen orientation override.</param>
        /// <param name="viewport">If set, the visible area of the page will be overridden to this viewport. This viewport change is not observed by the page, e.g. viewport-relative elements do not change positions. EXPERIMENTAL</param>
        public void SetDeviceMetricsOverride(SetDeviceMetricsOverrideRequest parameters)
        {
            SendCommand("Emulation.setDeviceMetricsOverride", parameters);
        }


        /// <summary>
        /// Capture page screenshot.
        /// </summary>
        /// <param name="format">Image compression format (defaults to png). jpeg, png</param>
        /// <param name="quality">Compression quality from range [0..100] (jpeg only).</param>
        /// <param name="fromSurface">Capture the screenshot from the surface, rather than the view. Defaults to true. EXPERIMENTAL</param>
        /// <returns></returns>
        public CaptureScreenshotResponse CaptureScreenshot(CaptureScreenshotRequest parameters)
        {
            return SendCommand<CaptureScreenshotResponse>("Page.captureScreenshot", parameters);
        }

        /// <summary>
        /// Set the behavior when downloading a file. EXPERIMENTAL
        /// </summary>
        /// <param name="behavior">Whether to allow all or deny all download requests, or use default Chrome behavior if available (otherwise deny). deny, allow, default</param>
        /// <param name="downloadPath">The default path to save downloaded files to. This is requred if behavior is set to 'allow'</param>
        public void SetDownloadBehavior(DownloadBehavior behavior, string downloadPath)
        {
            /*
            var parameters = new Dictionary<string, object>
            {
                {"behavior", behavior.GetDescription()},
                {"downloadPath", downloadPath },
            };
            */

            var parameters = new SetDownloadBehaviorRequest()
            {
                Behavior = behavior,
                DownloadPath = downloadPath,
            };

            SendCommand("Page.setDownloadBehavior", parameters);
        }

        /// <summary>
        /// Starts sending each frame using the `screencastFrame` event.EXPERIMENTAL
        /// </summary>
        /// <param name="format">Image compression format. jpeg, png</param>
        /// <param name="quality">Compression quality from range [0..100].</param>
        /// <param name="maxWidth">Maximum screenshot width.</param>
        /// <param name="maxHeight">Maximum screenshot height.</param>
        /// <param name="everyNthFrame">Send every n-th frame.</param>
        public void StartScreencast(ImageFormat format, int quality, int maxWidth, int maxHeight, int everyNthFrame)
        {
            var parameters = new StartScreencastParams()
            {
                format = format,
                Quality = quality,
                MaxWidth = maxWidth,
                MaxHeight = maxHeight,
                EveryNthFrame = everyNthFrame,
            };

            SendCommand("Page.startScreencast", parameters);
        }

        /// <summary>
        /// Acknowledges that a screencast frame has been received by the frontend.EXPERIMENTAL
        /// </summary>
        /// <param name="sessionId">Frame number.</param>
        public void ScreencastFrameAck(int sessionId)
        {
            var parameters = new Dictionary<string, object>
            {
                {"sessionId", sessionId},
            };

            SendCommand("Page.screencastFrameAck", parameters);
        }

        /// <summary>
        /// Stops sending each frame in the `screencastFrame`.EXPERIMENTAL
        /// </summary>
        public void StopScreencast()
        {
            SendCommand("Page.stopScreencast");
        }

        public void SetIgnoreCertificateErrors(bool ignore)
        {
            var parameters = new SetIgnoreCertificateErrorsRequest()
            {
                Ignore = ignore,
            };

            SendCommand("Security.setIgnoreCertificateErrors", parameters);
        }

        public void SecurityDisable()
        {
            SendCommand("Security.disable");
        }

        public void GetInfo()
        {
            var response = SendCommand("SystemInfo.getInfo");
        }

        public EvaluateResponse RuntimeEvaluate(EvaluateRequest request)
        {
            return SendCommand<EvaluateResponse>("Runtime.evaluate", request);
        }

        public T RuntimeEvaluate<T>(EvaluateRequest request)
        {
            return JsonConvert.DeserializeObject<T>(RuntimeEvaluate(request).Result.Value.ToString());
        }

        public CaptureScreenshotResponse CaptureFullSizeScreenshot(ImageFormat? Format = null, int? Quality = null)
        {
            var evaluateRequest = new EvaluateRequest()
            {
                Expression = @"
                    ({
                        width: Math.max(window.innerWidth,document.body.scrollWidth,document.documentElement.scrollWidth)|0,
                        height: Math.max(window.innerHeight,document.body.scrollHeight,document.documentElement.scrollHeight)|0,
                        deviceScaleFactor: window.devicePixelRatio || 1,
                        mobile: typeof window.orientation !== 'undefined'
                    })",
                ReturnByValue = true
            };
            var metrics = RuntimeEvaluate<SetDeviceMetricsOverrideRequest>(evaluateRequest);
            SetDeviceMetricsOverride(metrics);
            var response = CaptureScreenshot(new CaptureScreenshotRequest() { Format = Format, Quality = Quality });
            ClearDeviceMetricsOverride();
            return response;
        }

        private void InitializeSendCommand()
        {
            var commandInfo = new CommandInfo(CommandInfo.PostCommand,
                $"/session/{driver.SessionId}/chromium/send_command_and_get_result");
            TryAddCommand(driver, "sendCommand", commandInfo);
        }

        private T SendCommand<T>(string cmd, object parameters = null)
        {
            var response = SendCommand(cmd, parameters);
            var str = JsonConvert.SerializeObject(response.Value);
            return JsonConvert.DeserializeObject<T>(str);
        }

        private Response SendCommand(string cmd, object parameters = null)
        {
            if (!sendCommandInitialized)
            {
                InitializeSendCommand();
                sendCommandInitialized = true;
            }

            var serializerSettings = new JsonSerializerSettings
            {
                ContractResolver = new CamelCasePropertyNamesContractResolver(),
                NullValueHandling = NullValueHandling.Ignore,
            };
            serializerSettings.Converters.Add(new StringEnumConverter { CamelCaseText = true });
            var json = JsonConvert.SerializeObject(parameters, serializerSettings);
            parameters = JsonConvert.DeserializeObject<Dictionary<string, object>>(json);

            var commandParams = new Dictionary<string, object>
            {
                { "cmd", cmd },
                { "params", parameters ?? new object() }
            };
            var response = Execute(driver, "sendCommand", commandParams);
            if (response.Status != WebDriverResult.Success)
            {
                throw new WebDriverException($"SendCommand failure while executing: {cmd}");
            }
            return response;
        }

        private static bool TryAddCommand(RemoteWebDriver driver, string commandName, CommandInfo commandInfo)
        {
            var commandExecutor = (ICommandExecutor)driver.GetType()
                .GetProperty("CommandExecutor", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(driver);

            if (commandExecutor == null)
                throw new WebDriverException("RemoteWebDriver.CommandExecutor property not found");

            return commandExecutor.CommandInfoRepository.TryAddCommand(commandName, commandInfo);
        }

        private static Response Execute(RemoteWebDriver driver, string driverCommandToExecute,
            Dictionary<string, object> parameters)
        {
            var executeMethod = driver.GetType().GetMethod("Execute", BindingFlags.Instance | BindingFlags.NonPublic);
            if (executeMethod == null)
                throw new WebDriverException("RemoteWebDriver.Execute method not found");

            var response = executeMethod.Invoke(driver, new object[] { driverCommandToExecute, parameters }) as Response;
            if (response == null)
                throw new WebDriverException("RemoteWebDriver.Execute failure");

            return response;
        }
    }
}
