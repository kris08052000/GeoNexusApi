namespace GeoNexusApi.Models
{
    public class Entity
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = "Person"; // Person, state, Group

        // Navigation properties for the "Nexus"
        public ICollection<Relationship> OutboundRelationships { get; set; } = new List<Relationship>();
        public ICollection<Relationship> InboundRelationships { get; set; } = new List<Relationship>();
    }
}