namespace BlazorSitemapper.Sitemap
{

    /// <summary>
    /// Attribute to specify metadata for sitemap URLs, used to help search engines 
    /// understand how often a page is updated and its priority relative to other pages.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
    public sealed class SitemapUrlAttribute : Attribute
    {
        public ChangeFreq ChangeFreq { get; }
        public double Priority { get; }
        /// <summary>
        /// Gets the explicit URL, or an empty string when the URL is inferred from the component's route.
        /// </summary>
        public string Url { get; }
        internal bool InferUrlFromRoute { get; }

        /// <summary>
        /// Includes the component's single static route in the sitemap using the default metadata.
        /// </summary>
        public SitemapUrlAttribute() : this(string.Empty)
        {
            InferUrlFromRoute = true;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SitemapUrlAttribute"/> class.
        /// </summary>
        /// <param name="url">The URL of the page.</param>
        /// <param name="changeFreq">The frequency with which the page is likely to change. Defaults to <see cref="ChangeFreq.Daily"/>.</param>
        /// <param name="priority">The priority of the page relative to other pages on the site. Defaults to 0.5.</param>
        public SitemapUrlAttribute(string url, ChangeFreq changeFreq = ChangeFreq.Daily, double priority = 0.5)
        {
            Url = url;
            ChangeFreq = changeFreq;
            Priority = priority;
        }
    }
}
