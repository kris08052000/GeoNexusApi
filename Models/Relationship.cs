namespace GeoNexusApi.Models
{
    public class Relationship
    {
        public Guid Id { get; set; }
        public string Description { get; set; } = string.Empty; // The "Story"

        public DateTime OccurredAt { get; set; }

        public string Confidence { get; set; } = "Unverified";
        
        public Guid SourceEntityId { get; set; }
        public Entity? SourceEntity { get; set; }

        public Guid TargetEntityId { get; set; }
        public Entity? TargetEntity { get; set; }
    }
}