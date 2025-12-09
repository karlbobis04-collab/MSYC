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
    public class dashboardController : Controller
    {
        private readonly CompanyDBContext _context;
        private readonly IConfiguration _config;
        private readonly ITokenService _tokenService;
        public dashboardController(CompanyDBContext context, IConfiguration config, ITokenService tokenService)
        {
            _context = context;
            _config = config;
            _tokenService = tokenService;
        }

/*        [Authorize]
*/        [Route("admin/dashboard")]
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

            var languages = await _context.Languages.ToListAsync();
            return View("~/Views/admin/dashboard/index.cshtml", languages);
        }
        /* [Authorize]*/
        [Route("admin/dashboard/save")]
        [HttpPost]
        public async Task<object> save([Bind("Id,LangId,LangText")] Language langData)
        {
            object data = null;
            Language language = await _context.Languages.FindAsync(langData.Id);
            if (language != null) {
                language.LangId=langData.LangId;
                language.LangText = langData.LangText;
                _context.Update(language);
                await _context.SaveChangesAsync();
                data = new
                {
                    status = 1,
                    message = "Text updated successfully!"
                };
            }
            else
            {
                 language = new Language();
                language.LangId = langData.LangId;
                language.LangText = langData.LangText;
                _context.Add(language);
                await _context.SaveChangesAsync();
                data = new
                {
                    status = 1,
                    message = "New text added succesfully!"
                };
            }
            return data;
        }
        [Route("admin/dashboard/get")]
        [HttpPost]
        public async Task<object> get([Bind("Id")] Language langData)
        {
            object data = null;
            Language language = await _context.Languages.FindAsync(langData.Id);
            data = new
            {
                status = 1,
                data = language
            };
            return data;
        }
        [Route("admin/dashboard/delete")]
        [HttpPost]
        public async Task<object> delete([Bind("Id")] Language langData)
        {
            object data = null;
            Language language = await _context.Languages.FindAsync(langData.Id);
            _context.Languages.Remove(language);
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
