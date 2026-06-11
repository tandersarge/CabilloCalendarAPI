namespace CabilloCalendarAPI.Models
{
    public class CalendarEvent
    {
        public int EventId { get; set; }
        public string EventDate { get; set; } = string.Empty;
        public string EventDescription { get; set; } = string.Empty;
    }
}