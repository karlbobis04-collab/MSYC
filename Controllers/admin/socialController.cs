using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using MYSC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace MYSC.Controllers.admin
{
    public class socialController : Controller
    {
        private readonly CompanyDBContext _context;
        private readonly IConfiguration _config;
        private readonly ITokenService _tokenService;
        public socialController(CompanyDBContext context, IConfiguration config, ITokenService tokenService)
        {
            _context = context;
            _config = config;
            _tokenService = tokenService;
        }

/*        [Authorize]
*/       
        [Route("admin/social")]
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            string token = HttpContext.Session.GetString("Token");

            if (token == null)
            {
                return Redirect("/login");
            }

            if (!_tokenService.IsTokenValid(_config["Jwt:Key"].ToString(),
                _config["Jwt:Issuer"].ToString(), token))
            {
                return Redirect("/login");
            }

            var socials = await _context.Socials.ToListAsync();
            return View("~/Views/admin/social/index.cshtml", socials);
        }
        /* [Authorize]*/
        [Route("admin/social/save")]
        [HttpPost]
        public async Task<object> save([Bind("Id,SocialId,SocialUrl")] Social socialData)
        {
            object data = null;
            Social social = await _context.Socials.FindAsync(socialData.Id);
            if (social != null)
            {
                social.SocialId = socialData.SocialId;
                social.SocialUrl = socialData.SocialUrl;
                _context.Update(social);
                await _context.SaveChangesAsync();
                data = new
                {
                    status = 1,
                    message = "Social Url updated successfully!"
                };
            }
            else
            {
                social = new Social();
                social.SocialId = socialData.SocialId;
                social.SocialUrl = socialData.SocialUrl;
                _context.Add(social);
                await _context.SaveChangesAsync();
                data = new
                {
                    status = 1,
                    message = "New Social Url added succesfully!"
                };
            }
            return data;
        }
        [Route("admin/social/get")]
        [HttpPost]
        public async Task<object> get([Bind("Id")] Social socialData)
        {
            object data = null;
            Social social = await _context.Socials.FindAsync(socialData.Id);
            data = new
            {
                status = 1,
                data = social
            };
            return data;
        }
        [Route("admin/social/delete")]
        [HttpPost]
        public async Task<object> delete([Bind("Id")] Social socialData)
        {
            object data = null;
            Social social = await _context.Socials.FindAsync(socialData.Id);
            _context.Socials.Remove(social);
            await _context.SaveChangesAsync();
            data = new
            {
                status = 1,
                message = "The record removed successfully!."
            };
            return data;
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }      
       
    }
}
