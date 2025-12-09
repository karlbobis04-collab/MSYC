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
    public class divisionController : Controller
    {
        private readonly CompanyDBContext _context;

        public divisionController(CompanyDBContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var divisions = await _context.Divisions.OrderByDescending(s => s.CreatedAt).ToListAsync();
            return View("~/Views/division.cshtml", divisions);
        }
        [Route("division_detail/{id}")]
        [HttpGet]
        public async Task<object> get(int id)
        {
            Division division = await _context.Divisions.FindAsync(id);
            var details = await _context.DivisionDetails.Where(s => s.DivisionId == id).OrderByDescending(s => s.CreatedAt).ToListAsync();
            division.sliders = details;
            return View("~/Views/division_detail.cshtml", division);
        }
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }      
       
    }
}
