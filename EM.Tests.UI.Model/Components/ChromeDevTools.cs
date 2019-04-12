using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Remote;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.Model.Components
{
    /// <summary>
    /// https://chromedevtools.github.io/devtools-protocol/
    /// </summary>
    public class ChromeDevTools
    {
        private readonly RemoteWebDriver driver;
        private bool sendCommandInitialized;

        public enum DownloadBehavior
        {
            [Description("deny")]
            Deny,

            [Description("allow")]
            Allow,

            [Description("default")]
            Default
        }

        public enum ImageFormat
        {
            [Description("jpeg")]
            Jpeg,

            [Description("png")]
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
            [Description("portraitPrimary")]
            PortraitPrimary,

            [Description("portraitSecondary")]
            PortraitSecondary,

            [Description("landscapePrimary")]
            LandscapePrimary,

            [Description("landscapeSecondary")]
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

        public ChromeDevTools(RemoteWebDriver driver)
        {
            this.driver = driver;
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
        public void SetDeviceMetricsOverride(int width, int height, decimal deviceScaleFactor, bool mobile, decimal scale,
            int screenWidth, int screenHeight, int positionX, int positionY, bool dontSetVisibleSize, ScreenOrientation screenOrientation, Viewport viewport)
        {
            var parameters = new Dictionary<string, object>
            {
                { "width", width },
                { "height", height },
                { "deviceScaleFactor", deviceScaleFactor },
                { "mobile", mobile },
                { "scale", scale },
                { "screenWidth", screenWidth },
                { "screenHeight", screenHeight },
                { "positionX", positionX },
                { "positionY", positionY },
                { "dontSetVisibleSize", dontSetVisibleSize },
                { "screenOrientation", new Dictionary<string, object>
                    {
                        { "type", screenOrientation.OrientationType.GetDescription() },
                        { "angle", screenOrientation.Angle },
                    }
                },
                { "viewport", new Dictionary<string, object>
                    {
                        { "x", viewport.X },
                        { "y", viewport.Y },
                        { "width", viewport.Width },
                        { "height", viewport.Height },
                        { "scale", viewport.Scale },
                    }
                },
            };

            SendCommand("Emulation.setDeviceMetricsOverride", parameters);
        }


        /// <summary>
        /// Capture page screenshot.
        /// </summary>
        /// <param name="format">Image compression format (defaults to png). jpeg, png</param>
        /// <param name="quality">Compression quality from range [0..100] (jpeg only).</param>
        /// <param name="fromSurface">Capture the screenshot from the surface, rather than the view. Defaults to true. EXPERIMENTAL</param>
        /// <returns></returns>
        public Screenshot CaptureScreenshot(ImageFormat format, int quality, Viewport clip, bool fromSurface)
        {
            var parameters = new Dictionary<string, object>
            {
                { "format", format.GetDescription() },
                { "quality", quality },
                { "viewport", new Dictionary<string, object>
                    {
                        { "x", clip.X },
                        { "y", clip.Y },
                        { "width", clip.Width },
                        { "height", clip.Height },
                        { "scale", clip.Scale },
                    }
                },
                { "fromSurface", fromSurface },
            };

            var responce = SendCommand("Page.captureScreenshot", parameters);
            var value = (Dictionary<string, object>)responce.Value;
            var base64Image = (string)value["data"];

            return new Screenshot(base64Image);
        }

        /// <summary>
        /// Set the behavior when downloading a file. EXPERIMENTAL
        /// </summary>
        /// <param name="behavior">Whether to allow all or deny all download requests, or use default Chrome behavior if available (otherwise deny). deny, allow, default</param>
        /// <param name="downloadPath">The default path to save downloaded files to. This is requred if behavior is set to 'allow'</param>
        public void SetDownloadBehavior(DownloadBehavior behavior, string downloadPath)
        {
            var parameters = new Dictionary<string, object>
            {
                {"behavior", behavior.GetDescription()},
                {"downloadPath", downloadPath },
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
            var parameters = new Dictionary<string, object>
            {
                {"format", format.GetDescription()},
                {"quality", quality},
                {"maxWidth", maxWidth},
                {"maxHeight", maxHeight},
                {"everyNthFrame", everyNthFrame},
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
            var parameters = new Dictionary<string, object>
            {
                {"ignore", ignore},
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

        private void InitializeSendCommand()
        {
            var commandInfo = new CommandInfo(CommandInfo.PostCommand,
                $"/session/{driver.SessionId}/chromium/send_command_and_get_result");
            TryAddCommand(driver, "sendCommand", commandInfo);
        }

        private Response SendCommand(string cmd, object parameters = null)
        {
            if (!sendCommandInitialized)
            {
                InitializeSendCommand();
                sendCommandInitialized = true;
            }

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
