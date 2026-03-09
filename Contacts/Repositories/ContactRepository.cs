using System;
using Contacts.Models;

namespace Contacts.Repositories {
    public static class ContactRepository {
        static List<Contact> contactsList;

        static ContactRepository() {
            contactsList = new() {
                new Contact() { FirstName = "John", Lastname = "Smith", PhoneNumber = "+1 555 123 456",
                                Email = "john.smith@email.com", Website = "www.johnsmith.dev",
                                ProfilePicturePath = "~/img/1.jpg" },
                new Contact() { FirstName = "Emma", Lastname = "Johnson", PhoneNumber = "+1 555 654 982",
                                Email = "emma.johnson@email.com", ProfilePicturePath = "~/img/2.jpg" },
                new Contact() { FirstName = "Michael", Lastname = "Brown", PhoneNumber = "+1 555 222 789",
                                Website = "www.michaelbrown.org", ProfilePicturePath = "~/img/3.jpg" },
                new Contact() { FirstName = "Olivia", Lastname = "Davis", PhoneNumber = "+1 555 777 321",
                                Email = "olivia.davis@email.com", Website = "www.oliviadavis.com",
                                ProfilePicturePath = "~/img/4.jpg" },
                new Contact() { FirstName = "Daniel", Lastname = "Wilson", PhoneNumber = "+1 555 999 111",
                                ProfilePicturePath = "~/img/5.jpg" },
                new Contact() { FirstName = "Sophia", Lastname = "Taylor", PhoneNumber = "sophia.taylor@email.com",
                                Email = "john.smith@email.com", Website = "www.johnsmith.dev", ProfilePicturePath = "~/img/6.jpg" }
            };
        }

        public static void AddContact(Contact contact)
            => contactsList.Add(contact);

        public static List<Contact> GetContacts()
            => contactsList;
    }
}

