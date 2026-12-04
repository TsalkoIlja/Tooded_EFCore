using System;
using System.Collections.Generic;
using System.Text;
using System.Globalization;

namespace Tooded_EFCore;

public static class ToodeValidaator
{
    public static bool OnKorrektneNimi(string? nimi) =>
        !string.IsNullOrWhiteSpace(nimi);

    public static bool LoeKogus(string? tekst, out int kogus) =>
        int.TryParse(tekst, out kogus) && kogus >= 0;

    public static bool LoeHind(string? tekst, out decimal hind) =>
        decimal.TryParse(
            (tekst ?? "").Replace(',', '.'),
            NumberStyles.Number,
            CultureInfo.InvariantCulture,
            out hind) && hind >= 0;
}