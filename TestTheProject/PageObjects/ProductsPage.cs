using FrameWork.Base;
using FrameWork.Extensions;
using OpenQA.Selenium;

namespace TestTheProject.PageObjects
{
    public class ProductsPage : BasePage
    {
        private readonly IWebDriver _webDriver;

        private readonly By _searchInput = By.Id("search_product");
        private readonly By _searchButton = By.Id("submit_search");
        private readonly By _searchedProductsHeading = By.CssSelector(".title.text-center");
        private readonly By _productCards = By.CssSelector(".productinfo p");

        public ProductsPage(IWebDriver driver)
        {
            _webDriver = driver;
        }

        public ProductsPage Search(string term)
        {
            WebHelper.EnterText(term, _searchInput, _webDriver);
            WebHelper.Click(_searchButton, _webDriver);
            return this;
        }

        public bool SearchedProductsHeadingIsVisible()
        {
            return WebHelper.GetText(_searchedProductsHeading, _webDriver)
                .Contains("SEARCHED PRODUCTS", StringComparison.OrdinalIgnoreCase);
        }

        public bool ResultsContain(string term)
        {
            var wait = new OpenQA.Selenium.Support.UI.WebDriverWait(_webDriver, TimeSpan.FromSeconds(10));
            var names = wait.Until(d => d.FindElements(_productCards));
            return names.Any(el => el.Text.Contains(term, StringComparison.OrdinalIgnoreCase));
        }
    }
}
