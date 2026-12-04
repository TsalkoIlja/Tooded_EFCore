using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Tooded_EFCore.Tests;

public abstract class AndmebaasiTest : IDisposable
{
    private readonly SqliteConnection _yhendus;
    protected readonly ToodedContext Db;

    protected AndmebaasiTest()
    {
        // Ühendus jääb avatuks kogu testi ajaks.
        _yhendus = new SqliteConnection(
            "Data Source=:memory:;Foreign Keys=True");

        _yhendus.Open();

        var options = new DbContextOptionsBuilder<ToodedContext>()
            .UseSqlite(_yhendus)
            .Options;

        Db = new ToodedContext(options);

        // Tabelid luuakse mudeli järgi, migratsioone ei kasutata.
        Db.Database.EnsureCreated();
    }

    public void Dispose()
    {
        Db.Dispose();
        _yhendus.Dispose();
    }
}
