using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Routing;

namespace MYSC.TagHelpers
{
    public static class MenuHelper    {

        public static string IsActive(this IHtmlHelper html,
        string controller = null,
        string action = null,
        string cssClass = "active")
        {
            var routeData = html.ViewContext.RouteData;

            var routeAction = routeData.Values["action"]?.ToString();
            var routeController = routeData.Values["controller"]?.ToString();

            bool isActive =
                (controller == null || controller == routeController) &&
                (action == null || action == routeAction);

            return isActive ? cssClass : "";
        }
    }
    
}
