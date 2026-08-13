namespace FrameWork.Base
{
    public class Base
    {
        public BasePage? CurrentPage { get; set; }

        public TPage As<TPage>() where TPage : BasePage
        {
            return (TPage)this;
        }
    }
}
