using FrameWork.Base;
using NUnit.Framework;
using OpenQA.Selenium;
using Reqnroll;
using TestTheProject.PageObjects;

namespace TestTheProject.Steps
{
    [Binding]
    public sealed class ContactSteps : BasePage
    {
        private readonly ScenarioContext _scenarioContext;
        private IWebDriver Driver => _scenarioContext.Get<IWebDriver>();

        public ContactSteps(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
        }

        [Given("I navigate to the contact us page")]
        public void GivenINavigateToTheContactUsPage()
        {
            CurrentPage = new Homepage(Driver).ClickContact();
        }

        [When("I send a contact message")]
        public void WhenISendAContactMessage()
        {
            CurrentPage.As<ContactPage>()
                .FillForm("Yande Tester", "e2e@yandetesting.com", "Store enquiry", "Please send store locations.")
                .Submit();
        }

        [Then("I see a contact success message")]
        public void ThenISeeAContactSuccessMessage()
        {
            Assert.That(CurrentPage.As<ContactPage>().SuccessIsVisible(), Is.True);
        }
    }
}
