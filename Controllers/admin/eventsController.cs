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
    public class eventsController : Controller
    {
        private readonly CompanyDBContext _context;
        private readonly IConfiguration _config;
        private readonly ITokenService _tokenService;
        public eventsController(CompanyDBContext context, IConfiguration config, ITokenService tokenService)
        {
            _context = context;
            _config = config;
            _tokenService = tokenService;
        }

/*        [Authorize]
*/       
        [Route("admin/events")]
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

            var events = await _context.Events.OrderByDescending(s => s.CreatedAt).ToListAsync();
            return View("~/Views/admin/events/index.cshtml", events);
        }

        [Route("admin/events/create")]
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


            return View("~/Views/admin/events/create.cshtml");
        }
        /* [Authorize]*/
        [Route("admin/events/save")]
        [HttpPost]
        public async Task<object> Save([Bind("Title,Text,Status")] New newData, IFormFile Photo)
        {
            DateTime date = DateTime.Now;
            Event events = new Event();
            events.Title = newData.Title;
            events.Text = newData.Text;
            events.Status = newData.Status;
            if (Photo != null)
            {
                string  file_name = (int)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds + Photo.FileName;
                var path = Path.Combine("wwwroot/uploads/", "events", file_name);
                using (FileStream stream = new FileStream(path, FileMode.Create, FileAccess.Write))
                {
                    await Photo.CopyToAsync(stream);
                }
                events.Photo = file_name;

            }
            events.CreatedAt = date;
            events.UpdatedAt = date;
            _context.Add(events);
            await _context.SaveChangesAsync();
            TempData["Message"] = "An Event was created successfully!";           
            return RedirectToAction("index", "events");
        }

        [Route("admin/events/update")]
        [HttpPost]
        public async Task<object> update([Bind("Id, Title,Text,Status")] Event newData, IFormFile Photo)
        {
            DateTime date = DateTime.Now;
            Event events = await _context.Events.FindAsync(newData.Id);
            events.Title = newData.Title;
            events.Text = newData.Text;
            events.Status = newData.Status;
            if (Photo != null)
            {
                string file_name = (int)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds + Photo.FileName;
                var path = Path.Combine("wwwroot/uploads/", "events", file_name);
                using (FileStream stream = new FileStream(path, FileMode.Create, FileAccess.Write))
                {
                    await Photo.CopyToAsync(stream);
                }
                events.Photo = file_name;

            }
            events.UpdatedAt = date;
            _context.Update(events);
            _ = await _context.SaveChangesAsync();
            TempData["Message"] = "The Event was updated successfully!";
            return RedirectToAction("index", "events");

        }
        [Route("admin/events/edit/{id}")]
        [HttpGet]
        public async Task<object> get(int id)
        {
            Event events = await _context.Events.FindAsync(id);
            return View("~/Views/admin/events/edit.cshtml", events);
        }
        [Route("admin/events/delete")]
        [HttpPost]
        public async Task<object> delete([Bind("Id")] New newData)
        {
            object data = null;
            Event events = await _context.Events.FindAsync(newData.Id);
            _context.Events.Remove(events);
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
