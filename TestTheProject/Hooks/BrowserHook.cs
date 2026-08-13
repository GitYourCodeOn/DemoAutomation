using FrameWork.Base;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using Reqnroll;

namespace TestTheProject.Hooks
{
    [Binding]
    public class BrowserHooks : BasePage
    {
        public const string BaseUrl = "https://www.automationexercise.com/";

        private readonly ScenarioContext _scenarioContext;
        private IWebDriver? _webDriver;

        public BrowserHooks(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
        }

        [BeforeScenario(Order = 1)]
        public void StartBrowser()
        {
            var options = new ChromeOptions();
            options.AddArgument("--window-size=1920,1080");
            options.AddArgument("--disable-dev-shm-usage");
            options.AddArgument("--no-sandbox");
            options.AddArgument("--disable-notifications");

            if (IsHeadless())
            {
                options.AddArgument("--headless=new");
            }

            _webDriver = new ChromeDriver(options);
            _webDriver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(0);
            _webDriver.Navigate().GoToUrl(BaseUrl);
            _scenarioContext.Set(_webDriver);
        }

        [AfterStep(Order = 1)]
        public void CaptureFailedStepScreenshot()
        {
            if (_scenarioContext.TestError == null || _webDriver == null)
            {
                return;
            }

            var folder = Path.Combine(TestContext.CurrentContext.WorkDirectory, "FailScreenshots");
            Directory.CreateDirectory(folder);
            var fileName = $"{_scenarioContext.ScenarioInfo.Title}-{DateTime.UtcNow:yyyyMMddHHmmss}.png";
            ((ITakesScreenshot)_webDriver).GetScreenshot().SaveAsFile(Path.Combine(folder, fileName));
        }

        [AfterScenario(Order = 1)]
        public void CloseBrowser()
        {
            _webDriver?.Quit();
            _webDriver?.Dispose();
        }

        private static bool IsHeadless()
        {
            var flag = Environment.GetEnvironmentVariable("HEADLESS");
            if (!string.IsNullOrWhiteSpace(flag))
            {
                return flag.Equals("1", StringComparison.OrdinalIgnoreCase)
                    || flag.Equals("true", StringComparison.OrdinalIgnoreCase);
            }

            return !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("CI"));
        }
    }
}
