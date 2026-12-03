using System.Collections.ObjectModel;
using TaibahMauiApp.Models;

namespace TaibahMauiApp;

public partial class CalendarPage : ContentPage
{
    private ObservableCollection<Appointment> Appointments { get; set; } = new ObservableCollection<Appointment>();
    private int nextId = 1;

    public CalendarPage()
    {
        InitializeComponent();

        // Sample initial data matching Lab 9 screenshot
        Appointments.Add(new Appointment
        {
            Id = nextId++,
            Title = "Appointment 2",
            Description = "Finish task 1",
            Day = new DateTime(2023, 9, 9),
            Time = new TimeSpan(0, 0, 0)
        });

        appointmentListView.ItemsSource = Appointments;
    }

    private void OnAddAppointmentClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtTitle.Text))
        {
            DisplayAlert("Validation", "Please enter a title", "OK");
            return;
        }

        Appointments.Add(new Appointment
        {
            Id = nextId++,
            Title = txtTitle.Text,
            Description = txtDesc.Text ?? "",
            Day = dpAppointment.Date ?? DateTime.Now,
            Time = tpAppointment.Time ?? TimeSpan.Zero
        });

        txtTitle.Text = "";
        txtDesc.Text = "";
    }

    private void OnDeleteInvoked(object sender, EventArgs e)
    {
        if (sender is SwipeItem swipeItem && swipeItem.BindingContext is Appointment appointment)
        {
            Appointments.Remove(appointment);
            DisplayAlert("Deleted", "Appointment removed", "OK");
        }
    }

    private void OnEditInvoked(object sender, EventArgs e)
    {
        if (sender is SwipeItem swipeItem && swipeItem.BindingContext is Appointment appointment)
        {
            txtTitle.Text = appointment.Title;
            txtDesc.Text = appointment.Description;
            dpAppointment.Date = appointment.Day;
            tpAppointment.Time = appointment.Time;
            Appointments.Remove(appointment);
        }
    }
}
