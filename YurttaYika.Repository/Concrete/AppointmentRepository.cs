using System.Data;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using YurttaYika.Entity.Enums;
using YurttaYika.Entity.Models;
using YurttaYika.Repository.Abstract;
using YurttaYika.Repository.Mappers;

namespace YurttaYika.Repository.Concrete;

public sealed class AppointmentRepository : IAppointmentRepository
{
    private readonly ISqlConnectionFactory _connectionFactory;


    public AppointmentRepository(ISqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }


    /// <inheritdoc />
    public async Task<List<Appointment>?> GetAllUpcomingAsync(Guid dormitoryId, Guid? laundryRoomId, Guid? machineId, Guid? userId, DateOnly? localDate, DateTime now, CancellationToken ct = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(ct);
        await using var command = new SqlCommand("usp_get_all_upcoming_appointments", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.Add("@p_dormitory_id", SqlDbType.UniqueIdentifier).Value = dormitoryId;
        command.Parameters.Add("@p_laundry_room_id", SqlDbType.UniqueIdentifier).Value = (object?)laundryRoomId ?? DBNull.Value;
        command.Parameters.Add("@p_machine_id", SqlDbType.UniqueIdentifier).Value = (object?)machineId ?? DBNull.Value;
        command.Parameters.Add("@p_user_id", SqlDbType.UniqueIdentifier).Value = (object?)userId ?? DBNull.Value;
        command.Parameters.Add("@p_local_date", SqlDbType.Date).Value = (object?)localDate ?? DBNull.Value;
        command.Parameters.Add("@p_now", SqlDbType.DateTime2).Value = now;

        await using var reader = await command.ExecuteReaderAsync(ct);
        return await AppointmentMapper.MapListWithDetailsAsync(reader, ct);
    }


    /// <inheritdoc />
    public async Task<List<Appointment>> CancelAllAsync(List<Guid> ids, Guid dormitoryId, Guid cancelledById, CancellationReason reason, DateTime now, IUnitOfWork unitOfWork, CancellationToken ct = default)
    {
        await using var command = new SqlCommand("usp_cancel_all_appointments", unitOfWork.Connection, unitOfWork.Transaction)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.Add("@p_ids", SqlDbType.NVarChar, -1).Value = JsonSerializer.Serialize(ids);
        command.Parameters.Add("@p_dormitory_id", SqlDbType.UniqueIdentifier).Value = dormitoryId;
        command.Parameters.Add("@p_cancelled_by_id", SqlDbType.UniqueIdentifier).Value = cancelledById;
        command.Parameters.Add("@p_cancellation_reason", SqlDbType.NVarChar, 20).Value = reason.ToString();
        command.Parameters.Add("@p_now", SqlDbType.DateTime2).Value = now;

        await using var reader = await command.ExecuteReaderAsync(ct);
        return await AppointmentMapper.MapListAsync(reader, ct) ?? [];
    }
}
