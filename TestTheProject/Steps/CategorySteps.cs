using FrameWork.Base;
using NUnit.Framework;
using OpenQA.Selenium;
using Reqnroll;
using TestTheProject.PageObjects;

namespace TestTheProject.Steps
{
    [Binding]
    public sealed class CategorySteps : BasePage
    {
        private readonly ScenarioContext _scenarioContext;
        private IWebDriver Driver => _scenarioContext.Get<IWebDriver>();

        public CategorySteps(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
        }

        [Given("I am on the shop homepage")]
        public void GivenIAmOnTheShopHomepage()
        {
            CurrentPage = new Homepage(Driver);
        }

        [When("I open the Women Dress category")]
        public void WhenIOpenTheWomenDressCategory()
        {
            Assert.That(CurrentPage.As<Homepage>().OpenWomenDressCategory(), Is.True);
        }

        [Then("the category heading shows Women Dress products")]
        public void ThenTheCategoryHeadingShowsWomenDressProducts()
        {
            Assert.That(
                CurrentPage.As<Homepage>().CategoryHeading(),
                Does.Contain("WOMEN").IgnoreCase.And.Contain("DRESS").IgnoreCase);
        }
    }
}
