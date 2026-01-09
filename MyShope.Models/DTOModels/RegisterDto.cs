using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyShope.Models.DTOModels
{
    public class RegisterDto
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string UserName { get; set; }
        [Required(ErrorMessage = "The Email is requried")] 
        [EmailAddress(ErrorMessage = "confrim email")] 
        [Display(Name = "Email Address")] 
        [MaxLength(256)]
        public string Email { get; set; }
        public string Password { get; set; }
        public string City { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }


    }
}
