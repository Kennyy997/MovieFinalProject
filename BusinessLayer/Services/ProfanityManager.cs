using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mailing;
using MovieFinalProject.BusinessLogicLayer.Services.Contracts;
using MovieFinalProject.DataAccessLayer;
using MovieFinalProject.DataContext.Entities;

namespace MovieFinalProject.BusinessLogicLayer.Services
{
    public class ProfanityManager : IProfanityService
    {
        private readonly AppDbContext _db;
        private readonly IMailService _mailService;

        // sadə söyüş siyahısı (istəsən DB-dən də oxuda bilərsən)
        private readonly List<string> _badWords = new() { "soyush1", "soyush2", "soyush3" };

        public ProfanityManager(AppDbContext db, IMailService mailService)
        {
            _db = db;
            _mailService = mailService;
        }

        public async Task<bool> CheckProfanityAsync(AppUser user, string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return true;

            bool containsBadWord = _badWords.Any(w => text.Contains(w, StringComparison.OrdinalIgnoreCase));

            if (!containsBadWord)
                return true;

            // Warning artır
            user.WarningCount++;
            await _db.SaveChangesAsync();

            if (user.WarningCount < 3)
            {
                 _mailService.SendMail(new Mail
                {
                    ToEmail = user.Email,
                    ToFullName = user.FullName,
                    Subject = "Profanity Warning",
                    TextBody = $"Uyğun olmayan söz işlətmisiniz. Hal-hazırda {user.WarningCount} xəbərdarlığınız var."
                });
            }
            else
            {
                // 3-cü dəfə → banla
                user.IsBanned = true;
                user.BanEndDate = DateTime.UtcNow.AddDays(7);
                await _db.SaveChangesAsync();

                 _mailService.SendMail(new Mail
                {
                    ToEmail = user.Email,
                    ToFullName = user.FullName,
                    Subject = "Account Banned",
                    TextBody = "Siz 3 dəfə uyğun olmayan söz işlətmisiniz. Hesabınız 1 həftəlik ban olundu."
                });
            }

            return false;
        }
    }
}