SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- ==============================================================================
-- Method:      CityRepository.GetAllAsync
-- Description: Returns the provinces by name.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_all_cities
AS
BEGIN
    SET NOCOUNT ON;

    SELECT id, name, created_at, updated_at, deleted_at
    FROM cities
    WHERE deleted_at IS NULL
    ORDER BY name;
END;
GO

-- ==============================================================================
-- Method:      DistrictRepository.GetAllByCityIdAsync
-- Description: Returns the districts of a province by name.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_all_districts_by_city_id
    @p_city_id UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    SELECT id, city_id, name, created_at, updated_at, deleted_at
    FROM districts
    WHERE city_id = @p_city_id AND deleted_at IS NULL
    ORDER BY name;
END;
GO

-- ==============================================================================
-- Method:      DormitoryRepository.GetAllAsync
-- Description: Returns a filtered page of dormitories with their managers.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_all_dormitories
    @p_search         NVARCHAR(100),
    @p_city_id        UNIQUEIDENTIFIER,
    @p_district_id    UNIQUEIDENTIFIER,
    @p_status         NVARCHAR(20),
    @p_sort_by        NVARCHAR(30),
    @p_sort_direction NVARCHAR(4),
    @p_page           INT,
    @p_page_size      INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT d.id, d.district_id, d.name, d.address, d.card_prefix, d.status, d.no_show_limit, d.block_days,
           d.created_at, d.updated_at, d.deleted_at,
           di.name AS district_name, c.id AS city_id, c.name AS city_name,
           manager.id AS manager_id, manager.first_name AS manager_first_name, manager.last_name AS manager_last_name,
           manager.email AS manager_email, CAST(IIF(manager.password_hash IS NULL, 0, 1) AS BIT) AS manager_has_joined,
           students.student_count, rooms.laundry_room_count, rooms.machine_count,
           COUNT(*) OVER() AS total_count
    FROM dormitories d
    JOIN districts di ON di.id = d.district_id
    JOIN cities c ON c.id = di.city_id
    OUTER APPLY
    (
        SELECT TOP (1) u.id, u.first_name, u.last_name, u.email, u.password_hash
        FROM dormitory_memberships m
        JOIN users u ON u.id = m.user_id AND u.role = N'DormitoryManager' AND u.deleted_at IS NULL
        WHERE m.dormitory_id = d.id AND m.status = N'Approved' AND m.deleted_at IS NULL
        ORDER BY m.created_at DESC
    ) manager
    CROSS APPLY
    (
        SELECT COUNT(*) AS student_count
        FROM dormitory_memberships m
        JOIN users u ON u.id = m.user_id AND u.role = N'Student' AND u.deleted_at IS NULL
        WHERE m.dormitory_id = d.id AND m.status = N'Approved' AND m.deleted_at IS NULL
    ) students
    CROSS APPLY
    (
        SELECT COUNT(DISTINCT r.id) AS laundry_room_count, COUNT(ma.id) AS machine_count
        FROM laundry_rooms r
        LEFT JOIN machines ma ON ma.laundry_room_id = r.id AND ma.deleted_at IS NULL
        WHERE r.dormitory_id = d.id AND r.deleted_at IS NULL
    ) rooms
    WHERE d.deleted_at IS NULL
      AND (@p_city_id IS NULL OR di.city_id = @p_city_id)
      AND (@p_district_id IS NULL OR d.district_id = @p_district_id)
      AND (@p_status IS NULL OR d.status = @p_status)
      AND (@p_search IS NULL OR CHARINDEX(@p_search, d.name) > 0
           OR CHARINDEX(@p_search, CONCAT(manager.first_name, N' ', manager.last_name)) > 0)
    ORDER BY
        CASE WHEN @p_sort_by = N'Name' AND @p_sort_direction = N'Asc' THEN d.name END ASC,
        CASE WHEN @p_sort_by = N'Name' AND @p_sort_direction = N'Desc' THEN d.name END DESC,
        CASE WHEN @p_sort_by = N'StudentCount' AND @p_sort_direction = N'Asc' THEN students.student_count END ASC,
        CASE WHEN @p_sort_by = N'StudentCount' AND @p_sort_direction = N'Desc' THEN students.student_count END DESC,
        CASE WHEN @p_sort_by = N'MachineCount' AND @p_sort_direction = N'Asc' THEN rooms.machine_count END ASC,
        CASE WHEN @p_sort_by = N'MachineCount' AND @p_sort_direction = N'Desc' THEN rooms.machine_count END DESC,
        CASE WHEN @p_sort_by = N'CreatedAt' AND @p_sort_direction = N'Asc' THEN d.created_at END ASC,
        CASE WHEN @p_sort_by = N'CreatedAt' AND @p_sort_direction = N'Desc' THEN d.created_at END DESC,
        d.id
    OFFSET (@p_page - 1) * @p_page_size ROWS FETCH NEXT @p_page_size ROWS ONLY;
END;
GO

-- ==============================================================================
-- Method:      DormitoryRepository.GetByIdAsync
-- Description: Returns a dormitory with its manager and counts.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_dormitory_by_id
    @p_id UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    SELECT d.id, d.district_id, d.name, d.address, d.card_prefix, d.status, d.no_show_limit, d.block_days,
           d.created_at, d.updated_at, d.deleted_at,
           di.name AS district_name, c.id AS city_id, c.name AS city_name,
           manager.id AS manager_id, manager.first_name AS manager_first_name, manager.last_name AS manager_last_name,
           manager.email AS manager_email, CAST(IIF(manager.password_hash IS NULL, 0, 1) AS BIT) AS manager_has_joined,
           students.student_count, rooms.laundry_room_count, rooms.machine_count
    FROM dormitories d
    JOIN districts di ON di.id = d.district_id
    JOIN cities c ON c.id = di.city_id
    OUTER APPLY
    (
        SELECT TOP (1) u.id, u.first_name, u.last_name, u.email, u.password_hash
        FROM dormitory_memberships m
        JOIN users u ON u.id = m.user_id AND u.role = N'DormitoryManager' AND u.deleted_at IS NULL
        WHERE m.dormitory_id = d.id AND m.status = N'Approved' AND m.deleted_at IS NULL
        ORDER BY m.created_at DESC
    ) manager
    CROSS APPLY
    (
        SELECT COUNT(*) AS student_count
        FROM dormitory_memberships m
        JOIN users u ON u.id = m.user_id AND u.role = N'Student' AND u.deleted_at IS NULL
        WHERE m.dormitory_id = d.id AND m.status = N'Approved' AND m.deleted_at IS NULL
    ) students
    CROSS APPLY
    (
        SELECT COUNT(DISTINCT r.id) AS laundry_room_count, COUNT(ma.id) AS machine_count
        FROM laundry_rooms r
        LEFT JOIN machines ma ON ma.laundry_room_id = r.id AND ma.deleted_at IS NULL
        WHERE r.dormitory_id = d.id AND r.deleted_at IS NULL
    ) rooms
    WHERE d.id = @p_id AND d.deleted_at IS NULL;
END;
GO

-- ==============================================================================
-- Method:      DormitoryRepository.GetAllByDistrictIdAsync
-- Description: Returns the active dormitories a student can apply to.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_all_dormitories_by_district_id
    @p_district_id UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    SELECT d.id, d.district_id, d.name, d.address, d.card_prefix, d.status, d.no_show_limit, d.block_days,
           d.created_at, d.updated_at, d.deleted_at
    FROM dormitories d
    WHERE d.district_id = @p_district_id AND d.status = N'Active' AND d.deleted_at IS NULL
    ORDER BY d.name;
END;
GO

-- ==============================================================================
-- Method:      DormitoryRepository.CreateAsync
-- Description: Inserts a dormitory and returns it.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_insert_dormitory
    @p_district_id UNIQUEIDENTIFIER,
    @p_name        NVARCHAR(150),
    @p_address     NVARCHAR(500),
    @p_card_prefix NVARCHAR(3),
    @p_status      NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dormitories (district_id, name, address, card_prefix, status)
    OUTPUT inserted.id, inserted.district_id, inserted.name, inserted.address, inserted.card_prefix,
           inserted.status, inserted.no_show_limit, inserted.block_days, inserted.created_at, inserted.updated_at,
           inserted.deleted_at
    VALUES (@p_district_id, @p_name, @p_address, @p_card_prefix, @p_status);
END;
GO

-- ==============================================================================
-- Method:      DormitoryRepository.UpdateAsync
-- Description: Updates a dormitory and returns it.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_update_dormitory
    @p_id          UNIQUEIDENTIFIER,
    @p_district_id UNIQUEIDENTIFIER,
    @p_name        NVARCHAR(150),
    @p_address     NVARCHAR(500),
    @p_card_prefix NVARCHAR(3),
    @p_status      NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dormitories
    SET district_id = @p_district_id,
        name = @p_name,
        address = @p_address,
        card_prefix = @p_card_prefix,
        status = @p_status,
        updated_at = SYSUTCDATETIME()
    OUTPUT inserted.id, inserted.district_id, inserted.name, inserted.address, inserted.card_prefix,
           inserted.status, inserted.no_show_limit, inserted.block_days, inserted.created_at, inserted.updated_at,
           inserted.deleted_at
    WHERE id = @p_id AND deleted_at IS NULL;
END;
GO

-- ==============================================================================
-- Method:      DormitoryRepository.UpdateRulesAsync
-- Description: Updates the no-show rules of a dormitory and returns it.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_update_dormitory_rules
    @p_id            UNIQUEIDENTIFIER,
    @p_no_show_limit TINYINT,
    @p_block_days    TINYINT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dormitories
    SET no_show_limit = @p_no_show_limit,
        block_days = @p_block_days,
        updated_at = SYSUTCDATETIME()
    OUTPUT inserted.id, inserted.district_id, inserted.name, inserted.address, inserted.card_prefix,
           inserted.status, inserted.no_show_limit, inserted.block_days, inserted.created_at, inserted.updated_at,
           inserted.deleted_at
    WHERE id = @p_id AND deleted_at IS NULL;
END;
GO

-- ==============================================================================
-- Method:      DormitoryRepository.DeleteAsync
-- Description: Soft deletes a dormitory that has no members.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_delete_dormitory
    @p_id UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM dormitory_memberships WITH (UPDLOCK, HOLDLOCK)
               WHERE dormitory_id = @p_id AND status IN (N'Pending', N'Approved') AND deleted_at IS NULL)
    BEGIN
        THROW 51000, N'chk_dormitories_has_members', 1;
    END;

    UPDATE dormitories
    SET deleted_at = SYSUTCDATETIME(), updated_at = SYSUTCDATETIME()
    WHERE id = @p_id AND deleted_at IS NULL;
END;
GO

-- ==============================================================================
-- Method:      UserRepository.GetByIdAsync
-- Description: Returns a user with the latest dormitory membership.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_user_by_id
    @p_id UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    SELECT u.id, u.role, u.first_name, u.last_name, u.email, u.password_hash, u.national_id_hash,
           u.national_id_last_two, u.email_verified_at, u.is_active, u.security_stamp, u.must_change_password,
           u.receives_announcement_emails, u.last_login_at, u.created_at, u.updated_at, u.deleted_at,
           m.id AS membership_id, m.dormitory_id, m.status AS membership_status, m.room_number, m.requested_room_number,
           m.rejection_reason, d.name AS dormitory_name, d.status AS dormitory_status
    FROM users u
    OUTER APPLY
    (
        SELECT TOP (1) dm.id, dm.dormitory_id, dm.status, dm.room_number, dm.requested_room_number, dm.rejection_reason
        FROM dormitory_memberships dm
        WHERE dm.user_id = u.id AND dm.deleted_at IS NULL
        ORDER BY IIF(dm.status = N'Rejected', 1, 0), dm.created_at DESC
    ) m
    LEFT JOIN dormitories d ON d.id = m.dormitory_id AND d.deleted_at IS NULL
    WHERE u.id = @p_id AND u.deleted_at IS NULL;
END;
GO

-- ==============================================================================
-- Method:      UserRepository.GetByEmailAsync
-- Description: Returns the user of an e-mail address with the membership.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_user_by_email
    @p_email NVARCHAR(254)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT u.id, u.role, u.first_name, u.last_name, u.email, u.password_hash, u.national_id_hash,
           u.national_id_last_two, u.email_verified_at, u.is_active, u.security_stamp, u.must_change_password,
           u.receives_announcement_emails, u.last_login_at, u.created_at, u.updated_at, u.deleted_at,
           m.id AS membership_id, m.dormitory_id, m.status AS membership_status, m.room_number, m.requested_room_number,
           m.rejection_reason, d.name AS dormitory_name, d.status AS dormitory_status
    FROM users u
    OUTER APPLY
    (
        SELECT TOP (1) dm.id, dm.dormitory_id, dm.status, dm.room_number, dm.requested_room_number, dm.rejection_reason
        FROM dormitory_memberships dm
        WHERE dm.user_id = u.id AND dm.deleted_at IS NULL
        ORDER BY IIF(dm.status = N'Rejected', 1, 0), dm.created_at DESC
    ) m
    LEFT JOIN dormitories d ON d.id = m.dormitory_id AND d.deleted_at IS NULL
    WHERE u.email = @p_email AND u.deleted_at IS NULL;
END;
GO

-- ==============================================================================
-- Method:      UserRepository.GetByExternalLoginAsync
-- Description: Returns the user linked to a provider account.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_user_by_external_login
    @p_provider         NVARCHAR(20),
    @p_provider_user_id NVARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT u.id, u.role, u.first_name, u.last_name, u.email, u.password_hash, u.national_id_hash,
           u.national_id_last_two, u.email_verified_at, u.is_active, u.security_stamp, u.must_change_password,
           u.receives_announcement_emails, u.last_login_at, u.created_at, u.updated_at, u.deleted_at,
           m.id AS membership_id, m.dormitory_id, m.status AS membership_status, m.room_number, m.requested_room_number,
           m.rejection_reason, d.name AS dormitory_name, d.status AS dormitory_status
    FROM users u
    OUTER APPLY
    (
        SELECT TOP (1) dm.id, dm.dormitory_id, dm.status, dm.room_number, dm.requested_room_number, dm.rejection_reason
        FROM dormitory_memberships dm
        WHERE dm.user_id = u.id AND dm.deleted_at IS NULL
        ORDER BY IIF(dm.status = N'Rejected', 1, 0), dm.created_at DESC
    ) m
    LEFT JOIN dormitories d ON d.id = m.dormitory_id AND d.deleted_at IS NULL
    WHERE u.deleted_at IS NULL
      AND EXISTS (SELECT 1 FROM external_logins e
                  WHERE e.user_id = u.id AND e.provider = @p_provider AND e.provider_user_id = @p_provider_user_id AND e.deleted_at IS NULL);
END;
GO

-- ==============================================================================
-- Method:      UserRepository.GetAllAsync
-- Description: Returns a filtered page of all accounts.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_all_users
    @p_search         NVARCHAR(100),
    @p_role           NVARCHAR(20),
    @p_dormitory_id   UNIQUEIDENTIFIER,
    @p_is_active      BIT,
    @p_sort_by        NVARCHAR(30),
    @p_sort_direction NVARCHAR(4),
    @p_page           INT,
    @p_page_size      INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT u.id, u.role, u.first_name, u.last_name, u.email, u.email_verified_at, u.is_active, u.last_login_at, u.created_at,
           CAST(IIF(u.password_hash IS NULL AND e.user_id IS NULL, 0, 1) AS BIT) AS has_joined,
           d.id AS dormitory_id, d.name AS dormitory_name, COUNT(*) OVER() AS total_count
    FROM users u
    LEFT JOIN dormitory_memberships m ON m.user_id = u.id AND m.status IN (N'Pending', N'Approved') AND m.deleted_at IS NULL
    LEFT JOIN dormitories d ON d.id = m.dormitory_id AND d.deleted_at IS NULL
    OUTER APPLY (SELECT TOP (1) el.user_id FROM external_logins el WHERE el.user_id = u.id AND el.deleted_at IS NULL) e
    WHERE u.deleted_at IS NULL
      AND (@p_role IS NULL OR u.role = @p_role)
      AND (@p_dormitory_id IS NULL OR m.dormitory_id = @p_dormitory_id)
      AND (@p_is_active IS NULL OR u.is_active = @p_is_active)
      AND (@p_search IS NULL OR CHARINDEX(@p_search, CONCAT(u.first_name, N' ', u.last_name)) > 0 OR CHARINDEX(@p_search, u.email) > 0)
    ORDER BY
        CASE WHEN @p_sort_by = N'Name' AND @p_sort_direction = N'Asc' THEN u.first_name END ASC,
        CASE WHEN @p_sort_by = N'Name' AND @p_sort_direction = N'Desc' THEN u.first_name END DESC,
        CASE WHEN @p_sort_by = N'Name' AND @p_sort_direction = N'Asc' THEN u.last_name END ASC,
        CASE WHEN @p_sort_by = N'Name' AND @p_sort_direction = N'Desc' THEN u.last_name END DESC,
        CASE WHEN @p_sort_by = N'Role' AND @p_sort_direction = N'Asc' THEN u.role END ASC,
        CASE WHEN @p_sort_by = N'Role' AND @p_sort_direction = N'Desc' THEN u.role END DESC,
        CASE WHEN @p_sort_by = N'LastLoginAt' AND @p_sort_direction = N'Asc' THEN u.last_login_at END ASC,
        CASE WHEN @p_sort_by = N'LastLoginAt' AND @p_sort_direction = N'Desc' THEN u.last_login_at END DESC,
        CASE WHEN @p_sort_by = N'CreatedAt' AND @p_sort_direction = N'Asc' THEN u.created_at END ASC,
        CASE WHEN @p_sort_by = N'CreatedAt' AND @p_sort_direction = N'Desc' THEN u.created_at END DESC,
        u.id
    OFFSET (@p_page - 1) * @p_page_size ROWS FETCH NEXT @p_page_size ROWS ONLY;
END;
GO

-- ==============================================================================
-- Method:      UserRepository.CreateAsync
-- Description: Inserts a user and returns it.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_insert_user
    @p_role                 NVARCHAR(20),
    @p_first_name           NVARCHAR(50),
    @p_last_name            NVARCHAR(50),
    @p_email                NVARCHAR(254),
    @p_password_hash        NVARCHAR(100),
    @p_national_id_hash     NVARCHAR(64),
    @p_national_id_last_two NVARCHAR(2),
    @p_email_verified_at    DATETIME2(3),
    @p_must_change_password BIT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO users (role, first_name, last_name, email, password_hash, national_id_hash, national_id_last_two, email_verified_at, must_change_password)
    OUTPUT inserted.id, inserted.role, inserted.first_name, inserted.last_name, inserted.email,
           inserted.password_hash, inserted.national_id_hash, inserted.national_id_last_two,
           inserted.email_verified_at, inserted.is_active, inserted.security_stamp, inserted.must_change_password,
           inserted.receives_announcement_emails, inserted.last_login_at, inserted.created_at, inserted.updated_at,
           inserted.deleted_at
    VALUES (@p_role, @p_first_name, @p_last_name, @p_email, @p_password_hash, @p_national_id_hash,
            @p_national_id_last_two, @p_email_verified_at, @p_must_change_password);
END;
GO

-- ==============================================================================
-- Method:      UserRepository.UpdateAsync
-- Description: Updates the profile of a user and returns it.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_update_user
    @p_id                           UNIQUEIDENTIFIER,
    @p_first_name                   NVARCHAR(50),
    @p_last_name                    NVARCHAR(50),
    @p_receives_announcement_emails BIT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE users
    SET first_name = @p_first_name,
        last_name = @p_last_name,
        receives_announcement_emails = @p_receives_announcement_emails,
        updated_at = SYSUTCDATETIME()
    OUTPUT inserted.id, inserted.role, inserted.first_name, inserted.last_name, inserted.email,
           inserted.password_hash, inserted.national_id_hash, inserted.national_id_last_two,
           inserted.email_verified_at, inserted.is_active, inserted.security_stamp, inserted.must_change_password,
           inserted.receives_announcement_emails, inserted.last_login_at, inserted.created_at, inserted.updated_at,
           inserted.deleted_at
    WHERE id = @p_id AND deleted_at IS NULL;
END;
GO

-- ==============================================================================
-- Method:      UserRepository.UpdateNationalIdAsync
-- Description: Stores the national ID of a user who has none.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_update_user_national_id
    @p_id                   UNIQUEIDENTIFIER,
    @p_national_id_hash     NVARCHAR(64),
    @p_national_id_last_two NVARCHAR(2)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE users
    SET national_id_hash = @p_national_id_hash,
        national_id_last_two = @p_national_id_last_two,
        updated_at = SYSUTCDATETIME()
    OUTPUT inserted.id, inserted.role, inserted.first_name, inserted.last_name, inserted.email,
           inserted.password_hash, inserted.national_id_hash, inserted.national_id_last_two,
           inserted.email_verified_at, inserted.is_active, inserted.security_stamp, inserted.must_change_password,
           inserted.receives_announcement_emails, inserted.last_login_at, inserted.created_at, inserted.updated_at,
           inserted.deleted_at
    WHERE id = @p_id AND national_id_hash IS NULL AND deleted_at IS NULL;
END;
GO

-- ==============================================================================
-- Method:      UserRepository.UpdatePasswordAsync
-- Description: Sets a new password and ends the open sessions.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_update_user_password
    @p_id            UNIQUEIDENTIFIER,
    @p_password_hash NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE users
    SET password_hash = @p_password_hash,
        must_change_password = 0,
        security_stamp = NEWID(),
        updated_at = SYSUTCDATETIME()
    OUTPUT inserted.id, inserted.role, inserted.first_name, inserted.last_name, inserted.email,
           inserted.password_hash, inserted.national_id_hash, inserted.national_id_last_two,
           inserted.email_verified_at, inserted.is_active, inserted.security_stamp, inserted.must_change_password,
           inserted.receives_announcement_emails, inserted.last_login_at, inserted.created_at, inserted.updated_at,
           inserted.deleted_at
    WHERE id = @p_id AND deleted_at IS NULL;
END;
GO

-- ==============================================================================
-- Method:      UserRepository.VerifyEmailAsync
-- Description: Marks the e-mail address of a user as verified.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_verify_user_email
    @p_id  UNIQUEIDENTIFIER,
    @p_now DATETIME2(3)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE users
    SET email_verified_at = COALESCE(email_verified_at, @p_now),
        updated_at = SYSUTCDATETIME()
    OUTPUT inserted.id, inserted.role, inserted.first_name, inserted.last_name, inserted.email,
           inserted.password_hash, inserted.national_id_hash, inserted.national_id_last_two,
           inserted.email_verified_at, inserted.is_active, inserted.security_stamp, inserted.must_change_password,
           inserted.receives_announcement_emails, inserted.last_login_at, inserted.created_at, inserted.updated_at,
           inserted.deleted_at
    WHERE id = @p_id AND deleted_at IS NULL;
END;
GO

-- ==============================================================================
-- Method:      UserRepository.UpdateActiveAsync
-- Description: Opens or closes an account and ends its sessions.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_update_user_active
    @p_id        UNIQUEIDENTIFIER,
    @p_is_active BIT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE users
    SET is_active = @p_is_active,
        security_stamp = NEWID(),
        updated_at = SYSUTCDATETIME()
    OUTPUT inserted.id, inserted.role, inserted.first_name, inserted.last_name, inserted.email,
           inserted.password_hash, inserted.national_id_hash, inserted.national_id_last_two,
           inserted.email_verified_at, inserted.is_active, inserted.security_stamp, inserted.must_change_password,
           inserted.receives_announcement_emails, inserted.last_login_at, inserted.created_at, inserted.updated_at,
           inserted.deleted_at
    WHERE id = @p_id AND deleted_at IS NULL;
END;
GO

-- ==============================================================================
-- Method:      UserRepository.UpdateLastLoginAsync
-- Description: Stores the time of the last sign-in.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_update_user_last_login
    @p_id  UNIQUEIDENTIFIER,
    @p_now DATETIME2(3)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE users
    SET last_login_at = @p_now,
        updated_at = SYSUTCDATETIME()
    OUTPUT inserted.id, inserted.role, inserted.first_name, inserted.last_name, inserted.email,
           inserted.password_hash, inserted.national_id_hash, inserted.national_id_last_two,
           inserted.email_verified_at, inserted.is_active, inserted.security_stamp, inserted.must_change_password,
           inserted.receives_announcement_emails, inserted.last_login_at, inserted.created_at, inserted.updated_at,
           inserted.deleted_at
    WHERE id = @p_id AND deleted_at IS NULL;
END;
GO

-- ==============================================================================
-- Method:      UserRepository.DeleteAsync
-- Description: Soft deletes a user with logins, links and memberships.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_delete_user
    @p_id UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @now DATETIME2(3) = SYSUTCDATETIME();

    UPDATE users
    SET deleted_at = @now, updated_at = @now, security_stamp = NEWID()
    WHERE id = @p_id AND deleted_at IS NULL;

    UPDATE external_logins
    SET deleted_at = @now, updated_at = @now
    WHERE user_id = @p_id AND deleted_at IS NULL;

    UPDATE verification_tokens
    SET deleted_at = @now, updated_at = @now
    WHERE user_id = @p_id AND deleted_at IS NULL;

    UPDATE dormitory_memberships
    SET deleted_at = @now, updated_at = @now
    WHERE user_id = @p_id AND deleted_at IS NULL;
END;
GO

-- ==============================================================================
-- Method:      ExternalLoginRepository.CreateAsync
-- Description: Links a provider account to a user.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_insert_external_login
    @p_user_id          UNIQUEIDENTIFIER,
    @p_provider         NVARCHAR(20),
    @p_provider_user_id NVARCHAR(200),
    @p_email            NVARCHAR(254)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO external_logins (user_id, provider, provider_user_id, email)
    OUTPUT inserted.id, inserted.user_id, inserted.provider, inserted.provider_user_id, inserted.email,
           inserted.created_at, inserted.updated_at, inserted.deleted_at
    VALUES (@p_user_id, @p_provider, @p_provider_user_id, @p_email);
END;
GO

-- ==============================================================================
-- Method:      VerificationTokenRepository.CreateAsync
-- Description: Inserts a link and cancels the older ones of its purpose.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_insert_verification_token
    @p_user_id    UNIQUEIDENTIFIER,
    @p_purpose    NVARCHAR(20),
    @p_token_hash NVARCHAR(64),
    @p_expires_at DATETIME2(3)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE verification_tokens
    SET deleted_at = SYSUTCDATETIME(), updated_at = SYSUTCDATETIME()
    WHERE user_id = @p_user_id AND purpose = @p_purpose AND used_at IS NULL AND deleted_at IS NULL;

    INSERT INTO verification_tokens (user_id, purpose, token_hash, expires_at)
    OUTPUT inserted.id, inserted.user_id, inserted.purpose, inserted.token_hash, inserted.expires_at,
           inserted.used_at, inserted.created_at, inserted.updated_at, inserted.deleted_at
    VALUES (@p_user_id, @p_purpose, @p_token_hash, @p_expires_at);
END;
GO

-- ==============================================================================
-- Method:      VerificationTokenRepository.GetByHashAsync
-- Description: Returns a link that can still be used.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_verification_token_by_hash
    @p_token_hash NVARCHAR(64),
    @p_purpose    NVARCHAR(20),
    @p_now        DATETIME2(3)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT t.id, t.user_id, t.purpose, t.token_hash, t.expires_at, t.used_at, t.created_at, t.updated_at,
           t.deleted_at
    FROM verification_tokens t
    WHERE t.token_hash = @p_token_hash AND t.purpose = @p_purpose AND t.used_at IS NULL AND t.expires_at > @p_now AND t.deleted_at IS NULL;
END;
GO

-- ==============================================================================
-- Method:      VerificationTokenRepository.UseAsync
-- Description: Uses a valid link once; returns nothing if it is not valid.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_use_verification_token
    @p_token_hash NVARCHAR(64),
    @p_purpose    NVARCHAR(20),
    @p_now        DATETIME2(3)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE verification_tokens
    SET used_at = @p_now,
        updated_at = SYSUTCDATETIME()
    OUTPUT inserted.id, inserted.user_id, inserted.purpose, inserted.token_hash, inserted.expires_at,
           inserted.used_at, inserted.created_at, inserted.updated_at, inserted.deleted_at
    WHERE token_hash = @p_token_hash AND purpose = @p_purpose AND used_at IS NULL AND expires_at > @p_now AND deleted_at IS NULL;
END;
GO

-- ==============================================================================
-- Method:      DormitoryMembershipRepository.CreateAsync
-- Description: Inserts a student application or a manager membership.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_insert_dormitory_membership
    @p_user_id      UNIQUEIDENTIFIER,
    @p_dormitory_id UNIQUEIDENTIFIER,
    @p_status       NVARCHAR(20),
    @p_room_number  NVARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dormitory_memberships (user_id, dormitory_id, status, room_number)
    OUTPUT inserted.id, inserted.user_id, inserted.dormitory_id, inserted.status, inserted.room_number,
           inserted.requested_room_number, inserted.reviewed_by_id, inserted.reviewed_at, inserted.rejection_reason,
           inserted.card_number, inserted.card_key, inserted.created_at, inserted.updated_at, inserted.deleted_at
    VALUES (@p_user_id, @p_dormitory_id, @p_status, @p_room_number);
END;
GO

-- ==============================================================================
-- Method:      DormitoryMembershipRepository.CreateAttendantAsync
-- Description: Adds an attendant with the next card number.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_insert_attendant_membership
    @p_user_id      UNIQUEIDENTIFIER,
    @p_dormitory_id UNIQUEIDENTIFIER,
    @p_card_key     NVARCHAR(64)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @card_number INT;

    SELECT @card_number = COALESCE((SELECT MAX(m.card_number) FROM dormitory_memberships m WHERE m.dormitory_id = d.id), 0) + 1
    FROM dormitories d WITH (UPDLOCK, HOLDLOCK)
    WHERE d.id = @p_dormitory_id AND d.deleted_at IS NULL;

    INSERT INTO dormitory_memberships (user_id, dormitory_id, status, card_number, card_key)
    OUTPUT inserted.id, inserted.user_id, inserted.dormitory_id, inserted.status, inserted.room_number,
           inserted.requested_room_number, inserted.reviewed_by_id, inserted.reviewed_at, inserted.rejection_reason,
           inserted.card_number, inserted.card_key, inserted.created_at, inserted.updated_at, inserted.deleted_at
    VALUES (@p_user_id, @p_dormitory_id, N'Approved', @card_number, @p_card_key);
END;
GO

-- ==============================================================================
-- Method:      DormitoryMembershipRepository.ApproveAsync
-- Description: Approves a pending application and returns it.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_approve_dormitory_membership
    @p_user_id        UNIQUEIDENTIFIER,
    @p_dormitory_id   UNIQUEIDENTIFIER,
    @p_reviewed_by_id UNIQUEIDENTIFIER,
    @p_now            DATETIME2(3)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dormitory_memberships
    SET status = N'Approved',
        reviewed_by_id = @p_reviewed_by_id,
        reviewed_at = @p_now,
        updated_at = SYSUTCDATETIME()
    OUTPUT inserted.id, inserted.user_id, inserted.dormitory_id, inserted.status, inserted.room_number,
           inserted.requested_room_number, inserted.reviewed_by_id, inserted.reviewed_at, inserted.rejection_reason,
           inserted.card_number, inserted.card_key, inserted.created_at, inserted.updated_at, inserted.deleted_at
    WHERE user_id = @p_user_id AND dormitory_id = @p_dormitory_id AND status = N'Pending' AND deleted_at IS NULL;
END;
GO

-- ==============================================================================
-- Method:      DormitoryMembershipRepository.RejectAsync
-- Description: Rejects a pending application with a reason.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_reject_dormitory_membership
    @p_user_id          UNIQUEIDENTIFIER,
    @p_dormitory_id     UNIQUEIDENTIFIER,
    @p_rejection_reason NVARCHAR(500),
    @p_reviewed_by_id   UNIQUEIDENTIFIER,
    @p_now              DATETIME2(3)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dormitory_memberships
    SET status = N'Rejected',
        rejection_reason = @p_rejection_reason,
        reviewed_by_id = @p_reviewed_by_id,
        reviewed_at = @p_now,
        updated_at = SYSUTCDATETIME()
    OUTPUT inserted.id, inserted.user_id, inserted.dormitory_id, inserted.status, inserted.room_number,
           inserted.requested_room_number, inserted.reviewed_by_id, inserted.reviewed_at, inserted.rejection_reason,
           inserted.card_number, inserted.card_key, inserted.created_at, inserted.updated_at, inserted.deleted_at
    WHERE user_id = @p_user_id AND dormitory_id = @p_dormitory_id AND status = N'Pending' AND deleted_at IS NULL;
END;
GO

-- ==============================================================================
-- Method:      DormitoryMembershipRepository.RequestRoomAsync
-- Description: Stores the room change a student asks for.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_request_dormitory_membership_room
    @p_user_id               UNIQUEIDENTIFIER,
    @p_requested_room_number NVARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dormitory_memberships
    SET requested_room_number = @p_requested_room_number,
        updated_at = SYSUTCDATETIME()
    OUTPUT inserted.id, inserted.user_id, inserted.dormitory_id, inserted.status, inserted.room_number,
           inserted.requested_room_number, inserted.reviewed_by_id, inserted.reviewed_at, inserted.rejection_reason,
           inserted.card_number, inserted.card_key, inserted.created_at, inserted.updated_at, inserted.deleted_at
    WHERE user_id = @p_user_id AND status = N'Approved' AND deleted_at IS NULL;
END;
GO

-- ==============================================================================
-- Method:      DormitoryMembershipRepository.UpdateRoomAsync
-- Description: Sets the room of a student and closes the open request.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_update_dormitory_membership_room
    @p_user_id      UNIQUEIDENTIFIER,
    @p_dormitory_id UNIQUEIDENTIFIER,
    @p_room_number  NVARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dormitory_memberships
    SET room_number = @p_room_number,
        requested_room_number = NULL,
        updated_at = SYSUTCDATETIME()
    OUTPUT inserted.id, inserted.user_id, inserted.dormitory_id, inserted.status, inserted.room_number,
           inserted.requested_room_number, inserted.reviewed_by_id, inserted.reviewed_at, inserted.rejection_reason,
           inserted.card_number, inserted.card_key, inserted.created_at, inserted.updated_at, inserted.deleted_at
    WHERE user_id = @p_user_id AND dormitory_id = @p_dormitory_id AND status = N'Approved' AND deleted_at IS NULL;
END;
GO

-- ==============================================================================
-- Method:      DormitoryMembershipRepository.DeleteAsync
-- Description: Removes a user from a dormitory.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_delete_dormitory_membership
    @p_user_id      UNIQUEIDENTIFIER,
    @p_dormitory_id UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dormitory_memberships
    SET deleted_at = SYSUTCDATETIME(), updated_at = SYSUTCDATETIME()
    WHERE user_id = @p_user_id AND dormitory_id = @p_dormitory_id AND status IN (N'Pending', N'Approved') AND deleted_at IS NULL;
END;
GO

-- ==============================================================================
-- Method:      StudentRepository.GetAllByDormitoryIdAsync
-- Description: Returns a filtered page of students and applications.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_all_students_by_dormitory_id
    @p_dormitory_id    UNIQUEIDENTIFIER,
    @p_search          NVARCHAR(100),
    @p_status          NVARCHAR(20),
    @p_floor           NVARCHAR(8),
    @p_created_from    DATETIME2(3),
    @p_month_starts_on DATE,
    @p_now             DATETIME2(3),
    @p_sort_by         NVARCHAR(30),
    @p_sort_direction  NVARCHAR(4),
    @p_page            INT,
    @p_page_size       INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT u.id, u.first_name, u.last_name, u.email, u.email_verified_at, u.is_active, u.national_id_last_two,
           m.status AS membership_status, m.room_number, m.requested_room_number, m.created_at, block.blocked_until,
           counts.monthly_appointment_count, COUNT(*) OVER() AS total_count
    FROM dormitory_memberships m
    JOIN users u ON u.id = m.user_id AND u.role = N'Student' AND u.deleted_at IS NULL
    CROSS APPLY (VALUES (dbo.fn_get_blocked_until(u.id, @p_now))) block (blocked_until)
    CROSS APPLY
    (
        SELECT COUNT(*) AS monthly_appointment_count
        FROM appointments a
        WHERE a.user_id = u.id AND a.local_date >= @p_month_starts_on AND a.local_date < DATEADD(MONTH, 1, @p_month_starts_on)
          AND a.status <> N'Cancelled' AND a.deleted_at IS NULL
    ) counts
    WHERE m.dormitory_id = @p_dormitory_id AND m.status IN (N'Pending', N'Approved') AND m.deleted_at IS NULL
      AND (@p_status IS NULL
           OR (@p_status = N'Pending' AND m.status = N'Pending')
           OR (@p_status = N'Approved' AND m.status = N'Approved' AND block.blocked_until IS NULL)
           OR (@p_status = N'Blocked' AND m.status = N'Approved' AND block.blocked_until IS NOT NULL))
      AND (@p_floor IS NULL OR (LEN(m.room_number) > 2 AND LEFT(m.room_number, LEN(m.room_number) - 2) = @p_floor))
      AND (@p_created_from IS NULL OR m.created_at >= @p_created_from)
      AND (@p_search IS NULL OR CHARINDEX(@p_search, CONCAT(u.first_name, N' ', u.last_name)) > 0
           OR CHARINDEX(@p_search, u.email) > 0 OR m.room_number = @p_search)
    ORDER BY
        CASE WHEN @p_sort_by = N'Name' AND @p_sort_direction = N'Asc' THEN u.first_name END ASC,
        CASE WHEN @p_sort_by = N'Name' AND @p_sort_direction = N'Desc' THEN u.first_name END DESC,
        CASE WHEN @p_sort_by = N'Name' AND @p_sort_direction = N'Asc' THEN u.last_name END ASC,
        CASE WHEN @p_sort_by = N'Name' AND @p_sort_direction = N'Desc' THEN u.last_name END DESC,
        CASE WHEN @p_sort_by = N'RoomNumber' AND @p_sort_direction = N'Asc' THEN m.room_number END ASC,
        CASE WHEN @p_sort_by = N'RoomNumber' AND @p_sort_direction = N'Desc' THEN m.room_number END DESC,
        CASE WHEN @p_sort_by = N'CreatedAt' AND @p_sort_direction = N'Asc' THEN m.created_at END ASC,
        CASE WHEN @p_sort_by = N'CreatedAt' AND @p_sort_direction = N'Desc' THEN m.created_at END DESC,
        CASE WHEN @p_sort_by = N'MonthlyAppointmentCount' AND @p_sort_direction = N'Asc' THEN counts.monthly_appointment_count END ASC,
        CASE WHEN @p_sort_by = N'MonthlyAppointmentCount' AND @p_sort_direction = N'Desc' THEN counts.monthly_appointment_count END DESC,
        IIF(m.status = N'Pending', 0, 1),
        u.id
    OFFSET (@p_page - 1) * @p_page_size ROWS FETCH NEXT @p_page_size ROWS ONLY;
END;
GO

-- ==============================================================================
-- Method:      StudentRepository.GetByIdAsync
-- Description: Returns a student of a dormitory with the totals.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_student_by_id
    @p_id           UNIQUEIDENTIFIER,
    @p_dormitory_id UNIQUEIDENTIFIER,
    @p_now          DATETIME2(3)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT u.id, u.first_name, u.last_name, u.email, u.email_verified_at, u.is_active, u.national_id_last_two,
           m.status AS membership_status, m.room_number, m.requested_room_number, m.created_at, block.blocked_until,
           reviewer.first_name AS reviewer_first_name, reviewer.last_name AS reviewer_last_name,
           counts.total_count, counts.completed_count, counts.no_show_count
    FROM dormitory_memberships m
    JOIN users u ON u.id = m.user_id AND u.role = N'Student' AND u.deleted_at IS NULL
    CROSS APPLY (VALUES (dbo.fn_get_blocked_until(u.id, @p_now))) block (blocked_until)
    LEFT JOIN users reviewer ON reviewer.id = m.reviewed_by_id
    CROSS APPLY
    (
        SELECT COUNT(*) AS total_count, COUNT(IIF(s.status = N'Completed', 1, NULL)) AS completed_count,
               COUNT(IIF(s.status = N'NoShow', 1, NULL)) AS no_show_count
        FROM appointments a
        CROSS APPLY (VALUES (dbo.fn_get_appointment_status(a.status, a.check_in_closes_at, a.ends_at, @p_now))) s (status)
        WHERE a.user_id = u.id AND a.status <> N'Cancelled' AND a.deleted_at IS NULL
    ) counts
    WHERE u.id = @p_id AND m.dormitory_id = @p_dormitory_id AND m.status IN (N'Pending', N'Approved') AND m.deleted_at IS NULL;
END;
GO

-- ==============================================================================
-- Method:      StudentRepository.GetStatsByDormitoryIdAsync
-- Description: Returns the student counts of a dormitory by status.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_student_stats_by_dormitory_id
    @p_dormitory_id UNIQUEIDENTIFIER,
    @p_now          DATETIME2(3)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT COUNT(*) AS total_count, COUNT(IIF(m.status = N'Approved', 1, NULL)) AS approved_count,
           COUNT(IIF(m.status = N'Pending', 1, NULL)) AS pending_count, COUNT(block.blocked_until) AS blocked_count,
           MIN(IIF(m.status = N'Pending', m.created_at, NULL)) AS oldest_pending_at
    FROM dormitory_memberships m
    JOIN users u ON u.id = m.user_id AND u.role = N'Student' AND u.deleted_at IS NULL
    CROSS APPLY (VALUES (dbo.fn_get_blocked_until(u.id, @p_now))) block (blocked_until)
    WHERE m.dormitory_id = @p_dormitory_id AND m.status IN (N'Pending', N'Approved') AND m.deleted_at IS NULL;
END;
GO

-- ==============================================================================
-- Method:      StudentRepository.GetBlockAsync
-- Description: Returns until when a student cannot book, or null.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_student_block
    @p_user_id UNIQUEIDENTIFIER,
    @p_now     DATETIME2(3)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT dbo.fn_get_blocked_until(@p_user_id, @p_now) AS blocked_until;
END;
GO

-- ==============================================================================
-- Method:      AttendantRepository.GetAllByDormitoryIdAsync
-- Description: Returns a page of the attendants with their cards.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_all_attendants_by_dormitory_id
    @p_dormitory_id   UNIQUEIDENTIFIER,
    @p_search         NVARCHAR(100),
    @p_sort_by        NVARCHAR(30),
    @p_sort_direction NVARCHAR(4),
    @p_page           INT,
    @p_page_size      INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT u.id, u.first_name, u.last_name, u.email, u.is_active, u.last_login_at, u.created_at,
           CAST(IIF(u.password_hash IS NULL, 0, 1) AS BIT) AS has_joined,
           m.card_number, m.card_key, d.card_prefix, d.id AS dormitory_id, d.name AS dormitory_name,
           COUNT(*) OVER() AS total_count
    FROM dormitory_memberships m
    JOIN users u ON u.id = m.user_id AND u.role = N'LaundryAttendant' AND u.deleted_at IS NULL
    JOIN dormitories d ON d.id = m.dormitory_id
    WHERE m.dormitory_id = @p_dormitory_id AND m.status = N'Approved' AND m.deleted_at IS NULL
      AND (@p_search IS NULL OR CHARINDEX(@p_search, CONCAT(u.first_name, N' ', u.last_name)) > 0 OR CHARINDEX(@p_search, u.email) > 0)
    ORDER BY
        CASE WHEN @p_sort_by = N'Name' AND @p_sort_direction = N'Asc' THEN u.first_name END ASC,
        CASE WHEN @p_sort_by = N'Name' AND @p_sort_direction = N'Desc' THEN u.first_name END DESC,
        CASE WHEN @p_sort_by = N'Name' AND @p_sort_direction = N'Asc' THEN u.last_name END ASC,
        CASE WHEN @p_sort_by = N'Name' AND @p_sort_direction = N'Desc' THEN u.last_name END DESC,
        CASE WHEN @p_sort_by = N'CardNumber' AND @p_sort_direction = N'Asc' THEN m.card_number END ASC,
        CASE WHEN @p_sort_by = N'CardNumber' AND @p_sort_direction = N'Desc' THEN m.card_number END DESC,
        CASE WHEN @p_sort_by = N'LastLoginAt' AND @p_sort_direction = N'Asc' THEN u.last_login_at END ASC,
        CASE WHEN @p_sort_by = N'LastLoginAt' AND @p_sort_direction = N'Desc' THEN u.last_login_at END DESC,
        u.id
    OFFSET (@p_page - 1) * @p_page_size ROWS FETCH NEXT @p_page_size ROWS ONLY;
END;
GO

-- ==============================================================================
-- Method:      AttendantRepository.GetByIdAsync
-- Description: Returns an attendant of a dormitory with the card.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_attendant_by_id
    @p_id           UNIQUEIDENTIFIER,
    @p_dormitory_id UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    SELECT u.id, u.first_name, u.last_name, u.email, u.is_active, u.last_login_at, u.created_at,
           CAST(IIF(u.password_hash IS NULL, 0, 1) AS BIT) AS has_joined,
           m.card_number, m.card_key, d.card_prefix, d.id AS dormitory_id, d.name AS dormitory_name
    FROM dormitory_memberships m
    JOIN users u ON u.id = m.user_id AND u.role = N'LaundryAttendant' AND u.deleted_at IS NULL
    JOIN dormitories d ON d.id = m.dormitory_id
    WHERE u.id = @p_id AND m.dormitory_id = @p_dormitory_id AND m.status = N'Approved' AND m.deleted_at IS NULL;
END;
GO

-- ==============================================================================
-- Method:      AttendantRepository.GetByCardKeyAsync
-- Description: Returns the attendant whose card is still valid.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_attendant_by_card_key
    @p_card_key NVARCHAR(64)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT u.id, u.first_name, u.last_name, u.email, u.is_active, u.last_login_at, u.created_at,
           CAST(IIF(u.password_hash IS NULL, 0, 1) AS BIT) AS has_joined,
           m.card_number, m.card_key, d.card_prefix, d.id AS dormitory_id, d.name AS dormitory_name
    FROM dormitory_memberships m
    JOIN users u ON u.id = m.user_id AND u.role = N'LaundryAttendant' AND u.deleted_at IS NULL
    JOIN dormitories d ON d.id = m.dormitory_id
    WHERE m.card_key = @p_card_key AND m.status = N'Approved' AND u.is_active = 1 AND m.deleted_at IS NULL;
END;
GO

-- ==============================================================================
-- Method:      LaundryRoomRepository.GetAllByDormitoryIdAsync
-- Description: Returns the laundry rooms of a dormitory.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_all_laundry_rooms_by_dormitory_id
    @p_dormitory_id UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    SELECT r.id, r.dormitory_id, r.name, r.is_active, r.column_count, r.row_count, r.wash_duration_minutes,
           r.dry_duration_minutes, r.max_days_ahead, r.daily_limit, r.cancel_limit_minutes,
           r.check_in_before_minutes, r.check_in_after_minutes, r.created_at, r.updated_at, r.deleted_at,
           counts.washing_machine_count, counts.drying_machine_count
    FROM laundry_rooms r
    CROSS APPLY
    (
        SELECT COUNT(IIF(ma.type = N'Washing', 1, NULL)) AS washing_machine_count,
               COUNT(IIF(ma.type = N'Drying', 1, NULL)) AS drying_machine_count
        FROM machines ma
        WHERE ma.laundry_room_id = r.id AND ma.deleted_at IS NULL
    ) counts
    WHERE r.dormitory_id = @p_dormitory_id AND r.deleted_at IS NULL
    ORDER BY r.created_at, r.id;
END;
GO

-- ==============================================================================
-- Method:      LaundryRoomRepository.GetByIdAsync
-- Description: Returns a laundry room of a dormitory.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_laundry_room_by_id
    @p_id           UNIQUEIDENTIFIER,
    @p_dormitory_id UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    SELECT r.id, r.dormitory_id, r.name, r.is_active, r.column_count, r.row_count, r.wash_duration_minutes,
           r.dry_duration_minutes, r.max_days_ahead, r.daily_limit, r.cancel_limit_minutes,
           r.check_in_before_minutes, r.check_in_after_minutes, r.created_at, r.updated_at, r.deleted_at,
           counts.washing_machine_count, counts.drying_machine_count
    FROM laundry_rooms r
    CROSS APPLY
    (
        SELECT COUNT(IIF(ma.type = N'Washing', 1, NULL)) AS washing_machine_count,
               COUNT(IIF(ma.type = N'Drying', 1, NULL)) AS drying_machine_count
        FROM machines ma
        WHERE ma.laundry_room_id = r.id AND ma.deleted_at IS NULL
    ) counts
    WHERE r.id = @p_id AND r.dormitory_id = @p_dormitory_id AND r.deleted_at IS NULL;
END;
GO

-- ==============================================================================
-- Method:      LaundryRoomRepository.CreateAsync
-- Description: Inserts a laundry room with the default rules.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_insert_laundry_room
    @p_dormitory_id UNIQUEIDENTIFIER,
    @p_name         NVARCHAR(100),
    @p_column_count TINYINT,
    @p_row_count    TINYINT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO laundry_rooms (dormitory_id, name, column_count, row_count)
    OUTPUT inserted.id, inserted.dormitory_id, inserted.name, inserted.is_active, inserted.column_count,
           inserted.row_count, inserted.wash_duration_minutes, inserted.dry_duration_minutes,
           inserted.max_days_ahead, inserted.daily_limit, inserted.cancel_limit_minutes,
           inserted.check_in_before_minutes, inserted.check_in_after_minutes, inserted.created_at,
           inserted.updated_at, inserted.deleted_at
    VALUES (@p_dormitory_id, @p_name, @p_column_count, @p_row_count);
END;
GO

-- ==============================================================================
-- Method:      LaundryRoomRepository.UpdateAsync
-- Description: Updates a laundry room and returns it.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_update_laundry_room
    @p_id           UNIQUEIDENTIFIER,
    @p_dormitory_id UNIQUEIDENTIFIER,
    @p_name         NVARCHAR(100),
    @p_is_active    BIT,
    @p_column_count TINYINT,
    @p_row_count    TINYINT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE laundry_rooms
    SET name = @p_name,
        is_active = @p_is_active,
        column_count = @p_column_count,
        row_count = @p_row_count,
        updated_at = SYSUTCDATETIME()
    OUTPUT inserted.id, inserted.dormitory_id, inserted.name, inserted.is_active, inserted.column_count,
           inserted.row_count, inserted.wash_duration_minutes, inserted.dry_duration_minutes,
           inserted.max_days_ahead, inserted.daily_limit, inserted.cancel_limit_minutes,
           inserted.check_in_before_minutes, inserted.check_in_after_minutes, inserted.created_at,
           inserted.updated_at, inserted.deleted_at
    WHERE id = @p_id AND dormitory_id = @p_dormitory_id AND deleted_at IS NULL;
END;
GO

-- ==============================================================================
-- Method:      LaundryRoomRepository.UpdateRulesAsync
-- Description: Updates the booking rules; made bookings keep theirs.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_update_laundry_room_rules
    @p_id                      UNIQUEIDENTIFIER,
    @p_dormitory_id            UNIQUEIDENTIFIER,
    @p_wash_duration_minutes   SMALLINT,
    @p_dry_duration_minutes    SMALLINT,
    @p_max_days_ahead          TINYINT,
    @p_daily_limit             TINYINT,
    @p_cancel_limit_minutes    SMALLINT,
    @p_check_in_before_minutes SMALLINT,
    @p_check_in_after_minutes  SMALLINT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE laundry_rooms
    SET wash_duration_minutes = @p_wash_duration_minutes,
        dry_duration_minutes = @p_dry_duration_minutes,
        max_days_ahead = @p_max_days_ahead,
        daily_limit = @p_daily_limit,
        cancel_limit_minutes = @p_cancel_limit_minutes,
        check_in_before_minutes = @p_check_in_before_minutes,
        check_in_after_minutes = @p_check_in_after_minutes,
        updated_at = SYSUTCDATETIME()
    OUTPUT inserted.id, inserted.dormitory_id, inserted.name, inserted.is_active, inserted.column_count,
           inserted.row_count, inserted.wash_duration_minutes, inserted.dry_duration_minutes,
           inserted.max_days_ahead, inserted.daily_limit, inserted.cancel_limit_minutes,
           inserted.check_in_before_minutes, inserted.check_in_after_minutes, inserted.created_at,
           inserted.updated_at, inserted.deleted_at
    WHERE id = @p_id AND dormitory_id = @p_dormitory_id AND deleted_at IS NULL;
END;
GO

-- ==============================================================================
-- Method:      LaundryRoomRepository.DeleteAsync
-- Description: Soft deletes a room and its machines without bookings.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_delete_laundry_room
    @p_id           UNIQUEIDENTIFIER,
    @p_dormitory_id UNIQUEIDENTIFIER,
    @p_now          DATETIME2(3)
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM appointments a WITH (UPDLOCK, HOLDLOCK)
               JOIN machines ma ON ma.id = a.machine_id
               JOIN laundry_rooms r ON r.id = ma.laundry_room_id AND r.dormitory_id = @p_dormitory_id
               WHERE ma.laundry_room_id = @p_id AND a.status IN (N'Booked', N'CheckedIn') AND a.ends_at > @p_now AND a.deleted_at IS NULL)
    BEGIN
        THROW 51000, N'chk_laundry_rooms_has_appointments', 1;
    END;

    UPDATE laundry_rooms
    SET deleted_at = @p_now, updated_at = @p_now
    WHERE id = @p_id AND dormitory_id = @p_dormitory_id AND deleted_at IS NULL;

    UPDATE machines
    SET deleted_at = @p_now, updated_at = @p_now
    WHERE laundry_room_id = @p_id AND deleted_at IS NULL
      AND EXISTS (SELECT 1 FROM laundry_rooms r WHERE r.id = @p_id AND r.dormitory_id = @p_dormitory_id AND r.deleted_at IS NOT NULL);
END;
GO

-- ==============================================================================
-- Method:      LaundryRoomHourRepository.GetAllByLaundryRoomIdAsync
-- Description: Returns the opening hours of a room by weekday.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_all_laundry_room_hours_by_laundry_room_id
    @p_laundry_room_id UNIQUEIDENTIFIER,
    @p_dormitory_id    UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    SELECT t.id, t.laundry_room_id, t.day_of_week, t.opens_at, t.closes_at, t.created_at, t.updated_at, t.deleted_at
    FROM laundry_room_hours t
    JOIN laundry_rooms r ON r.id = t.laundry_room_id AND r.deleted_at IS NULL
    WHERE t.laundry_room_id = @p_laundry_room_id AND r.dormitory_id = @p_dormitory_id AND t.deleted_at IS NULL
    ORDER BY t.day_of_week;
END;
GO

-- ==============================================================================
-- Method:      LaundryRoomHourRepository.ReplaceAsync
-- Description: Replaces the hours; JSON of dayOfWeek, opensAt, closesAt.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_replace_laundry_room_hours
    @p_laundry_room_id UNIQUEIDENTIFIER,
    @p_dormitory_id    UNIQUEIDENTIFIER,
    @p_hours           NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE laundry_room_hours
    SET deleted_at = SYSUTCDATETIME(), updated_at = SYSUTCDATETIME()
    WHERE laundry_room_id = @p_laundry_room_id AND deleted_at IS NULL
      AND EXISTS (SELECT 1 FROM laundry_rooms r WHERE r.id = @p_laundry_room_id AND r.dormitory_id = @p_dormitory_id AND r.deleted_at IS NULL);

    INSERT INTO laundry_room_hours (laundry_room_id, day_of_week, opens_at, closes_at)
    OUTPUT inserted.id, inserted.laundry_room_id, inserted.day_of_week, inserted.opens_at, inserted.closes_at,
           inserted.created_at, inserted.updated_at, inserted.deleted_at
    SELECT @p_laundry_room_id, j.day_of_week, j.opens_at, j.closes_at
    FROM OPENJSON(@p_hours)
    WITH (day_of_week TINYINT '$.dayOfWeek', opens_at TIME(0) '$.opensAt', closes_at TIME(0) '$.closesAt') j
    WHERE EXISTS (SELECT 1 FROM laundry_rooms r WHERE r.id = @p_laundry_room_id AND r.dormitory_id = @p_dormitory_id AND r.deleted_at IS NULL);
END;
GO

-- ==============================================================================
-- Method:      LaundryRoomClosureRepository.GetAllByLaundryRoomIdAsync
-- Description: Returns the closed days of a room from a date on.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_all_laundry_room_closures_by_laundry_room_id
    @p_laundry_room_id UNIQUEIDENTIFIER,
    @p_dormitory_id    UNIQUEIDENTIFIER,
    @p_from_date       DATE
AS
BEGIN
    SET NOCOUNT ON;

    SELECT t.id, t.laundry_room_id, t.closed_on, t.reason, t.created_at, t.updated_at, t.deleted_at
    FROM laundry_room_closures t
    JOIN laundry_rooms r ON r.id = t.laundry_room_id AND r.deleted_at IS NULL
    WHERE t.laundry_room_id = @p_laundry_room_id AND r.dormitory_id = @p_dormitory_id AND t.deleted_at IS NULL AND t.closed_on >= @p_from_date
    ORDER BY t.closed_on;
END;
GO

-- ==============================================================================
-- Method:      LaundryRoomClosureRepository.CreateAsync
-- Description: Closes a day of a room and returns it.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_insert_laundry_room_closure
    @p_laundry_room_id UNIQUEIDENTIFIER,
    @p_dormitory_id    UNIQUEIDENTIFIER,
    @p_closed_on       DATE,
    @p_reason          NVARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO laundry_room_closures (laundry_room_id, closed_on, reason)
    OUTPUT inserted.id, inserted.laundry_room_id, inserted.closed_on, inserted.reason, inserted.created_at,
           inserted.updated_at, inserted.deleted_at
    SELECT @p_laundry_room_id, @p_closed_on, @p_reason
    WHERE EXISTS (SELECT 1 FROM laundry_rooms r WHERE r.id = @p_laundry_room_id AND r.dormitory_id = @p_dormitory_id AND r.deleted_at IS NULL);
END;
GO

-- ==============================================================================
-- Method:      LaundryRoomClosureRepository.UpdateAsync
-- Description: Updates a closed day and returns it.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_update_laundry_room_closure
    @p_id           UNIQUEIDENTIFIER,
    @p_dormitory_id UNIQUEIDENTIFIER,
    @p_closed_on    DATE,
    @p_reason       NVARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE laundry_room_closures
    SET closed_on = @p_closed_on,
        reason = @p_reason,
        updated_at = SYSUTCDATETIME()
    OUTPUT inserted.id, inserted.laundry_room_id, inserted.closed_on, inserted.reason, inserted.created_at,
           inserted.updated_at, inserted.deleted_at
    WHERE id = @p_id AND deleted_at IS NULL
      AND EXISTS (SELECT 1 FROM laundry_rooms r WHERE r.id = laundry_room_closures.laundry_room_id AND r.dormitory_id = @p_dormitory_id AND r.deleted_at IS NULL);
END;
GO

-- ==============================================================================
-- Method:      LaundryRoomClosureRepository.DeleteAsync
-- Description: Opens a closed day again.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_delete_laundry_room_closure
    @p_id           UNIQUEIDENTIFIER,
    @p_dormitory_id UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE laundry_room_closures
    SET deleted_at = SYSUTCDATETIME(), updated_at = SYSUTCDATETIME()
    WHERE id = @p_id AND deleted_at IS NULL
      AND EXISTS (SELECT 1 FROM laundry_rooms r WHERE r.id = laundry_room_closures.laundry_room_id AND r.dormitory_id = @p_dormitory_id AND r.deleted_at IS NULL);
END;
GO

-- ==============================================================================
-- Method:      MachineRepository.GetAllByLaundryRoomIdAsync
-- Description: Returns the machines of a laundry room with their positions.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_all_machines_by_laundry_room_id
    @p_laundry_room_id UNIQUEIDENTIFIER,
    @p_dormitory_id    UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    SELECT t.id, t.laundry_room_id, t.code, t.type, t.status, t.brand_model, t.capacity_kg, t.note, t.column_index,
           t.row_index, t.stack_level, t.created_at, t.updated_at, t.deleted_at
    FROM machines t
    JOIN laundry_rooms r ON r.id = t.laundry_room_id AND r.deleted_at IS NULL
    WHERE t.laundry_room_id = @p_laundry_room_id AND r.dormitory_id = @p_dormitory_id AND t.deleted_at IS NULL
    ORDER BY t.type DESC, LEN(t.code), t.code;
END;
GO

-- ==============================================================================
-- Method:      MachineRepository.GetByIdAsync
-- Description: Returns a machine of a dormitory with its room name.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_machine_by_id
    @p_id           UNIQUEIDENTIFIER,
    @p_dormitory_id UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    SELECT t.id, t.laundry_room_id, t.code, t.type, t.status, t.brand_model, t.capacity_kg, t.note, t.column_index,
           t.row_index, t.stack_level, t.created_at, t.updated_at, t.deleted_at,
           r.name AS laundry_room_name
    FROM machines t
    JOIN laundry_rooms r ON r.id = t.laundry_room_id AND r.deleted_at IS NULL
    WHERE t.id = @p_id AND r.dormitory_id = @p_dormitory_id AND t.deleted_at IS NULL;
END;
GO

-- ==============================================================================
-- Method:      MachineRepository.CreateAsync
-- Description: Inserts a machine and returns it.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_insert_machine
    @p_laundry_room_id UNIQUEIDENTIFIER,
    @p_dormitory_id    UNIQUEIDENTIFIER,
    @p_code            NVARCHAR(10),
    @p_type            NVARCHAR(20),
    @p_status          NVARCHAR(20),
    @p_brand_model     NVARCHAR(100),
    @p_capacity_kg     TINYINT,
    @p_note            NVARCHAR(500),
    @p_column_index    TINYINT,
    @p_row_index       TINYINT,
    @p_stack_level     TINYINT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO machines (laundry_room_id, code, type, status, brand_model, capacity_kg, note, column_index, row_index, stack_level)
    OUTPUT inserted.id, inserted.laundry_room_id, inserted.code, inserted.type, inserted.status,
           inserted.brand_model, inserted.capacity_kg, inserted.note, inserted.column_index, inserted.row_index,
           inserted.stack_level, inserted.created_at, inserted.updated_at, inserted.deleted_at
    SELECT @p_laundry_room_id, @p_code, @p_type, @p_status, @p_brand_model, @p_capacity_kg, @p_note, @p_column_index, @p_row_index,
           @p_stack_level
    WHERE EXISTS (SELECT 1 FROM laundry_rooms r WHERE r.id = @p_laundry_room_id AND r.dormitory_id = @p_dormitory_id AND r.deleted_at IS NULL);
END;
GO

-- ==============================================================================
-- Method:      MachineRepository.UpdateAsync
-- Description: Updates a machine and returns it.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_update_machine
    @p_id           UNIQUEIDENTIFIER,
    @p_dormitory_id UNIQUEIDENTIFIER,
    @p_code         NVARCHAR(10),
    @p_type         NVARCHAR(20),
    @p_status       NVARCHAR(20),
    @p_brand_model  NVARCHAR(100),
    @p_capacity_kg  TINYINT,
    @p_note         NVARCHAR(500)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE machines
    SET code = @p_code,
        type = @p_type,
        status = @p_status,
        brand_model = @p_brand_model,
        capacity_kg = @p_capacity_kg,
        note = @p_note,
        updated_at = SYSUTCDATETIME()
    OUTPUT inserted.id, inserted.laundry_room_id, inserted.code, inserted.type, inserted.status,
           inserted.brand_model, inserted.capacity_kg, inserted.note, inserted.column_index, inserted.row_index,
           inserted.stack_level, inserted.created_at, inserted.updated_at, inserted.deleted_at
    WHERE id = @p_id AND deleted_at IS NULL
      AND EXISTS (SELECT 1 FROM laundry_rooms r WHERE r.id = machines.laundry_room_id AND r.dormitory_id = @p_dormitory_id AND r.deleted_at IS NULL);
END;
GO

-- ==============================================================================
-- Method:      MachineRepository.UpdateStatusAsync
-- Description: Updates the status of a machine and returns it.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_update_machine_status
    @p_id           UNIQUEIDENTIFIER,
    @p_dormitory_id UNIQUEIDENTIFIER,
    @p_status       NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE machines
    SET status = @p_status,
        updated_at = SYSUTCDATETIME()
    OUTPUT inserted.id, inserted.laundry_room_id, inserted.code, inserted.type, inserted.status,
           inserted.brand_model, inserted.capacity_kg, inserted.note, inserted.column_index, inserted.row_index,
           inserted.stack_level, inserted.created_at, inserted.updated_at, inserted.deleted_at
    WHERE id = @p_id AND deleted_at IS NULL
      AND EXISTS (SELECT 1 FROM laundry_rooms r WHERE r.id = machines.laundry_room_id AND r.dormitory_id = @p_dormitory_id AND r.deleted_at IS NULL);
END;
GO

-- ==============================================================================
-- Method:      MachineRepository.UpdatePositionsAsync
-- Description: Moves machines at once; JSON of id and the position.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_update_machine_positions
    @p_laundry_room_id UNIQUEIDENTIFIER,
    @p_dormitory_id    UNIQUEIDENTIFIER,
    @p_positions       NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE machines
    SET column_index = j.column_index,
        row_index = j.row_index,
        stack_level = j.stack_level,
        updated_at = SYSUTCDATETIME()
    OUTPUT inserted.id, inserted.laundry_room_id, inserted.code, inserted.type, inserted.status,
           inserted.brand_model, inserted.capacity_kg, inserted.note, inserted.column_index, inserted.row_index,
           inserted.stack_level, inserted.created_at, inserted.updated_at, inserted.deleted_at
    FROM machines
    JOIN OPENJSON(@p_positions)
    WITH (id UNIQUEIDENTIFIER '$.id', column_index TINYINT '$.columnIndex', row_index TINYINT '$.rowIndex', stack_level TINYINT '$.stackLevel') j
        ON j.id = machines.id
    WHERE machines.laundry_room_id = @p_laundry_room_id AND machines.deleted_at IS NULL
      AND EXISTS (SELECT 1 FROM laundry_rooms r WHERE r.id = @p_laundry_room_id AND r.dormitory_id = @p_dormitory_id AND r.deleted_at IS NULL);
END;
GO

-- ==============================================================================
-- Method:      MachineRepository.DeleteAsync
-- Description: Soft deletes a machine that has no upcoming bookings.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_delete_machine
    @p_id           UNIQUEIDENTIFIER,
    @p_dormitory_id UNIQUEIDENTIFIER,
    @p_now          DATETIME2(3)
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM appointments a WITH (UPDLOCK, HOLDLOCK)
               JOIN machines ma ON ma.id = a.machine_id
               JOIN laundry_rooms r ON r.id = ma.laundry_room_id AND r.dormitory_id = @p_dormitory_id
               WHERE ma.id = @p_id AND a.status IN (N'Booked', N'CheckedIn') AND a.ends_at > @p_now AND a.deleted_at IS NULL)
    BEGIN
        THROW 51000, N'chk_machines_has_appointments', 1;
    END;

    UPDATE machines
    SET deleted_at = @p_now, updated_at = @p_now
    WHERE id = @p_id AND deleted_at IS NULL
      AND EXISTS (SELECT 1 FROM laundry_rooms r WHERE r.id = machines.laundry_room_id AND r.dormitory_id = @p_dormitory_id AND r.deleted_at IS NULL);
END;
GO

-- ==============================================================================
-- Method:      LayoutItemRepository.GetAllByLaundryRoomIdAsync
-- Description: Returns the tables, doors and windows of a room.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_all_layout_items_by_laundry_room_id
    @p_laundry_room_id UNIQUEIDENTIFIER,
    @p_dormitory_id    UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    SELECT t.id, t.laundry_room_id, t.type, t.column_index, t.row_index, t.wall, t.wall_index, t.created_at,
           t.updated_at, t.deleted_at
    FROM layout_items t
    JOIN laundry_rooms r ON r.id = t.laundry_room_id AND r.deleted_at IS NULL
    WHERE t.laundry_room_id = @p_laundry_room_id AND r.dormitory_id = @p_dormitory_id AND t.deleted_at IS NULL
    ORDER BY t.type, t.id;
END;
GO

-- ==============================================================================
-- Method:      LayoutItemRepository.ReplaceAsync
-- Description: Replaces the items; JSON of type and the position.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_replace_layout_items
    @p_laundry_room_id UNIQUEIDENTIFIER,
    @p_dormitory_id    UNIQUEIDENTIFIER,
    @p_items           NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE layout_items
    SET deleted_at = SYSUTCDATETIME(), updated_at = SYSUTCDATETIME()
    WHERE laundry_room_id = @p_laundry_room_id AND deleted_at IS NULL
      AND EXISTS (SELECT 1 FROM laundry_rooms r WHERE r.id = @p_laundry_room_id AND r.dormitory_id = @p_dormitory_id AND r.deleted_at IS NULL);

    INSERT INTO layout_items (laundry_room_id, type, column_index, row_index, wall, wall_index)
    OUTPUT inserted.id, inserted.laundry_room_id, inserted.type, inserted.column_index, inserted.row_index,
           inserted.wall, inserted.wall_index, inserted.created_at, inserted.updated_at, inserted.deleted_at
    SELECT @p_laundry_room_id, j.type, j.column_index, j.row_index, j.wall, j.wall_index
    FROM OPENJSON(@p_items)
    WITH (type NVARCHAR(20) '$.type', column_index TINYINT '$.columnIndex', row_index TINYINT '$.rowIndex',
          wall NVARCHAR(10) '$.wall', wall_index TINYINT '$.wallIndex') j
    WHERE EXISTS (SELECT 1 FROM laundry_rooms r WHERE r.id = @p_laundry_room_id AND r.dormitory_id = @p_dormitory_id AND r.deleted_at IS NULL);
END;
GO

-- ==============================================================================
-- Method:      MachineFaultRepository.CreateAsync
-- Description: Inserts a fault of a machine and returns it.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_insert_machine_fault
    @p_dormitory_id   UNIQUEIDENTIFIER,
    @p_machine_id     UNIQUEIDENTIFIER,
    @p_reported_by_id UNIQUEIDENTIFIER,
    @p_problem        NVARCHAR(20),
    @p_description    NVARCHAR(500)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO machine_faults (machine_id, reported_by_id, problem, description)
    OUTPUT inserted.id, inserted.machine_id, inserted.reported_by_id, inserted.problem, inserted.description,
           inserted.status, inserted.resolved_by_id, inserted.resolved_at, inserted.created_at, inserted.updated_at,
           inserted.deleted_at
    SELECT @p_machine_id, @p_reported_by_id, @p_problem, @p_description
    WHERE EXISTS (SELECT 1 FROM machines ma JOIN laundry_rooms r ON r.id = ma.laundry_room_id
                  WHERE ma.id = @p_machine_id AND r.dormitory_id = @p_dormitory_id AND ma.deleted_at IS NULL);
END;
GO

-- ==============================================================================
-- Method:      MachineFaultRepository.UpdateStatusAsync
-- Description: Moves a fault to service or closes it.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_update_machine_fault_status
    @p_id           UNIQUEIDENTIFIER,
    @p_dormitory_id UNIQUEIDENTIFIER,
    @p_status       NVARCHAR(20),
    @p_user_id      UNIQUEIDENTIFIER,
    @p_now          DATETIME2(3)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE machine_faults
    SET status = @p_status,
        resolved_by_id = IIF(@p_status = N'Resolved', @p_user_id, NULL),
        resolved_at = IIF(@p_status = N'Resolved', @p_now, NULL),
        updated_at = SYSUTCDATETIME()
    OUTPUT inserted.id, inserted.machine_id, inserted.reported_by_id, inserted.problem, inserted.description,
           inserted.status, inserted.resolved_by_id, inserted.resolved_at, inserted.created_at, inserted.updated_at,
           inserted.deleted_at
    WHERE id = @p_id AND deleted_at IS NULL
      AND EXISTS (SELECT 1 FROM machines ma JOIN laundry_rooms r ON r.id = ma.laundry_room_id
                  WHERE ma.id = machine_faults.machine_id AND r.dormitory_id = @p_dormitory_id);
END;
GO

-- ==============================================================================
-- Method:      MachineFaultRepository.GetAllByDormitoryIdAsync
-- Description: Returns a page of the faults of a dormitory.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_all_machine_faults_by_dormitory_id
    @p_dormitory_id   UNIQUEIDENTIFIER,
    @p_status         NVARCHAR(20),
    @p_sort_by        NVARCHAR(30),
    @p_sort_direction NVARCHAR(4),
    @p_page           INT,
    @p_page_size      INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT f.id, f.machine_id, f.reported_by_id, f.problem, f.description, f.status, f.resolved_by_id,
           f.resolved_at, f.created_at, f.updated_at, f.deleted_at,
           ma.code AS machine_code, ma.type AS machine_type, r.name AS laundry_room_name,
           u.first_name AS reporter_first_name, u.last_name AS reporter_last_name,
           COUNT(*) OVER() AS total_count
    FROM machine_faults f
    JOIN machines ma ON ma.id = f.machine_id
    JOIN laundry_rooms r ON r.id = ma.laundry_room_id
    JOIN users u ON u.id = f.reported_by_id
    WHERE r.dormitory_id = @p_dormitory_id AND f.deleted_at IS NULL
      AND (@p_status IS NULL OR f.status = @p_status)
    ORDER BY
        CASE WHEN @p_sort_by = N'CreatedAt' AND @p_sort_direction = N'Asc' THEN f.created_at END ASC,
        CASE WHEN @p_sort_by = N'CreatedAt' AND @p_sort_direction = N'Desc' THEN f.created_at END DESC,
        CASE WHEN @p_sort_by = N'Machine' AND @p_sort_direction = N'Asc' THEN ma.code END ASC,
        CASE WHEN @p_sort_by = N'Machine' AND @p_sort_direction = N'Desc' THEN ma.code END DESC,
        CASE WHEN @p_sort_by = N'Status' AND @p_sort_direction = N'Asc' THEN f.status END ASC,
        CASE WHEN @p_sort_by = N'Status' AND @p_sort_direction = N'Desc' THEN f.status END DESC,
        IIF(@p_sort_by = N'CreatedAt', NULL, f.created_at) DESC,
        f.id
    OFFSET (@p_page - 1) * @p_page_size ROWS FETCH NEXT @p_page_size ROWS ONLY;
END;
GO

-- ==============================================================================
-- Method:      MachineFaultRepository.GetByIdAsync
-- Description: Returns a fault of a dormitory.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_machine_fault_by_id
    @p_id           UNIQUEIDENTIFIER,
    @p_dormitory_id UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    SELECT f.id, f.machine_id, f.reported_by_id, f.problem, f.description, f.status, f.resolved_by_id,
           f.resolved_at, f.created_at, f.updated_at, f.deleted_at,
           ma.code AS machine_code, ma.type AS machine_type, r.name AS laundry_room_name,
           u.first_name AS reporter_first_name, u.last_name AS reporter_last_name
    FROM machine_faults f
    JOIN machines ma ON ma.id = f.machine_id
    JOIN laundry_rooms r ON r.id = ma.laundry_room_id
    JOIN users u ON u.id = f.reported_by_id
    WHERE r.dormitory_id = @p_dormitory_id AND f.deleted_at IS NULL AND f.id = @p_id;
END;
GO

-- ==============================================================================
-- Method:      AppointmentRepository.CreateAsync
-- Description: Books a machine after checking the student and the slot.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_insert_appointment
    @p_user_id            UNIQUEIDENTIFIER,
    @p_machine_id         UNIQUEIDENTIFIER,
    @p_dormitory_id       UNIQUEIDENTIFIER,
    @p_local_date         DATE,
    @p_starts_at          DATETIME2(3),
    @p_ends_at            DATETIME2(3),
    @p_cancel_until       DATETIME2(3),
    @p_check_in_opens_at  DATETIME2(3),
    @p_check_in_closes_at DATETIME2(3),
    @p_ticket_key         NVARCHAR(64),
    @p_ticket_code        NVARCHAR(8),
    @p_now                DATETIME2(3)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @appointments TABLE
    (
        id UNIQUEIDENTIFIER,
        user_id UNIQUEIDENTIFIER,
        machine_id UNIQUEIDENTIFIER,
        local_date DATE,
        starts_at DATETIME2(3),
        ends_at DATETIME2(3),
        cancel_until DATETIME2(3),
        check_in_opens_at DATETIME2(3),
        check_in_closes_at DATETIME2(3),
        status NVARCHAR(20),
        ticket_key NVARCHAR(64),
        ticket_code NVARCHAR(8),
        checked_in_at DATETIME2(3),
        checked_in_by_id UNIQUEIDENTIFIER,
        cancelled_at DATETIME2(3),
        cancelled_by_id UNIQUEIDENTIFIER,
        cancellation_reason NVARCHAR(20),
        created_at DATETIME2(3),
        updated_at DATETIME2(3),
        deleted_at DATETIME2(3)
    );
    DECLARE @type NVARCHAR(20), @daily_limit TINYINT;

    IF NOT EXISTS
    (
        SELECT 1
        FROM users u WITH (UPDLOCK, HOLDLOCK)
        JOIN dormitory_memberships m ON m.user_id = u.id AND m.dormitory_id = @p_dormitory_id AND m.status = N'Approved' AND m.deleted_at IS NULL
        WHERE u.id = @p_user_id AND u.is_active = 1 AND u.deleted_at IS NULL
    )
    BEGIN
        THROW 51000, N'chk_appointments_membership', 1;
    END;

    IF dbo.fn_get_blocked_until(@p_user_id, @p_now) IS NOT NULL
    BEGIN
        THROW 51000, N'chk_appointments_blocked', 1;
    END;

    SELECT @type = ma.type, @daily_limit = r.daily_limit
    FROM machines ma WITH (UPDLOCK, HOLDLOCK)
    JOIN laundry_rooms r ON r.id = ma.laundry_room_id AND r.dormitory_id = @p_dormitory_id AND r.is_active = 1 AND r.deleted_at IS NULL
    WHERE ma.id = @p_machine_id AND ma.status = N'Available' AND ma.deleted_at IS NULL;

    IF @type IS NULL
    BEGIN
        THROW 51000, N'chk_appointments_machine_available', 1;
    END;

    IF EXISTS (SELECT 1 FROM appointments a
               WHERE a.machine_id = @p_machine_id AND a.starts_at < @p_ends_at AND a.ends_at > @p_starts_at
                 AND a.status <> N'Cancelled' AND a.deleted_at IS NULL)
    BEGIN
        THROW 51000, N'chk_appointments_slot_free', 1;
    END;

    IF (SELECT COUNT(*) FROM appointments a
        JOIN machines ma ON ma.id = a.machine_id AND ma.type = @type
        WHERE a.user_id = @p_user_id AND a.local_date = @p_local_date
          AND a.status <> N'Cancelled' AND a.deleted_at IS NULL) >= @daily_limit
    BEGIN
        THROW 51000, N'chk_appointments_daily_limit', 1;
    END;

    INSERT INTO appointments (user_id, machine_id, local_date, starts_at, ends_at, cancel_until, check_in_opens_at, check_in_closes_at,
                              ticket_key, ticket_code)
    OUTPUT inserted.id, inserted.user_id, inserted.machine_id, inserted.local_date, inserted.starts_at,
           inserted.ends_at, inserted.cancel_until, inserted.check_in_opens_at, inserted.check_in_closes_at,
           inserted.status, inserted.ticket_key, inserted.ticket_code, inserted.checked_in_at,
           inserted.checked_in_by_id, inserted.cancelled_at, inserted.cancelled_by_id, inserted.cancellation_reason,
           inserted.created_at, inserted.updated_at, inserted.deleted_at
    INTO @appointments
    VALUES (@p_user_id, @p_machine_id, @p_local_date, @p_starts_at, @p_ends_at, @p_cancel_until, @p_check_in_opens_at, @p_check_in_closes_at,
            @p_ticket_key, @p_ticket_code);

    INSERT INTO appointment_status_logs (appointment_id, status, changed_by_id)
    SELECT a.id, a.status, a.user_id
    FROM @appointments a;

    SELECT a.id, a.user_id, a.machine_id, a.local_date, a.starts_at, a.ends_at, a.cancel_until, a.check_in_opens_at,
           a.check_in_closes_at, a.status, a.ticket_key, a.ticket_code, a.checked_in_at, a.checked_in_by_id,
           a.cancelled_at, a.cancelled_by_id, a.cancellation_reason, a.created_at, a.updated_at, a.deleted_at
    FROM @appointments a;
END;
GO

-- ==============================================================================
-- Method:      AppointmentRepository.GetByIdAsync
-- Description: Returns an appointment of a dormitory with its ticket.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_appointment_by_id
    @p_id           UNIQUEIDENTIFIER,
    @p_dormitory_id UNIQUEIDENTIFIER,
    @p_now          DATETIME2(3)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT a.id, a.user_id, a.machine_id, a.local_date, a.starts_at, a.ends_at, a.cancel_until, a.check_in_opens_at,
           a.check_in_closes_at, a.ticket_key, a.ticket_code, a.checked_in_at, a.checked_in_by_id, a.cancelled_at,
           a.cancelled_by_id, a.cancellation_reason, a.created_at, a.updated_at, a.deleted_at,
           s.status, ma.code AS machine_code, ma.type AS machine_type, ma.stack_level AS machine_stack_level,
           r.id AS laundry_room_id, r.name AS laundry_room_name, d.id AS dormitory_id, d.name AS dormitory_name,
           u.first_name, u.last_name, u.email, m.room_number
    FROM appointments a
    CROSS APPLY (VALUES (dbo.fn_get_appointment_status(a.status, a.check_in_closes_at, a.ends_at, @p_now))) s (status)
    JOIN machines ma ON ma.id = a.machine_id
    JOIN laundry_rooms r ON r.id = ma.laundry_room_id
    JOIN dormitories d ON d.id = r.dormitory_id
    JOIN users u ON u.id = a.user_id
    LEFT JOIN dormitory_memberships m ON m.user_id = u.id AND m.dormitory_id = d.id AND m.status = N'Approved' AND m.deleted_at IS NULL
    WHERE a.id = @p_id AND r.dormitory_id = @p_dormitory_id AND a.deleted_at IS NULL;
END;
GO

-- ==============================================================================
-- Method:      AppointmentRepository.GetByTicketKeyAsync
-- Description: Returns the appointment of a scanned QR code.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_appointment_by_ticket_key
    @p_ticket_key   NVARCHAR(64),
    @p_dormitory_id UNIQUEIDENTIFIER,
    @p_now          DATETIME2(3)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT a.id, a.user_id, a.machine_id, a.local_date, a.starts_at, a.ends_at, a.cancel_until, a.check_in_opens_at,
           a.check_in_closes_at, a.ticket_key, a.ticket_code, a.checked_in_at, a.checked_in_by_id, a.cancelled_at,
           a.cancelled_by_id, a.cancellation_reason, a.created_at, a.updated_at, a.deleted_at,
           s.status, ma.code AS machine_code, ma.type AS machine_type, ma.stack_level AS machine_stack_level,
           r.id AS laundry_room_id, r.name AS laundry_room_name, d.id AS dormitory_id, d.name AS dormitory_name,
           u.first_name, u.last_name, u.email, m.room_number
    FROM appointments a
    CROSS APPLY (VALUES (dbo.fn_get_appointment_status(a.status, a.check_in_closes_at, a.ends_at, @p_now))) s (status)
    JOIN machines ma ON ma.id = a.machine_id
    JOIN laundry_rooms r ON r.id = ma.laundry_room_id
    JOIN dormitories d ON d.id = r.dormitory_id
    JOIN users u ON u.id = a.user_id
    LEFT JOIN dormitory_memberships m ON m.user_id = u.id AND m.dormitory_id = d.id AND m.status = N'Approved' AND m.deleted_at IS NULL
    WHERE a.ticket_key = @p_ticket_key AND r.dormitory_id = @p_dormitory_id AND a.deleted_at IS NULL;
END;
GO

-- ==============================================================================
-- Method:      AppointmentRepository.GetByTicketCodeAsync
-- Description: Returns the appointment of a typed ticket code.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_appointment_by_ticket_code
    @p_ticket_code  NVARCHAR(8),
    @p_dormitory_id UNIQUEIDENTIFIER,
    @p_now          DATETIME2(3)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT a.id, a.user_id, a.machine_id, a.local_date, a.starts_at, a.ends_at, a.cancel_until, a.check_in_opens_at,
           a.check_in_closes_at, a.ticket_key, a.ticket_code, a.checked_in_at, a.checked_in_by_id, a.cancelled_at,
           a.cancelled_by_id, a.cancellation_reason, a.created_at, a.updated_at, a.deleted_at,
           s.status, ma.code AS machine_code, ma.type AS machine_type, ma.stack_level AS machine_stack_level,
           r.id AS laundry_room_id, r.name AS laundry_room_name, d.id AS dormitory_id, d.name AS dormitory_name,
           u.first_name, u.last_name, u.email, m.room_number
    FROM appointments a
    CROSS APPLY (VALUES (dbo.fn_get_appointment_status(a.status, a.check_in_closes_at, a.ends_at, @p_now))) s (status)
    JOIN machines ma ON ma.id = a.machine_id
    JOIN laundry_rooms r ON r.id = ma.laundry_room_id
    JOIN dormitories d ON d.id = r.dormitory_id
    JOIN users u ON u.id = a.user_id
    LEFT JOIN dormitory_memberships m ON m.user_id = u.id AND m.dormitory_id = d.id AND m.status = N'Approved' AND m.deleted_at IS NULL
    WHERE a.ticket_code = @p_ticket_code AND r.dormitory_id = @p_dormitory_id AND a.deleted_at IS NULL;
END;
GO

-- ==============================================================================
-- Method:      AppointmentRepository.GetAllByUserIdAsync
-- Description: Returns a page of the upcoming or past bookings of a user.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_all_appointments_by_user_id
    @p_user_id     UNIQUEIDENTIFIER,
    @p_is_upcoming BIT,
    @p_status      NVARCHAR(20),
    @p_now         DATETIME2(3),
    @p_page        INT,
    @p_page_size   INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT a.id, a.user_id, a.machine_id, a.local_date, a.starts_at, a.ends_at, a.cancel_until, a.check_in_opens_at,
           a.check_in_closes_at, a.ticket_key, a.ticket_code, a.checked_in_at, a.checked_in_by_id, a.cancelled_at,
           a.cancelled_by_id, a.cancellation_reason, a.created_at, a.updated_at, a.deleted_at,
           s.status, ma.code AS machine_code, ma.type AS machine_type, ma.stack_level AS machine_stack_level,
           r.id AS laundry_room_id, r.name AS laundry_room_name, d.id AS dormitory_id, d.name AS dormitory_name,
           u.first_name, u.last_name, u.email, m.room_number,
           COUNT(*) OVER() AS total_count
    FROM appointments a
    CROSS APPLY (VALUES (dbo.fn_get_appointment_status(a.status, a.check_in_closes_at, a.ends_at, @p_now))) s (status)
    JOIN machines ma ON ma.id = a.machine_id
    JOIN laundry_rooms r ON r.id = ma.laundry_room_id
    JOIN dormitories d ON d.id = r.dormitory_id
    JOIN users u ON u.id = a.user_id
    LEFT JOIN dormitory_memberships m ON m.user_id = u.id AND m.dormitory_id = d.id AND m.status = N'Approved' AND m.deleted_at IS NULL
    CROSS APPLY (VALUES (CAST(IIF(s.status IN (N'Booked', N'CheckedIn'), 1, 0) AS BIT))) state (is_upcoming)
    WHERE a.user_id = @p_user_id AND a.deleted_at IS NULL
      AND (@p_is_upcoming IS NULL OR state.is_upcoming = @p_is_upcoming)
      AND (@p_status IS NULL OR s.status = @p_status)
    ORDER BY state.is_upcoming DESC, IIF(state.is_upcoming = 1, a.starts_at, NULL), a.starts_at DESC, a.id
    OFFSET (@p_page - 1) * @p_page_size ROWS FETCH NEXT @p_page_size ROWS ONLY;
END;
GO

-- ==============================================================================
-- Method:      AppointmentRepository.GetAllByDormitoryIdAsync
-- Description: Returns a filtered page of the bookings of a dormitory.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_all_appointments_by_dormitory_id
    @p_dormitory_id    UNIQUEIDENTIFIER,
    @p_search          NVARCHAR(100),
    @p_laundry_room_id UNIQUEIDENTIFIER,
    @p_date_from       DATE,
    @p_date_to         DATE,
    @p_status          NVARCHAR(20),
    @p_now             DATETIME2(3),
    @p_sort_by         NVARCHAR(30),
    @p_sort_direction  NVARCHAR(4),
    @p_page            INT,
    @p_page_size       INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT a.id, a.user_id, a.machine_id, a.local_date, a.starts_at, a.ends_at, a.cancel_until, a.check_in_opens_at,
           a.check_in_closes_at, a.ticket_key, a.ticket_code, a.checked_in_at, a.checked_in_by_id, a.cancelled_at,
           a.cancelled_by_id, a.cancellation_reason, a.created_at, a.updated_at, a.deleted_at,
           s.status, ma.code AS machine_code, ma.type AS machine_type, ma.stack_level AS machine_stack_level,
           r.id AS laundry_room_id, r.name AS laundry_room_name, d.id AS dormitory_id, d.name AS dormitory_name,
           u.first_name, u.last_name, u.email, m.room_number,
           COUNT(*) OVER() AS total_count
    FROM appointments a
    CROSS APPLY (VALUES (dbo.fn_get_appointment_status(a.status, a.check_in_closes_at, a.ends_at, @p_now))) s (status)
    JOIN machines ma ON ma.id = a.machine_id
    JOIN laundry_rooms r ON r.id = ma.laundry_room_id
    JOIN dormitories d ON d.id = r.dormitory_id
    JOIN users u ON u.id = a.user_id
    LEFT JOIN dormitory_memberships m ON m.user_id = u.id AND m.dormitory_id = d.id AND m.status = N'Approved' AND m.deleted_at IS NULL
    WHERE r.dormitory_id = @p_dormitory_id AND a.deleted_at IS NULL
      AND (@p_laundry_room_id IS NULL OR r.id = @p_laundry_room_id)
      AND (@p_date_from IS NULL OR a.local_date >= @p_date_from)
      AND (@p_date_to IS NULL OR a.local_date <= @p_date_to)
      AND (@p_status IS NULL OR s.status = @p_status)
      AND (@p_search IS NULL OR CHARINDEX(@p_search, CONCAT(u.first_name, N' ', u.last_name)) > 0
           OR ma.code = @p_search OR a.ticket_code = @p_search)
    ORDER BY
        CASE WHEN @p_sort_by = N'StartsAt' AND @p_sort_direction = N'Asc' THEN a.starts_at END ASC,
        CASE WHEN @p_sort_by = N'StartsAt' AND @p_sort_direction = N'Desc' THEN a.starts_at END DESC,
        CASE WHEN @p_sort_by = N'Student' AND @p_sort_direction = N'Asc' THEN u.first_name END ASC,
        CASE WHEN @p_sort_by = N'Student' AND @p_sort_direction = N'Desc' THEN u.first_name END DESC,
        CASE WHEN @p_sort_by = N'Student' AND @p_sort_direction = N'Asc' THEN u.last_name END ASC,
        CASE WHEN @p_sort_by = N'Student' AND @p_sort_direction = N'Desc' THEN u.last_name END DESC,
        CASE WHEN @p_sort_by = N'Machine' AND @p_sort_direction = N'Asc' THEN ma.code END ASC,
        CASE WHEN @p_sort_by = N'Machine' AND @p_sort_direction = N'Desc' THEN ma.code END DESC,
        CASE WHEN @p_sort_by = N'Status' AND @p_sort_direction = N'Asc' THEN s.status END ASC,
        CASE WHEN @p_sort_by = N'Status' AND @p_sort_direction = N'Desc' THEN s.status END DESC,
        a.id
    OFFSET (@p_page - 1) * @p_page_size ROWS FETCH NEXT @p_page_size ROWS ONLY;
END;
GO

-- ==============================================================================
-- Method:      AppointmentRepository.GetAllBusyByLaundryRoomIdAsync
-- Description: Returns the taken times of the machines in a period.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_all_busy_appointments_by_laundry_room_id
    @p_laundry_room_id UNIQUEIDENTIFIER,
    @p_dormitory_id    UNIQUEIDENTIFIER,
    @p_starts_from     DATETIME2(3),
    @p_starts_to       DATETIME2(3)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT a.machine_id, a.starts_at, a.ends_at
    FROM appointments a
    JOIN machines ma ON ma.id = a.machine_id
    JOIN laundry_rooms r ON r.id = ma.laundry_room_id
    WHERE r.id = @p_laundry_room_id AND r.dormitory_id = @p_dormitory_id
      AND a.starts_at < @p_starts_to AND a.ends_at > @p_starts_from
      AND a.status <> N'Cancelled' AND a.deleted_at IS NULL
    ORDER BY a.starts_at;
END;
GO

-- ==============================================================================
-- Method:      AppointmentRepository.GetAllUpcomingAsync
-- Description: Returns the open bookings that a change would affect.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_all_upcoming_appointments
    @p_dormitory_id    UNIQUEIDENTIFIER,
    @p_laundry_room_id UNIQUEIDENTIFIER,
    @p_machine_id      UNIQUEIDENTIFIER,
    @p_user_id         UNIQUEIDENTIFIER,
    @p_local_date      DATE,
    @p_now             DATETIME2(3)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT a.id, a.user_id, a.machine_id, a.local_date, a.starts_at, a.ends_at, a.cancel_until, a.check_in_opens_at,
           a.check_in_closes_at, a.ticket_key, a.ticket_code, a.checked_in_at, a.checked_in_by_id, a.cancelled_at,
           a.cancelled_by_id, a.cancellation_reason, a.created_at, a.updated_at, a.deleted_at,
           s.status, ma.code AS machine_code, ma.type AS machine_type, ma.stack_level AS machine_stack_level,
           r.id AS laundry_room_id, r.name AS laundry_room_name, d.id AS dormitory_id, d.name AS dormitory_name,
           u.first_name, u.last_name, u.email, m.room_number
    FROM appointments a
    CROSS APPLY (VALUES (dbo.fn_get_appointment_status(a.status, a.check_in_closes_at, a.ends_at, @p_now))) s (status)
    JOIN machines ma ON ma.id = a.machine_id
    JOIN laundry_rooms r ON r.id = ma.laundry_room_id
    JOIN dormitories d ON d.id = r.dormitory_id
    JOIN users u ON u.id = a.user_id
    LEFT JOIN dormitory_memberships m ON m.user_id = u.id AND m.dormitory_id = d.id AND m.status = N'Approved' AND m.deleted_at IS NULL
    WHERE r.dormitory_id = @p_dormitory_id AND a.deleted_at IS NULL
      AND a.status = N'Booked' AND a.check_in_closes_at >= @p_now
      AND (@p_laundry_room_id IS NULL OR r.id = @p_laundry_room_id)
      AND (@p_machine_id IS NULL OR a.machine_id = @p_machine_id)
      AND (@p_user_id IS NULL OR a.user_id = @p_user_id)
      AND (@p_local_date IS NULL OR a.local_date = @p_local_date)
    ORDER BY a.starts_at, a.id;
END;
GO

-- ==============================================================================
-- Method:      AppointmentRepository.CancelAsync
-- Description: Cancels a booking of a student before the cancel limit.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_cancel_appointment
    @p_id      UNIQUEIDENTIFIER,
    @p_user_id UNIQUEIDENTIFIER,
    @p_now     DATETIME2(3)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @appointments TABLE
    (
        id UNIQUEIDENTIFIER,
        user_id UNIQUEIDENTIFIER,
        machine_id UNIQUEIDENTIFIER,
        local_date DATE,
        starts_at DATETIME2(3),
        ends_at DATETIME2(3),
        cancel_until DATETIME2(3),
        check_in_opens_at DATETIME2(3),
        check_in_closes_at DATETIME2(3),
        status NVARCHAR(20),
        ticket_key NVARCHAR(64),
        ticket_code NVARCHAR(8),
        checked_in_at DATETIME2(3),
        checked_in_by_id UNIQUEIDENTIFIER,
        cancelled_at DATETIME2(3),
        cancelled_by_id UNIQUEIDENTIFIER,
        cancellation_reason NVARCHAR(20),
        created_at DATETIME2(3),
        updated_at DATETIME2(3),
        deleted_at DATETIME2(3)
    );

    IF EXISTS (SELECT 1 FROM appointments a WITH (UPDLOCK, HOLDLOCK)
               WHERE a.id = @p_id AND a.user_id = @p_user_id AND a.status = N'Booked' AND a.cancel_until < @p_now AND a.deleted_at IS NULL)
    BEGIN
        THROW 51000, N'chk_appointments_cancel_until', 1;
    END;

    UPDATE appointments
    SET status = N'Cancelled',
        cancelled_at = @p_now,
        cancelled_by_id = @p_user_id,
        cancellation_reason = N'ByStudent',
        updated_at = SYSUTCDATETIME()
    OUTPUT inserted.id, inserted.user_id, inserted.machine_id, inserted.local_date, inserted.starts_at,
           inserted.ends_at, inserted.cancel_until, inserted.check_in_opens_at, inserted.check_in_closes_at,
           inserted.status, inserted.ticket_key, inserted.ticket_code, inserted.checked_in_at,
           inserted.checked_in_by_id, inserted.cancelled_at, inserted.cancelled_by_id, inserted.cancellation_reason,
           inserted.created_at, inserted.updated_at, inserted.deleted_at
    INTO @appointments
    WHERE id = @p_id AND user_id = @p_user_id AND status = N'Booked' AND deleted_at IS NULL;

    INSERT INTO appointment_status_logs (appointment_id, status, changed_by_id)
    SELECT a.id, a.status, @p_user_id
    FROM @appointments a;

    SELECT a.id, a.user_id, a.machine_id, a.local_date, a.starts_at, a.ends_at, a.cancel_until, a.check_in_opens_at,
           a.check_in_closes_at, a.status, a.ticket_key, a.ticket_code, a.checked_in_at, a.checked_in_by_id,
           a.cancelled_at, a.cancelled_by_id, a.cancellation_reason, a.created_at, a.updated_at, a.deleted_at
    FROM @appointments a;
END;
GO

-- ==============================================================================
-- Method:      AppointmentRepository.CancelAllAsync
-- Description: Cancels open bookings for the dormitory; JSON list of ids.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_cancel_all_appointments
    @p_ids                 NVARCHAR(MAX),
    @p_dormitory_id        UNIQUEIDENTIFIER,
    @p_cancelled_by_id     UNIQUEIDENTIFIER,
    @p_cancellation_reason NVARCHAR(20),
    @p_now                 DATETIME2(3)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @appointments TABLE
    (
        id UNIQUEIDENTIFIER,
        user_id UNIQUEIDENTIFIER,
        machine_id UNIQUEIDENTIFIER,
        local_date DATE,
        starts_at DATETIME2(3),
        ends_at DATETIME2(3),
        cancel_until DATETIME2(3),
        check_in_opens_at DATETIME2(3),
        check_in_closes_at DATETIME2(3),
        status NVARCHAR(20),
        ticket_key NVARCHAR(64),
        ticket_code NVARCHAR(8),
        checked_in_at DATETIME2(3),
        checked_in_by_id UNIQUEIDENTIFIER,
        cancelled_at DATETIME2(3),
        cancelled_by_id UNIQUEIDENTIFIER,
        cancellation_reason NVARCHAR(20),
        created_at DATETIME2(3),
        updated_at DATETIME2(3),
        deleted_at DATETIME2(3)
    );

    UPDATE appointments
    SET status = N'Cancelled',
        cancelled_at = @p_now,
        cancelled_by_id = @p_cancelled_by_id,
        cancellation_reason = @p_cancellation_reason,
        updated_at = SYSUTCDATETIME()
    OUTPUT inserted.id, inserted.user_id, inserted.machine_id, inserted.local_date, inserted.starts_at,
           inserted.ends_at, inserted.cancel_until, inserted.check_in_opens_at, inserted.check_in_closes_at,
           inserted.status, inserted.ticket_key, inserted.ticket_code, inserted.checked_in_at,
           inserted.checked_in_by_id, inserted.cancelled_at, inserted.cancelled_by_id, inserted.cancellation_reason,
           inserted.created_at, inserted.updated_at, inserted.deleted_at
    INTO @appointments
    WHERE id IN (SELECT CAST(j.value AS UNIQUEIDENTIFIER) FROM OPENJSON(@p_ids) j)
      AND status = N'Booked' AND check_in_closes_at >= @p_now AND deleted_at IS NULL
      AND EXISTS (SELECT 1 FROM machines ma JOIN laundry_rooms r ON r.id = ma.laundry_room_id
                  WHERE ma.id = appointments.machine_id AND r.dormitory_id = @p_dormitory_id);

    INSERT INTO appointment_status_logs (appointment_id, status, changed_by_id)
    SELECT a.id, a.status, @p_cancelled_by_id
    FROM @appointments a;

    SELECT a.id, a.user_id, a.machine_id, a.local_date, a.starts_at, a.ends_at, a.cancel_until, a.check_in_opens_at,
           a.check_in_closes_at, a.status, a.ticket_key, a.ticket_code, a.checked_in_at, a.checked_in_by_id,
           a.cancelled_at, a.cancelled_by_id, a.cancellation_reason, a.created_at, a.updated_at, a.deleted_at
    FROM @appointments a
    ORDER BY a.starts_at;
END;
GO

-- ==============================================================================
-- Method:      AppointmentRepository.CheckInAsync
-- Description: Lets a student in once and within the check-in window.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_check_in_appointment
    @p_id               UNIQUEIDENTIFIER,
    @p_dormitory_id     UNIQUEIDENTIFIER,
    @p_checked_in_by_id UNIQUEIDENTIFIER,
    @p_now              DATETIME2(3)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @appointments TABLE
    (
        id UNIQUEIDENTIFIER,
        user_id UNIQUEIDENTIFIER,
        machine_id UNIQUEIDENTIFIER,
        local_date DATE,
        starts_at DATETIME2(3),
        ends_at DATETIME2(3),
        cancel_until DATETIME2(3),
        check_in_opens_at DATETIME2(3),
        check_in_closes_at DATETIME2(3),
        status NVARCHAR(20),
        ticket_key NVARCHAR(64),
        ticket_code NVARCHAR(8),
        checked_in_at DATETIME2(3),
        checked_in_by_id UNIQUEIDENTIFIER,
        cancelled_at DATETIME2(3),
        cancelled_by_id UNIQUEIDENTIFIER,
        cancellation_reason NVARCHAR(20),
        created_at DATETIME2(3),
        updated_at DATETIME2(3),
        deleted_at DATETIME2(3)
    );
    DECLARE @status NVARCHAR(20), @opens_at DATETIME2(3), @closes_at DATETIME2(3);

    SELECT @status = a.status, @opens_at = a.check_in_opens_at, @closes_at = a.check_in_closes_at
    FROM appointments a WITH (UPDLOCK, HOLDLOCK)
    JOIN machines ma ON ma.id = a.machine_id
    JOIN laundry_rooms r ON r.id = ma.laundry_room_id
    WHERE a.id = @p_id AND r.dormitory_id = @p_dormitory_id AND a.deleted_at IS NULL;

    IF @status = N'Cancelled'
    BEGIN
        THROW 51000, N'chk_appointments_not_cancelled', 1;
    END;

    IF @status IN (N'CheckedIn', N'Completed')
    BEGIN
        THROW 51000, N'chk_appointments_checked_in_once', 1;
    END;

    IF @p_now < @opens_at
    BEGIN
        THROW 51000, N'chk_appointments_check_in_opens_at', 1;
    END;

    IF @status = N'NoShow' OR @p_now > @closes_at
    BEGIN
        THROW 51000, N'chk_appointments_check_in_closes_at', 1;
    END;

    UPDATE appointments
    SET status = N'CheckedIn',
        checked_in_at = @p_now,
        checked_in_by_id = @p_checked_in_by_id,
        updated_at = SYSUTCDATETIME()
    OUTPUT inserted.id, inserted.user_id, inserted.machine_id, inserted.local_date, inserted.starts_at,
           inserted.ends_at, inserted.cancel_until, inserted.check_in_opens_at, inserted.check_in_closes_at,
           inserted.status, inserted.ticket_key, inserted.ticket_code, inserted.checked_in_at,
           inserted.checked_in_by_id, inserted.cancelled_at, inserted.cancelled_by_id, inserted.cancellation_reason,
           inserted.created_at, inserted.updated_at, inserted.deleted_at
    INTO @appointments
    WHERE id = @p_id AND @status = N'Booked';

    INSERT INTO appointment_status_logs (appointment_id, status, changed_by_id)
    SELECT a.id, a.status, @p_checked_in_by_id
    FROM @appointments a;

    SELECT a.id, a.user_id, a.machine_id, a.local_date, a.starts_at, a.ends_at, a.cancel_until, a.check_in_opens_at,
           a.check_in_closes_at, a.status, a.ticket_key, a.ticket_code, a.checked_in_at, a.checked_in_by_id,
           a.cancelled_at, a.cancelled_by_id, a.cancellation_reason, a.created_at, a.updated_at, a.deleted_at
    FROM @appointments a;
END;
GO

-- ==============================================================================
-- Method:      AppointmentRepository.UpdateFinishedAsync
-- Description: Stores the missed and completed bookings; returns the count.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_update_finished_appointments
    @p_now DATETIME2(3)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @finished TABLE (id UNIQUEIDENTIFIER, status NVARCHAR(20));

    UPDATE appointments
    SET status = dbo.fn_get_appointment_status(status, check_in_closes_at, ends_at, @p_now),
        updated_at = SYSUTCDATETIME()
    OUTPUT inserted.id, inserted.status
    INTO @finished
    WHERE deleted_at IS NULL
      AND ((status = N'Booked' AND check_in_closes_at < @p_now) OR (status = N'CheckedIn' AND ends_at <= @p_now));

    INSERT INTO appointment_status_logs (appointment_id, status)
    SELECT f.id, f.status
    FROM @finished f;

    SELECT COUNT(*) AS updated_count
    FROM @finished;
END;
GO

-- ==============================================================================
-- Method:      StatisticsRepository.GetByDormitoryIdAsync
-- Description: Returns the numbers on the home page of a manager.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_statistics_by_dormitory_id
    @p_dormitory_id UNIQUEIDENTIFIER,
    @p_local_date   DATE,
    @p_now          DATETIME2(3)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT days.today_count, days.last_week_count, days.no_show_count, days.last_week_no_show_count,
           machines.machine_count, machines.faulty_count, machines.in_use_count,
           applications.pending_count, applications.oldest_pending_at
    FROM
    (
        SELECT COUNT(IIF(a.local_date = @p_local_date, 1, NULL)) AS today_count,
               COUNT(IIF(a.local_date = DATEADD(DAY, -7, @p_local_date), 1, NULL)) AS last_week_count,
               COUNT(IIF(a.local_date > DATEADD(DAY, -7, @p_local_date) AND s.status = N'NoShow', 1, NULL)) AS no_show_count,
               COUNT(IIF(a.local_date <= DATEADD(DAY, -7, @p_local_date) AND s.status = N'NoShow', 1, NULL)) AS last_week_no_show_count
        FROM appointments a
        CROSS APPLY (VALUES (dbo.fn_get_appointment_status(a.status, a.check_in_closes_at, a.ends_at, @p_now))) s (status)
        JOIN machines ma ON ma.id = a.machine_id
        JOIN laundry_rooms r ON r.id = ma.laundry_room_id
        WHERE r.dormitory_id = @p_dormitory_id AND a.local_date > DATEADD(DAY, -14, @p_local_date) AND a.local_date <= @p_local_date
          AND a.status <> N'Cancelled' AND a.deleted_at IS NULL
    ) days
    CROSS JOIN
    (
        SELECT COUNT(*) AS machine_count, COUNT(IIF(ma.status <> N'Available', 1, NULL)) AS faulty_count,
               COUNT(IIF(ma.status = N'Available' AND busy.machine_id IS NOT NULL, 1, NULL)) AS in_use_count
        FROM machines ma
        JOIN laundry_rooms r ON r.id = ma.laundry_room_id AND r.deleted_at IS NULL
        OUTER APPLY (SELECT TOP (1) a.machine_id FROM appointments a
                     WHERE a.machine_id = ma.id AND a.status = N'CheckedIn' AND a.starts_at <= @p_now AND a.ends_at > @p_now AND a.deleted_at IS NULL) busy
        WHERE r.dormitory_id = @p_dormitory_id AND ma.deleted_at IS NULL
    ) machines
    CROSS JOIN
    (
        SELECT COUNT(*) AS pending_count, MIN(m.created_at) AS oldest_pending_at
        FROM dormitory_memberships m
        WHERE m.dormitory_id = @p_dormitory_id AND m.status = N'Pending' AND m.deleted_at IS NULL
    ) applications;
END;
GO

-- ==============================================================================
-- Method:      StatisticsRepository.GetAllSlotsByDormitoryIdAsync
-- Description: Returns the bookings of a day by start time and type.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_all_slot_statistics_by_dormitory_id
    @p_dormitory_id UNIQUEIDENTIFIER,
    @p_local_date   DATE
AS
BEGIN
    SET NOCOUNT ON;

    SELECT a.starts_at, ma.type AS machine_type, COUNT(*) AS appointment_count
    FROM appointments a
    JOIN machines ma ON ma.id = a.machine_id
    JOIN laundry_rooms r ON r.id = ma.laundry_room_id
    WHERE r.dormitory_id = @p_dormitory_id AND a.local_date = @p_local_date AND a.status <> N'Cancelled' AND a.deleted_at IS NULL
    GROUP BY a.starts_at, ma.type
    ORDER BY a.starts_at, ma.type DESC;
END;
GO

-- ==============================================================================
-- Method:      StatisticsRepository.GetAllRoomsByDormitoryIdAsync
-- Description: Returns the booked minutes of each room on a day.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_all_room_statistics_by_dormitory_id
    @p_dormitory_id UNIQUEIDENTIFIER,
    @p_local_date   DATE
AS
BEGIN
    SET NOCOUNT ON;

    SELECT r.id AS laundry_room_id, COUNT(a.id) AS appointment_count,
           COALESCE(SUM(DATEDIFF(MINUTE, a.starts_at, a.ends_at)), 0) AS booked_minutes
    FROM laundry_rooms r
    LEFT JOIN machines ma ON ma.laundry_room_id = r.id AND ma.deleted_at IS NULL
    LEFT JOIN appointments a ON a.machine_id = ma.id AND a.local_date = @p_local_date AND a.status <> N'Cancelled' AND a.deleted_at IS NULL
    WHERE r.dormitory_id = @p_dormitory_id AND r.deleted_at IS NULL
    GROUP BY r.id;
END;
GO

-- ==============================================================================
-- Method:      StatisticsRepository.GetSystemAsync
-- Description: Returns the numbers on the home page of the super admin.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_system_statistics
    @p_month_starts_on DATE,
    @p_month_starts_at DATETIME2(3)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT dorms.dormitory_count, dorms.active_dormitory_count, dorms.setup_dormitory_count, dorms.city_count, dorms.new_dormitory_count,
           dorms.unmanaged_dormitory_count, students.student_count, students.new_student_count, machine_totals.machine_count,
           machine_totals.faulty_machine_count, machine_totals.faulty_dormitory_count,
           bookings.month_appointment_count, bookings.last_month_appointment_count, invitations.pending_invitation_count
    FROM
    (
        SELECT COUNT(*) AS dormitory_count, COUNT(IIF(d.status = N'Active', 1, NULL)) AS active_dormitory_count,
               COUNT(IIF(d.status = N'Setup', 1, NULL)) AS setup_dormitory_count, COUNT(DISTINCT di.city_id) AS city_count,
               COUNT(IIF(d.created_at >= @p_month_starts_at, 1, NULL)) AS new_dormitory_count,
               COUNT(IIF(manager.found IS NULL, 1, NULL)) AS unmanaged_dormitory_count
        FROM dormitories d
        JOIN districts di ON di.id = d.district_id
        OUTER APPLY (SELECT TOP (1) 1 AS found FROM dormitory_memberships m
                     JOIN users u ON u.id = m.user_id AND u.role = N'DormitoryManager' AND u.deleted_at IS NULL
                     WHERE m.dormitory_id = d.id AND m.status = N'Approved' AND m.deleted_at IS NULL) manager
        WHERE d.deleted_at IS NULL
    ) dorms
    CROSS JOIN
    (
        SELECT COUNT(*) AS student_count, COUNT(IIF(m.reviewed_at >= @p_month_starts_at, 1, NULL)) AS new_student_count
        FROM users u
        JOIN dormitory_memberships m ON m.user_id = u.id AND m.status = N'Approved' AND m.deleted_at IS NULL
        WHERE u.role = N'Student' AND u.deleted_at IS NULL
    ) students
    CROSS JOIN
    (
        SELECT COUNT(*) AS machine_count, COUNT(IIF(ma.status = N'Faulty', 1, NULL)) AS faulty_machine_count,
               COUNT(DISTINCT IIF(ma.status = N'Faulty', r.dormitory_id, NULL)) AS faulty_dormitory_count
        FROM machines ma
        JOIN laundry_rooms r ON r.id = ma.laundry_room_id AND r.deleted_at IS NULL
        WHERE ma.deleted_at IS NULL
    ) machine_totals
    CROSS JOIN
    (
        SELECT COUNT(IIF(a.local_date >= @p_month_starts_on, 1, NULL)) AS month_appointment_count,
               COUNT(IIF(a.local_date < @p_month_starts_on, 1, NULL)) AS last_month_appointment_count
        FROM appointments a
        WHERE a.local_date >= DATEADD(MONTH, -1, @p_month_starts_on) AND a.local_date < DATEADD(MONTH, 1, @p_month_starts_on)
          AND a.status <> N'Cancelled' AND a.deleted_at IS NULL
    ) bookings
    CROSS JOIN
    (
        SELECT COUNT(*) AS pending_invitation_count
        FROM users u
        WHERE u.role = N'DormitoryManager' AND u.password_hash IS NULL AND u.deleted_at IS NULL
    ) invitations;
END;
GO

-- ==============================================================================
-- Method:      StatisticsRepository.GetAllTopDormitoriesAsync
-- Description: Returns the dormitories with the most bookings in a month.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_all_top_dormitory_statistics
    @p_month_starts_on DATE,
    @p_count           INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP (@p_count) d.id, d.name, COUNT(*) AS appointment_count
    FROM appointments a
    JOIN machines ma ON ma.id = a.machine_id
    JOIN laundry_rooms r ON r.id = ma.laundry_room_id
    JOIN dormitories d ON d.id = r.dormitory_id AND d.deleted_at IS NULL
    WHERE a.local_date >= @p_month_starts_on AND a.local_date < DATEADD(MONTH, 1, @p_month_starts_on)
      AND a.status <> N'Cancelled' AND a.deleted_at IS NULL
    GROUP BY d.id, d.name
    ORDER BY appointment_count DESC, d.name;
END;
GO

-- ==============================================================================
-- Method:      AnnouncementRepository.CreateAsync
-- Description: Inserts an announcement; no dormitory means everyone.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_insert_announcement
    @p_dormitory_id UNIQUEIDENTIFIER,
    @p_author_id    UNIQUEIDENTIFIER,
    @p_title        NVARCHAR(150),
    @p_body         NVARCHAR(2000),
    @p_starts_at    DATETIME2(3),
    @p_ends_at      DATETIME2(3),
    @p_sends_email  BIT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO announcements (dormitory_id, author_id, title, body, starts_at, ends_at, sends_email)
    OUTPUT inserted.id, inserted.dormitory_id, inserted.author_id, inserted.title, inserted.body,
           inserted.starts_at, inserted.ends_at, inserted.sends_email, inserted.created_at, inserted.updated_at,
           inserted.deleted_at
    VALUES (@p_dormitory_id, @p_author_id, @p_title, @p_body, @p_starts_at, @p_ends_at, @p_sends_email);
END;
GO

-- ==============================================================================
-- Method:      AnnouncementRepository.UpdateAsync
-- Description: Updates an announcement of its owner and returns it.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_update_announcement
    @p_id           UNIQUEIDENTIFIER,
    @p_dormitory_id UNIQUEIDENTIFIER,
    @p_title        NVARCHAR(150),
    @p_body         NVARCHAR(2000),
    @p_starts_at    DATETIME2(3),
    @p_ends_at      DATETIME2(3)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE announcements
    SET title = @p_title,
        body = @p_body,
        starts_at = @p_starts_at,
        ends_at = @p_ends_at,
        updated_at = SYSUTCDATETIME()
    OUTPUT inserted.id, inserted.dormitory_id, inserted.author_id, inserted.title, inserted.body,
           inserted.starts_at, inserted.ends_at, inserted.sends_email, inserted.created_at, inserted.updated_at,
           inserted.deleted_at
    WHERE id = @p_id AND (dormitory_id = @p_dormitory_id OR (dormitory_id IS NULL AND @p_dormitory_id IS NULL)) AND deleted_at IS NULL;
END;
GO

-- ==============================================================================
-- Method:      AnnouncementRepository.DeleteAsync
-- Description: Soft deletes an announcement of its owner.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_delete_announcement
    @p_id           UNIQUEIDENTIFIER,
    @p_dormitory_id UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE announcements
    SET deleted_at = SYSUTCDATETIME(), updated_at = SYSUTCDATETIME()
    WHERE id = @p_id AND (dormitory_id = @p_dormitory_id OR (dormitory_id IS NULL AND @p_dormitory_id IS NULL)) AND deleted_at IS NULL;
END;
GO

-- ==============================================================================
-- Method:      AnnouncementRepository.GetByIdAsync
-- Description: Returns an announcement of its owner.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_announcement_by_id
    @p_id           UNIQUEIDENTIFIER,
    @p_dormitory_id UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    SELECT a.id, a.dormitory_id, a.author_id, a.title, a.body, a.starts_at, a.ends_at, a.sends_email, a.created_at,
           a.updated_at, a.deleted_at
    FROM announcements a
    WHERE a.id = @p_id AND (a.dormitory_id = @p_dormitory_id OR (a.dormitory_id IS NULL AND @p_dormitory_id IS NULL)) AND a.deleted_at IS NULL;
END;
GO

-- ==============================================================================
-- Method:      AnnouncementRepository.GetAllByDormitoryIdAsync
-- Description: Returns a page of announcements with how many read them.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_all_announcements_by_dormitory_id
    @p_dormitory_id UNIQUEIDENTIFIER,
    @p_page         INT,
    @p_page_size    INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT a.id, a.dormitory_id, a.author_id, a.title, a.body, a.starts_at, a.ends_at, a.sends_email, a.created_at,
           a.updated_at, a.deleted_at,
           reads.read_count, audience.audience_count, COUNT(*) OVER() AS total_count
    FROM announcements a
    CROSS APPLY
    (
        SELECT COUNT(*) AS read_count
        FROM announcement_reads ar
        JOIN users u ON u.id = ar.user_id AND u.deleted_at IS NULL AND (@p_dormitory_id IS NULL OR u.role = N'Student')
        WHERE ar.announcement_id = a.id AND ar.deleted_at IS NULL
    ) reads
    CROSS JOIN
    (
        SELECT COUNT(*) AS audience_count
        FROM users u
        LEFT JOIN dormitory_memberships m ON m.user_id = u.id AND m.status = N'Approved' AND m.deleted_at IS NULL
        WHERE u.is_active = 1 AND u.deleted_at IS NULL AND u.role <> N'SuperAdmin'
          AND (@p_dormitory_id IS NULL OR (m.dormitory_id = @p_dormitory_id AND u.role = N'Student'))
    ) audience
    WHERE (a.dormitory_id = @p_dormitory_id OR (a.dormitory_id IS NULL AND @p_dormitory_id IS NULL)) AND a.deleted_at IS NULL
    ORDER BY a.starts_at DESC, a.id
    OFFSET (@p_page - 1) * @p_page_size ROWS FETCH NEXT @p_page_size ROWS ONLY;
END;
GO

-- ==============================================================================
-- Method:      AnnouncementRepository.GetAllByUserIdAsync
-- Description: Returns the published announcements a user may see.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_all_announcements_by_user_id
    @p_user_id UNIQUEIDENTIFIER,
    @p_now     DATETIME2(3)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT a.id, a.dormitory_id, a.author_id, a.title, a.body, a.starts_at, a.ends_at, a.sends_email, a.created_at,
           a.updated_at, a.deleted_at,
           d.name AS dormitory_name, CAST(IIF(ar.id IS NULL, 0, 1) AS BIT) AS is_read
    FROM announcements a
    LEFT JOIN dormitories d ON d.id = a.dormitory_id
    LEFT JOIN announcement_reads ar ON ar.announcement_id = a.id AND ar.user_id = @p_user_id AND ar.deleted_at IS NULL
    WHERE a.starts_at <= @p_now AND a.ends_at > @p_now AND a.deleted_at IS NULL
      AND (a.dormitory_id IS NULL OR EXISTS (SELECT 1 FROM dormitory_memberships m
                                             WHERE m.user_id = @p_user_id AND m.dormitory_id = a.dormitory_id AND m.status = N'Approved' AND m.deleted_at IS NULL))
    ORDER BY a.starts_at DESC, a.id;
END;
GO

-- ==============================================================================
-- Method:      AnnouncementRepository.MarkAllReadAsync
-- Description: Marks the announcements a user can see as read.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_insert_announcement_reads
    @p_user_id UNIQUEIDENTIFIER,
    @p_now     DATETIME2(3)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO announcement_reads (announcement_id, user_id)
    SELECT a.id, @p_user_id
    FROM announcements a
    WHERE a.starts_at <= @p_now AND a.ends_at > @p_now AND a.deleted_at IS NULL
      AND (a.dormitory_id IS NULL OR EXISTS (SELECT 1 FROM dormitory_memberships m
                                             WHERE m.user_id = @p_user_id AND m.dormitory_id = a.dormitory_id AND m.status = N'Approved' AND m.deleted_at IS NULL))
      AND NOT EXISTS (SELECT 1 FROM announcement_reads ar WITH (UPDLOCK, HOLDLOCK)
                      WHERE ar.announcement_id = a.id AND ar.user_id = @p_user_id AND ar.deleted_at IS NULL);
END;
GO

-- ==============================================================================
-- Method:      AnnouncementRepository.GetAllRecipientsAsync
-- Description: Returns the users who want announcements by e-mail.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_all_announcement_recipients
    @p_dormitory_id UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    SELECT u.id, u.first_name, u.last_name, u.email
    FROM users u
    LEFT JOIN dormitory_memberships m ON m.user_id = u.id AND m.status = N'Approved' AND m.deleted_at IS NULL
    WHERE u.is_active = 1 AND u.deleted_at IS NULL AND u.role <> N'SuperAdmin'
      AND (@p_dormitory_id IS NULL OR (m.dormitory_id = @p_dormitory_id AND u.role = N'Student'))
      AND u.receives_announcement_emails = 1 AND u.email_verified_at IS NOT NULL
    ORDER BY u.id;
END;
GO

-- ==============================================================================
-- Method:      EmailMessageRepository.CreateAsync
-- Description: Adds a message to the queue and returns it.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_insert_email_message
    @p_recipient       NVARCHAR(254),
    @p_subject         NVARCHAR(200),
    @p_body            NVARCHAR(MAX),
    @p_qr_codes        NVARCHAR(MAX),
    @p_next_attempt_at DATETIME2(3)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO email_messages (recipient, subject, body, qr_codes, next_attempt_at)
    OUTPUT inserted.id, inserted.recipient, inserted.subject, inserted.body, inserted.qr_codes, inserted.status,
           inserted.attempt_count, inserted.next_attempt_at, inserted.last_error, inserted.sent_at,
           inserted.created_at, inserted.updated_at, inserted.deleted_at
    VALUES (@p_recipient, @p_subject, @p_body, @p_qr_codes, @p_next_attempt_at);
END;
GO

-- ==============================================================================
-- Method:      EmailMessageRepository.CreateAllAsync
-- Description: Adds many messages; JSON of recipient, subject and body.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_insert_all_email_messages
    @p_messages        NVARCHAR(MAX),
    @p_next_attempt_at DATETIME2(3)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO email_messages (recipient, subject, body, next_attempt_at)
    SELECT j.recipient, j.subject, j.body, @p_next_attempt_at
    FROM OPENJSON(@p_messages)
    WITH (recipient NVARCHAR(254) '$.recipient', subject NVARCHAR(200) '$.subject', body NVARCHAR(MAX) '$.body') j;
END;
GO

-- ==============================================================================
-- Method:      EmailMessageRepository.ClaimAllAsync
-- Description: Takes due messages; unfinished ones are due again at retry.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_claim_all_email_messages
    @p_count    INT,
    @p_now      DATETIME2(3),
    @p_retry_at DATETIME2(3)
AS
BEGIN
    SET NOCOUNT ON;

    WITH due AS
    (
        SELECT TOP (@p_count) id, recipient, subject, body, qr_codes, status, attempt_count, next_attempt_at, last_error, sent_at,
            created_at, updated_at, deleted_at
        FROM email_messages WITH (UPDLOCK, READPAST, ROWLOCK)
        WHERE status IN (N'Pending', N'Sending') AND next_attempt_at <= @p_now AND deleted_at IS NULL
        ORDER BY next_attempt_at
    )
    UPDATE due
    SET status = N'Sending',
        attempt_count = attempt_count + 1,
        next_attempt_at = @p_retry_at,
        updated_at = SYSUTCDATETIME()
    OUTPUT inserted.id, inserted.recipient, inserted.subject, inserted.body, inserted.qr_codes, inserted.status,
           inserted.attempt_count, inserted.next_attempt_at, inserted.last_error, inserted.sent_at,
           inserted.created_at, inserted.updated_at, inserted.deleted_at;
END;
GO

-- ==============================================================================
-- Method:      EmailMessageRepository.MarkSentAsync
-- Description: Marks a message as sent and clears its private content.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_mark_email_message_sent
    @p_id  UNIQUEIDENTIFIER,
    @p_now DATETIME2(3)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE email_messages
    SET status = N'Sent',
        sent_at = @p_now,
        body = N'',
        qr_codes = NULL,
        last_error = NULL,
        updated_at = SYSUTCDATETIME()
    WHERE id = @p_id AND status = N'Sending' AND deleted_at IS NULL;
END;
GO

-- ==============================================================================
-- Method:      EmailMessageRepository.MarkFailedAsync
-- Description: Plans the next attempt; without a time it gives up.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_mark_email_message_failed
    @p_id              UNIQUEIDENTIFIER,
    @p_last_error      NVARCHAR(500),
    @p_next_attempt_at DATETIME2(3)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE email_messages
    SET status = IIF(@p_next_attempt_at IS NULL, N'Failed', N'Pending'),
        next_attempt_at = COALESCE(@p_next_attempt_at, next_attempt_at),
        last_error = @p_last_error,
        updated_at = SYSUTCDATETIME()
    WHERE id = @p_id AND status = N'Sending' AND deleted_at IS NULL;
END;
GO
