using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Rico.ApiIntegration.Models;

public class EquipmentRelationships
{
    [JsonPropertyName("nuclei_id")]
    public int? NucleiId { get; set; }

    [JsonPropertyName("nuclei_number")]
    public int? NucleiNumber { get; set; }

    [JsonPropertyName("batch_id")]
    public int? BatchId { get; set; }

    [JsonPropertyName("batch_number")]
    public string? BatchNumber { get; set; }

    [JsonPropertyName("sector_id")]
    public int? SectorId { get; set; }

    [JsonPropertyName("sector_number")]
    public int? SectorNumber { get; set; }

    [JsonPropertyName("side_id")]
    public int? SideId { get; set; }

    [JsonPropertyName("side_name")]
    public string? SideName { get; set; }

    [JsonPropertyName("side_box_id")]
    public int? SideBoxId { get; set; }

    [JsonPropertyName("side_box_number")]
    public string? SideBoxNumber { get; set; }
}
