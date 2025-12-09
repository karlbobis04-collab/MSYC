using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using MYSC.Models;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using MYSC.TagHelpers;

namespace MYSC.Controllers
{
    public class HomeController : Controller
    {
        private readonly CompanyDBContext _context;

        public HomeController(CompanyDBContext context, IConfiguration configuration)
        {
            _context = context;
            Configuration = configuration;
        }
        public IConfiguration Configuration { get; }
        
        public async Task<IActionResult> IndexAsync()

        {
            /*var key = Configuration["security_key"];
            var content = "Example test";

            var encrypted = Helper.EncryptString(content, key);*/
            var webconfigs = await _context.Webconfig.ToListAsync();
            var AboutText = webconfigs.Where(x => x.Item == "AboutText").FirstOrDefault();
            var AboutLogo = webconfigs.Where(x => x.Item == "AboutLogo").FirstOrDefault();
            var AboutSmallLogo = webconfigs.Where(x => x.Item == "AboutSmallLogo").FirstOrDefault();

            var WhatTodoText = webconfigs.Where(x => x.Item == "WhatTodoText").FirstOrDefault();
            var WhatTodoLogo = webconfigs.Where(x => x.Item == "WhatTodoLogo").FirstOrDefault();
            var PhilosophiesLogo = webconfigs.Where(x => x.Item == "PhilosophiesLogo").FirstOrDefault();
            var PhilosophiesSmallLogo = webconfigs.Where(x => x.Item == "PhilosophiesSmallLogo").FirstOrDefault();
            var PhilosophiesText = webconfigs.Where(x => x.Item == "PhilosophiesText").FirstOrDefault();
            var news = await _context.News.Where(x => x.Status == 1).OrderByDescending(s => s.PublishDate).ThenByDescending(s => s.CreatedAt).ToListAsync();
            var events = await _context.Events.Where(x => x.Status == 1).OrderByDescending(s => s.CreatedAt).ToListAsync();
            var WhatSliders = await _context.WhatToDoDetails.OrderByDescending(s => s.CreatedAt).ToListAsync();
            var teams = await _context.Teams.ToListAsync();
            var visions = await _context.Visions.ToListAsync();
            var histories = await _context.Histories.ToListAsync();
            var philosophies = await _context.Philosophies.ToListAsync();
            var divisions = await _context.Divisions.OrderByDescending(s => s.CreatedAt).ToListAsync();
            var sliders = await _context.Sliders.ToListAsync();
            HomeData model = new HomeData();
            model.News = news;
            model.Events = events;
            model.Visions = visions;
            model.Histories = histories;
            model.Philosophies = philosophies;
            model.Divisions = divisions;
            model.Teams = teams;
            model.Sliders = sliders;
            model.WhatSliders = WhatSliders;
            model.AboutText = (AboutText != null) ? AboutText.Content : "";
            model.AboutLogo = (AboutLogo != null) ? AboutLogo.Content : "";
            model.AboutSmallLogo = (AboutSmallLogo != null) ? AboutSmallLogo.Content : "";
            model.WhatTodoText = (WhatTodoText != null) ? WhatTodoText.Content : "";
            model.WhatTodoLogo = (WhatTodoLogo != null) ? WhatTodoLogo.Content : "";
            model.PhilosophiesLogo = (PhilosophiesLogo != null) ? PhilosophiesLogo.Content : "";
            model.PhilosophiesSmallLogo = (PhilosophiesSmallLogo != null) ? PhilosophiesSmallLogo.Content : "";
            model.PhilosophiesText = (PhilosophiesText != null) ? PhilosophiesText.Content : "";
            return View("~/Views/index.cshtml", model);
        }
        
       
        public async Task<bool> send_mailAsync(string email, string name)
        {
            var webconfigs = await _context.Webconfig.ToListAsync();
            var Smtp_Host = webconfigs.Where(x => x.Item == "Smtp_Host").FirstOrDefault();
            var Smtp_Port = webconfigs.Where(x => x.Item == "Smtp_Port").FirstOrDefault();
            var Smtp_Email = webconfigs.Where(x => x.Item == "Smtp_Email").FirstOrDefault();
            var To_Email = webconfigs.Where(x => x.Item == "To_Email").FirstOrDefault();
            var Smtp_Password = webconfigs.Where(x => x.Item == "Smtp_Password").FirstOrDefault();
            var From_Email = webconfigs.Where(x => x.Item == "From_Email").FirstOrDefault();
            var From_Name = webconfigs.Where(x => x.Item == "From_Name").FirstOrDefault();

            string Smtpemail = (Smtp_Email != null) ? Smtp_Email.Content : "";
            string Smtppassword = (Smtp_Password != null) ? Smtp_Password.Content : "";
            string Smtphost = (Smtp_Host != null) ? Smtp_Host.Content : "";
            string port = (Smtp_Port != null) ? Smtp_Port.Content : "";
            string to_email = (To_Email != null) ? To_Email.Content : "";
            string from_email = (From_Email != null) ? From_Email.Content : "";
            string from_name = (From_Name != null) ? From_Name.Content : "";
            int Smtpport = int.Parse(port);

            MailAddress from = new MailAddress(from_email, from_name, System.Text.Encoding.UTF8);
            MailAddress to = new MailAddress(to_email);
            MailMessage message = new MailMessage(from, to);
            message.Subject = "Subscribe Now";
            string Body1 = @"<html>
                            <body>
                                <p>You have been successfully added to Triumph Project Consulting Inc mailing list.</p>
                                <p>Thank you, Regards</p>
                                <p>{0}</p>
                                </body>
                            </html>";
            string Body = string.Format(Body1, email, name);
            message.Body = Body;

            message.IsBodyHtml = true;
            SmtpClient smtp = new SmtpClient();
            smtp.Host = Smtphost; //Or Your SMTP Server Address
            smtp.Port = Smtpport;
            smtp.Credentials = new NetworkCredential(Smtpemail, Smtppassword);
            smtp.EnableSsl = true;
            try
            {
                smtp.Send(message);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        [Route("new_detail/{id}")]
        [HttpGet]
        public async Task<object> new_detail(int id)
        {
            New news = await _context.News.FindAsync(id);
            return View("~/Views/new_detail.cshtml", news);
        }
        [Route("event_detail/{id}")]
        [HttpGet]
        public async Task<object> event_detail(int id)
        {
            Event events = await _context.Events.FindAsync(id);
            return View("~/Views/event_detail.cshtml", events);
        }
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }        
    }
}
