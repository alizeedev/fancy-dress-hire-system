namespace FancyDressHireSystem.Core.Services
{
    ///<summary>
    ///It works out the late fee for a costume that is returned after its due date
    ///If returned on time or early, lateFee=0, otherwise, fee = 1.5 * daily hire price * days late
    ///</summary>
   
   public static class LateFeeCalculator
    {
        ///<summary>
        ///How much extra a late day costs compared to the normal daily price
        ///</summary>
        public const decimal LateFeeMultiplier = 1.5m;

        ///<summary>
        ///Calculates the late fee for one rental
        ///</summary>
        ///<param name="dailyHirePrice">The costume's normal price per day (>0)</param>
        ///<param name="dueDate">The date the costume was due back.</param>
        ///<param name="returnDate">The date it actually came back.</param>
        ///<returns>The late fee in rupees rounded to 2 dp.</returns>
        
        public static decimal Calculate(decimal dailyHirePrice, DateTime dueDate, DateTime returnDate)
        {
            if (dailyHirePrice <= 0)
                throw new ArgumentException("Daily hire price must be greater than 0.");
            // .Date ignores the time of day, so only whole days count
            int daysLate = (returnDate.Date - dueDate.Date).Days;
            if (daysLate <= 0)
                return 0m;
            return Math.Round(LateFeeMultiplier * dailyHirePrice * daysLate, 2);

        }
    }

}
