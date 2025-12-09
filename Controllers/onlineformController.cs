using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using MYSC.Models;

namespace MYSC.Controllers
{
    public class onlineformController : Controller
    {
        private readonly CompanyDBContext _context;

        public onlineformController(CompanyDBContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var onlineforms = await _context.OnlineForms.Where(x => x.Status == 1).ToListAsync();
            return View("~/Views/onlineforms.cshtml", onlineforms);
        }

        [Route("custom_form1")]
        [HttpGet]
        public async Task<object> customForm1()
        {
            return View("~/Views/custom_form1.cshtml");
        }

        [Route("custom_form2")]
        [HttpGet]
        public async Task<object> customForm2()
        {
            return View("~/Views/custom_form2.cshtml");
        }

        [Route("form/{id}")]
        [HttpGet]
        public async Task<object> get(int id)
        {
            var onlineForm = await _context.OnlineForms.FindAsync(id);
            var sections = await _context.OnlineFormSections.Where(s => s.OnlineFormId == id).ToListAsync();
            foreach (var section in sections)
            {
                var elements = await _context.OnlineFormElements.Where(s => s.OnlineFormSectionId == section.Id).ToListAsync();
                section.Elements = elements;
            }
            onlineForm.Sections = sections;
            return View("~/Views/onlineform_detail.cshtml", onlineForm);
        }

        [Route("form/submit")]
        [HttpPost]
        public async Task<object> SaveFormData(SubmitOnlineForm newData)
        {

            DateTime date = DateTime.Now;
            OnlineFormData onlineFormData = new OnlineFormData();
            onlineFormData.OnlineFormId = newData.OnlineFormId;           
            onlineFormData.CreatedAt = date;
            onlineFormData.UpdatedAt = date;
            _context.Add(onlineFormData);
            await _context.SaveChangesAsync();
            // var items = JsonSerializer.Deserialize<List<Item>>(newData.Items);
            var webconfigs = await _context.Webconfig.ToListAsync();
            var maxfilesize = webconfigs.Where(x => x.Item == "MaxFileSize").FirstOrDefault();
            string MaxFileSize = (maxfilesize != null) ? maxfilesize.Content : "";
            string path = Path.Combine("wwwroot/uploads/forms_data/", newData.OnlineFormId.ToString());
            if (!Directory.Exists(path))
                Directory.CreateDirectory(path);
            foreach (var item in newData.Items)
            {
                var cells = await _context.OnlineFormElements.ToListAsync();
                var cell = cells.Where(x => x.Id == int.Parse(item.Cell)).FirstOrDefault();
                if (cell.Type == "File")
                {
                    List<string> files_names = new List<string>();
                    OnlineFormDataDetail onlineFormDataDetail = new OnlineFormDataDetail();
                    onlineFormDataDetail.OnlineFormDataId = onlineFormData.Id;
                    onlineFormDataDetail.Key = item.Cell;
                    if (item.Files.Count()>0)
                    {
                        foreach (var file in item.Files) {
                            
                            string file_name = (int)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds + file.FileName;
                            var file_path = Path.Combine("wwwroot/uploads/forms_data/", newData.OnlineFormId.ToString(), file_name);
                            using (FileStream stream = new FileStream(file_path, FileMode.Create, FileAccess.Write))
                            {
                                await file.CopyToAsync(stream);
                            }
                            files_names.Add(file_name);
                        }
                        onlineFormDataDetail.Value = String.Join(",", files_names);
                    }
                   
                    onlineFormDataDetail.CreatedAt = date;
                    onlineFormDataDetail.UpdatedAt = date;
                    _context.Add(onlineFormDataDetail);
                }
                else {
                    OnlineFormDataDetail onlineFormDataDetail = new OnlineFormDataDetail();
                    onlineFormDataDetail.OnlineFormDataId = onlineFormData.Id;
                    onlineFormDataDetail.Key = item.Cell;
                    onlineFormDataDetail.Value = item.Value;
                    onlineFormDataDetail.CreatedAt = date;
                    onlineFormDataDetail.UpdatedAt = date;
                    _context.Add(onlineFormDataDetail);
                }
               
            }
           
            await _context.SaveChangesAsync();


            TempData["Message"] = "You has been submit the data successfully.";
            return RedirectToAction("Index", "onlineform");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }      
       
    }
}
