using System.Data;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using YurttaYika.Entity.Enums;
using YurttaYika.Entity.Models;
using YurttaYika.Repository.Abstract;
using YurttaYika.Repository.Mappers;

namespace YurttaYika.Repository.Concrete
{
    public sealed class AppointmentRepository : IAppointmentRepository
    {
        private readonly ISqlConnectionFactory _connectionFactory;


        public AppointmentRepository(ISqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }


        /// <inheritdoc />
        public async Task<Appointment> CreateAsync(Appointment appointment, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await using var command = new SqlCommand("usp_insert_appointment", unitOfWork.Connection, unitOfWork.Transaction)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_id", SqlDbType.UniqueIdentifier).Value = appointment.Id;
            command.Parameters.Add("@p_user_id", SqlDbType.UniqueIdentifier).Value = appointment.UserId;
            command.Parameters.Add("@p_machine_id", SqlDbType.UniqueIdentifier).Value = appointment.MachineId;
            command.Parameters.Add("@p_local_date", SqlDbType.Date).Value = appointment.LocalDate;
            command.Parameters.Add("@p_starts_at", SqlDbType.DateTime2).Value = appointment.StartsAt;
            command.Parameters.Add("@p_ends_at", SqlDbType.DateTime2).Value = appointment.EndsAt;
            command.Parameters.Add("@p_cancel_until", SqlDbType.DateTime2).Value = appointment.CancelUntil;
            command.Parameters.Add("@p_check_in_opens_at", SqlDbType.DateTime2).Value = appointment.CheckInOpensAt;
            command.Parameters.Add("@p_check_in_closes_at", SqlDbType.DateTime2).Value = appointment.CheckInClosesAt;
            command.Parameters.Add("@p_ticket_key", SqlDbType.NVarChar, 64).Value = appointment.TicketKey;
            command.Parameters.Add("@p_ticket_code", SqlDbType.NVarChar, 8).Value = appointment.TicketCode;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return (await AppointmentMapper.MapSingleAsync(reader, ct))!;
        }


        /// <inheritdoc />
        public async Task<Appointment?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);
            await using var command = new SqlCommand("usp_get_appointment_by_id", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_id", SqlDbType.UniqueIdentifier).Value = id;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await AppointmentMapper.MapSingleWithDetailsAsync(reader, ct);
        }


        /// <inheritdoc />
        public async Task<Appointment?> GetByTicketKeyAsync(string ticketKey, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);
            await using var command = new SqlCommand("usp_get_appointment_by_ticket_key", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_ticket_key", SqlDbType.NVarChar, 64).Value = ticketKey;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await AppointmentMapper.MapSingleWithDetailsAsync(reader, ct);
        }


        /// <inheritdoc />
        public async Task<Appointment?> GetByTicketCodeAsync(string ticketCode, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);
            await using var command = new SqlCommand("usp_get_appointment_by_ticket_code", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_ticket_code", SqlDbType.NVarChar, 8).Value = ticketCode;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await AppointmentMapper.MapSingleWithDetailsAsync(reader, ct);
        }


        /// <inheritdoc />
        public async Task<List<Appointment>?> GetAllByDormitoryIdAsync(Guid dormitoryId, string? search, Guid? laundryRoomId, DateOnly? dateFrom, DateOnly? dateTo, AppointmentStatus? status, string? sort, string? direction, int page, int pageSize, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);
            await using var command = new SqlCommand("usp_get_all_appointments_by_dormitory_id", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_dormitory_id", SqlDbType.UniqueIdentifier).Value = dormitoryId;
            command.Parameters.Add("@p_search", SqlDbType.NVarChar, 100).Value = (object?)search ?? DBNull.Value;
            command.Parameters.Add("@p_laundry_room_id", SqlDbType.UniqueIdentifier).Value = (object?)laundryRoomId ?? DBNull.Value;
            command.Parameters.Add("@p_date_from", SqlDbType.Date).Value = (object?)dateFrom ?? DBNull.Value;
            command.Parameters.Add("@p_date_to", SqlDbType.Date).Value = (object?)dateTo ?? DBNull.Value;
            command.Parameters.Add("@p_status", SqlDbType.NVarChar, 20).Value = (object?)status?.ToString() ?? DBNull.Value;
            command.Parameters.Add("@p_sort_by", SqlDbType.NVarChar, 30).Value = (object?)sort ?? DBNull.Value;
            command.Parameters.Add("@p_sort_direction", SqlDbType.NVarChar, 4).Value = (object?)direction ?? DBNull.Value;
            command.Parameters.Add("@p_page", SqlDbType.Int).Value = page;
            command.Parameters.Add("@p_page_size", SqlDbType.Int).Value = pageSize;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await AppointmentMapper.MapListWithDetailsAsync(reader, ct);
        }


        /// <inheritdoc />
        public async Task<int> GetCountByDormitoryIdAsync(Guid dormitoryId, string? search, Guid? laundryRoomId, DateOnly? dateFrom, DateOnly? dateTo, AppointmentStatus? status, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);
            await using var command = new SqlCommand("usp_get_appointment_count_by_dormitory_id", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_dormitory_id", SqlDbType.UniqueIdentifier).Value = dormitoryId;
            command.Parameters.Add("@p_search", SqlDbType.NVarChar, 100).Value = (object?)search ?? DBNull.Value;
            command.Parameters.Add("@p_laundry_room_id", SqlDbType.UniqueIdentifier).Value = (object?)laundryRoomId ?? DBNull.Value;
            command.Parameters.Add("@p_date_from", SqlDbType.Date).Value = (object?)dateFrom ?? DBNull.Value;
            command.Parameters.Add("@p_date_to", SqlDbType.Date).Value = (object?)dateTo ?? DBNull.Value;
            command.Parameters.Add("@p_status", SqlDbType.NVarChar, 20).Value = (object?)status?.ToString() ?? DBNull.Value;

            return (int)(await command.ExecuteScalarAsync(ct))!;
        }


        /// <inheritdoc />
        public async Task<List<Appointment>?> GetAllByUserIdAsync(Guid userId, bool? isUpcoming, AppointmentStatus? status, int page, int pageSize, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);
            await using var command = new SqlCommand("usp_get_all_appointments_by_user_id", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_user_id", SqlDbType.UniqueIdentifier).Value = userId;
            command.Parameters.Add("@p_is_upcoming", SqlDbType.Bit).Value = (object?)isUpcoming ?? DBNull.Value;
            command.Parameters.Add("@p_status", SqlDbType.NVarChar, 20).Value = (object?)status?.ToString() ?? DBNull.Value;
            command.Parameters.Add("@p_page", SqlDbType.Int).Value = page;
            command.Parameters.Add("@p_page_size", SqlDbType.Int).Value = pageSize;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await AppointmentMapper.MapListWithDetailsAsync(reader, ct);
        }


        /// <inheritdoc />
        public async Task<int> GetCountByUserIdAsync(Guid userId, bool? isUpcoming, AppointmentStatus? status, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);
            await using var command = new SqlCommand("usp_get_appointment_count_by_user_id", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_user_id", SqlDbType.UniqueIdentifier).Value = userId;
            command.Parameters.Add("@p_is_upcoming", SqlDbType.Bit).Value = (object?)isUpcoming ?? DBNull.Value;
            command.Parameters.Add("@p_status", SqlDbType.NVarChar, 20).Value = (object?)status?.ToString() ?? DBNull.Value;

            return (int)(await command.ExecuteScalarAsync(ct))!;
        }


        /// <inheritdoc />
        public async Task<List<Appointment>?> GetAllBusyByLaundryRoomIdAsync(Guid laundryRoomId, DateTime startsFrom, DateTime startsTo, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);
            await using var command = new SqlCommand("usp_get_all_busy_appointments_by_laundry_room_id", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_laundry_room_id", SqlDbType.UniqueIdentifier).Value = laundryRoomId;
            command.Parameters.Add("@p_starts_from", SqlDbType.DateTime2).Value = startsFrom;
            command.Parameters.Add("@p_starts_to", SqlDbType.DateTime2).Value = startsTo;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await AppointmentMapper.MapListAsync(reader, ct);
        }


        /// <inheritdoc />
        public async Task<List<Appointment>?> GetAllUpcomingAsync(Guid dormitoryId, Guid? laundryRoomId, Guid? machineId, Guid? userId, DateOnly? localDate, CancellationToken ct = default)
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

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await AppointmentMapper.MapListWithDetailsAsync(reader, ct);
        }


        /// <inheritdoc />
        public async Task<Appointment?> CheckInAsync(Appointment appointment, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await using var command = new SqlCommand("usp_check_in_appointment", unitOfWork.Connection, unitOfWork.Transaction)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_id", SqlDbType.UniqueIdentifier).Value = appointment.Id;
            command.Parameters.Add("@p_checked_in_by_id", SqlDbType.UniqueIdentifier).Value = appointment.CheckedInById;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await AppointmentMapper.MapSingleAsync(reader, ct);
        }


        /// <inheritdoc />
        public async Task<int> UpdateFinishedAsync(IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await using var command = new SqlCommand("usp_update_finished_appointments", unitOfWork.Connection, unitOfWork.Transaction)
            {
                CommandType = CommandType.StoredProcedure
            };

            return (int)(await command.ExecuteScalarAsync(ct))!;
        }


        /// <inheritdoc />
        public async Task<Appointment?> CancelAsync(Appointment appointment, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await using var command = new SqlCommand("usp_cancel_appointment", unitOfWork.Connection, unitOfWork.Transaction)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_id", SqlDbType.UniqueIdentifier).Value = appointment.Id;
            command.Parameters.Add("@p_cancelled_by_id", SqlDbType.UniqueIdentifier).Value = appointment.CancelledById;
            command.Parameters.Add("@p_cancellation_reason", SqlDbType.NVarChar, 20).Value = appointment.CancellationReason.ToString();

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await AppointmentMapper.MapSingleAsync(reader, ct);
        }


        /// <inheritdoc />
        public async Task<List<Appointment>> BulkUpdateAsync(List<Appointment> appointments, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await using var command = new SqlCommand("usp_bulk_update_appointments", unitOfWork.Connection, unitOfWork.Transaction)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_appointments", SqlDbType.NVarChar, -1).Value = JsonSerializer.Serialize(appointments.Select(appointment => new
            {
                id = appointment.Id,
                status = appointment.Status.ToString(),
                cancelledById = appointment.CancelledById,
                cancellationReason = appointment.CancellationReason.ToString()
            }));

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await AppointmentMapper.MapListAsync(reader, ct) ?? [];
        }
    }
}
