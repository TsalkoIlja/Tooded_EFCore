using System;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Text;

namespace Tooded_EFCore;

public class GmailSaatja : IEmailSaatja
{
    public void Saada(
        string saaja,
        string teema,
        string sisu,
        string manusFail)
    {
        string? gmail =
            Environment.GetEnvironmentVariable("GMAIL_ADDRESS");

        string? parool =
            Environment.GetEnvironmentVariable("GMAIL_APP_PASSWORD");

        if (string.IsNullOrWhiteSpace(gmail) ||
            string.IsNullOrWhiteSpace(parool))
        {
            throw new InvalidOperationException(
                "Gmaili seaded puuduvad!");
        }

        using var kiri = new MailMessage(
            gmail, saaja, teema, sisu);

        kiri.SubjectEncoding = Encoding.UTF8;
        kiri.BodyEncoding = Encoding.UTF8;

        kiri.Attachments.Add(new Attachment(manusFail));

        using var smtp = new SmtpClient("smtp.gmail.com", 587)
        {
            Credentials = new NetworkCredential(
                gmail, parool.Replace(" ", "")),
            EnableSsl = true,
            Timeout = 15000
        };

        smtp.Send(kiri);
    }
}
