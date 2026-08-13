using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;

namespace FrameWork.Extensions
{
    public static class WebHelper
    {
        private static IWebElement SafeWait(By by, IWebDriver driver, int seconds = 15)
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(seconds));
            return wait.Until(d =>
            {
                var element = d.FindElement(by);
                return element.Displayed ? element : null;
            })!;
        }

        public static bool IsElementDisplayed(By by, IWebDriver driver)
        {
            try
            {
                return SafeWait(by, driver).Displayed;
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

        public static string GetText(By by, IWebDriver driver)
        {
            return SafeWait(by, driver).Text.Trim();
        }

        public static void EnterText(string keys, By by, IWebDriver driver)
        {
            var element = SafeWait(by, driver);
            element.Clear();
            element.SendKeys(keys);
        }

        public static void Click(By by, IWebDriver driver)
        {
            var element = SafeWait(by, driver);
            try
            {
                element.Click();
            }
            catch (ElementClickInterceptedException)
            {
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", element);
            }
        }

        public static void HoverOnElement(By by, IWebDriver driver)
        {
            var element = SafeWait(by, driver);
            new Actions(driver).MoveToElement(element).Perform();
        }

        public static void DropDownSelectByText(By by, string textValue, IWebDriver driver)
        {
            new SelectElement(SafeWait(by, driver)).SelectByText(textValue);
        }

        public static void AcceptAlertIfPresent(IWebDriver driver)
        {
            try
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(3));
                wait.Until(d => d.SwitchTo().Alert());
                driver.SwitchTo().Alert().Accept();
            }
            catch (WebDriverException)
            {
                // No browser alert to dismiss.
            }
        }
    }
}
