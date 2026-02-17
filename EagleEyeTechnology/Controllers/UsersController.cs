
using EagleEyeTechnology.Models.ViewModel;
using EagleEyeTechnology.DAO;
using EagleEyeTechnology.Models;
using Microsoft.AspNetCore.Mvc;

namespace EagleEyeTechnology.Controllers
{
    public class UsersController : Controller
    {
        ApplicationDbContext _context;

        public UsersController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult AddUser(int? id)
        {
            return View();
        }

        public IActionResult Userdetails()
        {
            return View();

        }




        [HttpGet]
        public JsonResult add_user(int? id, string username, string fullname, string password, string email, DateTime validdate, string number)
        {

            if (id == null || id == 0)
            {

                Users newuser = new Users();

                newuser.Email = email;
                newuser.FullName = fullname;
                newuser.Password = password;
                newuser.UserName = username;
                newuser.Validto = validdate;
                newuser.Validfrom = DateTime.Now;
                newuser.MobileNumber = number;
                newuser.IsActive = true;


                _context.Users.Add(newuser);
                _context.SaveChanges();

                return Json(new
                {

                    success = true,
                    message = "the data is added successfully"

                });

            }
            else
            {
                Users onedata = _context.Users.Where(x => x.UserID == id).FirstOrDefault();

                onedata.FullName = fullname;
                onedata.UserName = username;
                onedata.Password = password;
                onedata.Email = email;
                onedata.Validto = validdate;

                onedata.MobileNumber = number;

                _context.SaveChanges();

                return Json(new
                {
                    success = true,
                    message = "task updated successfully"
                });

            }


        }

        public JsonResult edit_req(int ID)
        {
            Users itemdata = _context.Users.Where(x => x.UserID == ID).FirstOrDefault();

            if (itemdata == null)
            {
                return Json(new
                {
                    success = false,
                    message = "data not found"
                });
            }
            else
            {
                return Json(new
                {
                    success = true,
                    message = "found data",
                    data = itemdata

                });
            }
        }

        public JsonResult view_data(string name, string email)
        {

            List<Users> users = _context.Users.Where(x => x.IsActive == true &&
                           (string.IsNullOrEmpty(name) || x.FullName.Contains(name)) &&
                           (string.IsNullOrEmpty(email) || x.Email.Contains(email))).ToList();
            return Json(users);

        }



        public JsonResult delete_data(int id)
        {
            Users itemdata = _context.Users.Where(x => x.UserID == id).FirstOrDefault();

            if (itemdata == null)
            {
                return Json(new
                {
                    success = false,
                    message = "not found",


                });
            }
            else
            {

                // _context.PostGroup.Remove(itemdata); //  Hard delete
                // _context.SaveChanges();

                itemdata.IsActive = false;

                _context.SaveChanges();

                return Json(new
                {
                    success = true,
                    message = "data soft deleted",


                });
            }

        }

    }
}
