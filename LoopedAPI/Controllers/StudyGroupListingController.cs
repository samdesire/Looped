using System.Security.Claims;
using LoopedAPI.Data;
using LoopedAPI.Models;
using LoopedAPI.Projections;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LoopedAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudyGroupListingController(AppDbContext db) : ControllerBase
{
    private async Task AddUserRole(string role, Guid id)
    {
        var user = await db.Users.FindAsync(id);
        if (user is null) return;
        user.Roles.Add(role);
    }

    private bool ValidateOwner(Guid userId, Guid listingId)
    {
        bool userOwnsGroup = db.UserGroupListings.Any(ug => ug.OwnerId == userId && ug.StudyGroupListingId == listingId);
        return userOwnsGroup;
    }

    private bool CheckHasListings(Guid userId, Guid listingId)
    {
        bool userHasListings = db.UserGroupListings.Any(ug => userId == ug.OwnerId && ug.StudyGroupListingId == listingId);
        return userHasListings;
    }

    [Authorize(Roles = "User")]
    [HttpGet]
    public async Task<IActionResult> GetAll() => 
        Ok(await db.GroupListings.ToListAsync());

    [Authorize(Roles = "User")]
    [HttpGet("Deleted")]
    public async Task<IActionResult> GetAllIncludingDeleted() =>
        Ok(
            await db.GroupListings
                    .IgnoreQueryFilters()
                    .Where(gl => gl.IsDeleted)
                    .ToListAsync()
        );

    [Authorize(Roles = "User")]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var listing = await db.GroupListings.FindAsync(id);
        return listing is null ? NotFound() : Ok(listing);
    } 

    [Authorize(Roles = "User")]
    [HttpPost]
    public async Task<IActionResult> CreateListing(StudyGroupListingProjection listingProjection)
    {
        var listing = new StudyGroupListing
        {
            SubjectName = listingProjection.SubjectName,
            CourseCode = listingProjection.CourseCode,
            Title = listingProjection.Title,
            Description = listingProjection.Description,
            Location = listingProjection.Location,
            MeetingTime = listingProjection.MeetingTime?.ToUniversalTime()
        };

        db.GroupListings.Add(listing);
        await AddUserRole("GroupOwner", Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? Guid.Empty.ToString()));
        db.UserGroupListings.Add(new UserStudyGroupListing
        {
            UserId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? Guid.Empty.ToString()),
            OwnerId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? Guid.Empty.ToString()),
            StudyGroupListingId = listing.Id,
            JoinedAt = DateTime.UtcNow
        });

        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = listing.Id }, listing);       
    }

    [Authorize(Roles = "GroupOwner")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateListing(Guid id, StudyGroupListingProjection newListingProjection)
    {
        var listing = await db.GroupListings.FindAsync(id);
        if (listing is null) return NotFound("Listing not found.");
        Guid userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? Guid.Empty.ToString());
        if (!ValidateOwner(userId, id))
        {
            return Unauthorized("You are not the owner of this listing.");
        } else
        {  
            listing.SubjectName = newListingProjection.SubjectName;
            listing.CourseCode = newListingProjection.CourseCode;
            listing.Title = newListingProjection.Title;
            listing.Description = newListingProjection.Description;
            listing.Location = newListingProjection.Location;
            listing.MeetingTime = newListingProjection.MeetingTime?.ToUniversalTime();

            await db.SaveChangesAsync();
        }
        return Ok("Edited successfully.");
    }

    [Authorize(Roles = "GroupOwner")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteListing(Guid id) //TODO: FIX 403 on call
    {
        var listing = await db.GroupListings.FindAsync(id);
        if (listing is null) return NotFound($"Listing with id: {id} not found."); 
        Guid userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? Guid.Empty.ToString());
        if (!ValidateOwner(userId, id))
        {
            return Unauthorized($"User with id: {userId} is not the owner of this listing. They do not have permission to delete this listing.");
        } else
        {
            db.GroupListings.Remove(listing);
            //await db.UserGroupListings.ForEachAsync(ug => db.UserGroupListings.Remove(ug)); removed EVERY userGroupListing
            var userGroupListing = db.UserGroupListings.FirstOrDefault(ug=> ug.StudyGroupListingId == listing.Id);
            if ( userGroupListing is not null )
            {
                db.UserGroupListings.Remove(userGroupListing); //TODO: Possible fix usergrouplisting not removed.
            }

            var user = await db.Users.FindAsync(Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? Guid.Empty.ToString()));

            if (user is not null)
            {
                if(!CheckHasListings(user.Id, id))
                {
                    user.Roles.Remove("GroupOwner");  //TODO: Possible fix user role not removed
                }
            }
            await db.SaveChangesAsync(); 
        }
        return Ok("Listing was removed successfully.");
    }

}