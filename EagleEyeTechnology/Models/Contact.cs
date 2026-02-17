using System.ComponentModel.DataAnnotations;

namespace EagleEyeTechnology.Models
{
    public class Contact
    {
        [Key]
        public int ContactId { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }


        public string PhoneNumber { get; set; }

        public string Email { get; set; }
        public string Message { get; set; }

        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;


    }
}
