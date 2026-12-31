using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

using Afov.Metabolism.Core.Vitals;

using Npgsql;

namespace Afov.Metabolism.Server.Persistence;

internal sealed class GaugeTable
{
    private const string SelectCodes = "select code from metabolism.gauge order by code";

    private readonly NpgsqlDataSource _database;
    private readonly string[] _expectedCodes;


    public GaugeTable(NpgsqlDataSource database, IEnumerable<GaugeDefinition> gauges)
    {
        _database = database ?? throw new ArgumentNullException(nameof(database));
        _expectedCodes = [.. gauges.Select(gauge => gauge.Id)];
    }

    /// Returns one message per difference, and nothing when both lists are the same
    public IReadOnlyList<string> FindDifferences()
    {
        List<string> savedCodes = ReadCodes();

        return
            [
                .. _expectedCodes.Except(savedCodes).Select(code => $"Gauge '{code}' is in vitals.json but not in the database"),
                .. savedCodes.Except(_expectedCodes).Select(code => $"Gauge '{code}' is in the database but not in vitals.json")
            ];
    }

    private List<string> ReadCodes()
    {
        using NpgsqlConnection connection = _database.OpenConnection();
        using NpgsqlCommand command = new(SelectCodes, connection);
        using NpgsqlDataReader reader = command.ExecuteReader();
        List<string> codes = [];

        while (reader.Read())
            codes.Add(reader.GetString(0));

        return codes;
    }
}
