namespace YurttaYika.Entity.DTOs.Responses;

/// <summary>
/// An invented student for the example list of the component page.
/// </summary>
public sealed record ShowcaseRowResponseDto(int Id, string FullName, string Email, string RoomNumber, string Status);
