using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;

namespace EM.Tests.UI.Model.Diablo.Administration.Communication.OGC
{
    public class AddNewDocumentModal : Modal<AddNewDocumentModal>
    {
        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.Id, Using = "file-upload")]
        IWebElement fileUpload;

        [FindsBy(How = How.Id)]
        IWebElement documentName;

        [FindsBy(How = How.Id)]
        IWebElement mergeTypeDocument;

        [FindsBy(How = How.Id)]
        IWebElement acceptanceDocument;

#pragma warning restore 649
        #endregion

        public AddNewDocumentModal(IWebDriver driver)
            : base(driver)
        {
        }

        public AddNewDocumentModal EnterFileName(string value)
        {
            fileUpload.SendKeys(value);
            return this;
        }

        public AddNewDocumentModal EnterDocumentName(string value)
        {
            documentName.Set(value);
            return this;
        }

        public string DocumentName => documentName.Value();
        public CheckboxElement MergeTypeDocument => new CheckboxElement(mergeTypeDocument);
        public CheckboxElement AcceptanceDocument => new CheckboxElement(acceptanceDocument);

        public OnlineGrantCommunications Save()
        {
            ClickSave();
            Alert.WaitSpinning(driver);
            return new OnlineGrantCommunications(driver).Load();
        }

        public OnlineGrantCommunications Save(string fileName, string documentName, bool mergeTypeDocument = false, bool acceptanceDocument = false)
        {
            EnterFileName(fileName);
            EnterDocumentName(documentName);
            MergeTypeDocument.SetSelect(mergeTypeDocument);
            AcceptanceDocument.SetSelect(acceptanceDocument);
            return Save();
        }
    }
}
