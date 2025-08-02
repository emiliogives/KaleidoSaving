using System.Text.Json.Serialization;

namespace KaleidoSavingPlan.Core.Models.KaleidoAPI
{
    public class NodeMetadata
    {
        [JsonPropertyName("_id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("_revision")]
        public string Revision { get; set; } = string.Empty;

        [JsonPropertyName("created_at")]
        public string CreatedAt { get; set; } = string.Empty;

        [JsonPropertyName("updated_at")]
        public string UpdatedAt { get; set; } = string.Empty;

        [JsonPropertyName("node_config_id")]
        public string NodeConfigId { get; set; } = string.Empty;

        [JsonPropertyName("kms_id")]
        public string KmsId { get; set; } = string.Empty;

        [JsonPropertyName("backup_id")]
        public string BackupId { get; set; } = string.Empty;

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("size")]
        public string Size { get; set; } = string.Empty;

        [JsonPropertyName("environment_id")]
        public string EnvironmentId { get; set; } = string.Empty;

        [JsonPropertyName("membership_id")]
        public string MembershipId { get; set; } = string.Empty;

        [JsonPropertyName("opsmetric_id")]
        public string OpsMetricId { get; set; } = string.Empty;

        [JsonPropertyName("ethconnect_id")]
        public string EthConnectId { get; set; } = string.Empty;

        [JsonPropertyName("networking_id")]
        public string NetworkingId { get; set; } = string.Empty;

        [JsonPropertyName("revision_added")]
        public int RevisionAdded { get; set; }

        [JsonPropertyName("provider")]
        public string Provider { get; set; } = string.Empty;

        [JsonPropertyName("consensus_type")]
        public string ConsensusType { get; set; } = string.Empty;

        [JsonPropertyName("enode_uri")]
        public string EnodeUri { get; set; } = string.Empty;

        [JsonPropertyName("node_identity")]
        public string NodeIdentity { get; set; } = string.Empty;

        [JsonPropertyName("consensus_identity")]
        public string ConsensusIdentity { get; set; } = string.Empty;

        [JsonPropertyName("first_user_account")]
        public string FirstUserAccount { get; set; } = string.Empty;

        [JsonPropertyName("role")]
        public string Role { get; set; } = string.Empty;

        [JsonPropertyName("init_consensus_role")]
        public string InitConsensusRole { get; set; } = string.Empty;

        [JsonPropertyName("quorum_private_address")]
        public string QuorumPrivateAddress { get; set; } = string.Empty;

        [JsonPropertyName("database_type")]
        public string DatabaseType { get; set; } = string.Empty;

        [JsonPropertyName("urls")]
        public object? Urls { get; set; }

        public ConsortiaEnvironment? Environment { get; set; }
    }
}
