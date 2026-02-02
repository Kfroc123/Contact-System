using Azure.Core;
using KennyContact.Context;
using KennyContact.Interface.Service;
using KennyContact.Models;
using KennyContact.Models.DTOs;
using KennyContact.Models.DTOs.Contacts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KennyContact.Controllers
{
    public class ContactsController : Controller
    {
        private readonly IContactService _contactServices;

        public ContactsController(IContactService contactServices)
        {
            _contactServices = contactServices;
        }

 
        public async Task<IActionResult> Index(string searchString)
        {
          
            var allContact = await _contactServices.GetAllContactAsync();
            if (!String.IsNullOrEmpty(searchString))
            {
                allContact.Data = allContact.Data.Where(n => n.Name.Contains(searchString, StringComparison.OrdinalIgnoreCase))
                   .ToList();
                return View(allContact);
            }
            if (allContact == null)
            {
                ViewBag.Message = "No data found";
            }

            return View(allContact);

        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateContactRequestModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
           
          
            await _contactServices.AddContact(model);


            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {

            var contact = await _contactServices.GetContact(id);

            // var response = new BaseResponse<UpdateNoteRequestModel>
            // {
            //     Data = new UpdateNoteRequestModel
            //     {
            //         Tittle = note.Data.Tittle,
            //         Content = note.Data.Content
            //     },
            //     Message = note.Message,
            //     Status = note.Status
            // };
            if (contact is null) return NotFound();
            return View(contact);


        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateContactRequestModel model)
        {
            await _contactServices.UpdateContact(id, model);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var dept = await _contactServices.GetContactById(id);
            if (!dept.Status) return NotFound();

            return View(dept);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _contactServices.DeleteContact(id);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Details(int id)
        {
            var department = await _contactServices.GetContactById(id);
            if (department == null)
            {
                throw new Exception("Request not found!");
            }

            return View(department);
        }
    }
}
