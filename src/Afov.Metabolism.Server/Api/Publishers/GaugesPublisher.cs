using System;
using System.Collections.Generic;

using Afov.Metabolism.Contracts.Dtos;
using Afov.Metabolism.Contracts.Events;
using Afov.Metabolism.Core.Vitals;

using CitizenFX.Core;

using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Afov.Metabolism.Server.Api.Publishers;

internal sealed class GaugesPublisher
{
    private const int DisplayDecimals = 1;

    private static readonly JsonSerializerSettings JsonSettings = new()
    {
        ContractResolver = new CamelCasePropertyNamesContractResolver(),
    };

    private readonly Player _player;
    private readonly Dictionary<string, GaugeDto> _lastPublished = [with(StringComparer.OrdinalIgnoreCase)];
    private readonly List<GaugeDto> _changes = [];


    public GaugesPublisher(Player player)
    {
        _player = player ?? throw new ArgumentNullException(nameof(player));
    }

    public void Publish(GaugeSet gauges)
    {
        _changes.Clear();

        foreach (Gauge gauge in gauges.All)
        {
            GaugeDto dto = ToDto(gauge);

            if (!HasChanged(dto))
                continue;

            _lastPublished[dto.Id] = dto;
            _changes.Add(dto);
        }

        if (_changes.Count == 0)
            return;

        _player.TriggerEvent(SyncEvents.GaugesUpdated, JsonConvert.SerializeObject(_changes, JsonSettings));
    }

    private bool HasChanged(GaugeDto gauge)
    {
        return !_lastPublished.TryGetValue(gauge.Id, out GaugeDto? last)
            || last.Value != gauge.Value
            || last.Status != gauge.Status;
    }

    private static GaugeDto ToDto(Gauge gauge)
    {
        return new GaugeDto(
            gauge.Id,
            (float)Math.Round(gauge.Value, DisplayDecimals),
            gauge.Definition.Min,
            gauge.Definition.Max,
            gauge.State.ToString());
    }
}