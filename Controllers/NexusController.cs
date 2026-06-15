using GeoNexusApi.Data;
using GeoNexusApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GeoNexusApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NexusController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public NexusController(ApplicationDbContext context)
    {
        _context = context;
    }
    // 1. Create a New Entity (Person, state, etc..)
    [HttpPost("entity")]
    public async Task<IActionResult> CreateEntity([FromBody] Entity entity)
    {
        _context.Entities.Add(entity);
        await _context.SaveChangesAsync();
        return Ok(entity);
    }

    [HttpPost("link")]
    public async Task<IActionResult> CreateLink([FromBody] Relationship rel)
    {
        // 1. Validation Logic: Ensure the entities exist
        var sourceExists = await _context.Entities.AnyAsync(e => e.Id == rel.SourceEntityId);
        var targetExists = await _context.Entities.AnyAsync(e => e.Id == rel.TargetEntityId);

        if (!sourceExists || !targetExists)
        {
            return BadRequest("One or both entities do not exist.");
        }

        // 2. Logic: If no date was provided (0001-01-01), default to Now
        if (rel.OccurredAt == default) rel.OccurredAt = DateTime.UtcNow;
        if (string.IsNullOrEmpty(rel.Confidence)) rel.Confidence = "Unverified";
        
        _context.Relationships.Add(rel);
        await _context.SaveChangesAsync();
        return Ok(new
        {
            Message = "Story linked successfully",
            DateRecorded = rel.OccurredAt.ToString("yyyy-MM--dd"),
            Status = rel.Confidence,
            rel.Description
        });
    }

    [HttpGet("map")]
    public async Task<IActionResult> GetMap()
    {
        var links = await _context.Relationships
        .Include(r => r.SourceEntity)
        .Include(r => r.TargetEntity)
        .Select(r => new
        {
            StoryId = r.Id,
            Description = r.Description,
            From = r.SourceEntity!.Name,
            To = r.TargetEntity!.Name,
            RelationType = r.SourceEntity.Type + " to " + r.TargetEntity.Type,
            Status = r.Confidence
        })
        .ToListAsync();

        return Ok(links);
    }

    [HttpGet("search/{query}")]
    public async Task<IActionResult> GlobalSearch(string query)
    {
        string term = query.ToLower();

        // 1. Logic: Find relationships where the Entity Name OR the Story Description matches
        var results = await _context.Relationships
            .Include(r => r.SourceEntity)
            .Include(r => r.TargetEntity)
            .Where(r =>
                r.SourceEntity!.Name.ToLower().Contains(term) ||
                r.TargetEntity!.Name.ToLower().Contains(term) ||
                r.Description.ToLower().Contains(term))
            .OrderByDescending(r => r.OccurredAt) // Most recent stories first
            .Select(r => new
            {
                Date = r.OccurredAt.ToString("yyyy-MM-dd"),
                Story = r.Description,
                From = r.SourceEntity!.Name,
                To = r.TargetEntity!.Name,
                FromType = r.SourceEntity.Type,
                ToType = r.TargetEntity.Type,
                Status = r.Confidence
            })
            .ToListAsync();
        if (!results.Any()) return NotFound($"No matches found for '{query}'");

        return Ok(new
        {
            SearchQuery = query,
            MatchCount = results.Count,
            Results = results
        });
    }
}

