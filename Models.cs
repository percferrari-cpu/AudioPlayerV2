using System.Text.Json.Serialization;

namespace AudioPlayerV2
{
    public class Role
    {
        [JsonPropertyName("roleid")]
        public int RoleID { get; set; }

        [JsonPropertyName("rolename")]
        public string RoleName { get; set; } = string.Empty;
    }

    public class User
    {
        [JsonPropertyName("userid")]
        public int UserID { get; set; }

        [JsonPropertyName("username")]
        public string Username { get; set; } = string.Empty;

        [JsonPropertyName("passwordhash")]
        public string PasswordHash { get; set; } = string.Empty;

        [JsonPropertyName("createdat")]
        public DateTime CreatedAt { get; set; }

        [JsonPropertyName("roleid")]
        public int RoleID { get; set; }

        [JsonPropertyName("isbanned")]
        public bool IsBanned { get; set; }
    }
}