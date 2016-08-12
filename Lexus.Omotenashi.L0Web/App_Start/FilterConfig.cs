using System.Web;
using System.Web.Mvc;

namespace Lexus.Omotenashi.L0Web
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}