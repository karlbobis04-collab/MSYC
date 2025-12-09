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
    public class visionsController : Controller
    {
        private readonly CompanyDBContext _context;
        private readonly IConfiguration _config;
        private readonly ITokenService _tokenService;
        public visionsController(CompanyDBContext context, IConfiguration config, ITokenService tokenService)
        {
            _context = context;
            _config = config;
            _tokenService = tokenService;
        }

/*        [Authorize]
*/       
        [Route("admin/visions")]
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

            var visions = await _context.Visions.OrderByDescending(s => s.CreatedAt).ToListAsync();
            return View("~/Views/admin/visions/index.cshtml", visions);
        }

        [Route("admin/visions/create")]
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


            return View("~/Views/admin/visions/create.cshtml");
        }
        /* [Authorize]*/
        [Route("admin/visions/save")]
        [HttpPost]
        public async Task<object> Save([Bind("Title,Text")] New newData, IFormFile Photo)
        {
            DateTime date = DateTime.Now;
            Vision visions = new Vision();
            visions.Title = newData.Title;
            visions.Text = newData.Text;
            if (Photo != null)
            {
                string  file_name = (int)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds + Photo.FileName;
                var path = Path.Combine("wwwroot/uploads/", "visions", file_name);
                using (FileStream stream = new FileStream(path, FileMode.Create, FileAccess.Write))
                {
                    await Photo.CopyToAsync(stream);
                }
                visions.Photo = file_name;

            }
            visions.CreatedAt = date;
            visions.UpdatedAt = date;
            _context.Add(visions);
            await _context.SaveChangesAsync();
            TempData["Message"] = "An vision was created successfully!";           
            return RedirectToAction("index", "visions");
        }

        [Route("admin/visions/update")]
        [HttpPost]
        public async Task<object> update([Bind("Id, Title,Text")] Event newData, IFormFile Photo)
        {
            DateTime date = DateTime.Now;
            Vision visions = await _context.Visions.FindAsync(newData.Id);
            visions.Title = newData.Title;
            visions.Text = newData.Text;
            if (Photo != null)
            {
                string file_name = (int)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds + Photo.FileName;
                var path = Path.Combine("wwwroot/uploads/", "visions", file_name);
                using (FileStream stream = new FileStream(path, FileMode.Create, FileAccess.Write))
                {
                    await Photo.CopyToAsync(stream);
                }
                visions.Photo = file_name;

            }
            visions.UpdatedAt = date;
            _context.Update(visions);
            _ = await _context.SaveChangesAsync();
            TempData["Message"] = "The vision was updated successfully!";
            return RedirectToAction("index", "visions");

        }
        [Route("admin/visions/edit/{id}")]
        [HttpGet]
        public async Task<object> get(int id)
        {
            Vision visions = await _context.Visions.FindAsync(id);
            return View("~/Views/admin/visions/edit.cshtml", visions);
        }
        [Route("admin/visions/delete")]
        [HttpPost]
        public async Task<object> delete([Bind("Id")] New newData)
        {
            object data = null;
            Vision visions = await _context.Visions.FindAsync(newData.Id);
            _context.Visions.Remove(visions);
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
