using Microsoft.Data.SqlClient;
using YurttaYika.Entity.Enums;
using YurttaYika.Entity.Models;

namespace YurttaYika.Repository.Mappers;

internal static class UserMapper
{
    public static async Task<User?> ToUserAsync(SqlDataReader reader, CancellationToken ct)
        => await reader.ReadAsync(ct) ? Read(reader) : null;


    /// <summary>
    /// Reads a user together with the latest membership and the dormitory of it.
    /// </summary>
    public static async Task<User?> ToUserWithMembershipAsync(SqlDataReader reader, CancellationToken ct)
    {
        if (!await reader.ReadAsync(ct))
        {
            return null;
        }

        var user = Read(reader);
        user.Membership = ReadMembership(reader, user.Id);
        return user;
    }


    private static User Read(SqlDataReader reader)
    {
        return new User
        {
            Id = reader.GetGuid(reader.GetOrdinal("id")),
            Role = Enum.Parse<UserRole>(reader.GetString(reader.GetOrdinal("role"))),
            FirstName = reader.GetString(reader.GetOrdinal("first_name")),
            LastName = reader.GetString(reader.GetOrdinal("last_name")),
            Email = reader.GetString(reader.GetOrdinal("email")),
            PasswordHash = reader.IsDBNull(reader.GetOrdinal("password_hash")) ? null : reader.GetString(reader.GetOrdinal("password_hash")),
            NationalIdHash = reader.IsDBNull(reader.GetOrdinal("national_id_hash")) ? null : reader.GetString(reader.GetOrdinal("national_id_hash")),
            NationalIdLastTwo = reader.IsDBNull(reader.GetOrdinal("national_id_last_two")) ? null : reader.GetString(reader.GetOrdinal("national_id_last_two")),
            IsEmailVerified = reader.GetBoolean(reader.GetOrdinal("is_email_verified")),
            IsActive = reader.GetBoolean(reader.GetOrdinal("is_active")),
            ReceivesAnnouncementEmails = reader.GetBoolean(reader.GetOrdinal("receives_announcement_emails")),
            LastLoginAt = reader.IsDBNull(reader.GetOrdinal("last_login_at")) ? null : DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("last_login_at")), DateTimeKind.Utc),
            CreatedAt = DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("created_at")), DateTimeKind.Utc),
            UpdatedAt = reader.IsDBNull(reader.GetOrdinal("updated_at")) ? null : DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("updated_at")), DateTimeKind.Utc),
            DeletedAt = reader.IsDBNull(reader.GetOrdinal("deleted_at")) ? null : DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("deleted_at")), DateTimeKind.Utc)
        };
    }


    private static DormitoryMembership? ReadMembership(SqlDataReader reader, Guid userId)
    {
        if (reader.IsDBNull(reader.GetOrdinal("membership_id")))
        {
            return null;
        }

        var dormitoryId = reader.GetGuid(reader.GetOrdinal("dormitory_id"));
        return new DormitoryMembership
        {
            Id = reader.GetGuid(reader.GetOrdinal("membership_id")),
            UserId = userId,
            DormitoryId = dormitoryId,
            Status = Enum.Parse<MembershipStatus>(reader.GetString(reader.GetOrdinal("membership_status"))),
            RoomNumber = reader.IsDBNull(reader.GetOrdinal("room_number")) ? null : reader.GetString(reader.GetOrdinal("room_number")),
            RequestedRoomNumber = reader.IsDBNull(reader.GetOrdinal("requested_room_number")) ? null : reader.GetString(reader.GetOrdinal("requested_room_number")),
            RejectionReason = reader.IsDBNull(reader.GetOrdinal("rejection_reason")) ? null : reader.GetString(reader.GetOrdinal("rejection_reason")),
            CreatedAt = DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("membership_created_at")), DateTimeKind.Utc),
            Dormitory = reader.IsDBNull(reader.GetOrdinal("dormitory_name")) ? null : new Dormitory
            {
                Id = dormitoryId,
                Name = reader.GetString(reader.GetOrdinal("dormitory_name")),
                Status = Enum.Parse<DormitoryStatus>(reader.GetString(reader.GetOrdinal("dormitory_status")))
            }
        };
    }
}
