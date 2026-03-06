using System;
namespace Contacts.Models {
    public class Contact {
        static int _id = 1;

        public int ID { get; set; }
        public string FirstName { get; set; }
        public string Lastname { get; set; }
        public string PhoneNumber { get; set; }
        public string? Email { get; set; } = null;
        public string? Website { get; set; } = null;

        public Contact() {
            ID = _id++;
        }
    }
}

