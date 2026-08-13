using FrameWork.Base;
using FrameWork.Extensions;
using OpenQA.Selenium;

namespace TestTheProject.PageObjects
{
    public class AccountsPage : BasePage
    {
        private readonly IWebDriver _webDriver;

        private readonly By _signupName = By.CssSelector("input[data-qa='signup-name']");
        private readonly By _signupEmail = By.CssSelector("input[data-qa='signup-email']");
        private readonly By _signupButton = By.CssSelector("button[data-qa='signup-button']");
        private readonly By _signupError = By.XPath("//p[contains(text(),'Email Address already exist')]");
        private readonly By _enterAccountInfo = By.XPath("//*[contains(text(),'Enter Account Information')]");
        private readonly By _password = By.CssSelector("input[data-qa='password']");
        private readonly By _firstName = By.CssSelector("input[data-qa='first_name']");
        private readonly By _lastName = By.CssSelector("input[data-qa='last_name']");
        private readonly By _address = By.CssSelector("input[data-qa='address']");
        private readonly By _state = By.CssSelector("input[data-qa='state']");
        private readonly By _city = By.CssSelector("input[data-qa='city']");
        private readonly By _zipcode = By.CssSelector("input[data-qa='zipcode']");
        private readonly By _mobile = By.CssSelector("input[data-qa='mobile_number']");
        private readonly By _createAccount = By.CssSelector("button[data-qa='create-account']");
        private readonly By _accountCreated = By.CssSelector("h2[data-qa='account-created']");
        private readonly By _continueButton = By.CssSelector("a[data-qa='continue-button']");
        private readonly By _logoutLink = By.CssSelector("a[href='/logout']");

        public AccountsPage(IWebDriver driver)
        {
            _webDriver = driver;
        }

        public AccountsPage EnterSignupDetails(string name, string email)
        {
            WebHelper.EnterText(name, _signupName, _webDriver);
            WebHelper.EnterText(email, _signupEmail, _webDriver);
            return this;
        }

        public AccountsPage ClickSignup()
        {
            WebHelper.Click(_signupButton, _webDriver);
            return this;
        }

        public bool AccountInformationFormIsVisible()
        {
            return WebHelper.IsElementDisplayed(_enterAccountInfo, _webDriver);
        }

        public bool ExistingEmailErrorIsVisible()
        {
            return WebHelper.IsElementDisplayed(_signupError, _webDriver);
        }

        public AccountsPage CompleteRequiredAccountFields(string firstName, string lastName, string password)
        {
            WebHelper.EnterText(password, _password, _webDriver);
            WebHelper.EnterText(firstName, _firstName, _webDriver);
            WebHelper.EnterText(lastName, _lastName, _webDriver);
            WebHelper.EnterText("10 Test Street", _address, _webDriver);
            WebHelper.EnterText("Lusaka", _state, _webDriver);
            WebHelper.EnterText("Lusaka", _city, _webDriver);
            WebHelper.EnterText("10101", _zipcode, _webDriver);
            WebHelper.EnterText("0970000000", _mobile, _webDriver);
            return this;
        }

        public AccountsPage SubmitCreateAccount()
        {
            WebHelper.Click(_createAccount, _webDriver);
            return this;
        }

        public bool AccountCreatedIsVisible()
        {
            return WebHelper.IsElementDisplayed(_accountCreated, _webDriver)
                && WebHelper.GetText(_accountCreated, _webDriver).Contains("ACCOUNT CREATED", StringComparison.OrdinalIgnoreCase);
        }

        public AccountsPage ContinueAndLogoutToSignup()
        {
            WebHelper.Click(_continueButton, _webDriver);
            WebHelper.Click(_logoutLink, _webDriver);
            WebHelper.Click(By.CssSelector("a[href='/login']"), _webDriver);
            return this;
        }
    }
}
