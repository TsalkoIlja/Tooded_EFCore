using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace Tooded_EFCore;

public class KasutajaTeenus
{
    private readonly ToodedContext _db;

    public KasutajaTeenus(ToodedContext db)
    {
        _db = db;
    }

    public Kasutaja? LogiSisse(string email, string parool)
    {
        string puhasEmail = email.Trim().ToLowerInvariant();

        var kasutaja = _db.Kasutajad
            .FirstOrDefault(k => k.Email == puhasEmail);

        if (kasutaja == null ||
            !PasswordHelper.Verify(parool, kasutaja.ParoolHash))
        {
            return null;
        }

        return kasutaja;
    }
}
