using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;



namespace Registraction_MVC.Models
{
    public class Registration
    {
        [Required(ErrorMessage = "First Name is Required")]
        public string Firstname { get; set; }

        [Required(ErrorMessage = "Last Name is Required")]
        public string Lastname { get; set; }

        [Required(ErrorMessage = "Password is Required")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required(ErrorMessage = "Confirm Password is Required")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        public string ConfirmPassword { get; set; }

        [Required(ErrorMessage = "Email is Required")]
        [EmailAddress(ErrorMessage = "Enter a valid Email")]
        public string Email { get; set; }
    }
}
