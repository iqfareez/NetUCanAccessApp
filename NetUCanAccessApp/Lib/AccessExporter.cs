using System.Diagnostics;

namespace NetUCanAccessApp.Lib;

public class AccessExporter
{
    /// <summary>
    /// Start export the Access database
    /// </summary>
    public static void ExportFile()
    {
        // Load driver
        java.lang.Class.forName("net.ucanaccess.jdbc.UcanaccessDriver");
        
        // Create a copy from Access template file
        var tempDirectory = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), "NetUCanAccessApp"));
        var randomString = Path.GetFileNameWithoutExtension(Path.GetRandomFileName());
        var accessDatabase = Path.Combine(tempDirectory.FullName, $"Access_{randomString}.mdb");
        File.WriteAllBytes(accessDatabase, Properties.Resources.SampleDatabaseTemplate);
        
        // build the connection string
        var connectionString = $"jdbc:ucanaccess://{accessDatabase}";
        var stopwatch = Stopwatch.StartNew();
        
        Console.WriteLine($"Connecting to the database at {connectionString}");
        var connection = java.sql.DriverManager.getConnection(connectionString);
        stopwatch.Stop();
        Console.WriteLine("Connected to the database in " + stopwatch.ElapsedMilliseconds + " ms");
        
        // Add some data to the database
        const string insertSql = "INSERT INTO [Contacts] (ID, [First Name], [Last Name], [Address], [Occupation], [Age], [Remarks]) VALUES(?, ?, ?, ?, ?, ?, ?);";
        using (var insertStatement = connection.prepareStatement(insertSql))
        {
            var randomKey = new Random().Next(30);
            insertStatement.setInt(1, randomKey);
            insertStatement.setString(2, "Saiful");
            insertStatement.setString(3, "Ahmad");
            insertStatement.setString(4, "Sg. Besar");
            insertStatement.setString(5, "Software Engineer");
            insertStatement.setInt(6, 21);
            insertStatement.setString(7, "");
            insertStatement.executeUpdate();

            insertStatement.setInt(1, randomKey + 1);
            insertStatement.setString(2, "Humaira");
            insertStatement.setString(3, "Ismail");
            insertStatement.setString(4, "Kota Kemuning");
            insertStatement.setString(5, "Farmer");
            insertStatement.setInt(6, 40);
            insertStatement.setString(7, "Test");
            insertStatement.executeUpdate();
        }

        // Read back the updated table
        const string readSql = "SELECT ID, [First Name], [Last Name], [Address], [Occupation], [Age], [Remarks] FROM [Contacts];";
        using var readStatement = connection.prepareStatement(readSql);
        using var resultSet = readStatement.executeQuery();

        while (resultSet.next())
        {
            Console.WriteLine(
                "ID={0}, First Name={1}, Last Name={2}, Address={3}, Occupation={4}, Age={5}, Remarks={6}",
                resultSet.getInt("ID"),
                resultSet.getString("First Name"),
                resultSet.getString("Last Name"),
                resultSet.getString("Address"),
                resultSet.getString("Occupation"),
                resultSet.getInt("Age"),
                resultSet.getString("Remarks"));
        }
        
        // TIP: Use preparedStatement method instead of createStatement to avoid possibly unwanted behavior.
        // Bad Example 1:
        var randomNum = new Random().Next(30, 50);
        var badInsertStatement = $"INSERT INTO [Contacts] (ID, [First Name], [Last Name]) VALUES ({randomNum}, 'Bad Example 1', 'My text have [square bracket]. Hi.')";
        using var createStatement = connection.createStatement();
        createStatement.execute(badInsertStatement);
        
        // Good Example 1:
        var goodInsertStatement = "INSERT INTO [Contacts] (ID, [First Name], [Last Name]) VALUES (?, ?, ?)";
        using (var goodStatement = connection.prepareStatement(goodInsertStatement))
        {
            goodStatement.setInt(1, ++randomNum); 
            goodStatement.setString(2, "Good Example 2");
            goodStatement.setString(3, "My text have [square bracket]. Hi.");
            goodStatement.executeUpdate();
        }
        
        // Bad Example 2:
        badInsertStatement = $"INSERT INTO [Contacts] (ID, [First Name], [Last Name]) VALUES ({++randomNum}, 'Bad Example 2', 'SomeText; Union; World')";
        createStatement.execute(badInsertStatement);
        
        // Good Example 2:
        using (var goodStatement = connection.prepareStatement(goodInsertStatement))
        {
            goodStatement.setInt(1, ++randomNum); 
            goodStatement.setString(2, "Good Example 3");
            goodStatement.setString(3, "SomeText; Union; World");
            goodStatement.executeUpdate();
        }

        // Disconnect db
        connection.close();
        Console.WriteLine("Connection closed");
    }
}