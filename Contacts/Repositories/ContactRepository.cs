using System;
using Contacts.Models;

namespace Contacts.Repositories {
    public static class ContactRepository {
        static List<Contact> contactsList;

        static ContactRepository() {
            contactsList = new() {
                new Contact() { FirstName = "John", Lastname = "Smith", PhoneNumber = "+994501234567",
                                Email = "john.smith@email.com", Website = "https://www.johnsmith.dev",
                                ProfilePicturePath = "~/img/1.jpg" },

                new Contact() { FirstName = "Emma", Lastname = "Johnson", PhoneNumber = "+994 51 654 98 21",
                                Email = "emma.johnson@email.com",
                                ProfilePicturePath = "~/img/2.jpg" },

                new Contact() { FirstName = "Michael", Lastname = "Brown", PhoneNumber = "+994 55 222 78 90",
                                Website = "https://www.michaelbrown.org",
                                ProfilePicturePath = "~/img/3.jpg" },

                new Contact() { FirstName = "Olivia", Lastname = "Davis", PhoneNumber = "+994 70 777 32 10",
                                Email = "olivia.davis@email.com", Website = "https://www.oliviadavis.com",
                                ProfilePicturePath = "~/img/4.jpg" },

                new Contact() { FirstName = "Daniel", Lastname = "Wilson", PhoneNumber = "077 999 11 22",
                                ProfilePicturePath = "~/img/5.jpg" },

                new Contact() { FirstName = "Sophia", Lastname = "Taylor", PhoneNumber = "+994 70 333 11 44",
                                Email = "sophia.taylor@email.com", Website = "https://www.sophiataylor.dev",
                                ProfilePicturePath = "~/img/6.jpg" }
            };
        }

        public static void AddContact(Contact contact)
            => contactsList.Add(contact);

        public static bool PhoneNumberExists(Contact contact)
            => contactsList.Exists(c => !c.ID.Equals(contact.ID) &&
                                   c.NormalizedPhone.Equals(contact.NormalizedPhone));

        public static bool EmailExists(Contact contact) {
            if (contact.Email == null)
                return false;

            return contactsList.Where(c => c.Email != null)
                               .ToList()
                               .Exists(c => !c.ID.Equals(contact.ID) &&
                                            c.Email.Equals(contact.Email));
        }

        public static List<Contact> GetContacts()
            => contactsList;

        public static List<Contact> FilterContacts(string searchTermn)
            => contactsList.Where(c => (c.FirstName +
                                        c.Lastname +
                                        c.PhoneNumber +
                                        c.Email +
                                        c.Website).ToLower()
                           .Contains(searchTermn.ToLower()))
                           .ToList();

        public static Contact GetContactById(int id)
            => contactsList.FirstOrDefault(c => c.ID.Equals(id));

        public static bool UpdateContact(Contact contact) {
            Contact? currentContact = GetContactById(contact.ID);

            if (currentContact == null)
                return false;

            currentContact.FirstName = contact.FirstName;
            currentContact.Lastname = contact.Lastname;
            currentContact.PhoneNumber = contact.PhoneNumber;
            currentContact.Email = contact.Email;
            currentContact.Website = contact.Website;
            currentContact.ProfilePicturePath = contact.ProfilePicturePath;

            return true;
        }

        public static bool DeleteContact(int id)
            => contactsList.Remove(GetContactById(id));
    }
}

