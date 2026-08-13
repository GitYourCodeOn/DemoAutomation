using FrameWork.Base;
using FrameWork.Extensions;
using OpenQA.Selenium;

namespace TestTheProject.PageObjects
{
    public class MyBasketPage : BasePage
    {
        private readonly IWebDriver _webDriver;

        private readonly By _cartItem = By.CssSelector("#cart_info tbody tr");
        private readonly By _deleteButton = By.CssSelector("a.cart_quantity_delete");
        private readonly By _emptyCart = By.XPath("//*[contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'cart is empty')]");

        public MyBasketPage(IWebDriver driver)
        {
            _webDriver = driver;
        }

        public bool HasItems()
        {
            return WebHelper.IsElementDisplayed(_cartItem, _webDriver);
        }

        public bool DeleteButtonIsVisible()
        {
            return WebHelper.IsElementDisplayed(_deleteButton, _webDriver);
        }

        public MyBasketPage DeleteItem()
        {
            WebHelper.Click(_deleteButton, _webDriver);
            return this;
        }

        public bool IsEmpty()
        {
            return WebHelper.IsElementDisplayed(_emptyCart, _webDriver);
        }
    }
}
