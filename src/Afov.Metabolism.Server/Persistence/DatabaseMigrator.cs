using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

using Npgsql;

namespace Afov.Metabolism.Server.Persistence;

/// Brings the tables up to date: 
/// runs each script of the sql folder once, in the order of their names
internal sealed class DatabaseMigrator
{
    private const string CreateHistory = "create table if not exists metabolism.schema_version (script text primary key, applied_at timestamptz not null default now())";
    private const string ReadHistory = "select script from metabolism.schema_version";
    private const string AddToHistory = "insert into metabolism.schema_version (script) values (@script)";

    private static readonly Assembly ScriptAssembly = typeof(DatabaseMigrator).Assembly;

    private readonly NpgsqlDataSource _database;


    public DatabaseMigrator(NpgsqlDataSource database)
    {
        _database = database ?? throw new ArgumentNullException(nameof(database));
    }

    /// Returns the scripts that were missing
    public IReadOnlyList<string> Migrate()
    {
        using NpgsqlConnection connection = _database.OpenConnection();

        using (NpgsqlCommand createHistory = new(CreateHistory, connection))
            createHistory.ExecuteNonQuery();

        HashSet<string> applied = ReadApplied(connection);
        string[] missing = [.. FindScripts().Where(script =>
            !applied.Contains(script))];

        foreach (string script in missing)
            Apply(connection, script);

        return missing;
    }

    private IEnumerable<string> FindScripts()
    {
        return ScriptAssembly
            .GetManifestResourceNames()
            .Where(name => name.EndsWith(".sql", StringComparison.Ordinal))
            .OrderBy(name => name, StringComparer.Ordinal);
    }

    private HashSet<string> ReadApplied(NpgsqlConnection connection)
    {
        using NpgsqlCommand command = new(ReadHistory, connection);
        using NpgsqlDataReader reader = command.ExecuteReader();
        HashSet<string> scripts = [with(StringComparer.Ordinal)];

        while (reader.Read())
            scripts.Add(reader.GetString(0));

        return scripts;
    }

    /// All or nothing: when a script fails halfway, PostgreSQL also undoes what it had already done
    private void Apply(NpgsqlConnection connection, string script)
    {
        using NpgsqlTransaction transaction = connection.BeginTransaction();

        using (NpgsqlCommand command = new(ReadText(script), connection, transaction))
            command.ExecuteNonQuery();

        using (NpgsqlCommand command = new(AddToHistory, connection, transaction))
        {
            command.Parameters.AddWithValue("script", script);
            command.ExecuteNonQuery();
        }

        transaction.Commit();
    }

    private static string ReadText(string script)
    {
        using Stream stream = ScriptAssembly.GetManifestResourceStream(script);
        using StreamReader reader = new(stream);

        return reader.ReadToEnd();
    }
}
