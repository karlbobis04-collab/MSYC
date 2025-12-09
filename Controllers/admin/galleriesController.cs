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
    public class galleriesController : Controller
    {
        private readonly CompanyDBContext _context;
        private readonly IConfiguration _config;
        private readonly ITokenService _tokenService;
        public galleriesController(CompanyDBContext context, IConfiguration config, ITokenService tokenService)
        {
            _context = context;
            _config = config;
            _tokenService = tokenService;
        }

/*        [Authorize]
*/       
        [Route("admin/galleries")]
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

            var gallery = await _context.Galleries.OrderByDescending(s => s.CreatedAt).ToListAsync();
            return View("~/Views/admin/galleries/index.cshtml", gallery);
        }

        [Route("admin/galleries/create")]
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


            return View("~/Views/admin/galleries/create.cshtml");
        }
        /* [Authorize]*/
        [Route("admin/galleries/save")]
        [HttpPost]
        public async Task<object> Save([Bind("Title,Text")] Gallery newData, IFormFile Photo, List<IFormFile> Images)
        {
            DateTime date = DateTime.Now;
            Gallery gallery = new Gallery();
            gallery.Title = newData.Title;
            gallery.Text = newData.Text;
            if (Photo != null)
            {
                string file_name = (int)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds + Photo.FileName;
                var path = Path.Combine("wwwroot/uploads/", "gallery", file_name);
                using (FileStream stream = new FileStream(path, FileMode.Create, FileAccess.Write))
                {
                    await Photo.CopyToAsync(stream);
                }
                gallery.Photo = file_name;

            }
            gallery.CreatedAt = date;
            gallery.UpdatedAt = date;
            _context.Add(gallery);
            await _context.SaveChangesAsync();
            foreach (IFormFile postedFile in Images)
            {
                if (postedFile != null) {
                    GalleryDetail detail = new GalleryDetail();
                    detail.GalleryId = gallery.Id;
                    string file_name = (int)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds + postedFile.FileName;
                    var path = Path.Combine("wwwroot/uploads/", "gallery", file_name);
                    using (FileStream stream = new FileStream(path, FileMode.Create, FileAccess.Write))
                    {
                        await postedFile.CopyToAsync(stream);
                        detail.Photo = file_name;
                        detail.CreatedAt = date;
                        detail.UpdatedAt = date;
                        _context.Add(detail);
                        await _context.SaveChangesAsync();
                    }
                    
                }
            }

            TempData["Message"] = "A gallery was created successfully!";           
            return RedirectToAction("index", "galleries");
        }

        [Route("admin/galleries/update")]
        [HttpPost]
        public async Task<object> update([Bind("Id,Title,Text")] Gallery newData, IFormFile Photo, List<IFormFile> Images)
        {
            DateTime date = DateTime.Now;
            Gallery gallery = await _context.Galleries.FindAsync(newData.Id);
            gallery.Title = newData.Title;
            gallery.Text = newData.Text;
            gallery.UpdatedAt = date;
            if (Photo != null)
            {
                string file_name = (int)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds + Photo.FileName;
                var path = Path.Combine("wwwroot/uploads/", "gallery", file_name);
                using (FileStream stream = new FileStream(path, FileMode.Create, FileAccess.Write))
                {
                    await Photo.CopyToAsync(stream);
                }
                gallery.Photo = file_name;

            }
            _context.Update(gallery);
            _ = await _context.SaveChangesAsync();
            foreach (IFormFile postedFile in Images)
            {
                if (postedFile != null)
                {
                    GalleryDetail detail = new GalleryDetail();
                    detail.GalleryId = gallery.Id;
                    string file_name = (int)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds + postedFile.FileName;
                    var path = Path.Combine("wwwroot/uploads/", "gallery", file_name);
                    using (FileStream stream = new FileStream(path, FileMode.Create, FileAccess.Write))
                    {
                        await postedFile.CopyToAsync(stream);
                        detail.Photo = file_name;
                        detail.CreatedAt = date;
                        detail.UpdatedAt = date;
                        _context.Add(detail);
                        await _context.SaveChangesAsync();
                    }

                }
            }
            TempData["Message"] = "The gallery was updated successfully!";
            return RedirectToAction("index", "galleries");

        }
        [Route("admin/galleries/edit/{id}")]
        [HttpGet]
        public async Task<object> get(int id)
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

            Gallery gallery = await _context.Galleries.FindAsync(id);
            var gallery_details = await _context.GalleryDetails.Where(s => s.GalleryId == id).OrderBy(s => s.CreatedAt).ToListAsync();
            gallery.GalleryDetails = gallery_details;
            return View("~/Views/admin/galleries/edit.cshtml", gallery);
        }


        [Route("admin/galleries/delete")]
        [HttpPost]
        public async Task<object> delete([Bind("Id")] Gallery newData)
        {
            object data = null;
            Gallery gallery = await _context.Galleries.FindAsync(newData.Id);
            _context.Galleries.Remove(gallery);

            var details = await _context.GalleryDetails.Where(s => s.GalleryId == newData.Id).ToListAsync();
            foreach ( var detail in details) {
                _context.GalleryDetails.Remove(detail);
            }
            await _context.SaveChangesAsync();
            data = new
            {
                status = 1,
                message = "The record removed successfully!."
            };
            return data;
        }
        [Route("admin/galleries/{id}/detail/create")]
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

            Gallery gallery = await _context.Galleries.FindAsync(id);
            return View("~/Views/admin/galleries/detail/create.cshtml", gallery);
        }
        [Route("admin/galleries/detail/edit/{id}")]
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

            GalleryDetail detail = await _context.GalleryDetails.FindAsync(id);
            return View("~/Views/admin/galleries/detail/edit.cshtml", detail);
        }
        /* [Authorize]*/
        [Route("admin/galleries/detail/save")]
        [HttpPost]
        public async Task<object> DetailSave([Bind("GalleryId")] GalleryDetail newData, IFormFile Photo)
        {
            DateTime date = DateTime.Now;
            GalleryDetail detail = new GalleryDetail();
            detail.GalleryId = newData.GalleryId;
            if (Photo != null)
            {
                string file_name = (int)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds + Photo.FileName;
                var path = Path.Combine("wwwroot/uploads/", "gallery", file_name);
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
            TempData["Message"] = "A gallery Photo was created successfully!";
            return Redirect("/admin/galleries/edit/"+ newData.GalleryId);
        }

        [Route("admin/galleries/detail/update")]
        [HttpPost]
        public async Task<object> DetailUpdate([Bind("Id,HyperLink, GalleryId")] GalleryDetail newData, IFormFile Photo)
        {
            DateTime date = DateTime.Now;
            GalleryDetail detail = await _context.GalleryDetails.FindAsync(newData.Id);
            detail.GalleryId = newData.GalleryId;
            if (Photo != null)
            {
                string file_name = (int)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds + Photo.FileName;
                var path = Path.Combine("wwwroot/uploads/", "gallery", file_name);
                using (FileStream stream = new FileStream(path, FileMode.Create, FileAccess.Write))
                {
                    await Photo.CopyToAsync(stream);
                }
                detail.Photo = file_name;

            }
            detail.CreatedAt = date;
            _context.Update(detail);
            _ = await _context.SaveChangesAsync();
            TempData["Message"] = "The gallery photo was updated successfully!";
            return Redirect("/admin/galleries/edit/" + newData.GalleryId);

        }
       
        [Route("admin/galleries/detail/delete")]
        [HttpPost]
        public async Task<object> detaildelete([Bind("Id")] GalleryDetail newData)
        {
            object data = null;
            GalleryDetail gallerydetail = await _context.GalleryDetails.FindAsync(newData.Id);
            _context.GalleryDetails.Remove(gallerydetail);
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
