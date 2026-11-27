using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Rico.ApiIntegration.Models;

public class EquipmentTimestamps
{
    [JsonPropertyName("time_zone")]
    public string? TimeZone { get; set; }

    [JsonPropertyName("updated_at")]
    public EquipmentTimestamp? UpdatedAt { get; set; }

    [JsonPropertyName("last_connection")]
    public EquipmentTimestamp? LastConnection { get; set; }

    [JsonPropertyName("last_upload")]
    public EquipmentTimestamp? LastUpload { get; set; }

    [JsonPropertyName("discarded_at")]
    public EquipmentTimestamp? DiscardedAt { get; set; }
}

public class EquipmentTimestamp
{
    [JsonPropertyName("utc")]
    public DateTimeOffset? Utc { get; set; }

    [JsonPropertyName("unit_local")]
    public DateTimeOffset? UnitLocal { get; set; }
}
