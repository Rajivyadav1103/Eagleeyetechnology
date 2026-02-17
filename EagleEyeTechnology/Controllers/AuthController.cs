
using EagleEyeTechnology.DAO;
using EagleEyeTechnology.Models;
using EagleEyeTechnology.Models.ViewModel;
using EagleEyeTechnology.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;


namespace ConstructionCompanyWebsite.Controllers
{
    public class AuthController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly EmailService _emailService;
        private readonly string _adminEmail;

        public AuthController(ApplicationDbContext context, EmailService emailService, IConfiguration config)
        {
            _context = context;
            _emailService = emailService;
            _adminEmail = config["EmailSettings:SenderEmail"]; // read admin email from appsettings
        }

        // GET: Login
        [HttpGet]
        public IActionResult Login()
        {
            var userId = HttpContext.Session.GetString("USER_ID");
            if (!string.IsNullOrEmpty(userId))
                return RedirectToAction("AdminDashboard", "Admin");

            return View();
        }

        // POST: Login
        [HttpPost]
        public IActionResult Login(LoginVM vm)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Error = "Invalid input!";
                return View(vm);
            }

            var user = _context.Users.FirstOrDefault(u => u.IsActive && u.UserName == vm.Username);
            if (user == null || user.Password != vm.Password) // In production, compare hashed passwords
            {
                ViewBag.Error = "Invalid Username or Password!";
                return View(vm);
            }

            HttpContext.Session.SetString("USER_ID", user.UserID.ToString());
            return RedirectToAction("AdminDashboard", "Admin");
        }

        // GET: Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Remove("USER_ID");
            return RedirectToAction("Login");
        }

        // GET: Forgot Password
        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        // POST: Forgot Password
        [HttpPost]
        public async Task<IActionResult> ForgotPassword(string email)
        {
            if (string.IsNullOrEmpty(email) || email != _adminEmail)
            {
                ViewBag.Error = "Invalid email!";
                return View();
            }

            // Generate token
            var token = Guid.NewGuid().ToString();
            var expiry = DateTime.Now.AddMinutes(2); // Token expires in 2 minutes

            var resetToken = new PasswordResetToken
            {
                Token = token,
                Expiry = expiry,
                UserEmail = email,
                IsUsed = false
            };

            _context.PasswordResetTokens.Add(resetToken);
            _context.SaveChanges();

            // Send email with reset link
            string resetLink = Url.Action("ResetPassword", "Auth", new { token = token }, Request.Scheme);
            string subject = "Reset Your Password";
            string body = $@"
                <h3>Password Reset Request</h3>
                <p>Click the link below to reset your password. The link will expire in 2 minutes.</p>
                <a href='{resetLink}'>{resetLink}</a>";

            await _emailService.SendEmailAsync(email, subject, body);

            ViewBag.Message = "Password reset link has been sent to your email.";
            return View();
        }

        // GET: Reset Password
        [HttpGet]
        public IActionResult ResetPassword(string token)
        {
            var tokenEntry = _context.PasswordResetTokens.FirstOrDefault(t => t.Token == token && !t.IsUsed);
            if (tokenEntry == null || tokenEntry.Expiry < DateTime.Now)
                return Content("Invalid or expired token.");

            ViewBag.Token = token;
            return View();
        }

        // POST: Reset Password
        [HttpPost]
        public IActionResult ResetPassword(string token, string newPassword, string confirmPassword)
        {
            if (newPassword != confirmPassword)
            {
                ViewBag.Error = "Passwords do not match.";
                ViewBag.Token = token;
                return View();
            }

            var tokenEntry = _context.PasswordResetTokens.FirstOrDefault(t => t.Token == token && !t.IsUsed);
            if (tokenEntry == null || tokenEntry.Expiry < DateTime.Now)
                return Content("Invalid or expired token.");

            var user = _context.Users.FirstOrDefault(u => u.Email == tokenEntry.UserEmail);
            if (user == null)
                return Content("User not found.");

            user.Password = newPassword; // ⚠️ Use hashing in production
            tokenEntry.IsUsed = true;

            _context.SaveChanges();

            return Content("Password successfully updated!");
        }
    }
}

//heree 
