using FrameWork.Base;
using NUnit.Framework;
using OpenQA.Selenium;
using Reqnroll;
using TestTheProject.PageObjects;

namespace TestTheProject.Steps
{
    [Binding]
    public sealed class BasketSteps : BasePage
    {
        private readonly ScenarioContext _scenarioContext;
        private IWebDriver Driver => _scenarioContext.Get<IWebDriver>();

        public BasketSteps(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
        }

        [Given("an item has been added to the cart")]
        public void GivenAnItemHasBeenAddedToTheCart()
        {
            CurrentPage = new Homepage(Driver).AddFirstProductToCart();
        }

        [Given("an item exists in my basket")]
        public void GivenAnItemExistsInMyBasket()
        {
            Assert.That(CurrentPage.As<MyBasketPage>().HasItems(), Is.True);
        }

        [Given("I am able to see the delete button")]
        public void GivenIAmAbleToSeeTheDeleteButton()
        {
            Assert.That(CurrentPage.As<MyBasketPage>().DeleteButtonIsVisible(), Is.True);
        }

        [When("I select the delete button")]
        public void WhenISelectTheDeleteButton()
        {
            CurrentPage.As<MyBasketPage>().DeleteItem();
        }

        [Then("the banner must display that the shopping cart is empty")]
        public void ThenTheBannerMustDisplayThatTheShoppingCartIsEmpty()
        {
            Assert.That(CurrentPage.As<MyBasketPage>().IsEmpty(), Is.True);
        }
    }
}
