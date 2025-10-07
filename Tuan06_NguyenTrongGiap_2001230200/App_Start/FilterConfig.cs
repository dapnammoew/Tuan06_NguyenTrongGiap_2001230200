using System.Web;
using System.Web.Mvc;

namespace Tuan06_NguyenTrongGiap_2001230200
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
