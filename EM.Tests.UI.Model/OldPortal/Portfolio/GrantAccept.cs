using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Model.OldPortal
{
    public class GrantAccept : BaseEmPage<GrantAccept>
    {
        private const string FRAGMENT_START = "/grants/grant-accept/";
        private const string FRAGMENT_END = "/o";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "div.txt-page-title")]
        private IWebElement pageTitle;

        [FindsBy(How = How.CssSelector, Using = "a[href='#draw-it']")]
        private IWebElement drawIt;

        [FindsBy(How = How.CssSelector, Using = "a[href='#clear']")]
        private IWebElement clear; // appears for drawIt only

        [FindsBy(How = How.CssSelector, Using = "a[href='#type-it']")]
        private IWebElement typeIt;

        // [FindsBy(How = How.CssSelector, Using = "canvas[class='pad']")]
        // IWebElement canvas;

        [FindsBy(How = How.Id)]
        private IWebElement name;

        [FindsBy(How = How.Id)]
        private IWebElement toc;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='cancel()']")]
        private IWebElement cancel;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='doAcceptGrant()']")]
        private IWebElement doAcceptGrant;

        private readonly By attachmentLinks = By.CssSelector(".card [ng-repeat^='doc in attachmentList'] a");

#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;
        private readonly string id;
        private readonly string fragment;


        public GrantAccept(IWebDriver driver)
            : this(driver, null, null) { }

        public GrantAccept(IWebDriver driver, string id, ILoadableComponent parentPage)
            : base(driver, TimeSpan.FromSeconds(30))
        {
            this.id = id;
            this.parentPage = parentPage;

            if (id != null)
            {
                this.fragment = FRAGMENT_START + id + FRAGMENT_END;
            }
        }

        protected override bool EvaluateLoadedStatus()
        {
            log.Debug("Current URL: " + driver.Url);

            PathEqual(PortalHelper.PortalPath);
            if (fragment != null)
                FragmentEqual(fragment);
            else
                FragmentMatch(FRAGMENT_START);
            ElementDisplayed(name);

            if (PortalHelper.IsPortalSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[Portal GrantAccept] Spinner is displayed";
                return false;
            }

            /*if (pageTitle.Text != "Accept Grant")
            {
                UnableToLoadMessage = "[Portal GrantAccept] Title not loaded";
                return false;
            }*/

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null && fragment != null)
            {
                parentPage.Load();
                driver.OpenPortal(fragment);
            }
        }

        public GrantAccept DrawIt()
        {
            drawIt.Click();
            return this;
        }

        public GrantAccept Clear()
        {
            clear.Click();
            return this;
        }

        public GrantAccept TypeIt()
        {
            typeIt.Click();
            return this;
        }

        public List<string> AttachmentLinkTitles => driver.FindElements(attachmentLinks).Select(l => l.GetNodeText()).ToList();

        public bool NameDisplayed => name.IsDisplayed();
        public GrantAccept EnterName(string value)
        {
            name.Set(value);
            return this;
        }

        public bool TocSelected => toc.Selected;

        public GrantAccept SelectToc()
        {
            if (!toc.Selected)
            {
                toc.ScrollIntoView();
                toc.Click();
            }
            return this;
        }

        public GrantAccept DeselectToc()
        {
            if (toc.Selected)
            {
                toc.ScrollIntoView();
                toc.Click();
            }
            return this;
        }

        public GrantAcceptSuccess AcceptGrant()
        {
            doAcceptGrant.Click();
            return new GrantAcceptSuccess(driver).Load();
        }

        public GrantAcceptSuccess AcceptGrant(string name)
        {
            EnterName(name);
            System.Threading.Thread.Sleep(100);
            return SelectToc().AcceptGrant();
        }

        public void Cancel()
        {
            cancel.Click();
            throw new NotImplementedException();
        }
    }
}
