using System;

namespace Route_Parser.Entity;

public class Waypoint
{
    public int Number {get; set; }
    public string Latitude {get; set; } = null!;
    public string Longitude {get; set; } = null!;
    public double Course {get; set; }
    public double DTG {get; set; }
    public double DMG {get; set; }
    public double PlannedSpeed {get; set; }
    public string? Remarks {get; set; }
}
