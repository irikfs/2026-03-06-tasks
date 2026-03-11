using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Contacts.Models;
using Contacts.Repositories;

namespace Contacts.Controllers;

public class ContactsController : Controller {
    

    public IActionResult ContactCards(string searchTerm) {
        var contacts = ContactRepository.GetContacts();

        if (!string.IsNullOrEmpty(searchTerm))
            contacts = ContactRepository.FilterContacts(searchTerm);

        ViewBag.SearchTerm = searchTerm;

        return View(contacts);
    }

    public IActionResult ContactInfo(int id) {
        Contact? contact = ContactRepository.GetContactById(id);

        if (contact == null)
            return RedirectToAction("ContactNotFound");

        return View(contact);
    }

    [HttpGet]
    public IActionResult AddContact() {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> AddContact(Contact contact) {
        if (ContactRepository.PhoneNumberExists(contact))
            ModelState.AddModelError("PhoneNumber", "A contact with this phone number already exists");

        if (ContactRepository.EmailExists(contact))
            ModelState.AddModelError("Email", "A contact with this email already exists.");

        if (!ModelState.IsValid)
            return View(contact);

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

    [HttpGet]
    public IActionResult EditContact(int id) {
        Contact? contact = ContactRepository.GetContacts().FirstOrDefault(c => c.ID.Equals(id));

        if (contact == null)
            return RedirectToAction("ContactNotFound");

        return View(contact);
    }

    [HttpPost]
    public async Task<IActionResult> EditContact(Contact contact) {
        if (ContactRepository.PhoneNumberExists(contact))
            ModelState.AddModelError("PhoneNumber", "A contact with this phone number already exists");

        if (ContactRepository.EmailExists(contact))
            ModelState.AddModelError("Email", "A contact with this email already exists.");

        if (!ModelState.IsValid) {
            return View(contact);
        }

        Contact existingContact = ContactRepository.GetContactById(contact.ID);
        if (contact.ProfilePicture != null) {
            string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img");
            string fileName = contact.ID.ToString() + Path.GetExtension(contact.ProfilePicture.FileName);
            string filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create)) {
                await contact.ProfilePicture.CopyToAsync(stream);
            }

            contact.ProfilePicturePath = "~/img/" + fileName;
        }
        else {
            contact.ProfilePicturePath = existingContact.ProfilePicturePath;
        }

        if (ContactRepository.UpdateContact(contact) == false)
            return RedirectToAction("ContactNotFound");

        return RedirectToAction("ContactInfo", "Contacts", new { id = contact.ID });
    }

    public IActionResult Delete(int id) {
        if (ContactRepository.DeleteContact(id) == false)
            return RedirectToAction("ContactNotFound");

        return RedirectToAction("ContactCards");
    }

    public IActionResult ContactNotFound() {
        return View();
    }
}


