using System.Text.Json.Serialization;

namespace KaleidoSavingPlan.Core.Models.KaleidoAPI
{
    public class ConsortiaEnvironment
    {
        [JsonPropertyName("_id")]
        public string? Id { get; set; }

        [JsonPropertyName("_revision")]
        public string? Revision { get; set; }

        [JsonPropertyName("created_at")]
        public string? CreatedAt { get; set; } 

        [JsonPropertyName("updated_at")]
        public string? UpdatedAt { get; set; } 

        [JsonPropertyName("name")]
        public string? Name { get; set; } 

        [JsonPropertyName("description")]
        public string? Description { get; set; } 

        [JsonPropertyName("state")]
        public string? State { get; set; } 

        [JsonPropertyName("release_id")]
        public string? ReleaseId { get; set; } 

        [JsonPropertyName("prefunded_accounts")]
        public object? PrefundedAccounts { get; set; } 

        [JsonPropertyName("region")]
        public string? Region { get; set; }

        [JsonPropertyName("provider")]
        public string? Provider { get; set; } 

        [JsonPropertyName("consensus_type")]
        public string? ConsensusType { get; set; } 

        [JsonPropertyName("chain_id")]
        public int? ChainId { get; set; }

        [JsonPropertyName("block_period")]
        public int? BlockPeriod { get; set; }

        [JsonPropertyName("test_features")]
        public TestFeatures? TestFeatures { get; set; }

        [JsonPropertyName("limit_initial_signers")]
        public bool? LimitInitialSigners { get; set; }

        [JsonPropertyName("consortia_id")]
        public string? ConsortiaId { get; set; } 

        [JsonPropertyName("limits")]
        public Limits? Limits { get; set; }

        [JsonPropertyName("zone_list")]
        public List<string>? ZoneList { get; set; } 

        [JsonPropertyName("node_list")]
        public List<string>? NodeList { get; set; } 

        [JsonPropertyName("service_list")]
        public List<string>? ServiceList { get; set; } 

        [JsonPropertyName("autopause_init_delay")]
        public int? AutopauseInitDelay { get; set; }

        [JsonPropertyName("autopause_idle_hours")]
        public int? AutopauseIdleHours { get; set; }

        [JsonPropertyName("deleted_at")]
        public string? DeletedAt { get; set; } 

        [JsonPropertyName("paused_at")]
        public string? PausedAt { get; set; } 

        [JsonPropertyName("resumed_at")]
        public string? ResumedAt { get; set; } 
    }

    public class TestFeatures
    {
        [JsonPropertyName("multi_region")]
        public bool MultiRegion { get; set; }
    }

    public class Limits
    {
        [JsonPropertyName("nodes")]
        public int Nodes { get; set; }

        [JsonPropertyName("signers")]
        public int Signers { get; set; }

        [JsonPropertyName("services")]
        public int Services { get; set; }

        [JsonPropertyName("keys")]
        public int Keys { get; set; }
    }

}
