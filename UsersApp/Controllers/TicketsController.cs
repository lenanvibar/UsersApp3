using System.Net;
using System.Net.Sockets;
using System.Reflection.Metadata.Ecma335;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing.Constraints;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using UsersApp.Data;
using UsersApp.Models;



namespace UsersApp.Controllers
{
    public class TicketsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public TicketsController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public IActionResult Create()
        {
            return View();

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Ticket ticket, IFormFile file)
        {
            if (ModelState.IsValid)
            {
                string uploads = Path.Combine(_environment.WebRootPath, "uploads");

                if (!Directory.Exists(uploads))
                {
                    Directory.CreateDirectory(uploads);
                }
                if (file != null && file.Length > 0)
                {
                    var originalFileName = Path.GetFileNameWithoutExtension(file.FileName);
                    var extension = Path.GetExtension(file.FileName);
                    var safeFileName = originalFileName.Replace(" ", "_") + "_" + Guid.NewGuid() + extension;

                    // Create file path safely
                    var filePath = Path.Combine(uploads, safeFileName);

                    // Save file
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }



                    ticket.FilePath = "/uploads/" + safeFileName;



                }

                _context.Tickets.Add(ticket);
                await _context.SaveChangesAsync();

                return RedirectToAction("Index", "Tickets");
            }
            return View(ticket);

        }

        public IActionResult Index()
        {
            var tickets = _context.Tickets.ToList();
            return View(tickets);
        
        }

        public IActionResult Delete(int id)
        {
            var ticket = _context.Tickets.FirstOrDefault(t => t.Id == id);

            if (ticket == null)
                return NotFound();

            // Delete the file if present
            if (!string.IsNullOrEmpty(ticket.FilePath))
            {
                var fullPath = Path.Combine(_environment.WebRootPath, ticket.FilePath.TrimStart('/'));

                if (System.IO.File.Exists(fullPath))
                    System.IO.File.Delete(fullPath);
            }

            // Delete DB record
            _context.Tickets.Remove(ticket);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var ticket = await _context.Tickets.FindAsync(id);

            if (ticket == null)
                return NotFound();

            return View(ticket);
        }
            
                [HttpPost]
                [ValidateAntiForgeryToken]
                public async Task<IActionResult> Edit(Ticket ticket)
                {
                    if (!ModelState.IsValid)
                        return View(ticket);
            var existingTicket = await _context.Tickets.FindAsync(ticket.Id);

            if (existingTicket == null)
                return NotFound();

            // update fields
            existingTicket.TicketTo = ticket.TicketTo;
            existingTicket.Contact = ticket.Contact;
            existingTicket.Summary = ticket.Summary;
            existingTicket.Description = ticket.Description;
            existingTicket.AssignedTo = ticket.AssignedTo;
            existingTicket.Priority = ticket.Priority;
            existingTicket.Category = ticket.Category;
            existingTicket.Location = ticket.Location;

           

           
                    await _context.SaveChangesAsync();

                    return RedirectToAction("Index", "Tickets");
        }


    }
     

}



