using System;
using System.Collections.Generic;
using System.Text;
using Xunit;

namespace Tooded_EFCore.Tests;

public class PasswordHelperTests
{
    [Fact]
    public void Hash_Parool_EiSalvestaParooliEnnast()
    {
        // Ettevalmistus
        string parool = "salajane";

        // Tegevus
        string rasi = PasswordHelper.Hash(parool);

        // Kontroll
        Assert.NotEqual(parool, rasi);
        Assert.DoesNotContain(parool, rasi);
    }

    [Fact]
    public void Verify_OigeParool_TagastabTrue()
    {
        string rasi = PasswordHelper.Hash("salajane");

        Assert.True(PasswordHelper.Verify("salajane", rasi));
    }

    [Fact]
    public void Verify_ValeParool_TagastabFalse()
    {
        string rasi = PasswordHelper.Hash("salajane");

        Assert.False(PasswordHelper.Verify("Salajane", rasi));
    }

    [Fact]
    public void Hash_SamaParoolKahesti_AnnabErinevadRasid()
    {
        string rasi1 = PasswordHelper.Hash("salajane");
        string rasi2 = PasswordHelper.Hash("salajane");

        Assert.NotEqual(rasi1, rasi2);
    }
}
