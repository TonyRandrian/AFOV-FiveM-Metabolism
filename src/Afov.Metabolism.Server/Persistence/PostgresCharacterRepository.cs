using System;
using System.Collections.Generic;
using System.Linq;

using Afov.Metabolism.Core.Characters.Snapshot;
using Afov.Metabolism.Core.Ports;

using Npgsql;

namespace Afov.Metabolism.Server.Persistence;

/// Contains all the SQL about the characters
internal sealed class PostgresCharacterRepository : ICharacterRepository
{
    private const string SelectGauges =
        "select gauge_code, value from metabolism.character_gauge where character_id = @character";

    private const string SaveState = """
        insert into metabolism.character_state (character_id, saved_at)
        values (@character, now())
        on conflict (character_id) do update set saved_at = excluded.saved_at
        """;

    /// The join skips a gauge that is not in the gauge table: the others must still be saved
    private const string SaveGauges = """
        insert into metabolism.character_gauge (character_id, gauge_code, value)
        select @character, code, saved.value
        from unnest(@codes, @values) as saved (code, value)
        join metabolism.gauge using (code)
        on conflict (character_id, gauge_code) do update set value = excluded.value
        """;

    private readonly NpgsqlDataSource _database;


    public PostgresCharacterRepository(NpgsqlDataSource database)
    {
        _database = database ?? throw new ArgumentNullException(nameof(database));
    }

    public CharacterSnapshot? Load(string characterId)
    {
        using NpgsqlConnection connection = _database.OpenConnection();
        using NpgsqlCommand command = new(SelectGauges, connection);
        command.Parameters.AddWithValue("character", characterId);

        using NpgsqlDataReader reader = command.ExecuteReader();
        Dictionary<string, float> gaugeValues = [with(StringComparer.Ordinal)];

        while (reader.Read())
            gaugeValues.Add(reader.GetString(0), reader.GetFloat(1));

        return gaugeValues.Count == 0 ? null : new CharacterSnapshot(gaugeValues, []);
    }

    /// One transaction: the character is saved as a whole, or not at all
    public void Save(string characterId, CharacterSnapshot snapshot)
    {
        using NpgsqlConnection connection = _database.OpenConnection();
        using NpgsqlTransaction transaction = connection.BeginTransaction();

        using (NpgsqlCommand command = new(SaveState, connection, transaction))
        {
            command.Parameters.AddWithValue("character", characterId);
            command.ExecuteNonQuery();
        }

        using (NpgsqlCommand command = new(SaveGauges, connection, transaction))
        {
            command.Parameters.AddWithValue("character", characterId);
            command.Parameters.AddWithValue("codes", snapshot.GaugeValues.Keys.ToArray());
            command.Parameters.AddWithValue("values", snapshot.GaugeValues.Values.ToArray());
            command.ExecuteNonQuery();
        }

        transaction.Commit();
    }
}
