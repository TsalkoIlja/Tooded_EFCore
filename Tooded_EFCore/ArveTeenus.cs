using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Net.Mail;

namespace Tooded_EFCore;

public class ArveTeenus
{
    private readonly IEmailSaatja _saatja;

    public ArveTeenus(IEmailSaatja saatja)
    {
        _saatja = saatja;
    }

    // Tagastab veateate või null, kui saatmine õnnestus.
    public string? SaadaArve(string saaja, string pdfFail)
    {
        string aadress = saaja.Trim();

        if (!MailAddress.TryCreate(aadress, out _))
        {
            return "Vale e-posti aadress.";
        }

        if (!File.Exists(pdfFail))
        {
            return "PDF-faili ei leitud.";
        }

        string arveNumber =
     Path.GetFileNameWithoutExtension(pdfFail);

        string teema = $"Tooded App - {arveNumber}";

        string sisu =
            "Tere!\n\n" +
            "Täname Teid, et kasutate Tooded Appi!\n\n" +
            "Saadame Teile arve PDF-failina. " +
            "Arve leiate selle kirja manusest.\n\n" +
            "Lugupidamisega\n" +
            "Tooded App meeskond";

        _saatja.Saada(aadress, teema, sisu, pdfFail);

        // Korv tühjendatakse ainult pärast edukat saatmist.
        Ostukorv.Tyhjenda();

        return null;
    }
}
