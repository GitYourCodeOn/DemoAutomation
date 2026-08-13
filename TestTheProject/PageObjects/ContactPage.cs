using FrameWork.Base;
using FrameWork.Extensions;
using OpenQA.Selenium;

namespace TestTheProject.PageObjects
{
    public class ContactPage : BasePage
    {
        private readonly IWebDriver _webDriver;

        private readonly By _name = By.CssSelector("input[data-qa='name']");
        private readonly By _email = By.CssSelector("input[data-qa='email']");
        private readonly By _subject = By.CssSelector("input[data-qa='subject']");
        private readonly By _message = By.CssSelector("textarea[data-qa='message']");
        private readonly By _submit = By.CssSelector("input[data-qa='submit-button']");
        private readonly By _success = By.CssSelector(".status.alert.alert-success");

        public ContactPage(IWebDriver driver)
        {
            _webDriver = driver;
        }

        public ContactPage FillForm(string name, string email, string subject, string message)
        {
            WebHelper.EnterText(name, _name, _webDriver);
            WebHelper.EnterText(email, _email, _webDriver);
            WebHelper.EnterText(subject, _subject, _webDriver);
            WebHelper.EnterText(message, _message, _webDriver);
            return this;
        }

        public ContactPage Submit()
        {
            WebHelper.Click(_submit, _webDriver);
            WebHelper.AcceptAlertIfPresent(_webDriver);
            return this;
        }

        public bool SuccessIsVisible()
        {
            return WebHelper.IsElementDisplayed(_success, _webDriver);
        }
    }
}
