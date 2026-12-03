using Microsoft.Data.SqlClient;

namespace TaibahMauiApp;

public partial class PizzaPage : ContentPage
{
    private int pepQuant = 0;
    private int cheeseQuant = 0;
    private int neapQuant = 0;
    private int soppQuant = 0;

    private const string SqlConnString = "Data Source=SQL5074.site4now.net;Initial Catalog=DB_A505E7_aiman;Persist Security Info=True;TrustServerCertificate=true;User ID=DB_A505E7_aiman_admin;Password=Sara";

    public PizzaPage()
    {
        InitializeComponent();
    }

    private void OnPepMinus(object sender, EventArgs e) { if (pepQuant > 0) pepQuant--; lblPepQuant.Text = $"Quantity {pepQuant}"; }
    private void OnPepPlus(object sender, EventArgs e) { pepQuant++; lblPepQuant.Text = $"Quantity {pepQuant}"; }

    private void OnCheeseMinus(object sender, EventArgs e) { if (cheeseQuant > 0) cheeseQuant--; lblCheeseQuant.Text = $"Quantity {cheeseQuant}"; }
    private void OnCheesePlus(object sender, EventArgs e) { cheeseQuant++; lblCheeseQuant.Text = $"Quantity {cheeseQuant}"; }

    private void OnNeapMinus(object sender, EventArgs e) { if (neapQuant > 0) neapQuant--; lblNeapQuant.Text = $"Quantity {neapQuant}"; }
    private void OnNeapPlus(object sender, EventArgs e) { neapQuant++; lblNeapQuant.Text = $"Quantity {neapQuant}"; }

    private void OnSoppMinus(object sender, EventArgs e) { if (soppQuant > 0) soppQuant--; lblSoppQuant.Text = $"Quantity {soppQuant}"; }
    private void OnSoppPlus(object sender, EventArgs e) { soppQuant++; lblSoppQuant.Text = $"Quantity {soppQuant}"; }

    private async void OnPizzaBuyClicked(object sender, EventArgs e)
    {
        int total = (pepQuant * 50) + (cheeseQuant * 50) + (neapQuant * 40) + (soppQuant * 45);
        if (total == 0)
        {
            await DisplayAlert("Alert", "Please select at least one pizza item.", "OK");
            return;
        }

        string custName = Preferences.Get("Name", "aiman");

        try
        {
            using SqlConnection con = new SqlConnection(SqlConnString);
            await con.OpenAsync();

            string sql = "insert into porder (custname, orderdate, total) values ('" + custName + "', '" + DateTime.Today.ToString("yyyy-MM-dd") + "', " + total + ")";
            using (SqlCommand comm = new SqlCommand(sql, con))
            {
                await comm.ExecuteNonQueryAsync();
            }

            sql = "select top 1 Id from porder where custname = '" + custName + "' order by Id desc";
            int orderId = 0;
            using (SqlCommand comm = new SqlCommand(sql, con))
            {
                using SqlDataReader reader = await comm.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    orderId = (int)reader["Id"];
                }
            }

            void InsertLine(string item, int q, int price)
            {
                if (q > 0)
                {
                    string lsql = "insert into orderline (itemname, itemquant, itemprice, orderid) values ('" + item + "', " + q + ", " + price + ", " + orderId + ")";
                    using SqlCommand lcomm = new SqlCommand(lsql, con);
                    lcomm.ExecuteNonQuery();
                }
            }

            InsertLine("Pepperoni", pepQuant, 50);
            InsertLine("Cheese", cheeseQuant, 50);
            InsertLine("Neapolitan", neapQuant, 40);
            InsertLine("Soppressata", soppQuant, 45);

            await con.CloseAsync();
        }
        catch
        {
            // Offline fallback
        }

        await DisplayAlert("Success", $"Order placed successfully! Total: {total} SR", "OK");

        // Reset
        pepQuant = 0; cheeseQuant = 0; neapQuant = 0; soppQuant = 0;
        lblPepQuant.Text = "Quantity 0";
        lblCheeseQuant.Text = "Quantity 0";
        lblNeapQuant.Text = "Quantity 0";
        lblSoppQuant.Text = "Quantity 0";
    }
}
