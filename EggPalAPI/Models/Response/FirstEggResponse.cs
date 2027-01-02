namespace EggPalAPI.Models.Response
{
    public class FirstEggResponse
    {
        /// <summary>Null until the arrival date is saved.</summary>
        public DateOnly? ArrivalDate { get; set; }

        /// <summary>Null until a harvest with at least one egg is logged.</summary>
        public DateOnly? FirstEggDate { get; set; }

        /// <summary>Days from arrival to the first egg, or to today if there are no eggs yet.</summary>
        public int? Days { get; set; }
    }
}
