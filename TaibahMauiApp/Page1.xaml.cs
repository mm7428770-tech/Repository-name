using System.Collections.ObjectModel;
using Microsoft.Data.SqlClient;
using TaibahMauiApp.Models;

namespace TaibahMauiApp;

public partial class Page1 : ContentPage
{
    private List<BookCata> BookC = new List<BookCata>();
    private const string SqlConnString = "Data Source=SQL5074.site4now.net;Initial Catalog=DB_A505E7_aiman;Persist Security Info=True;TrustServerCertificate=true;User ID=DB_A505E7_aiman_admin;Password=Sara";

    public Page1()
    {
        InitializeComponent();

        // Lab 10 Part 2: Category list
        BookC.Add(new BookCata { cataTitle = "Science Books", ImageUrl = "b1.png", cata = 1 });
        BookC.Add(new BookCata { cataTitle = "Programming", ImageUrl = "b2.png", cata = 2 });
        BookC.Add(new BookCata { cataTitle = "Math Books", ImageUrl = "b3.png", cata = 3 });
        BookC.Add(new BookCata { cataTitle = "IT Books", ImageUrl = "b4.png", cata = 4 });
        BookC.Add(new BookCata { cataTitle = "General Books", ImageUrl = "b5.png", cata = 5 });
        BookC.Add(new BookCata { cataTitle = "Data Science", ImageUrl = "b6.png", cata = 6 });

        collView.ItemsSource = BookC;
    }

    // Slide 86: Logout handler
    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        if (Preferences.ContainsKey("Name"))
        {
            Preferences.Remove("Pass");
            Preferences.Remove("Name");
        }
        await DisplayAlert("Success", "Logged out successfully", "OK");
        await Navigation.PopToRootAsync();
    }

    // Lab 10 Part 2: Category selection changed -> load books from SQL Server
    private async void OnCollectionViewSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not BookCata current)
            return;

        List<Book> books = new List<Book>();

        try
        {
            using SqlConnection con = new SqlConnection(SqlConnString);
            string sql = "SELECT * FROM book where category = '" + current.cata + "'";
            using SqlCommand comm = new SqlCommand(sql, con);
            await con.OpenAsync();
            using SqlDataReader reader = await comm.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                books.Add(new Book
                {
                    Title = reader["title"]?.ToString() ?? "",
                    Price = reader["price"] != DBNull.Value ? Convert.ToInt32(reader["price"]) : 0,
                    ImageUrl = reader["imgfile"]?.ToString() ?? "book1.png",
                    info = reader["info"]?.ToString() ?? ""
                });
            }
        }
        catch
        {
            // Offline demo data matching category
            if (current.cata == 1)
            {
                books.Add(new Book { Title = "The Psychology of Money", Price = 100, ImageUrl = "book1.png", info = "Finance" });
                books.Add(new Book { Title = "Think and Grow Rich", Price = 120, ImageUrl = "book2.png", info = "Success" });
            }
            else if (current.cata == 2)
            {
                books.Add(new Book { Title = "C# and .NET MAUI Mastery", Price = 150, ImageUrl = "book2.png", info = "Coding" });
                books.Add(new Book { Title = "ASP.NET Core in Action", Price = 180, ImageUrl = "book3.png", info = "Web" });
            }
            else
            {
                books.Add(new Book { Title = "A Beginner Guide To Data", Price = 90, ImageUrl = "book3.png", info = "Data" });
                books.Add(new Book { Title = "Computer Networking Basics", Price = 110, ImageUrl = "book1.png", info = "Tech" });
            }
        }

        myListView.ItemsSource = books;
    }

    // Lab 10 Part 2: Book selected -> navigate to Page2(selectedBook)
    private async void myListView_ItemSelected(object sender, SelectedItemChangedEventArgs e)
    {
        if (e.SelectedItem is Book selectedBook)
        {
            selectedBook.quant = 1;
            await Navigation.PushAsync(new Page2(selectedBook));
            ((ListView)sender).SelectedItem = null;
        }
    }

    // Lab 8 Part 2: Register Button Clicked
    private async void Button_Clicked(object sender, EventArgs e)
    {
        string username = regTxt1.Text?.Trim() ?? "";
        string password = regTxt2.Text?.Trim() ?? "";
        string birthDate = dpick.Date?.ToString("d/M/yyyy") ?? "";
        string specialization = picker.SelectedItem?.ToString() ?? "Not Selected";

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            await DisplayAlert("Validation", "Please enter both Username and Password to register.", "OK");
            return;
        }

        // Save new user locally so they can log in
        Preferences.Set("User_" + username, password);

        // Try to save to remote DB if accessible
        try
        {
            using SqlConnection con = new SqlConnection(SqlConnString);
            string sql = "INSERT INTO usertable (username, userpass) VALUES ('" + username + "', '" + password + "')";
            using SqlCommand comm = new SqlCommand(sql, con);
            await con.OpenAsync();
            await comm.ExecuteNonQueryAsync();
        }
        catch
        {
            // Offline fallback
        }

        await DisplayAlert("Registration Success", "Account created successfully for " + username + "! You can now log in.", "OK");
        await Navigation.PopToRootAsync();
    }
}
