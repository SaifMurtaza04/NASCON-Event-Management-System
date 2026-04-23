using System;
using System.Data.SqlClient;
using System.Linq;

public class EventReminderEventArgs : EventArgs
{
    public string EventName { get; set; }
    public DateTime EventDate { get; set; }

    public EventReminderEventArgs(string eventName, DateTime eventDate)
    {
        EventName = eventName;
        EventDate = eventDate;
    }
}

public class EventReminderScheduler
{
    private string connectionString = "Data Source=DESKTOP-1RG1AL0\\SQLEXPRESS;Database=nascon;Integrated Security=True";
    private int currentUserId;

    // Define the event
    public event EventHandler<EventReminderEventArgs> EventReminder;

    public EventReminderScheduler(int userId)
    {
        currentUserId = userId;
    }

    // Check for upcoming events
    public void CheckUpcomingEvents()
    {
        DateTime currentDate = DateTime.Now;
        DateTime reminderWindowStart = currentDate;
        DateTime reminderWindowEnd = currentDate.AddHours(24);

        using (SqlConnection con = new SqlConnection(connectionString))
        {
            string query = @"
                SELECT e.EventID, e.EventName, e.EventDate
                FROM Events e
                JOIN EventRegistrations er ON e.EventID = er.EventID
                WHERE er.ParticipantID = @UserID
                AND e.EventDate BETWEEN @Start AND @End";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@UserID", currentUserId);
            cmd.Parameters.AddWithValue("@Start", reminderWindowStart);
            cmd.Parameters.AddWithValue("@End", reminderWindowEnd);

            con.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                string eventName = reader["EventName"].ToString();
                DateTime eventDate = Convert.ToDateTime(reader["EventDate"]);

                // Trigger the event if the event is within the next 24 hours
                OnEventReminder(new EventReminderEventArgs(eventName, eventDate));
            }
            con.Close();
        }
    }

    // This method raises the event
    protected virtual void OnEventReminder(EventReminderEventArgs e)
    {
        EventReminder?.Invoke(this, e);  // Raise the event
    }
}
