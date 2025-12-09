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
    public class historiesController : Controller
    {
        private readonly CompanyDBContext _context;
        private readonly IConfiguration _config;
        private readonly ITokenService _tokenService;
        public historiesController(CompanyDBContext context, IConfiguration config, ITokenService tokenService)
        {
            _context = context;
            _config = config;
            _tokenService = tokenService;
        }

/*        [Authorize]
*/       
        [Route("admin/histories")]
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

            var histories = await _context.Histories.OrderByDescending(s => s.CreatedAt).ToListAsync();
            return View("~/Views/admin/histories/index.cshtml", histories);
        }

        [Route("admin/histories/create")]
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


            return View("~/Views/admin/histories/create.cshtml");
        }
        /* [Authorize]*/
        [Route("admin/histories/save")]
        [HttpPost]
        public async Task<object> Save([Bind("Title,Text")] New newData, IFormFile Photo)
        {
            DateTime date = DateTime.Now;
            History histories = new History();
            histories.Title = newData.Title;
            histories.Text = newData.Text;
            if (Photo != null)
            {
                string  file_name = (int)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds + Photo.FileName;
                var path = Path.Combine("wwwroot/uploads/", "history", file_name);
                using (FileStream stream = new FileStream(path, FileMode.Create, FileAccess.Write))
                {
                    await Photo.CopyToAsync(stream);
                }
                histories.Photo = file_name;

            }
            histories.CreatedAt = date;
            histories.UpdatedAt = date;
            _context.Add(histories);
            await _context.SaveChangesAsync();
            TempData["Message"] = "A history was created successfully!";           
            return RedirectToAction("index", "histories");
        }

        [Route("admin/histories/update")]
        [HttpPost]
        public async Task<object> update([Bind("Id, Title,Text")] Event newData, IFormFile Photo)
        {
            DateTime date = DateTime.Now;
            History histories = await _context.Histories.FindAsync(newData.Id);
            histories.Title = newData.Title;
            histories.Text = newData.Text;
            if (Photo != null)
            {
                string file_name = (int)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds + Photo.FileName;
                var path = Path.Combine("wwwroot/uploads/", "history", file_name);
                using (FileStream stream = new FileStream(path, FileMode.Create, FileAccess.Write))
                {
                    await Photo.CopyToAsync(stream);
                }
                histories.Photo = file_name;

            }
            histories.UpdatedAt = date;
            _context.Update(histories);
            _ = await _context.SaveChangesAsync();
            TempData["Message"] = "The history was updated successfully!";
            return RedirectToAction("index", "histories");

        }
        [Route("admin/histories/edit/{id}")]
        [HttpGet]
        public async Task<object> get(int id)
        {
            History histories = await _context.Histories.FindAsync(id);
            return View("~/Views/admin/histories/edit.cshtml", histories);
        }
        [Route("admin/histories/delete")]
        [HttpPost]
        public async Task<object> delete([Bind("Id")] New newData)
        {
            object data = null;
            History histories = await _context.Histories.FindAsync(newData.Id);
            _context.Histories.Remove(histories);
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
