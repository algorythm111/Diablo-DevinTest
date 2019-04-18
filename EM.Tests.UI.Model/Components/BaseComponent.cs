using log4net;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;

namespace EM.Tests.UI.Model.Components
{
    public abstract class BaseComponent
    {
        protected readonly ILog log;
        protected readonly ISearchContext context;

        protected BaseComponent(ISearchContext context)
        {
            this.log = LogManager.GetLogger(GetType());

#pragma warning disable CS0618 // Type or member is obsolete
            if (context != null) PageFactory.InitElements(context, this);
#pragma warning restore CS0618 // Type or member is obsolete

            this.context = context;
        }
    }
}
