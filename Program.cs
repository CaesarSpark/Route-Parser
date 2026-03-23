using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using Route_Parser.Entity;
using UglyToad.PdfPig;

var pdfPath = "route.pdf";
var waypoints = ParseRoutePdf(pdfPath);

double totalRemaining = 0;
for (int i = waypoints.Count - 1; i>0; i--)
{
    totalRemaining += waypoints[i].DMG;
    waypoints[i].DTG = Math.Round(totalRemaining, 3);
}

foreach (var wp in waypoints)
{
    Console.WriteLine($"WP {wp.Number, -3} | Lat: {wp.Latitude, -12} | Course: {wp.Course, -6} | Distance: {wp.DMG, -6} | DTG: {wp.DTG}");
}

static List<Waypoint> ParseRoutePdf(string path)
{
    var result = new List<Waypoint>();
    using (var pdf = PdfDocument.Open(path))
    {
        foreach (var page in pdf.GetPages())
        {
            string text = page.Text;
            var wpBlocks = Regex.Split(text, @"(?=WP\d+:)");
            foreach (var block in wpBlocks)
            {
                if (string.IsNullOrWhiteSpace(block) || !block.Contains("WP")) continue;
                var wp = new Waypoint();
                // WP Number
                var numberMatch = Regex.Match(block, @"WP(\d+):");
                if (numberMatch.Success) wp.Number = int.Parse(numberMatch.Groups[1].Value);
                // Coordinates
                var latitudeMatch = Regex.Match(block, @"\b(\d{1,2}°\d{1,2}\.\d+'[NS])");
                var longitudeMatch = Regex.Match(block, @"\b(\d{1,3}°\d{1,2}\.\d+'[EW])");
                if (latitudeMatch.Success)
                {
                    wp.Latitude = latitudeMatch.Groups[1].Value;
                }
                if (longitudeMatch.Success)
                {
                    wp.Longitude = longitudeMatch.Groups[1].Value;
                }
                if (string.IsNullOrEmpty(wp.Latitude)) continue;
                // Course
                wp.Course = ExtractDouble(block, @"Leg bearing:\s*([\d.]+)");
                // Distance Made Good
                wp.DMG = ExtractDouble(block, @"Leg distance:\s*([\d.]+)");
                // Speed
                wp.PlannedSpeed = ExtractDouble(block, @"Planned speed:\s*([\d.]+)");
                // Remarks
                if (wp.Number == 1)
                {
                    var remarksMatch = Regex.Match(block, @"REPORT TO.*?(?=\d+°)");
                    wp.Remarks = remarksMatch.Value.Replace("\n", " ").Trim();
                }

                result.Add(wp);
            }
        }
    }
    return result;
}
static double ExtractDouble(string input, string pattern)
{
    var match = Regex.Match(input, pattern);
    if (match.Success && double.TryParse(match.Groups[1].Value, CultureInfo.InvariantCulture, out double value))
    {
        return value;
    }
    return 0;
}