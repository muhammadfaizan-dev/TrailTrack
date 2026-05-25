using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;
namespace TrailTrack.Services
{
    public class EmailService
    {
        private readonly IConfiguration _config;
        public EmailService(IConfiguration config)
        {
            _config = config;
        }
        public async Task SendVerificationCodeAsync(string toEmail, string userName, string code)
        {
            var settings = _config.GetSection("EmailSettings");
            string smtpHost = settings["SmtpHost"]!;
            int smtpPort = int.Parse(settings["SmtpPort"]!);
            string senderEmail = settings["SenderEmail"]!;
            string senderName = settings["SenderName"]!;
            string password = settings["Password"]!;

            string body = $@"
<!DOCTYPE html>
<html>
<body style='font-family:Arial,sans-serif;background:#f4f4f4;padding:20px;'>
  <div style='max-width:500px;margin:0 auto;background:#fff;border-radius:10px;
              padding:32px;box-shadow:0 2px 10px rgba(0,0,0,0.1);'>
    <div style='text-align:center;margin-bottom:24px;'>
      <h2 style='color:#1565c0;margin:0;'>🚂 TrailTrack</h2>
      <p style='color:#666;margin:4px 0;'>Pakistan Railway Booking System</p>
    </div>
    <h3 style='color:#333;'>Email Verification</h3>
    <p style='color:#555;'>Hello <strong>{userName}</strong>,</p>
    <p style='color:#555;'>
      Use the following verification code to complete your account registration:
    </p>
    <div style='background:#f0f7ff;border:2px solid #1565c0;border-radius:10px;
                text-align:center;padding:20px;margin:24px 0;'>
      <p style='margin:0;color:#666;font-size:13px;'>Verification Code</p>
      <h1 style='margin:8px 0;color:#1565c0;font-size:40px;letter-spacing:10px;'>
        {code}
      </h1>
      <p style='margin:0;color:#999;font-size:12px;'>
        ⏰ This code will expire in 10 minutes
      </p>
    </div>
    <p style='color:#555;font-size:13px;'>
      If you did not request this, please ignore this email.
    </p>
    <hr style='border:none;border-top:1px solid #eee;margin:24px 0;'/>
    <p style='color:#999;font-size:12px;text-align:center;'>
      TrailTrack — Pakistan's Modern Railway Booking System
    </p>
  </div>
</body>
</html>";

            using var client = new SmtpClient(smtpHost, smtpPort)
            {
                Credentials = new NetworkCredential(senderEmail, password),
                EnableSsl = true,
                DeliveryMethod = SmtpDeliveryMethod.Network
            };
            using var message = new MailMessage
            {
                From = new MailAddress(senderEmail, senderName),
                Subject = $"TrailTrack — Verification Code: {code}",
                Body = body,
                IsBodyHtml = true
            };
            message.To.Add(toEmail);
            await client.SendMailAsync(message);
        }
    }
}