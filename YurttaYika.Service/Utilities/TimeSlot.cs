namespace YurttaYika.Service.Utilities
{
    /// <summary>
    /// A bookable time in the local time of the laundry room.
    /// </summary>
    public sealed record TimeSlot(DateTime StartsAt, DateTime EndsAt);
}
