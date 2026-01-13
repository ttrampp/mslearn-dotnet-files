// See https://aka.ms/new-console-template for more information
using System.IO;                                            // Provides classes for working with files, directories, and paths
using System.Collections.Generic;                           // Provides generic collection classes like List<T>
using Newtonsoft.Json;
using System.Text;                                      // Enables JSON parsing with JsonConvert (Newtonsoft.Json)
//Console.WriteLine("Hello, World!");

// Determine the current working directory of the application
// This is the folder where the program is being executed from
var currentDirectory = Directory.GetCurrentDirectory();       
// Build the full path to the "stores" directory using the current directory
// Path.Combine ensures the correct path separator is used for the OS      
var storesDirectory = Path.Combine(currentDirectory, "stores");
// Create a new folder called newDir.. a new directory... stores/201/newDir
// // // Directory.CreateDirectory(Path.Combine(Directory.GetCurrentDirectory(), "stores","201","newDir"));
// Check if the directory exists
// // // bool doesDirectoryExist = Directory.Exists(Path.Combine(Directory.GetCurrentDirectory(), "stores","201","newDir"));       
// Create a text file named greeting.txt in the current directory
// If the file exists, it will be overwritten
// // // File.WriteAllText(Path.Combine(Directory.GetCurrentDirectory(), "greeting.txt"), "Hello World!");

// Demonstration outputs for understanding paths
// Console.WriteLine(Directory.GetCurrentDirectory());                 // Print the current working directory
// Console.WriteLine($"stores{Path.DirectorySeparatorChar}201");       // Demonstrate using the OS-specific directory seperator character
// Console.WriteLine(Path.Combine("stores","201"));                    // Demonstrate building a path using Path.Combine
// Console.WriteLine(Path.GetExtension("sales.json"));                 // Demonstrate retrieving a file extension

// Retrieve a special system folder path (Documents / Home)
// This works across operating systems
// // // string docPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
// Build a file path manually using directory separators
// This is for demonstration purposes only
// // // string fileName = $"stores{Path.DirectorySeparatorChar}201{Path.DirectorySeparatorChar}sales{Path.DirectorySeparatorChar}sales.json";
// Create a FileInfo object to inspect metadata about the file
// FileInfo does not read or modify the file contents
// // // FileInfo info = new FileInfo(fileName);
// Display metadata about the file path
// // // Console.WriteLine($"Full Name: {info.FullName}{Environment.NewLine}Directory: {info.Directory}{Environment.NewLine}Extension: {info.Extension}{Environment.NewLine}Create Date: {info.CreationTime}"); // And many more

// Build the full path to the salesTotalDir directory
// This directory will store the final sales totals file
var salesTotalDir = Path.Combine(currentDirectory, "salesTotalDir");
// Create the salesTotalDir if it does not already exist
Directory.CreateDirectory(salesTotalDir);

// Find and display all JSON files under the stores directory
// Call the FindFiles funstion using the dynamically built stores directory 
//var salesFiles = FindFiles("stores");
var salesFiles = FindFiles(storesDirectory);
var salesTotal = CalculateSalesTotal(salesFiles);

CreateSalesSummary(salesFiles, salesTotalDir);
Console.WriteLine("Sales summary file created.");
// Create an empty totals.txt file inside the salesTotalDir directory
// If the file already exists, it will be overwritten
// File.WriteAllText(Path.Combine(salesTotalDir, "totals.txt"), String.Empty);       //previously commenting out so not to erase/reset the file, but going to append instead

// // // var salesJson = File.ReadAllText($"stores{Path.DirectorySeparatorChar}201{Path.DirectorySeparatorChar}sales.json");
// // // var salesData = JsonConvert.DeserializeObject<SalesTotal>(salesJson);
//Convert JSON text into a SalesTotal object
// // // var data = JsonConvert.DeserializeObject<SalesTotal>(salesJson)!;
// File.AppendAllText($"salesTotalDir{Path.DirectorySeparatorChar}totals.txt", $"{data.Total}{Environment.NewLine}"); changed to salesTotal
File.AppendAllText(Path.Combine(salesTotalDir, "totals.txt"), $"{salesTotal}{Environment.NewLine}");
// // // Console.WriteLine($"Appended Total: {data.Total}");
// // // Console.WriteLine(salesData.Total);

// Print each JSON file path found


//foreach (var file in salesFiles)
//{
//    Console.WriteLine(file);
//}

// Funtion: FindFiles
// Puropose: Recursively searches a directory for .json files
IEnumerable<string> FindFiles(string folderName)
{
    // Create a list to store matching file paths
    List<string> salesFiles = new List<string>();
    // Enumerate all files in the directory and its subdirectories
    var foundFiles = Directory.EnumerateFiles(folderName, "*", SearchOption.AllDirectories);
    // Loop through each file found
    foreach (var file in foundFiles)
    {
        // Extract the file extension
        var extension = Path.GetExtension(file);
        // Check if the file is a JSON file
        // The file name will contain the full path, so only check the end of it
        //if (file.EndsWith("sales.json"))
        if (extension == ".json")
        {
            // Add the file path to the results list
            salesFiles.Add(file);
        }
    }
    // Return the list of matching JSON files
    return salesFiles;
}
double CalculateSalesTotal(IEnumerable<string> salesFiles)
{
    double salesTotal = 0;

    // Loop over each file path in salesFiles
    foreach (var file in salesFiles)
    {      
        // Read the contents of the file
        string salesJson = File.ReadAllText(file);

        // Parse the contents as JSON
        SalesData? data = JsonConvert.DeserializeObject<SalesData?>(salesJson);
        
        // Add the amount found in the Total field to the salesTotal variable
        salesTotal += data?.Total ?? 0;
    }

    return salesTotal;
}

Console.WriteLine($"Sales total: {salesTotal.ToString("C")}");
// class SalesTotal
// {
//   public double Total { get; set; }
// }

void CreateSalesSummary(IEnumerable<string> salesFiles, string reportDirectory)
{
    var reportText = new StringBuilder();

    reportText.AppendLine("Sales Summary");
    reportText.AppendLine("--------------------------");

    var totalSales = CalculateSalesTotal(salesFiles);
    reportText.AppendLine($" Total Sales: {totalSales.ToString("C")}");      // format for currency
    reportText.AppendLine();
    reportText.AppendLine(" Details:");
    foreach (var file in salesFiles)                // do this for each sales file found
    {
        var salesJson = File.ReadAllText(file);
        SalesData? data = JsonConvert.DeserializeObject<SalesData?>(salesJson);
        var fileName = Path.GetFileName(file);      // just the filename not the whole path
        var fileTotal = data?.Total ?? 0;           // if something weird is found, don't crash, just use zero

        reportText.AppendLine($" {fileName}: {fileTotal.ToString("C")}");
    }
    File.WriteAllText(Path.Combine(reportDirectory, "sales-summary.txt"), reportText.ToString()); 
}

record SalesData (double Total);
