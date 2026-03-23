using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using Route_Parser.Entity;
using UglyToad.PdfPig;
using ClosedXML.Excel;
using System.Text;

var pdfPath = "route.pdf";
var waypoints = ParseRoutePdf(pdfPath);

if (waypoints.Count > 0)
{
    double runningTotal = 0;
    for (int i = waypoints.Count - 1; i >= 0; i--)
    {
        runningTotal += waypoints[i].DMG;
        waypoints[i].DTG = Math.Round(runningTotal, 2);
    }

    ExportToExcel(waypoints, "Voyage_Plan_Final.xlsx");
    Console.WriteLine($"Успех! Данные выровнены. Обработано {waypoints.Count} точек.");
}

static List<Waypoint> ParseRoutePdf(string path)
{
    var result = new List<Waypoint>();
    var sb = new StringBuilder();

    using (var pdf = PdfDocument.Open(path))
    {
        foreach (var page in pdf.GetPages())
        {
            string pageText = Regex.Replace(page.Text, @"\s+", " ");
            sb.Append(pageText).Append(" ");
        }
    }

    string fullText = sb.ToString();
    var wpBlocks = Regex.Split(fullText, @"(?=WP\d+:)");

    foreach (var block in wpBlocks)
    {
        if (!block.Contains("WP")) continue;
        var wp = new Waypoint();
        
        var numberMatch = Regex.Match(block, @"WP(\d+):");
        if (numberMatch.Success) wp.Number = int.Parse(numberMatch.Groups[1].Value);

        var coordMatch = Regex.Match(block, @"(\d{1,2})°(\d{1,2}\.\d+)'([NS])\s+(\d{1,3})°(\d{1,2}\.\d+)'([EW])");
        if (coordMatch.Success)
        {
            wp.Latitude = FormatCoord(coordMatch.Groups[1].Value, coordMatch.Groups[2].Value, coordMatch.Groups[3].Value, false);
            wp.Longitude = FormatCoord(coordMatch.Groups[4].Value, coordMatch.Groups[5].Value, coordMatch.Groups[6].Value, true);
        }
        else continue;

        var remarksMatch = Regex.Match(block, @"WP\d+:?\s*(.*?)(?=\d{1,2}°\d{1,2})");
        if (remarksMatch.Success) wp.Remarks = remarksMatch.Groups[1].Value.Trim();

        wp.Course = ExtractDouble(block, @"bearing:?\s*([\d.]+)");
        wp.DMG = ExtractDouble(block, @"distance:?\s*([\d.]+)");
        wp.PlannedSpeed = ExtractDouble(block, @"speed:?\s*([\d.]+)");

        result.Add(wp);
    }
    return result;
}

static string FormatCoord(string degStr, string minStr, string dir, bool isLon)
{
    int deg = int.Parse(degStr);
    double min = double.Parse(minStr, CultureInfo.InvariantCulture);
    
    min = Math.Round(min, 1);
    if (min >= 60.0) { deg += 1; min = 0.0; }
    
    string degFmt = isLon ? "D3" : "D2";
    return $"{deg.ToString(degFmt)}°{min:00.0}'{dir}";
}

static double ExtractDouble(string input, string pattern)
{
    var m = Regex.Match(input, pattern, RegexOptions.IgnoreCase);
    return (m.Success && double.TryParse(m.Groups[1].Value, CultureInfo.InvariantCulture, out double v)) ? v : 0;
}

static void ExportToExcel(List<Waypoint> data, string fileName)
{
    using var workbook = new XLWorkbook();
    var ws = workbook.Worksheets.Add("Waypoints");
    
    string[] headers = { "WP No", "Position (lat)", "Position (long)", "Course", "Dist to go", "Dist made good", "Planned speed", "Remarks" };
    for (int i = 0; i < headers.Length; i++) {
        ws.Cell(1, i + 1).Value = headers[i];
        ws.Cell(1, i + 1).Style.Font.Bold = true;
        ws.Cell(1, i + 1).Style.Fill.BackgroundColor = XLColor.LightGray;
    }

    for (int i = 0; i < data.Count; i++)
    {
        var wp = data[i];
        int row = i + 2;

        ws.Cell(row, 1).Value = wp.Number;
        ws.Cell(row, 2).Value = wp.Latitude;
        ws.Cell(row, 3).Value = wp.Longitude;
        ws.Cell(row, 4).Value = wp.Course.ToString("000.0", CultureInfo.InvariantCulture) + "°";
        ws.Cell(row, 4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
        ws.Cell(row, 5).Value = wp.DTG;          
        ws.Cell(row, 6).Value = wp.DMG;          
        ws.Cell(row, 7).Value = wp.PlannedSpeed; 
        ws.Cell(row, 8).Value = wp.Remarks;
    }
    ws.Columns().AdjustToContents();
    workbook.SaveAs(fileName);
}