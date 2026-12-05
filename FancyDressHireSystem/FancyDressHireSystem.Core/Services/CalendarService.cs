using System.Text;

namespace FancyDressHireSystem.Core.Services
{
    ///<summary>
    ///Build .ics(iCalendar) files so a rental's due date can be added to any calendar app.
    ///Reference: RFC 5545 (Internet Calendaring and Scheduling, iCalendar)</summary>
    public static class CalendarService
    {
        ///<summary>
        ///Builds a return reminder: all day event on the due date with an alert the day before.
        ///</summary>
        /// <param name="rentalId">The rental,e.g. "R016".</param>
        /// <param name="costumeName">The costume being returned.</param>
        /// <param name="customerName">The customer who hired it.</param>
        /// <param name="dueDate">The day the costume must come back.</param>
        /// <returns>The full .ics file as text.</returns>
        public static string BuildReturnReminder(string rentalId, string costumeName, string customerName, DateTime dueDate)
        {
            if (string.IsNullOrWhiteSpace(rentalId))
                throw new ArgumentException("Rental ID cannot be empty");
            StringBuilder ics = new StringBuilder();

            //iCalendar lines must end with CRLF ("\r\n")
            AddLine(ics, "BEGIN:VCALENDAR");
            AddLine(ics, "VERSION:2.0");
            AddLine(ics, "PRODID:-//Grand Atelier//Fancy Dress Hire//EN");
            AddLine(ics, "METHOD:PUBLISH");
            AddLine(ics, "BEGIN:VEVENT");
            AddLine(ics, "UID:" + rentalId + "@grand-atelier"); //unique ID for this event
            AddLine(ics, "DTSTAMP:" + DateTime.UtcNow.ToString("yyyyMMdd'T'HHmmss'Z'")); //when the file was made
            AddLine(ics, "DTSTART;VALUE=DATE:" + dueDate.ToString("yyyyMMdd")); //all day event on the due date
            AddLine(ics, "DTEND;VALUE=DATE:" + dueDate.AddDays(1).ToString("yyyyMMdd"));
            AddLine(ics, "SUMMARY:" + Escape("Return costume: " + costumeName));
            AddLine(ics, "DESCRIPTION:" + Escape($"Rental {rentalId} for {customerName} is due back today at Grand Atelier. " + "Late returns cost 1.5x the daily price per day."));

            //Reminder alert one day before
            AddLine(ics, "BEGIN:VALARM");
            AddLine(ics, "TRIGGER:-P1D");
            AddLine(ics, "ACTION:DISPLAY");
            AddLine(ics, "DESCRIPTION:" + Escape("Costume return due tomorrow: " + costumeName));
            AddLine(ics, "END:VALARM");
            AddLine(ics, "END:VEVENT");
            AddLine(ics, "END:VCALENDAR");

            return ics.ToString();

        }

        ///<summary>
        ///Adds one line with CRRLF ending that iCalendar requires
        ///</summary>
        private static void AddLine(StringBuilder ics, string line)
        {
            ics.Append(line).Append("\r\n");
        }

        ///<summary>
        ///Escape characters that have a special meaning in iCalendar text.
        ///(backslash, comma, semicolon, new line)
        ///</summary>
        private static string Escape(string text)
        {
            return text
                .Replace("\\", "\\\\")
                .Replace(";", "\\;")
                .Replace(",", "\\,")
                .Replace("\n", "\\n");
        }
    }
}
