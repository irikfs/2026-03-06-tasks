using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Contacts.Models;
using Contacts.Repositories;

namespace Contacts.Controllers;

public class ContactsController : Controller {
    

    public IActionResult ContactCards() {
        return View(ContactRepository.GetContacts());
    }

    public IActionResult ContactInfo(int id) {
        Contact? contact = ContactRepository.GetContacts().FirstOrDefault(c => c.ID.Equals(id));

        if (contact == null)
            return RedirectToAction("ContactCards", ContactRepository.GetContacts());

        return View(contact);
    }

    [HttpGet]
    public IActionResult AddContact() {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> AddContact(Contact contact) {
        if (!ModelState.IsValid) {
            return View(contact);
        }

        if (contact.ProfilePicture != null) {
            string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img");
            string fileName = contact.ID.ToString() + Path.GetExtension(contact.ProfilePicture.FileName);
            string filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create)) {
                await contact.ProfilePicture.CopyToAsync(stream);
            }

            contact.ProfilePicturePath = "~/img/" + fileName;
        }

        ContactRepository.AddContact(contact);

        return RedirectToAction("ContactCards");
    }
}


