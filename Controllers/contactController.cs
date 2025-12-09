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
    public class contactController : Controller
    {
        private readonly CompanyDBContext _context;

        public contactController(CompanyDBContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var messages = await _context.Contacts.ToListAsync();
            return View(messages);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        [HttpPost]
        public async Task<object> SendMessage([Bind("Name,Email,Message,Subject, Phone, ToEmail")] Contact contactData)
        {
            object data = null;
            Contact contact = new Contact();
            

            DateTime date = DateTime.Now;
            contact.Name = contactData.Name;
            contact.Email = contactData.Email;
            contact.Message = contactData.Message;
            contact.Subject = contactData.Subject;
            contact.Phone = contactData.Phone;
            contact.ToEmail = contactData.ToEmail;
            contact.CreatedAt = date;
            contact.UpdatedAt = date;
            _context.Add(contact);
            await _context.SaveChangesAsync();

            bool mailstatus = await send_mailAsync(contactData.Email, contactData.Name, contactData.Message, contactData.Subject, contactData.Phone, contactData.ToEmail);
            if (mailstatus)
            {
                data = new
                {
                    status = 1,
                    message = "Email has been successfully sent."
                };
            }
            else
            {
                data = new
                {
                    status = 0,
                    message = "Send Failed"
                };
            }

            return data;
        }
        public async Task<bool> send_mailAsync(string Email, string Name, string Message, string subject, string phone, string to_email)
        {
            var webconfigs = await _context.Webconfig.ToListAsync();
            var Smtp_Host = webconfigs.Where(x => x.Item == "Smtp_Host").FirstOrDefault();
            var Smtp_Port = webconfigs.Where(x => x.Item == "Smtp_Port").FirstOrDefault();
            var Smtp_Email = webconfigs.Where(x => x.Item == "Smtp_Email").FirstOrDefault();
            var Smtp_Password = webconfigs.Where(x => x.Item == "Smtp_Password").FirstOrDefault();
            var To_Email = webconfigs.Where(x => x.Item == "To_Email").FirstOrDefault();
            var From_Email = webconfigs.Where(x => x.Item == "From_Email").FirstOrDefault();
            var From_Name = webconfigs.Where(x => x.Item == "From_Name").FirstOrDefault();

            string Smtpemail = (Smtp_Email != null) ? Smtp_Email.Content : "";
            string Smtppassword = (Smtp_Password != null) ? Smtp_Password.Content : "";
            string Smtphost = (Smtp_Host != null) ? Smtp_Host.Content : "";
            string port = (Smtp_Port != null) ? Smtp_Port.Content : "";
            string from_email = (From_Email != null) ? From_Email.Content : "";
            string from_name = (From_Name != null) ? From_Name.Content : "";
            int Smtpport = int.Parse(port);
            MailAddress from = new MailAddress(from_email, from_name, System.Text.Encoding.UTF8);
            MailAddress to = new MailAddress(to_email);
            MailMessage message = new MailMessage(from, to);
            message.Subject = subject;
            string Body1 = @"<html>
                            <body>
                                <p>Triumph Project Consulting Inc</p>
                                <p>{0}</p>
                                <p>Email:{2}</p>
                                <p>phone:{3}</p>
                                <p>Thank you Regards</p>
                                <p>{1}</p>
                                </body>
                            </html>";
            string Body = string.Format(Body1, Message, Name, Email, phone);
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
    }
}
