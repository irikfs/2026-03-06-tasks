using System;
using System.ComponentModel.DataAnnotations;

namespace Contacts.Models {
    public class Contact {
        static int _id = 1;

        public int ID { get; set; }

        public string? ProfilePicturePath { get; set; }
        public IFormFile ProfilePicture { get; set; }

        [Required(ErrorMessage = "First name is required")]
        [RegularExpression(@"^[A-Za-z][A-Za-z'-]{1,20}$", ErrorMessage = "Name can only have characters")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Last name is required")]
        [RegularExpression(@"^[A-Za-z][A-Za-z'-]{1,20}$", ErrorMessage = "Name can only have characters")]
        public string Lastname { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        [Phone(ErrorMessage = "Invalid phone number")]
        public string PhoneNumber { get; set; }

        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string? Email { get; set; }

        [Url(ErrorMessage = "Invalid website URL")]
        public string? Website { get; set; }

        public Contact() {
            ID = _id++;
        }

        public Contact(string firstName,
                       string lastName,
                       string phoneNumber,
                       string? profilePicturePath = null,
                       string? email = null,
                       string? website = null) {
            ID = _id++;
            ProfilePicturePath = profilePicturePath;
            FirstName = firstName;
            Lastname = lastName;
            PhoneNumber = phoneNumber;
            Email = email;
            Website = website;
        }
    }
}

