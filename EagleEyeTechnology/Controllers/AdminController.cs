using Azure;


using EagleEyeTechnology.Models;
using EagleEyeTechnology.Controllers;
using EagleEyeTechnology.DAO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Collections.Generic;
using System.Linq;

namespace EagleEyeTechnology.Controllers
{
    public class AdminController : BaseController
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Prevent caching for security
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
            Response.Headers["Pragma"] = "no-cache";
            Response.Headers["Expires"] = "0";

            base.OnActionExecuting(context);
        }

        // Admin dashboard
        public IActionResult AdminDashboard()
        {
            // Load only active contacts safely
            List<Contact> activeContacts = _context.Contacts
                                                   .Where(c => c.IsActive)
                                                   .ToList();

            return View(activeContacts);
        }
    }

}

