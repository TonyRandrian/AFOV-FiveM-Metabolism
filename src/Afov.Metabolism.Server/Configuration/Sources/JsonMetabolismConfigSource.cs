using System;
using System.Collections.Generic;

using Afov.Metabolism.Core.Needs;
using Afov.Metabolism.Core.Vitals;
using Afov.Metabolism.Server.Configuration.Json;

using Newtonsoft.Json;

namespace Afov.Metabolism.Server.Configuration.Sources;

public sealed class JsonMetabolismConfigSource : IMetabolismConfigSource
{
    private const string VitalsFile = "config/vitals.json";
    private const string NeedsFile = "config/needs.json";


    private static readonly JsonSerializerSettings Settings = new()
    {
        MissingMemberHandling = MissingMemberHandling.Error
    };

    private readonly Func<string, string?> _readFile;


    public JsonMetabolismConfigSource(Func<string, string?> readFile)
    {
        _readFile = readFile ?? throw new ArgumentNullException(nameof(readFile));
    }

    public MetabolismConfig Load()
    {
        List<GaugeDefinition> gauges = ReadEntries<GaugeDefinitionJson, GaugeDefinition>
            (VitalsFile, entry => entry.ToDefinition());
        List<NeedDrainRate> needRates = ReadEntries<NeedDrainRateJson, NeedDrainRate>
            (NeedsFile, entry => entry.ToRate());

        return new MetabolismConfig(gauges, needRates);
    }

    private List<TResult> ReadEntries<TJson, TResult>(string path, Func<TJson, TResult> convert)
    {
        string? json = _readFile(path);

        if (string.IsNullOrWhiteSpace(json))
            throw new InvalidOperationException($"{path}: file is missing or empty.");

        List<TJson> entries;
        try
        {
            entries = JsonConvert.DeserializeObject<List<TJson>>(json!, Settings)
                ?? throw new InvalidOperationException($"{path}: expected a JSON array.");
        }
        catch (JsonException exception)
        {
            throw new InvalidOperationException($"{path}: {exception.Message}", exception);
        }

        List<TResult> results = [with(entries.Count)];

        for (int i = 0; i < entries.Count; i++)
        {
            try
            {
                results.Add(convert(entries[i]));
            }
            catch (ArgumentException exception)
            {
                throw new InvalidOperationException($"{path}, entry #{i + 1}: {exception.Message}", exception);
            }
        }

        return results;
    }
}
