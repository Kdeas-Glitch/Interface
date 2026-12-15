using System.Text.Json.Serialization;

namespace GrumingInterface_2._0.Models;

public class VkUserDto
{
    [JsonPropertyName("id")]
    public long Id { get; set; }

    [JsonPropertyName("first_name")]
    public string FirstName { get; set; } = string.Empty;

    [JsonPropertyName("last_name")]
    public string LastName { get; set; } = string.Empty;

    public string Role = "User";


    public int Clientid { get; set; } = 0;

}

