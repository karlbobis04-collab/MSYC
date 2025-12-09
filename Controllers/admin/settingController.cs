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
    public class settingController : Controller
    {
        private readonly CompanyDBContext _context;
        private readonly IConfiguration _config;
        private readonly ITokenService _tokenService;
        public settingController(CompanyDBContext context, IConfiguration config, ITokenService tokenService)
        {
            _context = context;
            _config = config;
            _tokenService = tokenService;
        }

/*        [Authorize]
*/       
        [Route("admin/setting")]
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
            var setting = new SettingModel();
            var webconfigs = await _context.Webconfig.ToListAsync();
            var SiteName = webconfigs.Where(x => x.Item == "SiteName").FirstOrDefault();
            var FooterTitle = webconfigs.Where(x => x.Item == "FooterTitle").FirstOrDefault();
            var Logo = webconfigs.Where(x => x.Item == "Logo").FirstOrDefault();
            var Street = webconfigs.Where(x => x.Item == "Street").FirstOrDefault();
            var City = webconfigs.Where(x => x.Item == "City").FirstOrDefault();
            var Country = webconfigs.Where(x => x.Item == "Country").FirstOrDefault();
            var Tell = webconfigs.Where(x => x.Item == "Tell").FirstOrDefault();
            var Email = webconfigs.Where(x => x.Item == "Email").FirstOrDefault();
            var Fax = webconfigs.Where(x => x.Item == "Fax").FirstOrDefault();
            var HeadTitle = webconfigs.Where(x => x.Item == "HeadTitle").FirstOrDefault();
            var Facebook = webconfigs.Where(x => x.Item == "Facebook").FirstOrDefault();
            var Youtube = webconfigs.Where(x => x.Item == "Youtube").FirstOrDefault();
            var Intgram = webconfigs.Where(x => x.Item == "Intgram").FirstOrDefault();
            var Seo = webconfigs.Where(x => x.Item == "Seo").FirstOrDefault();
            var KeyWord = webconfigs.Where(x => x.Item == "KeyWord").FirstOrDefault();
            var maxfilesize = webconfigs.Where(x => x.Item == "MaxFileSize").FirstOrDefault();
            var GoogleCode = webconfigs.Where(x => x.Item == "GoogleCode").FirstOrDefault();
            var SiteKey = webconfigs.Where(x => x.Item == "SiteKey").FirstOrDefault();
            var SecretKey = webconfigs.Where(x => x.Item == "SecretKey").FirstOrDefault();
            var Domain = webconfigs.Where(x => x.Item == "Domain").FirstOrDefault();

            setting.SiteName = (SiteName != null) ? SiteName.Content :"";
            setting.FooterTitle = (FooterTitle != null) ? FooterTitle.Content : "";
            setting.Logo = (Logo != null) ? Logo.Content : "";
            setting.Street = (Street != null) ? Street.Content : "";
            setting.City = (City != null) ? City.Content : "";
            setting.Country = (Country != null) ? Country.Content : "";
            setting.Tell = (Tell != null) ? Tell.Content : "";
            setting.Email = (Email != null) ? Email.Content : "";
            setting.Fax = (Fax != null) ? Fax.Content : "";
            setting.HeadTitle = (HeadTitle != null) ? HeadTitle.Content : "";
            setting.Facebook = (Facebook != null) ? Facebook.Content : "";
            setting.Youtube = (Youtube != null) ? Youtube.Content : "";
            setting.Intgram = (Intgram != null) ? Intgram.Content : "";
            setting.Seo = (Seo != null) ? Seo.Content : "";
            setting.KeyWord = (KeyWord != null) ? KeyWord.Content : "";
            setting.MaxFileSize = (maxfilesize != null) ? maxfilesize.Content : "";
            setting.GoogleCode = (GoogleCode != null) ? GoogleCode.Content : "";
            setting.SiteKey = (SiteKey != null) ? SiteKey.Content : "";
            setting.SecretKey = (SecretKey != null) ? SecretKey.Content : "";
            setting.Domain = (Domain != null) ? Domain.Content : "";
            return View("~/Views/admin/setting/index.cshtml", setting);
        }
       /* [Authorize]*/
        [Route("admin/setting/update")]
        [HttpPost]
        public async Task<IActionResult> Update([Bind("SiteName,FooterTitle,Street,City,Country,Tell,Email,Fax, HeadTitle, Facebook, Youtube, Intgram, Seo, KeyWord, MaxFileSize, GoogleCode, SiteKey, SecretKey, Domain")] SettingModel settingData, IFormFile Logo)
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
            var SiteName = webconfigs.Where(x => x.Item == "SiteName").FirstOrDefault();
            var FooterTitle = webconfigs.Where(x => x.Item == "FooterTitle").FirstOrDefault();
            var LogoImage = webconfigs.Where(x => x.Item == "Logo").FirstOrDefault();
            var Street = webconfigs.Where(x => x.Item == "Street").FirstOrDefault();
            var City = webconfigs.Where(x => x.Item == "City").FirstOrDefault();
            var Country = webconfigs.Where(x => x.Item == "Country").FirstOrDefault();
            var Tell = webconfigs.Where(x => x.Item == "Tell").FirstOrDefault();
            var Email = webconfigs.Where(x => x.Item == "Email").FirstOrDefault();
            var Fax = webconfigs.Where(x => x.Item == "Fax").FirstOrDefault();
            var HeadTitle = webconfigs.Where(x => x.Item == "HeadTitle").FirstOrDefault();
            var Facebook = webconfigs.Where(x => x.Item == "Facebook").FirstOrDefault();
            var Youtube = webconfigs.Where(x => x.Item == "Youtube").FirstOrDefault();
            var Intgram = webconfigs.Where(x => x.Item == "Intgram").FirstOrDefault();
            var Seo = webconfigs.Where(x => x.Item == "Seo").FirstOrDefault();
            var KeyWord = webconfigs.Where(x => x.Item == "KeyWord").FirstOrDefault();
            var MaxFileSize = webconfigs.Where(x => x.Item == "MaxFileSize").FirstOrDefault();
            var GoogleCode = webconfigs.Where(x => x.Item == "GoogleCode").FirstOrDefault();
            var SiteKey = webconfigs.Where(x => x.Item == "SiteKey").FirstOrDefault();
            var SecretKey = webconfigs.Where(x => x.Item == "SecretKey").FirstOrDefault();
            var Domain = webconfigs.Where(x => x.Item == "Domain").FirstOrDefault();
            if (HeadTitle != null)
            {
                HeadTitle.Content = settingData.HeadTitle;
                _context.Update(HeadTitle);
            }
            else
            {
                HeadTitle = new Webconfig();
                HeadTitle.Item = "HeadTitle";
                HeadTitle.Content = settingData.HeadTitle;
                _context.Add(HeadTitle);
            }
            if (Facebook != null)
            {
                Facebook.Content = settingData.Facebook;
                _context.Update(Facebook);
            }
            else
            {
                Facebook = new Webconfig();
                Facebook.Item = "Facebook";
                Facebook.Content = settingData.Facebook;
                _context.Add(Facebook);
            }
            if (Youtube != null)
            {
                Youtube.Content = settingData.Youtube;
                _context.Update(Youtube);
            }
            else
            {
                Youtube = new Webconfig();
                Youtube.Item = "Youtube";
                Youtube.Content = settingData.Youtube;
                _context.Add(Youtube);
            }
            if (Intgram != null)
            {
                Intgram.Content = settingData.Intgram;
                _context.Update(Intgram);
            }
            else
            {
                Intgram = new Webconfig();
                Intgram.Item = "Intgram";
                Intgram.Content = settingData.Intgram;
                _context.Add(Intgram);
            }


            if (SiteName != null)
            {
                SiteName.Content = settingData.SiteName;
                _context.Update(SiteName);
            }
            else
            {
                SiteName = new Webconfig();
                SiteName.Item = "SiteName";
                SiteName.Content = settingData.SiteName;
                _context.Add(SiteName);
            }
            if (FooterTitle != null)
            {
                FooterTitle.Content = settingData.FooterTitle;
                _context.Update(FooterTitle);
            }
            else
            {
                FooterTitle = new Webconfig();
                FooterTitle.Item = "FooterTitle";
                FooterTitle.Content = settingData.FooterTitle;
                _context.Add(FooterTitle);
            }

            if (Street != null)
            {
                Street.Content = settingData.Street;
                _context.Update(Street);
            }
            else
            {
                Street = new Webconfig();
                Street.Item = "Street";
                Street.Content = settingData.Street;
                _context.Add(Street);
            }

            if (City != null)
            {
                City.Content = settingData.City;
                _context.Update(City);
            }
            else
            {
                City = new Webconfig();
                City.Item = "City";
                City.Content = settingData.City;
                _context.Add(City);
            }
            if (Country != null)
            {
                Country.Content = settingData.Country;
                _context.Update(Country);
            }
            else
            {
                Country = new Webconfig();
                Country.Item = "Country";
                Country.Content = settingData.Country;
                _context.Add(Country);
            }
            if (Tell != null)
            {
                Tell.Content = settingData.Tell;
                _context.Update(Tell);
            }
            else
            {
                Tell = new Webconfig();
                Tell.Item = "Tell";
                Tell.Content = settingData.Tell;
                _context.Add(Tell);
            }
            if (Email != null)
            {
                Email.Content = settingData.Email;
                _context.Update(Email);
            }
            else
            {
                Email = new Webconfig();
                Email.Item = "Email";
                Email.Content = settingData.Email;
                _context.Add(Email);
            }
            if (Fax != null)
            {
                Fax.Content = settingData.Fax;
                _context.Update(Fax);
            }
            else
            {
                Fax = new Webconfig();
                Fax.Item = "Fax";
                Fax.Content = settingData.Fax;
                _context.Add(Fax);
            }
            if (Seo != null)
            {
                Seo.Content = settingData.Seo;
                _context.Update(Seo);
            }
            else
            {
                Seo = new Webconfig();
                Seo.Item = "Seo";
                Seo.Content = settingData.Seo;
                _context.Add(Seo);
            }
            if (KeyWord != null)
            {
                KeyWord.Content = settingData.KeyWord;
                _context.Update(KeyWord);
            }
            else
            {
                KeyWord = new Webconfig();
                KeyWord.Item = "KeyWord";
                KeyWord.Content = settingData.KeyWord;
                _context.Add(KeyWord);
            }

            if (MaxFileSize != null)
            {
                MaxFileSize.Content = settingData.MaxFileSize;
                _context.Update(MaxFileSize);
            }
            else
            {
                MaxFileSize = new Webconfig();
                MaxFileSize.Item = "MaxFileSize";
                MaxFileSize.Content = settingData.MaxFileSize;
                _context.Add(MaxFileSize);
            }
            if (GoogleCode != null)
            {
                GoogleCode.Content = settingData.GoogleCode;
                _context.Update(GoogleCode);
            }
            else
            {
                GoogleCode = new Webconfig();
                GoogleCode.Item = "GoogleCode";
                GoogleCode.Content = settingData.GoogleCode;
                _context.Add(GoogleCode);
            }
            if (SiteKey != null)
            {
                SiteKey.Content = settingData.SiteKey;
                _context.Update(SiteKey);
            }
            else
            {
                SiteKey = new Webconfig();
                SiteKey.Item = "SiteKey";
                SiteKey.Content = settingData.SiteKey;
                _context.Add(SiteKey);
            }
            if (SecretKey != null)
            {
                SecretKey.Content = settingData.SecretKey;
                _context.Update(SecretKey);
            }
            else
            {
                SecretKey = new Webconfig();
                SecretKey.Item = "SecretKey";
                SecretKey.Content = settingData.SecretKey;
                _context.Add(SecretKey);
            }
            if (Domain != null)
            {
                Domain.Content = settingData.Domain;
                _context.Update(Domain);
            }
            else
            {
                Domain = new Webconfig();
                Domain.Item = "Domain";
                Domain.Content = settingData.Domain;
                _context.Add(Domain);
            }

            if (Logo != null)
            {
                string file_name = (int)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds + Logo.FileName;
                var path = Path.Combine("wwwroot/", "img", file_name);
                using (FileStream stream = new FileStream(path, FileMode.Create, FileAccess.Write))
                {
                    await Logo.CopyToAsync(stream);
                }
                if (LogoImage != null)
                {
                    LogoImage.Content = file_name;
                    _context.Update(LogoImage);
                }
                else
                {
                    LogoImage = new Webconfig();
                    LogoImage.Item = "Logo";
                    LogoImage.Content = file_name;
                    _context.Add(LogoImage);
                }
            }
            await _context.SaveChangesAsync();
            TempData["message"] = "Genenal information updated successfully!.";
            return RedirectToAction("index", "setting");
        }
        /*        [Authorize]
*/
        [Route("admin/about")]
        [HttpGet]
        public async Task<IActionResult> About()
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
            var setting = new AboutModel();
            var webconfigs = await _context.Webconfig.ToListAsync();
            var AboutText = webconfigs.Where(x => x.Item == "AboutText").FirstOrDefault();
            var AboutLogo = webconfigs.Where(x => x.Item == "AboutLogo").FirstOrDefault();
            var AboutSmallLogo = webconfigs.Where(x => x.Item == "AboutSmallLogo").FirstOrDefault();


            setting.AboutText = (AboutText != null) ? AboutText.Content : "";
            setting.AboutLogo = (AboutLogo != null) ? AboutLogo.Content : "";
            setting.AboutSmallLogo = (AboutSmallLogo != null) ? AboutSmallLogo.Content : "";
            return View("~/Views/admin/about/index.cshtml", setting);
        }
        /* [Authorize]*/
        [Route("admin/about/update")]
        [HttpPost]
        public async Task<IActionResult> AboutUpdate([Bind("AboutText")] AboutModel settingData, IFormFile AboutSmallLogo, IFormFile AboutLogo)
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
            var AboutText = webconfigs.Where(x => x.Item == "AboutText").FirstOrDefault();
            var LogoImage = webconfigs.Where(x => x.Item == "AboutLogo").FirstOrDefault();
            var SmallLogo = webconfigs.Where(x => x.Item == "AboutSmallLogo").FirstOrDefault();
            if (AboutText != null)
            {
                AboutText.Content = settingData.AboutText;
                _context.Update(AboutText);
            }
            else
            {
                AboutText = new Webconfig();
                AboutText.Item = "AboutText";
                AboutText.Content = settingData.AboutText;
                _context.Add(AboutText);
            }

            if (AboutSmallLogo != null)
            {
                string file_name = (int)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds + AboutSmallLogo.FileName;
                var path = Path.Combine("wwwroot/", "img", file_name);
                using (FileStream stream = new FileStream(path, FileMode.Create, FileAccess.Write))
                {
                    await AboutSmallLogo.CopyToAsync(stream);
                }
                if (SmallLogo != null)
                {
                    SmallLogo.Content = file_name;
                    _context.Update(SmallLogo);
                }
                else
                {
                    SmallLogo = new Webconfig();
                    SmallLogo.Item = "AboutSmallLogo";
                    SmallLogo.Content = file_name;
                    _context.Add(SmallLogo);
                }
            }

            if (AboutLogo != null)
            {
                string file_name = (int)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds + AboutLogo.FileName;
                var path = Path.Combine("wwwroot/", "img", file_name);
                using (FileStream stream = new FileStream(path, FileMode.Create, FileAccess.Write))
                {
                    await AboutLogo.CopyToAsync(stream);
                }
                if (LogoImage != null)
                {
                    LogoImage.Content = file_name;
                    _context.Update(SmallLogo);
                }
                else
                {
                    LogoImage = new Webconfig();
                    LogoImage.Item = "AboutLogo";
                    LogoImage.Content = file_name;
                    _context.Add(LogoImage);
                }
            }

            

            await _context.SaveChangesAsync();
            TempData["message"] = "About Us page has been updated successfully!.";
            return RedirectToAction("About", "setting");
        }

        /*        [Authorize]
*/
        [Route("admin/whattodo")]
        [HttpGet]
        public async Task<IActionResult> Whattodo()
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
            var setting = new WhatTodoModel();
            var webconfigs = await _context.Webconfig.ToListAsync();
            var WhatTodoText = webconfigs.Where(x => x.Item == "WhatTodoText").FirstOrDefault();
            var WhatTodoLogo = webconfigs.Where(x => x.Item == "WhatTodoLogo").FirstOrDefault();

            var details = await _context.WhatToDoDetails.OrderByDescending(s => s.CreatedAt).ToListAsync();
            setting.Sliders = details;

            setting.WhatTodoText = (WhatTodoText != null) ? WhatTodoText.Content : "";
            setting.WhatTodoLogo = (WhatTodoLogo != null) ? WhatTodoLogo.Content : "";
            return View("~/Views/admin/what_to_do/index.cshtml", setting);
        }
        /* [Authorize]*/
        [Route("admin/whattodo/update")]
        [HttpPost]
        public async Task<IActionResult> WhattodoUpdate([Bind("WhatTodoText")] WhatTodoModel settingData, IFormFile WhatTodoLogo)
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
            var WhatTodoText = webconfigs.Where(x => x.Item == "WhatTodoText").FirstOrDefault();
            var LogoImage = webconfigs.Where(x => x.Item == "WhatTodoLogo").FirstOrDefault();
            if (WhatTodoText != null)
            {
                WhatTodoText.Content = settingData.WhatTodoText;
                _context.Update(WhatTodoText);
            }
            else
            {
                WhatTodoText = new Webconfig();
                WhatTodoText.Item = "WhatTodoText";
                WhatTodoText.Content = settingData.WhatTodoText;
                _context.Add(WhatTodoText);
            }


            if (WhatTodoLogo != null)
            {
                string file_name = (int)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds + WhatTodoLogo.FileName;
                var path = Path.Combine("wwwroot/", "img", file_name);
                using (FileStream stream = new FileStream(path, FileMode.Create, FileAccess.Write))
                {
                    await WhatTodoLogo.CopyToAsync(stream);
                }
                if (LogoImage != null)
                {
                    LogoImage.Content = file_name;
                    _context.Update(LogoImage);
                }
                else
                {
                    LogoImage = new Webconfig();
                    LogoImage.Item = "WhatTodoLogo";
                    LogoImage.Content = file_name;
                    _context.Add(LogoImage);
                }
            }
            await _context.SaveChangesAsync();
            TempData["message"] = "What to do Page has been updated successfully!.";
            return RedirectToAction("Whattodo", "setting");
        }

        [Route("admin/whattodo/create")]
        [HttpGet]
        public IActionResult WhatToDoCreate()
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


            return View("~/Views/admin/what_to_do/create.cshtml");
        }
        /* [Authorize]*/
        [Route("admin/whattodo/save")]
        [HttpPost]
        public async Task<object> WhatToDoSave([Bind("Title,HyperLink")] WhatToDoDetail newData, IFormFile Photo)
        {
            DateTime date = DateTime.Now;
            WhatToDoDetail detail = new WhatToDoDetail();
            detail.Title = newData.Title;
            detail.HyperLink = newData.HyperLink;            
            if (Photo != null)
            {
                string file_name = (int)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds + Photo.FileName;
                var path = Path.Combine("wwwroot/", "img", file_name);
                using (FileStream stream = new FileStream(path, FileMode.Create, FileAccess.Write))
                {
                    await Photo.CopyToAsync(stream);
                }
                detail.Photo = file_name;

            }
            detail.CreatedAt = date;
            detail.UpdatedAt = date;
            _context.Add(detail);
            await _context.SaveChangesAsync();
            TempData["Message"] = "The Photo created successfully!";
            return RedirectToAction("Whattodo", "setting");
        }
        [Route("admin/whattodo/edit/{id}")]
        [HttpGet]
        public async Task<object> whattodoget(int id)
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

            WhatToDoDetail detail = await _context.WhatToDoDetails.FindAsync(id);
            return View("~/Views/admin/what_to_do/edit.cshtml", detail);
        }
        /* [Authorize]*/
        [Route("admin/whattodo/slider/update")]
        [HttpPost]
        public async Task<object> WhatToDoDetailUpdate([Bind("Id,Title,HyperLink")] WhatToDoDetail newData, IFormFile Photo)
        {
            DateTime date = DateTime.Now;
            WhatToDoDetail detail = await _context.WhatToDoDetails.FindAsync(newData.Id);
            detail.Title = newData.Title;
            detail.HyperLink = newData.HyperLink;
            if (Photo != null)
            {
                string file_name = (int)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds + Photo.FileName;
                var path = Path.Combine("wwwroot/", "img", file_name);
                using (FileStream stream = new FileStream(path, FileMode.Create, FileAccess.Write))
                {
                    await Photo.CopyToAsync(stream);
                }
                detail.Photo = file_name;

            }
            detail.UpdatedAt = date;
            _context.Update(detail);
            await _context.SaveChangesAsync();
            TempData["Message"] = "The Photo updated successfully!";
            return RedirectToAction("Whattodo", "setting");
        }
        [Route("admin/whattodo/delete")]
        [HttpPost]
        public async Task<object> whattododelete([Bind("Id")] WhatToDoDetail newData)
        {
            object data = null;
            WhatToDoDetail detail = await _context.WhatToDoDetails.FindAsync(newData.Id);
            _context.WhatToDoDetails.Remove(detail);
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
