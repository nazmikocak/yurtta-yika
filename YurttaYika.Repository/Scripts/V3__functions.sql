SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- ==============================================================================
-- Used by:     usp_insert_appointment, usp_get_student_block and student lists
-- Description: Returns the end of the no-show block of a student, or null.
-- ==============================================================================

CREATE OR ALTER FUNCTION dbo.fn_get_blocked_until (@p_user_id UNIQUEIDENTIFIER, @p_now DATETIME2(3))
RETURNS DATETIME2(3)
AS
BEGIN
    DECLARE @limit TINYINT, @days TINYINT, @blocked_until DATETIME2(3);

    SELECT @limit = d.no_show_limit, @days = d.block_days
    FROM dormitory_memberships m
    JOIN dormitories d ON d.id = m.dormitory_id
    WHERE m.user_id = @p_user_id AND m.status = N'Approved' AND m.deleted_at IS NULL;

    WITH missed AS
    (
        SELECT a.check_in_closes_at AS missed_at
        FROM appointments a
        WHERE a.user_id = @p_user_id AND a.check_in_closes_at < @p_now AND a.status IN (N'Booked', N'NoShow') AND a.deleted_at IS NULL
    )
    SELECT @blocked_until = DATEADD(DAY, @days, MAX(last_missed.missed_at))
    FROM missed last_missed
    WHERE last_missed.missed_at > DATEADD(DAY, -@days, @p_now)
      AND (SELECT COUNT(*) FROM missed earlier
           WHERE earlier.missed_at <= last_missed.missed_at
             AND earlier.missed_at > DATEADD(DAY, -30, last_missed.missed_at)) >= @limit;

    RETURN @blocked_until;
END;
GO

-- ==============================================================================
-- Used by:     every procedure that returns or filters appointment statuses
-- Description: Returns the status that follows from the current time.
-- ==============================================================================

CREATE OR ALTER FUNCTION dbo.fn_get_appointment_status (@p_status NVARCHAR(20), @p_check_in_closes_at DATETIME2(3), @p_ends_at DATETIME2(3), @p_now DATETIME2(3))
RETURNS NVARCHAR(20)
AS
BEGIN
    RETURN CASE
        WHEN @p_status = N'Booked' AND @p_check_in_closes_at < @p_now THEN N'NoShow'
        WHEN @p_status = N'CheckedIn' AND @p_ends_at <= @p_now THEN N'Completed'
        ELSE @p_status
    END;
END;
GO
