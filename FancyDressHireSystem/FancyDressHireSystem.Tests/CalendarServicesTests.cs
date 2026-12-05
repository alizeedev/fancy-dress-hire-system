using Microsoft.VisualStudio.TestTools.UnitTesting;
using FancyDressHireSystem.Core.Services;

namespace FancyDressHireSystem.Tests
{
    [TestClass]
    public class CalendarServiceTests
    {
        private readonly DateTime _dueDate = new DateTime(2026, 12, 12);

        //---- The file starts and ends like a real calendar file ----
        [TestMethod]
        public void BuildReturnReminder_HasCalendarStartAndEnd()
        {
            string ics = CalendarService.BuildReturnReminder("R016", "Versailles Duchess Gown", "Jane Smith", _dueDate);
            Assert.IsTrue(ics.StartsWith("BEGIN:VCALENDAR\r\n"));
            Assert.IsTrue(ics.EndsWith("END:VCALENDAR\r\n"));
        }

        //----The event is on the due date----
        [TestMethod]

        public void BuildReturnReminder_EventIsOnDueDate()
        {
            string ics = CalendarService.BuildReturnReminder("R016", "Versailles Duchess Gown", "Jane Smith", _dueDate);
            Assert.IsTrue(ics.Contains("DTSTART;VALUE=DATE:20261212"));

        }

        //----The title names the costumes ----
        [TestMethod]
        public void BuildReturnReminder_TitleNamesCostume()
        {
            string ics = CalendarService.BuildReturnReminder("R016", "Versailles Duchess Gown", "Jane Smith", _dueDate);
            Assert.IsTrue(ics.Contains("SUMMARY:Return costume: Versailles Duchess Gown"));

        }

        // ----Commas in names are escaped so calendar apps read them correctly ----
        [TestMethod]
        public void BuildReturnReminder_EscapesCommas()
        {
            string ics = CalendarService.BuildReturnReminder("R016", "Gown, Gold", "Jane Smith", _dueDate);
            Assert.IsTrue(ics.Contains("Gown\\, Gold"));

        }

        //----empty rental ID is rejected ----
        [TestMethod]
        public void BuildReturnReminder_EmptyRentalId_Throws()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
            CalendarService.BuildReturnReminder("", "Versailles Duchess Gown", "Jane Smith", _dueDate));
        }
    }
}
