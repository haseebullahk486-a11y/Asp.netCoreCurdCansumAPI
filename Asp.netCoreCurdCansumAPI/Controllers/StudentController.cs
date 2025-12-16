using Asp.netCoreCurdCansumAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace Asp.netCoreCurdCansumAPI.Controllers
{
    public class StudentController : Controller
    {
        private string url = "https://localhost:7085/api/Student/";
        private HttpClient client = new HttpClient();
        [HttpGet]
        public IActionResult Index()
        {
            List<Student> students = new List<Student>();
            HttpResponseMessage response = client.GetAsync(url).Result;
            if (response.IsSuccessStatusCode)
            {
                var result = response.Content.ReadAsStringAsync().Result;
                var data = JsonConvert.DeserializeObject<List<Student>>(result);
                if (data != null)
                {
                    students = data;
                }
            }
            return View(students);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Student std)
        {
            var data = JsonConvert.SerializeObject(std);
            StringContent content = new StringContent(data, Encoding.UTF8, "application/json");
            HttpResponseMessage response = await client.PostAsync(url, content);
            if (response.IsSuccessStatusCode)
            {
                TempData["Successfully"] = "Student added Successfully";
                return RedirectToAction("Index");
            }
            return View();
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            Student student = new Student();
            HttpResponseMessage response = client.GetAsync(url + id).Result;

            if (response.IsSuccessStatusCode)
            {
                string result = response.Content.ReadAsStringAsync().Result;
                var apiResponse = JsonConvert.DeserializeObject<ApiResponse>(result);

                if (apiResponse != null && apiResponse.Result != null)
                {
                    student = apiResponse.Result;
                }
            }
            return View(student);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(Student std)
        {
            var data = JsonConvert.SerializeObject(std);
            StringContent content = new StringContent(data, Encoding.UTF8, "application/json");
            HttpResponseMessage response = await client.PutAsync(url + std.ID, content);
            if (response.IsSuccessStatusCode)
            {
                TempData["Successfully"] = "Student Updated Successfully";
                return RedirectToAction("Index");
            }
            return View();
        }
        [HttpGet]
        public IActionResult Details(int id)
        {
            Student student = new Student();
            HttpResponseMessage response = client.GetAsync(url + id).Result;

            if (response.IsSuccessStatusCode)
            {
                string result = response.Content.ReadAsStringAsync().Result;
                var apiResponse = JsonConvert.DeserializeObject<ApiResponse>(result);

                if (apiResponse != null && apiResponse.Result != null)
                {
                    student = apiResponse.Result;
                }
            }
            return View(student);
        }
        [HttpGet]
        public IActionResult Delete(int id)
        {
            Student student = new Student();
            HttpResponseMessage response = client.GetAsync(url + id).Result;

            if (response.IsSuccessStatusCode)
            {
                string result = response.Content.ReadAsStringAsync().Result;
                var apiResponse = JsonConvert.DeserializeObject<ApiResponse>(result);

                if (apiResponse != null && apiResponse.Result != null)
                {
                    student = apiResponse.Result;
                }
            }
            return View(student);
        }
        [HttpPost]
        public IActionResult Delete(Student std)
        {
            HttpResponseMessage response = client.DeleteAsync(url + std.ID).Result;

            if (response.IsSuccessStatusCode)
            {
                TempData["Successfully"] = "Student Deleted Successfully";
                return RedirectToAction("Index");
            }
            return View();
        }

    }
}
