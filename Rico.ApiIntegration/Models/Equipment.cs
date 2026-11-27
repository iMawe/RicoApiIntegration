using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Rico.ApiIntegration.Models
{
    internal class Equipment
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("serie")]
        public string Serie { get; set; } = string.Empty;

        [JsonPropertyName("equipment_model")]
        public string EquipmentModel { get; set; } = string.Empty;

        [JsonPropertyName("status")]
        public string Status { get; set; } = string.Empty;

        [JsonPropertyName("relationships")]
        public EquipmentRelationships? Relationships { get; set; }

        [JsonPropertyName("timestamps")]
        public EquipmentTimestamps? Timestamps { get; set; }
    }
}
