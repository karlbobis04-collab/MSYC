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
    public class philosophiesController : Controller
    {
        private readonly CompanyDBContext _context;
        private readonly IConfiguration _config;
        private readonly ITokenService _tokenService;
        public philosophiesController(CompanyDBContext context, IConfiguration config, ITokenService tokenService)
        {
            _context = context;
            _config = config;
            _tokenService = tokenService;
        }

/*        [Authorize]
*/       
        [Route("admin/philosophies")]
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
            var setting = new PhilosophiesModel();
            var webconfigs = await _context.Webconfig.ToListAsync();
            var PhilosophiesLogo = webconfigs.Where(x => x.Item == "PhilosophiesLogo").FirstOrDefault();
            var PhilosophiesSmallLogo = webconfigs.Where(x => x.Item == "PhilosophiesSmallLogo").FirstOrDefault();
            var PhilosophiesText = webconfigs.Where(x => x.Item == "PhilosophiesText").FirstOrDefault();
            setting.PhilosophiesLogo = (PhilosophiesLogo != null) ? PhilosophiesLogo.Content : "";
            setting.PhilosophiesSmallLogo = (PhilosophiesSmallLogo != null) ? PhilosophiesSmallLogo.Content : "";
            setting.PhilosophiesText = (PhilosophiesText != null) ? PhilosophiesText.Content : "";
            return View("~/Views/admin/philosophies/index.cshtml", setting);
        }

        [Route("admin/philosophies/create")]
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


            return View("~/Views/admin/philosophies/create.cshtml");
        }
        /* [Authorize]*/
        [Route("admin/philosophies/save")]
        [HttpPost]
        public async Task<object> Save([Bind("PhilosophiesText")] PhilosophiesModel settingData, IFormFile PhilosophiesSmallLogo, IFormFile PhilosophiesLogo)
        {

            string token = HttpContext.Session.GetString("Token");

            if (token == null)
            {
                return (RedirectToAction("Index"));
            }

            if (!_tokenService.IsTokenValid(_config["Jwt:Key"].ToString(),
                _config["Jwt:Issuer"].ToString(), token))
            {
                return (RedirectToAction("Index"));
            }

            var webconfigs = await _context.Webconfig.ToListAsync();
            var PhilosophiesText = webconfigs.Where(x => x.Item == "PhilosophiesText").FirstOrDefault();
            var LogoImage = webconfigs.Where(x => x.Item == "PhilosophiesLogo").FirstOrDefault();
            var SmallLogo = webconfigs.Where(x => x.Item == "PhilosophiesSmallLogo").FirstOrDefault();
            if (PhilosophiesText != null)
            {
                PhilosophiesText.Content = settingData.PhilosophiesText;
                _context.Update(PhilosophiesText);
            }
            else
            {
                PhilosophiesText = new Webconfig();
                PhilosophiesText.Item = "PhilosophiesText";
                PhilosophiesText.Content = settingData.PhilosophiesText;
                _context.Add(PhilosophiesText);
            }

            if (PhilosophiesSmallLogo != null)
            {
                string file_name = (int)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds + PhilosophiesSmallLogo.FileName;
                var path = Path.Combine("wwwroot/", "img", file_name);
                using (FileStream stream = new FileStream(path, FileMode.Create, FileAccess.Write))
                {
                    await PhilosophiesSmallLogo.CopyToAsync(stream);
                }
                if (SmallLogo != null)
                {
                    SmallLogo.Content = file_name;
                    _context.Update(SmallLogo);
                }
                else
                {
                    SmallLogo = new Webconfig();
                    SmallLogo.Item = "PhilosophiesSmallLogo";
                    SmallLogo.Content = file_name;
                    _context.Add(SmallLogo);
                }
            }

            if (PhilosophiesLogo != null)
            {
                string file_name = (int)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds + PhilosophiesLogo.FileName;
                var path = Path.Combine("wwwroot/", "img", file_name);
                using (FileStream stream = new FileStream(path, FileMode.Create, FileAccess.Write))
                {
                    await PhilosophiesLogo.CopyToAsync(stream);
                }
                if (LogoImage != null)
                {
                    LogoImage.Content = file_name;
                    _context.Update(SmallLogo);
                }
                else
                {
                    LogoImage = new Webconfig();
                    LogoImage.Item = "PhilosophiesLogo";
                    LogoImage.Content = file_name;
                    _context.Add(LogoImage);
                }
            }

            await _context.SaveChangesAsync();
            TempData["Message"] = "A philosophy was created successfully!";           
            return RedirectToAction("index", "philosophies");
        }

        [Route("admin/philosophies/update")]
        [HttpPost]
        public async Task<object> update([Bind("Id, Title,Text")] Event newData, IFormFile Photo)
        {
            DateTime date = DateTime.Now;
            Philosophy philosophies = await _context.Philosophies.FindAsync(newData.Id);
            philosophies.Title = newData.Title;
            philosophies.Text = newData.Text;
            if (Photo != null)
            {
                string file_name = (int)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds + Photo.FileName;
                var path = Path.Combine("wwwroot/uploads/", "philosophy", file_name);
                using (FileStream stream = new FileStream(path, FileMode.Create, FileAccess.Write))
                {
                    await Photo.CopyToAsync(stream);
                }
                philosophies.Photo = file_name;

            }
            philosophies.UpdatedAt = date;
            _context.Update(philosophies);
            _ = await _context.SaveChangesAsync();
            TempData["Message"] = "The Philosophy was updated successfully!";
            return RedirectToAction("index", "philosophies");

        }
        [Route("admin/philosophies/edit/{id}")]
        [HttpGet]
        public async Task<object> get(int id)
        {
            Philosophy philosophies = await _context.Philosophies.FindAsync(id);
            return View("~/Views/admin/philosophies/edit.cshtml", philosophies);
        }
        [Route("admin/philosophies/delete")]
        [HttpPost]
        public async Task<object> delete([Bind("Id")] New newData)
        {
            object data = null;
            Philosophy philosophies = await _context.Philosophies.FindAsync(newData.Id);
            _context.Philosophies.Remove(philosophies);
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
