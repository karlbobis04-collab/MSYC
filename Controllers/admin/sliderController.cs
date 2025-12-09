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
    public class sliderController : Controller
    {
        private readonly CompanyDBContext _context;
        private readonly IConfiguration _config;
        private readonly ITokenService _tokenService;
        public sliderController(CompanyDBContext context, IConfiguration config, ITokenService tokenService)
        {
            _context = context;
            _config = config;
            _tokenService = tokenService;
        }

/*        [Authorize]
*/       
        [Route("admin/slider")]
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

            var sliders = await _context.Sliders.ToListAsync();
            return View("~/Views/admin/slider/index.cshtml", sliders);
        }

        [Route("admin/slider/create")]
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


            return View("~/Views/admin/slider/create.cshtml");
        }
        /* [Authorize]*/
        [Route("admin/slider/save")]
        [HttpPost]
        public async Task<object> Save([Bind("Title,Text")] Slider sliderData, IFormFile ImageUrl)
        {
            Slider slider = new Slider();
            slider.Title = sliderData.Title;
            slider.Text = sliderData.Text;
            if (ImageUrl != null)
            {
                string  file_name = (int)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds + ImageUrl.FileName;
                var path = Path.Combine("wwwroot/uploads/", "slider", file_name);
                using (FileStream stream = new FileStream(path, FileMode.Create, FileAccess.Write))
                {
                    await ImageUrl.CopyToAsync(stream);
                }
                slider.ImageUrl = file_name;

            }           
            _context.Add(slider);
            await _context.SaveChangesAsync();
            TempData["Message"] = "A Slider created successfully!";           
            return RedirectToAction("index", "slider");
        }

        [Route("admin/slider/update")]
        [HttpPost]
        public async Task<object> update([Bind("Id, Title,Text")] Slider sliderData, IFormFile ImageUrl)
        {
            Slider slider = await _context.Sliders.FindAsync(sliderData.Id);
            slider.Title = sliderData.Title;
            slider.Text = sliderData.Text;
            if (ImageUrl != null)
            {
                string file_name = (int)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds + ImageUrl.FileName;
                var path = Path.Combine("wwwroot/uploads/", "slider", file_name);
                using (FileStream stream = new FileStream(path, FileMode.Create, FileAccess.Write))
                {
                    await ImageUrl.CopyToAsync(stream);
                }
                slider.ImageUrl = file_name;

            }
            _context.Update(slider);
            _ = await _context.SaveChangesAsync();
            TempData["Message"] = "The Slider updated successfully!";
            return RedirectToAction("index", "slider");

        }
        [Route("admin/slider/edit/{id}")]
        [HttpGet]
        public async Task<object> get(int id)
        {
            Slider slider = await _context.Sliders.FindAsync(id);
            return View("~/Views/admin/slider/edit.cshtml", slider);
        }
        [Route("admin/slider/delete")]
        [HttpPost]
        public async Task<object> delete([Bind("Id")] Slider sliderData)
        {
            object data = null;
            Slider slider = await _context.Sliders.FindAsync(sliderData.Id);
            _context.Sliders.Remove(slider);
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
