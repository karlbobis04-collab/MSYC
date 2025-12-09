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
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
//using System.Security.Claims;

namespace MYSC.Controllers.admin
{
    public class profileController : Controller
    {
        private readonly CompanyDBContext _context;
        private readonly IConfiguration _config;
        private readonly ITokenService _tokenService;
        public profileController(CompanyDBContext context, IConfiguration config, ITokenService tokenService)
        {
            _context = context;
            _config = config;
            _tokenService = tokenService;
        }

/*        [Authorize]
*/       
        [Route("admin/profile")]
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
            var userId = User.FindFirstValue(ClaimTypes.Sid);
            User user = await _context.Users.FindAsync(int.Parse(userId));
            return View("~/Views/admin/profile/index.cshtml", user);
        }

        /* [Authorize]*/
        [Route("admin/profile/update")]
        [HttpPost]
        public async Task<IActionResult> Update(User userData)
        {            
            var userId = User.FindFirstValue(ClaimTypes.Sid);
            User user = await _context.Users.FindAsync(int.Parse(userId));
            user.Name = userData.Name;
            user.Email = userData.Email;
            _context.Update(user);
            await _context.SaveChangesAsync();
            TempData["status"] = "1";
            TempData["message"] = "Your Profile updated successfully!.";
            return (RedirectToAction("Index"));
        }
        [Route("admin/profile/changePass")]
        [HttpPost]
        public async Task<object> changePass([Bind("OldPassword, NewPassword, ConfirmPassword")] PassChange passData)
        {
            object data = null;
            var userId = User.FindFirstValue(ClaimTypes.Sid);
            User user = await _context.Users.FindAsync(int.Parse(userId));
            if (passData.ConfirmPassword == passData.NewPassword)
            {
                if (user.Password == passData.OldPassword)
                {
                    user.Password = passData.NewPassword;
                    _context.Update(user);
                    await _context.SaveChangesAsync();
                    data = new
                    {
                        status = 1,
                        message = "New password updated successfully!"
                    };
                }
                else
                {
                    data = new
                    {
                        status = 0,
                        message = "Old Password isn't correct."
                    };
                }
            }
            else
            {
                data = new
                {
                    status = 0,
                    message = "You have to confirm New password."
                };
            }
                  
            return data;
        }
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }      
       
    }
}
