using FrameWork.Base;
using FrameWork.Extensions;
using OpenQA.Selenium;

namespace TestTheProject.PageObjects
{
    public class Homepage : BasePage
    {
        private readonly IWebDriver _webDriver;

        private readonly By _signInLink = By.CssSelector("a[href='/login']");
        private readonly By _productsLink = By.CssSelector("a[href='/products']");
        private readonly By _cartLink = By.CssSelector("a[href='/view_cart']");
        private readonly By _contactLink = By.CssSelector("a[href='/contact_us']");
        private readonly By _womenCategory = By.CssSelector("a[href='#Women']");
        private readonly By _womenDress = By.CssSelector("a[href='/category_products/1']");
        private readonly By _firstProductAdd = By.CssSelector(".productinfo a[data-product-id='1']");
        private readonly By _continueShopping = By.CssSelector(".btn.btn-success.close-modal");
        private readonly By _loggedInAs = By.XPath("//a[contains(.,'Logged in as')]");

        public Homepage(IWebDriver driver)
        {
            _webDriver = driver;
        }

        public AccountsPage ClickSignIn()
        {
            WebHelper.Click(_signInLink, _webDriver);
            return new AccountsPage(_webDriver);
        }

        public ProductsPage ClickProducts()
        {
            WebHelper.Click(_productsLink, _webDriver);
            return new ProductsPage(_webDriver);
        }

        public ContactPage ClickContact()
        {
            WebHelper.Click(_contactLink, _webDriver);
            return new ContactPage(_webDriver);
        }

        public MyBasketPage ClickCart()
        {
            WebHelper.Click(_cartLink, _webDriver);
            return new MyBasketPage(_webDriver);
        }

        public bool OpenWomenDressCategory()
        {
            WebHelper.Click(_productsLink, _webDriver);
            WebHelper.Click(_womenCategory, _webDriver);
            WebHelper.Click(_womenDress, _webDriver);
            return WebHelper.IsElementDisplayed(By.CssSelector(".title.text-center"), _webDriver);
        }

        public string CategoryHeading()
        {
            return WebHelper.GetText(By.CssSelector(".title.text-center"), _webDriver);
        }

        public MyBasketPage AddFirstProductToCart()
        {
            WebHelper.Click(_firstProductAdd, _webDriver);
            WebHelper.Click(_continueShopping, _webDriver);
            WebHelper.Click(_cartLink, _webDriver);
            return new MyBasketPage(_webDriver);
        }

        public bool IsLoggedIn()
        {
            return WebHelper.IsElementDisplayed(_loggedInAs, _webDriver);
        }
    }
}
