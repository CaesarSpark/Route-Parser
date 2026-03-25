# Route Parser (Marine Navigation Tool)

Small app for automatic extracting of ECDIS Waypoints data from PDF and convert it as main required template in Excel.

### Main features:
* **Automatic parsing**: Extracting coordinates, courses, distances (DMG/DTG) and speed.
* **Naming**: Takes passage name directly from PDF.
* **Portability**: Works without installation, saving results in any folder, where program located.

### How to use:
1. Drag your PDF-file directry on program file `Route_Parser.exe`.
2. Program process file in background.
3. Excel-file creates in same folder, where program located.

### Technologies:
* C#, .NET 10
* PdfPig (PDF parsing)
* ClosedXML (Excel generation)