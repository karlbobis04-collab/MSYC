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
    public class formsController : Controller
    {
        private readonly CompanyDBContext _context;
        private readonly IConfiguration _config;
        private readonly ITokenService _tokenService;
        public formsController(CompanyDBContext context, IConfiguration config, ITokenService tokenService)
        {
            _context = context;
            _config = config;
            _tokenService = tokenService;
        }

/*        [Authorize]
*/       
        [Route("admin/forms")]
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

            var onlines = await _context.OnlineForms.OrderBy(s => s.CreatedAt).ToListAsync();
            return View("~/Views/admin/forms/index.cshtml", onlines);
        }

        [Route("admin/forms/create")]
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


            return View("~/Views/admin/forms/create.cshtml");
        }
        /* [Authorize]*/
        [Route("admin/forms/save")]
        [HttpPost]
        public async Task<object> Save([Bind("Title,Text, Status")] OnlineForm newData, IFormFile Photo)
        {
            DateTime date = DateTime.Now;
            OnlineForm onlineForm = new OnlineForm();
            onlineForm.Title = newData.Title;
            onlineForm.Text = newData.Text;
            onlineForm.Status = newData.Status;
            if (Photo != null)
            {
                string  file_name = (int)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds + Photo.FileName;
                var path = Path.Combine("wwwroot/uploads/", "forms", file_name);
                using (FileStream stream = new FileStream(path, FileMode.Create, FileAccess.Write))
                {
                    await Photo.CopyToAsync(stream);
                }
                onlineForm.Photo = file_name;

            }
            onlineForm.CreatedAt = date;
            onlineForm.UpdatedAt = date;
            _context.Add(onlineForm);
            await _context.SaveChangesAsync();
            TempData["Message"] = "A Online Form was created successfully!";           
            return RedirectToAction("index", "forms");
        }

        [Route("admin/forms/update")]
        [HttpPost]
        public async Task<object> update([Bind("Id, Title,Text, Status")] OnlineForm newData, IFormFile Photo)
        {
            DateTime date = DateTime.Now;
            OnlineForm onlineForm = await _context.OnlineForms.FindAsync(newData.Id);
            onlineForm.Title = newData.Title;
            onlineForm.Text = newData.Text;
            onlineForm.Status = newData.Status;
            if (Photo != null)
            {
                string file_name = (int)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds + Photo.FileName;
                var path = Path.Combine("wwwroot/uploads/", "forms", file_name);
                using (FileStream stream = new FileStream(path, FileMode.Create, FileAccess.Write))
                {
                    await Photo.CopyToAsync(stream);
                }
                onlineForm.Photo = file_name;

            }
            onlineForm.UpdatedAt = date;
            _context.Update(onlineForm);
            _ = await _context.SaveChangesAsync();
            TempData["Message"] = "The Online form was updated successfully!";
            return RedirectToAction("index", "forms");

        }
        [Route("admin/forms/view/{id}")]
        [HttpGet]
        public async Task<object> view(int id)
        {
            OnlineForm onlineForm = await _context.OnlineForms.FindAsync(id);
            var onlineFormDatas = await _context.OnlineFormDatas.Where(s => s.OnlineFormId == id).OrderByDescending(s => s.Id).ToListAsync();
            var sections = await _context.OnlineFormSections.Where(s => s.OnlineFormId == id).ToListAsync();
            foreach (var section in sections) { 
                var elements = await _context.OnlineFormElements.Where(s => s.OnlineFormSectionId == section.Id).ToListAsync();
                section.Elements = elements;
            }
            OnlineFormDataView view_data = new OnlineFormDataView();
            view_data.onlineFormDatas = onlineFormDatas;
            view_data.Id = onlineForm.Id;
            view_data.Title = onlineForm.Title;
            view_data.onlineFormSections = sections;

            return View("~/Views/admin/forms/view.cshtml", view_data);
        }
        [Route("admin/forms/edit/{id}")]
        [HttpGet]
        public async Task<object> get(int id)
        {
            OnlineForm onlineForm = await _context.OnlineForms.FindAsync(id);
            onlineForm.Sections = await _context.OnlineFormSections.Where(s => s.OnlineFormId == id).ToListAsync();

            return View("~/Views/admin/forms/edit.cshtml", onlineForm);
        }
        [Route("admin/forms/delete")]
        [HttpPost]
        public async Task<object> delete([Bind("Id")] OnlineForm newData)
        {
            object data = null;
            OnlineForm onlineForm = await _context.OnlineForms.FindAsync(newData.Id);
            
            var sections = await _context.OnlineFormSections.Where(s => s.OnlineFormId == newData.Id).ToListAsync();
            foreach (var section in sections)
            {
               
                var elements = await _context.OnlineFormElements.Where(s => s.OnlineFormSectionId == section.Id).ToListAsync();
                foreach (var element in elements)
                {
                    _context.OnlineFormElements.Remove(element);
                }
                _context.OnlineFormSections.Remove(section);
            }
            _context.OnlineForms.Remove(onlineForm);
            await _context.SaveChangesAsync();
            data = new
            {
                status = 1,
                message = "The record removed successfully!."
            };
            return data;
        }

        [Route("admin/forms/{id}/section/create")]
        [HttpGet]
        public async Task<IActionResult> SectionCreateAsync(int id)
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

            OnlineForm onlineForm = await _context.OnlineForms.FindAsync(id);
            return View("~/Views/admin/forms/section/create.cshtml", onlineForm);
        }
        [Route("admin/forms/section/edit/{id}")]
        [HttpGet]
        public async Task<IActionResult> SectionEditAsync(int id)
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

            OnlineFormSection section = await _context.OnlineFormSections.FindAsync(id);
            section.Elements = await _context.OnlineFormElements.Where(s => s.OnlineFormSectionId == id).OrderBy(s => s.CreatedAt).ToListAsync();
            return View("~/Views/admin/forms/section/edit.cshtml", section);
        }
        /* [Authorize]*/
        [Route("admin/forms/section/save")]
        [HttpPost]
        public async Task<object> SectionSave([Bind("OnlineFormId, Title, Text")] OnlineFormSection newData)
        {
            DateTime date = DateTime.Now;
            OnlineFormSection section = new OnlineFormSection();
            section.Title = newData.Title;
            section.Text = newData.Text;
            section.OnlineFormId = newData.OnlineFormId;
            section.CreatedAt = date;
            section.UpdatedAt = date;
            _context.Add(section);
            await _context.SaveChangesAsync();
            TempData["Message"] = "A Section was created successfully!";
            return Redirect("/admin/forms/edit/" + newData.OnlineFormId);
        }

        [Route("admin/forms/section/update")]
        [HttpPost]
        public async Task<object> SectionUpdate([Bind("Id,OnlineFormId, Title, Text")] OnlineFormSection newData)
        {
            DateTime date = DateTime.Now;
            OnlineFormSection section = await _context.OnlineFormSections.FindAsync(newData.Id);
            section.Title = newData.Title;
            section.Text = newData.Text;
            section.OnlineFormId = newData.OnlineFormId;
            section.UpdatedAt = date;
            _context.Update(section);
            _ = await _context.SaveChangesAsync();
            TempData["Message"] = "The Section was updated successfully!";
            return Redirect("/admin/forms/edit/" + newData.OnlineFormId);

        }

        [Route("admin/forms/section/delete")]
        [HttpPost]
        public async Task<object> Sectiondelete([Bind("Id")] OnlineFormSection newData)
        {
            object data = null;
            OnlineFormSection section = await _context.OnlineFormSections.FindAsync(newData.Id);
            
            var elemtents = await _context.OnlineFormElements.Where(s => s.OnlineFormSectionId == newData.Id).ToListAsync();
            foreach (var item in elemtents)
            {
                _context.OnlineFormElements.Remove(item);
            }
            _context.OnlineFormSections.Remove(section);
            await _context.SaveChangesAsync();
            data = new
            {
                status = 1,
                message = "The record removed successfully!."
            };
            return data;
        }
        /* [Authorize]*/
        [Route("admin/forms/element/save")]
        [HttpPost]
        public async Task<object> ElementSave([Bind("Id,OnlineFormSectionId,Type,Label,Note, Required")] OnlineFormElement newData)
        {
            object data = null;
            DateTime date = DateTime.Now;
            OnlineFormElement element = await _context.OnlineFormElements.FindAsync(newData.Id);
            if (element != null)
            {
                element.OnlineFormSectionId = newData.OnlineFormSectionId;
                element.Type = newData.Type;
                element.Label = newData.Label;
                element.Note = newData.Note;
                element.Required = newData.Required;

                element.UpdatedAt = date;
                _context.Update(element);
                await _context.SaveChangesAsync();
                data = new
                {
                    status = 1,
                    message = "The Element updated successfully!"
                };
            }
            else
            {
                element = new OnlineFormElement();
                element.OnlineFormSectionId = newData.OnlineFormSectionId;
                element.Type = newData.Type;
                element.Label = newData.Label;
                element.Note = newData.Note;
                element.Required = newData.Required;
                element.CreatedAt = date;
                element.UpdatedAt = date;
                _context.Add(element);
                await _context.SaveChangesAsync();
                data = new
                {
                    status = 1,
                    message = "New Element added succesfully!"
                };
            }
            return data;
        }

        [Route("admin/forms/getFormElement")]
        [HttpPost]
        public async Task<object> getFormElement([Bind("Id")] OnlineFormElement newData)
        {
            object data = null;
            OnlineFormElement element = await _context.OnlineFormElements.FindAsync(newData.Id);
            data = new
            {
                status = 1,
                data = element
            };
            return data;
        }
        [Route("admin/forms/element/delete")]
        [HttpPost]
        public async Task<object> Elementdelete([Bind("Id")] OnlineFormElement newData)
        {
            object data = null;
            OnlineFormElement element = await _context.OnlineFormElements.FindAsync(newData.Id);
            _context.OnlineFormElements.Remove(element);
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
