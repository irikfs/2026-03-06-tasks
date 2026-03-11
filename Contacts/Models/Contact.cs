using System;
using System.ComponentModel.DataAnnotations;
using System.Numerics;
using System.Text.RegularExpressions;

namespace Contacts.Models {
    public class Contact {
        static int _id = 1;
        const string _phonePattern = @"^(?:\+994[\s-]?0?|0)?(50|51|55|70|77|99)[\s-]?\d{3}[\s-]?\d{2}[\s-]?\d{2}$";

        public int ID { get; set; }

        public string? ProfilePicturePath { get; set; }
        public IFormFile? ProfilePicture { get; set; }

        [Required(ErrorMessage = "First name is required")]
        [RegularExpression(@"^[A-Za-z][A-Za-z'-]{1,20}$", ErrorMessage = "Name can only have characters")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Last name is required")]
        [RegularExpression(@"^[A-Za-z][A-Za-z'-]{1,20}$", ErrorMessage = "Name can only have characters")]
        public string Lastname { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        [RegularExpression(_phonePattern, ErrorMessage = "Invalid phone number")]
        public string PhoneNumber { get; set; }

        public string NormalizedPhone {
            get {
                if (string.IsNullOrWhiteSpace(PhoneNumber))
                    return null;

                // Remove spaces and dashes
                var digits = Regex.Replace(PhoneNumber, @"[\s-]", "");

                // Remove + if present
                if (digits.StartsWith("+"))
                    digits = digits.Substring(1);

                // Handle country code
                if (digits.StartsWith("994"))
                    digits = digits.Substring(3);

                // Remove trunk prefix
                if (digits.StartsWith("0"))
                    digits = digits.Substring(1);

                // Must now be 9 digits (AZ mobile format)
                if (!Regex.IsMatch(digits, @"^\d{9}$"))
                    return null;

                return "+994" + digits;
            }
        }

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

