using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mission10_Steele.Data;

namespace Mission10_Steele.Controllers;

[ApiController]
[Route("[controller]")]
public class BowlingController : ControllerBase
{
    private BowlingLeagueContext _context;

    public BowlingController(BowlingLeagueContext temp)
    {
        _context = temp;
    }

    [HttpGet("GetBowlers")]
    public IActionResult GetBowlers()
    {
        var bowlers = _context.Bowlers
            .Include(b => b.Team)
            .Where(b => b.Team.TeamName == "Marlins" || b.Team.TeamName == "Sharks")
            .Select(b => new
            {
                b.BowlerFirstName,
                b.BowlerMiddleInit,
                b.BowlerLastName,
                TeamName = b.Team.TeamName,
                b.BowlerAddress,
                b.BowlerCity,
                b.BowlerState,
                b.BowlerZip,
                b.BowlerPhoneNumber
            })
            .ToList();

        return Ok(bowlers);
    }
}