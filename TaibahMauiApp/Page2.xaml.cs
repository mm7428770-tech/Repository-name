using System.Collections.ObjectModel;
using Microsoft.Data.SqlClient;
using TaibahMauiApp.Models;

namespace TaibahMauiApp;

public partial class Page2 : ContentPage
{
    private static List<Book> BuyBooks = new List<Book>();
    private const string SqlConnString = "Data Source=SQL5074.site4now.net;Initial Catalog=DB_A505E7_aiman;Persist Security Info=True;TrustServerCertificate=true;User ID=DB_A505E7_aiman_admin;Password=Sa05";

    public Page2()
    {
        InitializeComponent();
        cartListView.ItemsSource = BuyBooks;
    }

    public Page2(Book bk)
    {
        InitializeComponent();

        bool flage = false;
        foreach (var book in BuyBooks.ToList())
        {
            if (book.Title == bk.Title)
            {
                flage = true;
                book.quant++;
            }
        }

        if (flage == false)
        {
            BuyBooks.Add(bk);
        }

        cartListView.ItemsSource = null;
        cartListView.ItemsSource = BuyBooks;
    }

    // Back to Page 1
    private void Button_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new Page1());
    }

    // Buy Button Clicked: Processes order, lines, updates quantities in SQL Server
    private async void Button_Clicked_1(object sender, EventArgs e)
    {
        if (BuyBooks.Count == 0)
        {
            await DisplayAlert("Cart", "Your cart is empty!", "OK");
            return;
        }

        int tot = 0;
        string custname = Preferences.Get("Name", "aiman");

        try
        {
            using SqlConnection con = new SqlConnection(SqlConnString);
            await con.OpenAsync();

            string sql = "insert into bookorder (custname, orderdate, total) values ('" + custname + "', '" + DateTime.Today.ToString("yyyy-MM-dd") + "', 0)";
            using (SqlCommand comm = new SqlCommand(sql, con))
            {
                await comm.ExecuteNonQueryAsync();
            }

            sql = "select * from bookorder where custname= '" + custname + "' order by id desc";
            int idd = 0;
            using (SqlCommand comm = new SqlCommand(sql, con))
            {
                using SqlDataReader reader = await comm.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    idd = (int)reader["id"];
                }
            }

            foreach (var book in BuyBooks.ToList())
            {
                if (book.quant > 0)
                {
                    sql = "insert into orderline (orderid, itemname, itemquant, itemprice) values ('" + idd + "', '" + book.Title + "', '" + book.quant + "', '" + book.Price + "')";
                    using (SqlCommand comm = new SqlCommand(sql, con))
                    {
                        await comm.ExecuteNonQueryAsync();
                    }

                    sql = "UPDATE book SET bookquantity = bookquantity - " + book.quant + " where title = '" + book.Title + "'";
                    using (SqlCommand comm = new SqlCommand(sql, con))
                    {
                        await comm.ExecuteNonQueryAsync();
                    }

                    tot = tot + (book.quant * book.Price);
                }
            }

            sql = "UPDATE bookorder SET total = " + tot + " where Id = " + idd;
            using (SqlCommand comm = new SqlCommand(sql, con))
            {
                await comm.ExecuteNonQueryAsync();
            }

            await con.CloseAsync();
        }
        catch
        {
            // Calculate total offline if remote SQL Server is unavailable
            foreach (var book in BuyBooks)
            {
                tot += book.quant * book.Price;
            }
        }

        await DisplayAlert("Alert", "Thank You for your purchase you need to pay " + tot, "OK");
        BuyBooks.Clear();
        cartListView.ItemsSource = null;
    }

    // Logout Button Clicked
    private async void ImageButton_Clicked(object sender, EventArgs e)
    {
        if (Preferences.ContainsKey("Name"))
        {
            Preferences.Remove("Pass");
            Preferences.Remove("Name");
        }
        await Navigation.PushAsync(new MainPage());
    }
}
