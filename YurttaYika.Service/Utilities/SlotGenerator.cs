namespace YurttaYika.Service.Utilities
{
    /// <summary>
    /// Divides the opening hours of a day into bookable times.
    /// </summary>
    public static class SlotGenerator
    {
        /// <summary>
        /// Returns the times of a day from the opening on; a time that would end after the closing is left out.
        /// </summary>
        public static List<TimeSlot> Generate(DateOnly date, TimeOnly opensAt, TimeOnly closesAt, int durationMinutes)
        {
            var slots = new List<TimeSlot>();
            var closing = date.ToDateTime(closesAt);
            var startsAt = date.ToDateTime(opensAt);
            while (startsAt.AddMinutes(durationMinutes) <= closing)
            {
                var endsAt = startsAt.AddMinutes(durationMinutes);
                slots.Add(new TimeSlot(startsAt, endsAt));
                startsAt = endsAt;
            }

            return slots;
        }
    }
}
