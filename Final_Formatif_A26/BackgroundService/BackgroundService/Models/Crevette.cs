using System.Text.Json.Serialization;

namespace MonBackgroundService.Models
{
    public class Crevette
    {
        public int Id { get; set; }
        public string Nom { get; set; } = string.Empty;
        public int IndexImage { get; set; }
        [JsonIgnore]
        public virtual CompteUsager? CompteUsager { get; set; }
    }
}
