using Microsoft.Data.Sqlite;

namespace DatabasesLab;

/// <summary>
/// Saves and loads found items in a SQLite database file.
/// Every method opens its own connection and closes it before it returns.
/// </summary>
public class LostAndFoundDb
{
    private readonly string connectionString;

    /// <summary>Remembers which database file to use. Nothing is opened yet. (Given)</summary>
    public LostAndFoundDb(string path)
    {
        connectionString = "Data Source=" + path;
    }


    // Creates a new connection to the database file, opens it, and returns it.
    private SqliteConnection Open()
    {
        SqliteConnection connection = new SqliteConnection(connectionString);
        connection.Open();
        return connection;
    }

    // Creates the items table if the database file doesn't have it yet.
    public void CreateTable()
    {
        using SqliteConnection connection = Open();
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS items (
                id          INTEGER PRIMARY KEY AUTOINCREMENT,
                description TEXT NOT NULL,
                location    TEXT NOT NULL
            )
            """;
        command.ExecuteNonQuery();
    }

    // Saves a new item using parameters and returns it with the id the database assigned.
    public FoundItem Add(string description, string location)
    {
        FoundItem draft = new FoundItem(0, description, location);

        using SqliteConnection connection = Open();
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO items (description, location)
            VALUES (@description, @location)
            RETURNING id
            """;
        command.Parameters.AddWithValue("@description", draft.Description);
        command.Parameters.AddWithValue("@location", draft.Location);

        int id = Convert.ToInt32(command.ExecuteScalar());
        return new FoundItem(id, draft.Description, draft.Location);
    }

    // Deletes the item with the given id and returns true if a row was deleted.
    public bool Claim(int id)
    {
        using SqliteConnection connection = Open();
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = "DELETE FROM items WHERE id = @id";
        command.Parameters.AddWithValue("@id", id);

        int rowsDeleted = command.ExecuteNonQuery();
        return rowsDeleted == 1;
    }

    // ---------------------------------------------------------------
    // Part B: read it back
    // ---------------------------------------------------------------

    // TODO Part B (demo): run the command's SELECT and turn every row into a FoundItem.
    private static List<FoundItem> ReadItems(SqliteCommand command)
    {
        throw new NotImplementedException("TODO Part B: ReadItems");
    }

    // TODO Part B (demo): return every item, oldest first.
    public List<FoundItem> All()
    {
        throw new NotImplementedException("TODO Part B: All");
    }

    // TODO Part B (demo): return how many items are waiting to be claimed.
    public int Count()
    {
        throw new NotImplementedException("TODO Part B: Count");
    }

    // TODO Exercise 2: return items whose description or location contains the word, oldest first.
    public List<FoundItem> Search(string word)
    {
        throw new NotImplementedException("TODO Exercise 2: Search");
    }
}
