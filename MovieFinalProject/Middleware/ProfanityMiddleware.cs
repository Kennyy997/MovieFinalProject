using System.Text;
using Mailing;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MovieFinalProject.BusinessLogicLayer;
using MovieFinalProject.BusinessLogicLayer.Services.Contracts;
using MovieFinalProject.DataAccessLayer;
using MovieFinalProject.DataContext;
using MovieFinalProject.DataContext.Entities;

public class CommentProfanityMiddleware
{
    private readonly RequestDelegate _next;

    public CommentProfanityMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context,
                                  AppDbContext db,
                                  IProfanityService profanityService,
                                  IMailService mailService)
    {
        if (context.Request.Path.StartsWithSegments("/comments") &&
            context.Request.Method == HttpMethods.Post)
        {
            context.Request.EnableBuffering();
            using var reader = new StreamReader(context.Request.Body, Encoding.UTF8, leaveOpen: true);
            string body = await reader.ReadToEndAsync();
            context.Request.Body.Position = 0;

            var commentText = ExtractCommentText(body);

            if (!string.IsNullOrEmpty(commentText))
            {
                int userId = int.Parse(context.User.FindFirst("Id")?.Value ?? "0");
                var user = await db.Users.FirstOrDefaultAsync(u => u.Id == userId.ToString());

                if (user != null)
                {
                    bool isClean = await profanityService.CheckProfanityAsync(user, commentText);

                    if (!isClean)
                    {
                        var lastComment = await db.Reviews
                            .OrderByDescending(c => c.Id)
                            .FirstOrDefaultAsync(c => c.AppUserId == user.Id);

                        if (lastComment != null)
                        {
                            db.Reviews.Remove(lastComment);
                            await db.SaveChangesAsync();
                        }

                        if (user.WarningCount < 3)
                        {
                            mailService.SendMail(new Mail
                            {
                                ToEmail = user.Email,
                                ToFullName = user.FullName,
                                Subject = "Profanity Warning",
                                TextBody = $"Siz uyğun olmayan söz işlətmisiniz. Hal-hazırda {user.WarningCount} xəbərdarlığınız var."
                            });
                        }
                        else
                        {
                            user.IsBanned = true;
                            user.BanEndDate = DateTime.UtcNow.AddDays(7);
                            await db.SaveChangesAsync();

                            mailService.SendMail(new Mail
                            {
                                ToEmail = user.Email,
                                ToFullName = user.FullName,
                                Subject = "Account Banned",
                                TextBody = "Siz 3 dəfə uyğun olmayan söz işlətmisiniz. Hesabınız 7 gunluk ban olundu."
                            });
                        }

                        context.Response.StatusCode = StatusCodes.Status400BadRequest;
                        await context.Response.WriteAsync("Commentdə uyğun olmayan söz tapıldı  Xəbərdarlıq göndərildi.");
                        return;
                    }
                }
            }
        }

        await _next(context);
    }

    private string ExtractCommentText(string body)
    {
        var marker = "\"comment\":\"";
        int start = body.IndexOf(marker);
        if (start == -1) return string.Empty;
        start += marker.Length;
        int end = body.IndexOf("\"", start);
        if (end == -1) return string.Empty;
        return body.Substring(start, end - start);
    }
}
