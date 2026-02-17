using EagleEyeTechnology.Services;
using EagleEyeTechnology.DAO;
using EagleEyeTechnology.Models;

using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace EagleEyeTechnology.Controllers
{
    public class HomeController : Controller
    {

        private readonly ApplicationDbContext _context;
        private readonly EmailService _emailService; // ? Inject email service

        public HomeController(ApplicationDbContext context, EmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Contact()
        {
           
            return View();
        }

        [HttpPost]
        public async Task<JsonResult> Create([FromBody] Contact con)
        {
            try
            {
                if (con == null)
                    return Json(new { success = false, message = "Invalid data received." });

                con.CreatedDate = DateTime.Now;
                con.IsActive = true;

                _context.Contacts.Add(con);
                _context.SaveChanges();

                // ? Send Thank You Email
                string subject = "Thank You for Contacting Us!";
                string body = $@"
                    <h3>Hi {con.FirstName},</h3>
                    <p>Thank you for reaching out to us. We’ve received your message:</p>
                    
                    <p>We’ll get back to you soon.</p>
                    <p><b>Best regards,<br> EagleEye Technology</b></p>";

                await _emailService.SendEmailAsync(con.Email, subject, body);

                return Json(new { success = true, message = " Your Message Send Successfully......!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }




        public IActionResult Products()
        {
            return View();
        }

        public IActionResult DetailView(string id)
        {
            // Example product (later you can fetch from database)
            ViewData["ProductId"] = id;
            return View();

        }


        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
