using Microsoft.VisualStudio.TestTools.UnitTesting;
using FancyDressHireSystem.Core.Services;

namespace FancyDressHireSystem.Tests
{
    [TestClass]
    public class LateFeeCalculatorTests
    {
        private readonly DateTime _dueDate = new DateTime(2026, 12, 10);

        // ---Returned on the due date, no late fee ---
        [TestMethod]
        public void Calculate_ReturnedOnDueDate_IsZero()
        {
            decimal fee = LateFeeCalculator.Calculate(1000m, _dueDate, _dueDate);
            Assert.AreEqual(0m, fee);

        }

        // ---Returned before due date (2 days early), no fee ---
        [TestMethod]
        public void Calculate_ReturnedEarly_IsZero()
        {
            decimal fee = LateFeeCalculator.Calculate(1000m, _dueDate, _dueDate.AddDays(-2));
            Assert.AreEqual(0m, fee);

        }

        // --- One day late: 1.5 * 1000 *1 = 1500 ---
        [TestMethod]
        public void Calculate_OneDayLate_IsOneAndAHalfTimesPrice()
        {
            decimal fee = LateFeeCalculator.Calculate(1000m, _dueDate, _dueDate.AddDays(1));
            Assert.AreEqual(1500m, fee);
        }

        //--- 3 days late: 1.5 * 800 * 3 = 3600 (800 is a made up dailyhireprice) --- 
        [TestMethod]
        public void Calculate_ThreeDaysLate_MultipliedByDays()
        {
            decimal fee = LateFeeCalculator.Calculate(800m, _dueDate, _dueDate.AddDays(3));
            Assert.AreEqual(3600m, fee);
        }

        // --- time of the day is ignored ---
        [TestMethod]
        public void Calculate_LateOnDueDate_IgnoresTimeOfDay()
        {
            decimal fee = LateFeeCalculator.Calculate(1000m, _dueDate, _dueDate.AddHours(23));
            Assert.AreEqual(0m, fee);

        }

        // --- price with cents : 1.5 * 650.50(made up price) *2 (2 days late) = 1951.50 ---
        [TestMethod]
        public void Calculate_PriceWithCents_RoundsToTwoDecimals()
        {
            decimal fee = LateFeeCalculator.Calculate(650.50m, _dueDate, _dueDate.AddDays(2));
            Assert.AreEqual(1951.50m, fee);
        }

        // --- Zero or negative price is not allowed ---
        [TestMethod]
        public void Calculate_ZeroPrice_Throws()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
                LateFeeCalculator.Calculate(0m, _dueDate, _dueDate.AddDays(1)));
        }
        // --- Negative price is not allowed ---
        [TestMethod]
        public void Calculate_NegativePrice_Throws()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
                LateFeeCalculator.Calculate(-50m, _dueDate, _dueDate.AddDays(1)));
        }
    }
}
