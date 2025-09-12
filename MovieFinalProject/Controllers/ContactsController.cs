using Mailing;
using Microsoft.AspNetCore.Mvc;
using MovieFinalProject.DataAccessLayer;
using MovieFinalProject.DataAccessLayer.Entities;

namespace MovieFinalProject.Controllers
{
    public class ContactsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IMailService _mailService;

        public ContactsController(AppDbContext context, IMailService mailService)
        {
            _context = context;
            _mailService = mailService;
        }

        public IActionResult Index() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SentMessage(Contact model)
        {
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login", "Account");
            }

            if (!ModelState.IsValid)
                return View("Index", model);

            _context.Contacts.Add(model);
            await _context.SaveChangesAsync();

            var mail = new Mail
            {
                ToEmail = model.Email,
                Subject = "Mesajınız uğurla göndərildi",
                TextBody = $"Salam {model.Name},\n\n" +
                           $"\"{model.Subject}\" başlıqlı mesajınız uğurla göndərildi. Tezliklə sizinlə əlaqə saxlayacağıq.\n\n" +
                           $"Hörmətlə,\n HotFlix komandası"
            };
            _mailService.SendMail(mail);

            TempData["SuccessMessage"] = "Your message has been sent successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}
