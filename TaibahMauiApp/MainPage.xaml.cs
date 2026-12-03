using System.Collections.ObjectModel;
using System.Globalization;
using Microsoft.Data.SqlClient;
using TaibahMauiApp.Models;

namespace TaibahMauiApp;

public partial class MainPage : ContentPage
{
    public ObservableCollection<Book> Books { get; set; } = new ObservableCollection<Book>();

    // Remote database connection string from Lab 10 manual
    private const string SqlConnString = "Data Source=SQL5074.site4now.net;Initial Catalog=DB_A505E7_aiman;Persist Security Info=True;TrustServerCertificate=true;User ID=DB_A505E7_aiman_admin;Password=Sara";

    public MainPage()
    {
        InitializeComponent();

        // Slide 84: Automatic login check using Preferences
        // If user already logged in, navigate directly to Page1
        if (Preferences.ContainsKey("Name"))
        {
            Navigation.PushAsync(new Page1());
        }

        // Lab 8 Part 4: Populate Books
        Books.Add(new Book { Title = "Programming C#", Price = 50, ImageUrl = "book1.png" });
        Books.Add(new Book { Title = "Database Systems", Price = 150, ImageUrl = "book2.png" });
        Books.Add(new Book { Title = "Web Development", Price = 250, ImageUrl = "book3.png" });

        myListView.ItemsSource = Books;
    }

    // Lab 8 Part 4: ListView Selection handler
    private void myListView_ItemSelected(object sender, SelectedItemChangedEventArgs e)
    {
        if (e.SelectedItem is Book selectedBook)
        {
            DisplayAlert("Alert", "You have been selected " + selectedBook.Title, "OK");
            ((ListView)sender).SelectedItem = null;
        }
    }

    // Lab 10 Part 1 / Lab 8 Part 4 (Slide 84): Login Button Clicked
    private async void OnLoginClicked(object sender, EventArgs e)
    {
        string username = txt1.Text?.Trim() ?? "";
        string password = txt2.Text?.Trim() ?? "";

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            await DisplayAlert("Alert", "Please enter both username and password", "OK");
            return;
        }

        // Check SQL Server first
        try
        {
            using SqlConnection con = new SqlConnection(SqlConnString);
            string sql = "SELECT * FROM usertable where username = '" + username + "' and userpass = '" + password + "' ";
            using SqlCommand comm = new SqlCommand(sql, con);
            await con.OpenAsync();
            using SqlDataReader reader = await comm.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                Preferences.Set("Name", username);
                Preferences.Set("Pass", password);
                txt1.Text = "";
                txt2.Text = "";
                await Navigation.PushAsync(new Page1());
                return;
            }
        }
        catch
        {
            // Offline local user repository support
        }

        // Local registered users or default lab accounts
        string storedPass = Preferences.Get("User_" + username, "");
        if (!string.IsNullOrEmpty(storedPass) && storedPass == password)
        {
            Preferences.Set("Name", username);
            Preferences.Set("Pass", password);
            txt1.Text = "";
            txt2.Text = "";
            await Navigation.PushAsync(new Page1());
            return;
        }

        if ((username == "aiman" && password == "1234") || (username == "ali" && password == "5678"))
        {
            Preferences.Set("Name", username);
            Preferences.Set("Pass", password);
            txt1.Text = "";
            txt2.Text = "";
            await Navigation.PushAsync(new Page1());
            return;
        }

        await DisplayAlert("Alert", "Wrong username or password", "OK");
    }

    private async void OnRegisterNavigationClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Page1());
    }
}
