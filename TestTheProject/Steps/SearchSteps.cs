using FrameWork.Base;
using NUnit.Framework;
using OpenQA.Selenium;
using Reqnroll;
using TestTheProject.PageObjects;

namespace TestTheProject.Steps
{
    [Binding]
    public sealed class SearchSteps : BasePage
    {
        private readonly ScenarioContext _scenarioContext;
        private IWebDriver Driver => _scenarioContext.Get<IWebDriver>();

        public SearchSteps(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
        }

        [Given("I have navigated to the products page")]
        public void GivenIHaveNavigatedToTheProductsPage()
        {
            CurrentPage = new Homepage(Driver).ClickProducts();
        }

        [When("I search for {string}")]
        public void WhenISearchFor(string term)
        {
            CurrentPage.As<ProductsPage>().Search(term);
        }

        [Then("I should see searched products that match Dress")]
        public void ThenIShouldSeeSearchedProductsThatMatchDress()
        {
            Assert.That(CurrentPage.As<ProductsPage>().SearchedProductsHeadingIsVisible(), Is.True);
            Assert.That(CurrentPage.As<ProductsPage>().ResultsContain("Dress"), Is.True);
        }
    }
}
