using System.Web;
using System.Web.Mvc;

namespace Puelles_Meyner_T2
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
