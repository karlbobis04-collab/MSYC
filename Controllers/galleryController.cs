using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.IO;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Net.Mail;
using System.Net;
using MYSC.Models;

namespace MYSC.Controllers
{
    public class galleryController : Controller
    {
        private readonly CompanyDBContext _context;

        public galleryController(CompanyDBContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var galleries = await _context.Galleries.OrderByDescending(s => s.CreatedAt).ToListAsync();           
            return View("~/Views/gallery.cshtml", galleries);
        }

        [Route("gallery_detail/{id}")]
        [HttpGet]
        public async Task<object> get(int id)
        {

            Gallery gallery = await _context.Galleries.FindAsync(id);
            var gallery_details = await _context.GalleryDetails.Where(s => s.GalleryId == id).OrderBy(s => s.CreatedAt).ToListAsync();
            gallery.GalleryDetails = gallery_details;
            return View("~/Views/gallery_detail.cshtml", gallery);
        }
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }      
       
    }
}
