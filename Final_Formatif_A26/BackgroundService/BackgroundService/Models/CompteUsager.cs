namespace MonBackgroundService.Models
{
    public class CompteUsager
    {
        public int Id { get; set; }
        public int Budget { get; set; }
        public string? UserId { get; set; }
        public virtual List<Crevette> Crevettes { get; set; }
    }
}
