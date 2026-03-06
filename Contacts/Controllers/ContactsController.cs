using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Contacts.Models;

namespace Contacts.Controllers;

public class ContactsController : Controller {
    List<Contact> contactsList;

    public ContactsController() {
        contactsList = new() {
            new Contact() { ID = 1, FirstName = "John", Lastname = "Smith", PhoneNumber = "+1 555 123 456",
                            Email = "john.smith@email.com", Website = "www.johnsmith.dev" },
            new Contact() { ID = 2, FirstName = "Emma", Lastname = "Johnson", PhoneNumber = "+1 555 654 982",
                            Email = "emma.johnson@email.com" },
            new Contact() { ID = 3, FirstName = "Michael", Lastname = "Brown", PhoneNumber = "+1 555 222 789",
                            Website = "www.michaelbrown.org" },
            new Contact() { ID = 4, FirstName = "Olivia", Lastname = "Davis", PhoneNumber = "+1 555 777 321",
                            Email = "olivia.davis@email.com", Website = "www.oliviadavis.com" },
            new Contact() { ID = 5, FirstName = "Daniel", Lastname = "Wilson", PhoneNumber = "+1 555 999 111"},
            new Contact() { ID = 6, FirstName = "Sophia", Lastname = "Taylor", PhoneNumber = "sophia.taylor@email.com",
                            Email = "john.smith@email.com", Website = "www.johnsmith.dev" }
        };
    }

    public IActionResult ContactCards() {
        return View(contactsList);
    }

    public IActionResult ContactInfo(int id) {
        Contact? contact = contactsList.FirstOrDefault(c => c.ID.Equals(id));

        if (contact == null)
            return RedirectToAction("ContactCards", contactsList);

        return View(contact);
    }
}


