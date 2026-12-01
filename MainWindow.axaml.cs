using Avalonia.Controls;
using Avalonia.Interactivity;

namespace DatabasesLab;

/// <summary>
/// The lost and found desk. The window asks the database and shows what it says.
/// It never keeps its own copy of the items.
/// </summary>
public partial class MainWindow : Window
{
    private readonly LostAndFoundDb db;

    /// <summary>Opens the desk on lostandfound.db, next to the program. (Given)</summary>
    public MainWindow() : this("lostandfound.db")
    {
    }

    /// <summary>Opens the desk on any database file. The lab check uses this one. (Given, plus Part C)</summary>
    public MainWindow(string databasePath)
    {
        InitializeComponent();
        db = new LostAndFoundDb(databasePath);


        db.CreateTable();
        ShowItems();
    }

    // Refills the list with items from the database and updates the count text.
    private void ShowItems()
    {
        ItemsList.Items.Clear();
        foreach (FoundItem item in db.Search(SearchBox.Text ?? ""))
        {
        ItemsList.Items.Add(item);
        }
        CountText.Text = "Waiting to be claimed: " + db.Count();
    }

    // Saves a new item from the two boxes and shows the result or the error.
    private void AddButton_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            FoundItem item = db.Add(DescriptionBox.Text ?? "",
                                    LocationBox.Text ?? "");
            DescriptionBox.Text = "";
            LocationBox.Text = "";
            StatusText.Text = "Added: " + item;
            ShowItems();
        }
        catch (ArgumentException ex)
        {
            StatusText.Text = ex.Message;
        }
    }

    // Claims the selected item and reports whether it worked.
    private void ClaimButton_Click(object? sender, RoutedEventArgs e)
    {
        FoundItem? item = ItemsList.SelectedItem as FoundItem;

        if (item == null)
        {
            StatusText.Text = "Select an item to claim.";
        }
        else if (db.Claim(item.Id))
        {
            StatusText.Text = "Claimed: " + item;
            ShowItems();
        }
        else
        {
            StatusText.Text = "That item was already claimed.";
            ShowItems();
        }
    }

    // Refreshes the list whenever the search text changes.
    private void SearchBox_TextChanged(object? sender, TextChangedEventArgs e)
    {
        ShowItems();
    }
}
