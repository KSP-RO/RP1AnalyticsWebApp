using Microsoft.AspNetCore.Http;
using OpenTelemetry;
using System;
using System.Diagnostics;

namespace RP1AnalyticsWebApp.Services
{
    public class CustomTelemetryInitializer : BaseProcessor<Activity>
    {
        private const string TokenKey = "token";
        private const string RedactedPlaceholder = "REDACTED";
        private static readonly string[] UrlTags = ["url.path", "url.query", "url.full", "http.target", "http.url"];

        private readonly IHttpContextAccessor _httpContextAccessor;

        public CustomTelemetryInitializer(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));
        }

        public override void OnEnd(Activity activity)
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext == null) return;

            if (httpContext.User.Identity?.IsAuthenticated ?? false)
            {
                activity.SetTag("enduser.id", httpContext.User.Identity.Name);
            }

            RedactCareerToken(activity, httpContext);
        }

        /// <summary>
        /// The career token is the upload credential but it travels in the URL
        /// (route value for the API and EditCareer page, query string for the delete handler).
        /// Strip it from the URL tags so that it doesn't end up in request telemetry.
        /// </summary>
        private static void RedactCareerToken(Activity activity, HttpContext httpContext)
        {
            RedactValue(activity, httpContext.Request.RouteValues[TokenKey]?.ToString());
            foreach (string token in httpContext.Request.Query[TokenKey])
            {
                RedactValue(activity, token);
            }
        }

        private static void RedactValue(Activity activity, string value)
        {
            if (string.IsNullOrEmpty(value)) return;

            foreach (string tag in UrlTags)
            {
                if (activity.GetTagItem(tag) is string url && url.Contains(value, StringComparison.OrdinalIgnoreCase))
                {
                    activity.SetTag(tag, url.Replace(value, RedactedPlaceholder, StringComparison.OrdinalIgnoreCase));
                }
            }
        }
    }
}
