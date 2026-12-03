using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing.Patterns;
using System.Reflection;

namespace BlazorSitemapper.Sitemap
{
    /// <summary>
    /// Generates sitemap entries for components in the application that are decorated with the <see
    /// cref="SitemapUrlAttribute"/>.
    /// </summary>
    /// <remarks>This class scans the entry assembly for components that inherit from <see
    /// cref="ComponentBase"/>  and are annotated with the <see cref="SitemapUrlAttribute"/>. For each matching
    /// component with a URL, it creates a <see cref="SitemapEntry"/> using the explicit or inferred URL and
    /// the current host information.</remarks>
    internal class SitemapGenerator
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public SitemapGenerator(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        /// <summary>
        /// Generates a list of sitemap entries based on components in the current application.
        /// </summary>
        /// <remarks>This method scans all components in the application's entry assembly that derive from
        /// <see cref="ComponentBase"/> and are decorated with the <see cref="SitemapUrlAttribute"/>. For each matching
        /// component with a URL, it creates a <see cref="SitemapEntry"/> using the attribute metadata and
        /// the current host information.</remarks>
        /// <returns>A list of <see cref="SitemapEntry"/> objects representing the sitemap entries for the application. The list
        /// will be empty if no components are decorated with the <see cref="SitemapUrlAttribute"/>.</returns>
        public List<SitemapEntry> GenerateSitemapEntries()
        {
            List<SitemapEntry> sitemapEntries = new();
            IEnumerable<Type> componentTypes = Assembly.GetEntryAssembly()
                .GetTypes()
                .Where(type => typeof(ComponentBase).IsAssignableFrom(type));

            foreach (Type componentType in componentTypes)
            {
                SitemapUrlAttribute? sitemapAttribute = componentType.GetCustomAttribute<SitemapUrlAttribute>();

                if (sitemapAttribute is null)
                {
                    continue;
                }

                string path = sitemapAttribute.Url;
                if (sitemapAttribute.InferUrlFromRoute)
                {
                    string? inferredPath = GetSingleStaticRoute(componentType);
                    if (inferredPath is null)
                    {
                        continue;
                    }

                    path = inferredPath;
                }

                HostString domain = _httpContextAccessor.HttpContext.Request.Host;
                sitemapEntries.Add(new SitemapEntry
                {
                    Url = $"https://{domain}{path}",
                    LastModified = DateTime.UtcNow,
                    ChangeFrequency = sitemapAttribute.ChangeFreq,
                    Priority = sitemapAttribute.Priority
                });
            }

            return sitemapEntries;
        }

        private static string? GetSingleStaticRoute(Type componentType)
        {
            string[] staticRoutes = componentType.GetCustomAttributes<RouteAttribute>(inherit: false)
                .Select(route => route.Template)
                .Where(template => RoutePatternFactory.Parse(template).Parameters.Count == 0)
                .Take(2)
                .ToArray();

            if (staticRoutes.Length != 1)
            {
                return null;
            }

            string path = staticRoutes[0].Replace("{{", "{").Replace("}}", "}");
            if (path.StartsWith("~/", StringComparison.Ordinal))
            {
                path = path[1..];
            }

            if (!path.StartsWith('/'))
            {
                path = "/" + path;
            }

            return new PathString(path).ToUriComponent();
        }
    }
}
