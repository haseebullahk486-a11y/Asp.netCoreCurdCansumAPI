using Asp.netCoreCurdCansumAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace Asp.netCoreCurdCansumAPI.Controllers
{
    public class LoginController : Controller
    {
        
        private HttpClient client = new HttpClient();
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost("Register")]
        public async Task<IActionResult> Register(Account user)
        {
            string url = "https://localhost:7085/api/Student/Register";
            var data = JsonConvert.SerializeObject(user);
            StringContent content = new StringContent(data, Encoding.UTF8, "application/json");
            HttpResponseMessage response = await client.PostAsync(url, content);
            if (response.IsSuccessStatusCode)
            {
                TempData["Successfully"] = "Register User Successfully";
                return RedirectToAction("Login", "Login");
            }
            return View();
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginDto login)
        {
            string url = "https://localhost:7085/api/Student/Login";
            var data = JsonConvert.SerializeObject(login);
            StringContent content = new StringContent(data, Encoding.UTF8, "application/json");
            HttpResponseMessage response = await client.PostAsync(url, content);
            if (response.IsSuccessStatusCode)
            {
                TempData["Successfully"] = "Login User Successfully";
                return RedirectToAction("Index","Home");
            }
            return View();
        }
        public IActionResult Logout()
        {
            return RedirectToAction("Login", "Login"); 
        }
    }
}
