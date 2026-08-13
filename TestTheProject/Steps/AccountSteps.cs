using FrameWork.Base;
using NUnit.Framework;
using OpenQA.Selenium;
using Reqnroll;
using TestTheProject.PageObjects;

namespace TestTheProject.Steps
{
    [Binding]
    public sealed class AccountSteps : BasePage
    {
        private readonly ScenarioContext _scenarioContext;
        private IWebDriver Driver => _scenarioContext.Get<IWebDriver>();

        public AccountSteps(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
        }

        [Given("I navigate to the Sign in page")]
        public void GivenINavigateToTheSignInPage()
        {
            CurrentPage = new Homepage(Driver).ClickSignIn();
        }

        [When("I enter a unique name and email on registration")]
        public void WhenIEnterAUniqueNameAndEmailOnRegistration()
        {
            var email = $"e2e.{Guid.NewGuid():N}@yandetesting.com";
            _scenarioContext["email"] = email;
            CurrentPage.As<AccountsPage>().EnterSignupDetails("Yande Tester", email);
        }

        [When("I select create account")]
        [Given("I select create account")]
        public void WhenISelectCreateAccount()
        {
            CurrentPage.As<AccountsPage>().ClickSignup();
        }

        [Then("the account information form is displayed")]
        public void ThenTheAccountInformationFormIsDisplayed()
        {
            Assert.That(CurrentPage.As<AccountsPage>().AccountInformationFormIsVisible(), Is.True);
        }

        [Then("I see an existing email error")]
        public void ThenISeeAnExistingEmailError()
        {
            Assert.That(CurrentPage.As<AccountsPage>().ExistingEmailErrorIsVisible(), Is.True);
        }

        [When("I populate all required fields and click create account")]
        public void WhenIPopulateAllRequiredFieldsAndClickCreateAccount()
        {
            CurrentPage.As<AccountsPage>()
                .CompleteRequiredAccountFields("Yande", "Kabwe", "TestPass123!")
                .SubmitCreateAccount();
        }

        [Then("an account will be created successfully")]
        public void ThenAnAccountWillBeCreatedSuccessfully()
        {
            Assert.That(CurrentPage.As<AccountsPage>().AccountCreatedIsVisible(), Is.True);
        }

        [When("I return to signup with the same email")]
        public void WhenIReturnToSignupWithTheSameEmail()
        {
            var email = (string)_scenarioContext["email"];
            CurrentPage.As<AccountsPage>()
                .ContinueAndLogoutToSignup()
                .EnterSignupDetails("Yande Tester", email)
                .ClickSignup();
        }
    }
}
