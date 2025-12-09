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
using System.Collections.Generic;

namespace MYSC.Controllers.admin
{
    public class divisionsController : Controller
    {
        private readonly CompanyDBContext _context;
        private readonly IConfiguration _config;
        private readonly ITokenService _tokenService;
        public divisionsController(CompanyDBContext context, IConfiguration config, ITokenService tokenService)
        {
            _context = context;
            _config = config;
            _tokenService = tokenService;
        }

/*        [Authorize]
*/       
        [Route("admin/divisions")]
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

            var divisions = await _context.Divisions.OrderByDescending(s => s.CreatedAt).ToListAsync();
            return View("~/Views/admin/divisions/index.cshtml", divisions);
        }

        [Route("admin/divisions/create")]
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


            return View("~/Views/admin/divisions/create.cshtml");
        }
        /* [Authorize]*/
        [Route("admin/divisions/save")]
        [HttpPost]
        public async Task<object> Save([Bind("Title,Text,FacebookUrl,TwitterUrl,LinkedinUrl,YoutubeURL,InstagramUrl,Street,City,Country,Tell,Email,Fax")] Division newData, IFormFile Photo)
        {
            DateTime date = DateTime.Now;
            Division divisions = new Division();
            divisions.Title = newData.Title;
            divisions.Text = newData.Text;
            divisions.FacebookUrl = newData.FacebookUrl;
            divisions.TwitterUrl = newData.TwitterUrl;
            divisions.LinkedinUrl = newData.LinkedinUrl;
            divisions.YoutubeURL = newData.YoutubeURL;
            divisions.InstagramUrl = newData.InstagramUrl;
            divisions.Street = newData.Street;
            divisions.City = newData.City;
            divisions.Country = newData.Country;
            divisions.Tell = newData.Tell;
            divisions.Email = newData.Email;
            divisions.Fax = newData.Fax;
            if (Photo != null)
            {
                string  file_name = (int)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds + Photo.FileName;
                var path = Path.Combine("wwwroot/uploads/", "divisions", file_name);
                using (FileStream stream = new FileStream(path, FileMode.Create, FileAccess.Write))
                {
                    await Photo.CopyToAsync(stream);
                }
                divisions.Photo = file_name;

            }
            divisions.CreatedAt = date;
            divisions.UpdatedAt = date;
            _context.Add(divisions);
            await _context.SaveChangesAsync();
           
            TempData["Message"] = "A section was created successfully!";           
            return RedirectToAction("index", "divisions");
        }

        [Route("admin/divisions/update")]
        [HttpPost]
        public async Task<object> update([Bind("Id,Title,Text,FacebookUrl,TwitterUrl,LinkedinUrl,YoutubeURL,InstagramUrl,Street,City,Country,Tell,Email,Fax")] Division newData, IFormFile Photo)
        {
            DateTime date = DateTime.Now;
            Division divisions = await _context.Divisions.FindAsync(newData.Id);
            divisions.Title = newData.Title;
            divisions.Text = newData.Text;
            divisions.FacebookUrl = newData.FacebookUrl;
            divisions.TwitterUrl = newData.TwitterUrl;
            divisions.LinkedinUrl = newData.LinkedinUrl;
            divisions.YoutubeURL = newData.YoutubeURL;
            divisions.InstagramUrl = newData.InstagramUrl;
            divisions.Street = newData.Street;
            divisions.City = newData.City;
            divisions.Country = newData.Country;
            divisions.Tell = newData.Tell;
            divisions.Email = newData.Email;
            divisions.Fax = newData.Fax;
            if (Photo != null)
            {
                string file_name = (int)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds + Photo.FileName;
                var path = Path.Combine("wwwroot/uploads/", "divisions", file_name);
                using (FileStream stream = new FileStream(path, FileMode.Create, FileAccess.Write))
                {
                    await Photo.CopyToAsync(stream);
                }
                divisions.Photo = file_name;

            }
            divisions.UpdatedAt = date;
            _context.Update(divisions);
            _ = await _context.SaveChangesAsync();
           
            TempData["Message"] = "The section was updated successfully!";
            return RedirectToAction("index", "divisions");

        }
        [Route("admin/divisions/edit/{id}")]
        [HttpGet]
        public async Task<object> get(int id)
        {
            Division divisions = await _context.Divisions.FindAsync(id);
            var details = await _context.DivisionDetails.Where(s => s.DivisionId == id).OrderByDescending(s => s.CreatedAt).ToListAsync();
            divisions.sliders = details;
            return View("~/Views/admin/divisions/edit.cshtml", divisions);
        }
        [Route("admin/divisions/delete")]
        [HttpPost]
        public async Task<object> delete([Bind("Id")] Division newData)
        {
            object data = null;
            Division divisions = await _context.Divisions.FindAsync(newData.Id);
            _context.Divisions.Remove(divisions);

            var details = await _context.DivisionDetails.Where(s => s.DivisionId == newData.Id).ToListAsync();
            foreach (var detail in details)
            {
                _context.DivisionDetails.Remove(detail);
            }
            await _context.SaveChangesAsync();
            data = new
            {
                status = 1,
                message = "The record removed successfully!."
            };
            return data;
        }
        [Route("admin/section/{id}/detail/create")]
        [HttpGet]
        public async Task<IActionResult> DetailCreateAsync(int id)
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

            Division division = await _context.Divisions.FindAsync(id);
            return View("~/Views/admin/divisions/detail/create.cshtml", division);
        }
        [Route("admin/section/detail/edit/{id}")]
        [HttpGet]
        public async Task<IActionResult> DetailEditAsync(int id)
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

            DivisionDetail detail = await _context.DivisionDetails.FindAsync(id);
            return View("~/Views/admin/divisions/detail/edit.cshtml", detail);
        }
        /* [Authorize]*/
        [Route("admin/section/detail/save")]
        [HttpPost]
        public async Task<object> DetailSave([Bind("DivisionId, Title, HyperLink")] DivisionDetail newData, IFormFile Photo)
        {
            DateTime date = DateTime.Now;
            DivisionDetail detail = new DivisionDetail();
            detail.DivisionId = newData.DivisionId;
            detail.Title = newData.Title;
            detail.HyperLink = newData.HyperLink;
            if (Photo != null)
            {
                string file_name = (int)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds + Photo.FileName;
                var path = Path.Combine("wwwroot/uploads/", "divisions", file_name);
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
            TempData["Message"] = "A section Photo was created successfully!";
            return Redirect("/admin/divisions/edit/" + newData.DivisionId);
        }

        [Route("admin/section/detail/update")]
        [HttpPost]
        public async Task<object> DetailUpdate([Bind("Id,DivisionId, Title, HyperLink")] DivisionDetail newData, IFormFile Photo)
        {
            DateTime date = DateTime.Now;
            DivisionDetail detail = await _context.DivisionDetails.FindAsync(newData.Id);
            detail.DivisionId = newData.DivisionId;
            detail.Title = newData.Title;
            detail.HyperLink = newData.HyperLink;
            if (Photo != null)
            {
                string file_name = (int)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds + Photo.FileName;
                var path = Path.Combine("wwwroot/uploads/", "divisions", file_name);
                using (FileStream stream = new FileStream(path, FileMode.Create, FileAccess.Write))
                {
                    await Photo.CopyToAsync(stream);
                }
                detail.Photo = file_name;

            }
            detail.CreatedAt = date;
            _context.Update(detail);
            _ = await _context.SaveChangesAsync();
            TempData["Message"] = "The section photo was updated successfully!";
            return Redirect("/admin/divisions/edit/" + newData.DivisionId);

        }

        [Route("admin/section/detail/delete")]
        [HttpPost]
        public async Task<object> detaildelete([Bind("Id")] DivisionDetail newData)
        {
            object data = null;
            DivisionDetail detail = await _context.DivisionDetails.FindAsync(newData.Id);
            _context.DivisionDetails.Remove(detail);

            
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
