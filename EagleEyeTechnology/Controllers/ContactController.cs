using EagleEyeTechnology.Controllers;
using EagleEyeTechnology.DAO;
using EagleEyeTechnology.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; // ✅ Needed for async SaveChangesAsync
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConstructionCompanyWebsite.Controllers
{
    public class ContactController : BaseController
    {
        private readonly ApplicationDbContext _context;

        public ContactController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ✅ Load active contacts only
        public IActionResult Index()
        {
            List<Contact> cts = _context
                .Contacts
                .Where(x => x.IsActive == true)
                .ToList();

            return View(cts);
        }

        // ✅ Asynchronous Create method for faster response
        [HttpPost]
        public async Task<JsonResult> Create([FromBody] Contact con)
        {
            try
            {
                con.CreatedDate = DateTime.Now;
                con.IsActive = true;

                await _context.Contacts.AddAsync(con);     // ✅ Non-blocking
                await _context.SaveChangesAsync();          // ✅ Non-blocking DB save

                return Json(new { success = true, message = "Message sent successfully!" });
            }
            catch (Exception ex)
            {
                // ✅ Return JSON error without breaking UI
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }
    }
}
