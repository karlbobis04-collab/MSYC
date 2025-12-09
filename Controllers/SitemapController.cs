using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Net;
using System.Net.Mail;
using System.Text;
using MYSC.Models;

namespace MYSC.Controllers
{
    public class SitemapController : Controller
    {
        private readonly ILogger<SitemapController> _logger;
        private readonly CompanyDBContext _context;
        public SitemapController(ILogger<SitemapController> logger, CompanyDBContext context)
        {
            _logger = logger;
            _context = context;
        }
   
        [Route("sitemap.xml")]
        [HttpGet]
        public async Task<IActionResult> IndexAsync()
        {
            var webconfigs = await _context.Webconfig.ToListAsync();
            var Domain = webconfigs.Where(x => x.Item == "Domain").FirstOrDefault();
            string domain_url = (Domain != null) ? Domain.Content : "";
            // Add your URLs dynamically if needed
            var urls = new List<string>
        {
            domain_url+"/",
            domain_url+"/division",
            domain_url+"/gallery",
            domain_url+"/onlineform"
        };

            var sb = new StringBuilder();
            sb.AppendLine(@"<?xml version=""1.0"" encoding=""UTF-8""?>");
            sb.AppendLine(@"<urlset xmlns=""http://www.sitemaps.org/schemas/sitemap/0.9"">");

            foreach (var url in urls)
            {
                sb.AppendLine("<url>");
                sb.AppendLine($"  <loc>{url}</loc>");
                sb.AppendLine("  <lastmod>2025-11-21</lastmod>");
                sb.AppendLine("  <changefreq>weekly</changefreq>");
                sb.AppendLine("  <priority>0.8</priority>");
                sb.AppendLine("</url>");
            }

            sb.AppendLine("</urlset>");

            return Content(sb.ToString(), "application/xml", Encoding.UTF8);
        }

    }
}
