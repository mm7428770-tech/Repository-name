namespace TaibahMauiApp;

public partial class LocationPage : ContentPage
{
    public LocationPage()
    {
        InitializeComponent();
    }

    private async void Button_Clicked(object sender, EventArgs e)
    {
        try
        {
            var location = await Geolocation.GetLocationAsync();
            if (location != null)
            {
                lbl1.Text = $"Latitude: {location.Latitude}, Longitude: {location.Longitude}";
                var options = new MapLaunchOptions { Name = "my building" };
                await Map.OpenAsync(location, options);
            }
            else
            {
                lbl1.Text = "Location not available";
            }
        }
        catch (Exception ex)
        {
            lbl1.Text = "Error: " + ex.Message;
        }
    }

    private async void Button_Clicked_2(object sender, EventArgs e)
    {
        try
        {
            // Destination location (Taibah University, Madinah coordinates)
            var location = new Location(24.4672, 39.6111);
            var options = new MapLaunchOptions { NavigationMode = NavigationMode.Driving };
            await Map.OpenAsync(location, options);
        }
        catch (Exception ex)
        {
            lbl2.Text = "Error: " + ex.Message;
        }
    }
}
