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
using System.IO;

namespace MYSC.Controllers.admin
{
    public class teamsController : Controller
    {
        private readonly CompanyDBContext _context;
        private readonly IConfiguration _config;
        private readonly ITokenService _tokenService;
        public teamsController(CompanyDBContext context, IConfiguration config, ITokenService tokenService)
        {
            _context = context;
            _config = config;
            _tokenService = tokenService;
        }

/*        [Authorize]
*/       
        [Route("admin/teams")]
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

            var teams = await _context.Teams.OrderByDescending(s => s.CreatedAt).ToListAsync();
            return View("~/Views/admin/teams/index.cshtml", teams);
        }

        [Route("admin/teams/create")]
        [HttpGet]
        public IActionResult Create()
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


            return View("~/Views/admin/teams/create.cshtml");
        }
        /* [Authorize]*/
        [Route("admin/teams/save")]
        [HttpPost]
        public async Task<object> Save([Bind("Name,Role,FacebookUrl,TwitterUrl,LinkedinUrl")] Team newData, IFormFile Photo)
        {
            DateTime date = DateTime.Now;
            Team teams = new Team();
            teams.Name = newData.Name;
            teams.Role = newData.Role;
            teams.FacebookUrl = newData.FacebookUrl;
            teams.TwitterUrl = newData.TwitterUrl;
            teams.LinkedinUrl = newData.LinkedinUrl;
            if (Photo != null)
            {
                string  file_name = (int)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds + Photo.FileName;
                var path = Path.Combine("wwwroot/uploads/", "teams", file_name);
                using (FileStream stream = new FileStream(path, FileMode.Create, FileAccess.Write))
                {
                    await Photo.CopyToAsync(stream);
                }
                teams.Photo = file_name;

            }
            teams.CreatedAt = date;
            teams.UpdatedAt = date;
            _context.Add(teams);
            await _context.SaveChangesAsync();
            TempData["Message"] = "A User was created successfully!";           
            return RedirectToAction("index", "teams");
        }

        [Route("admin/teams/update")]
        [HttpPost]
        public async Task<object> update([Bind("Id, Name,Role,FacebookUrl,TwitterUrl,LinkedinUrl")] Team newData, IFormFile Photo)
        {
            DateTime date = DateTime.Now;
            Team teams = await _context.Teams.FindAsync(newData.Id);
            teams.Name = newData.Name;
            teams.Role = newData.Role;
            teams.FacebookUrl = newData.FacebookUrl;
            teams.TwitterUrl = newData.TwitterUrl;
            teams.LinkedinUrl = newData.LinkedinUrl;
            if (Photo != null)
            {
                string file_name = (int)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds + Photo.FileName;
                var path = Path.Combine("wwwroot/uploads/", "teams", file_name);
                using (FileStream stream = new FileStream(path, FileMode.Create, FileAccess.Write))
                {
                    await Photo.CopyToAsync(stream);
                }
                teams.Photo = file_name;

            }
            teams.UpdatedAt = date;
            _context.Update(teams);
            _ = await _context.SaveChangesAsync();
            TempData["Message"] = "The User was updated successfully!";
            return RedirectToAction("index", "teams");

        }
        [Route("admin/teams/edit/{id}")]
        [HttpGet]
        public async Task<object> get(int id)
        {
            Team teams = await _context.Teams.FindAsync(id);
            return View("~/Views/admin/teams/edit.cshtml", teams);
        }
        [Route("admin/teams/delete")]
        [HttpPost]
        public async Task<object> delete([Bind("Id")] New newData)
        {
            object data = null;
            Team teams = await _context.Teams.FindAsync(newData.Id);
            _context.Teams.Remove(teams);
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
