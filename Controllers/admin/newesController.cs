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
    public class newesController : Controller
    {
        private readonly CompanyDBContext _context;
        private readonly IConfiguration _config;
        private readonly ITokenService _tokenService;
        public newesController(CompanyDBContext context, IConfiguration config, ITokenService tokenService)
        {
            _context = context;
            _config = config;
            _tokenService = tokenService;
        }

/*        [Authorize]
*/       
        [Route("admin/newes")]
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

            var news = await _context.News.OrderByDescending(s => s.PublishDate).ThenByDescending(s => s.CreatedAt).ToListAsync();
            return View("~/Views/admin/newes/index.cshtml", news);
        }

        [Route("admin/newes/create")]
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


            return View("~/Views/admin/newes/create.cshtml");
        }
        /* [Authorize]*/
        [Route("admin/newes/save")]
        [HttpPost]
        public async Task<object> Save([Bind("Title,Text,PublishDate, Status")] New newData, IFormFile ImageUrl)
        {
            DateTime date = DateTime.Now;
            New news = new New();
            news.Title = newData.Title;
            news.Text = newData.Text;
            news.PublishDate = newData.PublishDate;
            news.Status = newData.Status;
            if (ImageUrl != null)
            {
                string  file_name = (int)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds + ImageUrl.FileName;
                var path = Path.Combine("wwwroot/uploads/", "news", file_name);
                using (FileStream stream = new FileStream(path, FileMode.Create, FileAccess.Write))
                {
                    await ImageUrl.CopyToAsync(stream);
                }
                news.ImageUrl = file_name;

            }
            news.CreatedAt = date;
            news.UpdatedAt = date;
            _context.Add(news);
            await _context.SaveChangesAsync();
            TempData["Message"] = "The News created successfully!";           
            return RedirectToAction("index", "newes");
        }

        [Route("admin/newes/update")]
        [HttpPost]
        public async Task<object> update([Bind("Id, Title,Text,PublishDate, Status")] New newData, IFormFile ImageUrl)
        {
            DateTime date = DateTime.Now;
            New news = await _context.News.FindAsync(newData.Id);
            news.Title = newData.Title;
            news.Text = newData.Text;
            news.PublishDate = newData.PublishDate;
            news.Status = newData.Status;
            if (ImageUrl != null)
            {
                string file_name = (int)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds + ImageUrl.FileName;
                var path = Path.Combine("wwwroot/uploads/", "news", file_name);
                using (FileStream stream = new FileStream(path, FileMode.Create, FileAccess.Write))
                {
                    await ImageUrl.CopyToAsync(stream);
                }
                news.ImageUrl = file_name;

            }
            news.UpdatedAt = date;
            _context.Update(news);
            _ = await _context.SaveChangesAsync();
            TempData["Message"] = "The News updated successfully!";
            return RedirectToAction("index", "newes");

        }
        [Route("admin/newes/edit/{id}")]
        [HttpGet]
        public async Task<object> get(int id)
        {
            New newes = await _context.News.FindAsync(id);
            return View("~/Views/admin/newes/edit.cshtml", newes);
        }
        [Route("admin/newes/delete")]
        [HttpPost]
        public async Task<object> delete(New newData)
        {
            object data = null;
            New newess = await _context.News.FindAsync(newData.Id);
            _context.News.Remove(newess);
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
