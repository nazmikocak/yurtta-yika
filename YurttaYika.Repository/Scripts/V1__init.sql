SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- ==============================================================================
-- Table:       cities
-- Description: The 81 provinces of Türkiye.
-- ==============================================================================

CREATE TABLE cities
(
    id         UNIQUEIDENTIFIER NOT NULL CONSTRAINT df_cities_id DEFAULT NEWSEQUENTIALID(),
    name       NVARCHAR(100) NOT NULL,
    created_at DATETIME2(3) NOT NULL CONSTRAINT df_cities_created_at DEFAULT SYSUTCDATETIME(),
    updated_at DATETIME2(3) NULL,
    deleted_at DATETIME2(3) NULL,

    CONSTRAINT pk_cities PRIMARY KEY (id)
);
GO

-- ==============================================================================
-- Table:       districts
-- Description: The districts of each province.
-- ==============================================================================

CREATE TABLE districts
(
    id         UNIQUEIDENTIFIER NOT NULL CONSTRAINT df_districts_id DEFAULT NEWSEQUENTIALID(),
    city_id    UNIQUEIDENTIFIER NOT NULL,
    name       NVARCHAR(100) NOT NULL,
    created_at DATETIME2(3) NOT NULL CONSTRAINT df_districts_created_at DEFAULT SYSUTCDATETIME(),
    updated_at DATETIME2(3) NULL,
    deleted_at DATETIME2(3) NULL,

    CONSTRAINT pk_districts PRIMARY KEY (id),
    CONSTRAINT fk_districts_city FOREIGN KEY (city_id) REFERENCES cities (id)
);
GO

-- ==============================================================================
-- Table:       dormitories
-- Description: Dormitories and their no-show rules.
-- ==============================================================================

CREATE TABLE dormitories
(
    id            UNIQUEIDENTIFIER NOT NULL CONSTRAINT df_dormitories_id DEFAULT NEWSEQUENTIALID(),
    district_id   UNIQUEIDENTIFIER NOT NULL,
    name          NVARCHAR(150) NOT NULL,
    address       NVARCHAR(500) NOT NULL,
    card_prefix   NVARCHAR(3) NOT NULL,
    status        NVARCHAR(20) NOT NULL CONSTRAINT df_dormitories_status DEFAULT (N'Setup'),
    no_show_limit TINYINT NOT NULL CONSTRAINT df_dormitories_no_show_limit DEFAULT (3),
    block_days    TINYINT NOT NULL CONSTRAINT df_dormitories_block_days DEFAULT (7),
    created_at    DATETIME2(3) NOT NULL CONSTRAINT df_dormitories_created_at DEFAULT SYSUTCDATETIME(),
    updated_at    DATETIME2(3) NULL,
    deleted_at    DATETIME2(3) NULL,

    CONSTRAINT pk_dormitories PRIMARY KEY (id),
    CONSTRAINT fk_dormitories_district FOREIGN KEY (district_id) REFERENCES districts (id),
    CONSTRAINT chk_dormitories_status CHECK (status IN (N'Setup', N'Active', N'Passive')),
    CONSTRAINT chk_dormitories_no_show_limit CHECK (no_show_limit BETWEEN 1 AND 30),
    CONSTRAINT chk_dormitories_block_days CHECK (block_days BETWEEN 1 AND 90)
);
GO

-- ==============================================================================
-- Table:       users
-- Description: Accounts of every role.
-- ==============================================================================

CREATE TABLE users
(
    id                           UNIQUEIDENTIFIER NOT NULL CONSTRAINT df_users_id DEFAULT NEWSEQUENTIALID(),
    role                         NVARCHAR(20) NOT NULL,
    first_name                   NVARCHAR(50) NOT NULL,
    last_name                    NVARCHAR(50) NOT NULL,
    email                        NVARCHAR(254) NOT NULL,
    password_hash                NVARCHAR(100) NULL,
    national_id_hash             NVARCHAR(64) NULL,
    national_id_last_two         NVARCHAR(2) NULL,
    email_verified_at            DATETIME2(3) NULL,
    is_active                    BIT NOT NULL CONSTRAINT df_users_is_active DEFAULT (1),
    security_stamp               UNIQUEIDENTIFIER NOT NULL CONSTRAINT df_users_security_stamp DEFAULT (NEWID()),
    must_change_password         BIT NOT NULL CONSTRAINT df_users_must_change_password DEFAULT (0),
    receives_announcement_emails BIT NOT NULL CONSTRAINT df_users_receives_announcement_emails DEFAULT (1),
    last_login_at                DATETIME2(3) NULL,
    created_at                   DATETIME2(3) NOT NULL CONSTRAINT df_users_created_at DEFAULT SYSUTCDATETIME(),
    updated_at                   DATETIME2(3) NULL,
    deleted_at                   DATETIME2(3) NULL,

    CONSTRAINT pk_users PRIMARY KEY (id),
    CONSTRAINT chk_users_role CHECK (role IN (N'SuperAdmin', N'DormitoryManager', N'LaundryAttendant', N'Student')),
    CONSTRAINT chk_users_national_id CHECK ((national_id_hash IS NULL AND national_id_last_two IS NULL) OR (national_id_hash IS NOT NULL AND national_id_last_two IS NOT NULL))
);
GO

-- ==============================================================================
-- Table:       external_logins
-- Description: Google and Microsoft accounts linked to users.
-- ==============================================================================

CREATE TABLE external_logins
(
    id               UNIQUEIDENTIFIER NOT NULL CONSTRAINT df_external_logins_id DEFAULT NEWSEQUENTIALID(),
    user_id          UNIQUEIDENTIFIER NOT NULL,
    provider         NVARCHAR(20) NOT NULL,
    provider_user_id NVARCHAR(200) NOT NULL,
    email            NVARCHAR(254) NOT NULL,
    created_at       DATETIME2(3) NOT NULL CONSTRAINT df_external_logins_created_at DEFAULT SYSUTCDATETIME(),
    updated_at       DATETIME2(3) NULL,
    deleted_at       DATETIME2(3) NULL,

    CONSTRAINT pk_external_logins PRIMARY KEY (id),
    CONSTRAINT fk_external_logins_user FOREIGN KEY (user_id) REFERENCES users (id),
    CONSTRAINT chk_external_logins_provider CHECK (provider IN (N'Google', N'Microsoft'))
);
GO

-- ==============================================================================
-- Table:       verification_tokens
-- Description: Hashes of the one-time links sent by e-mail.
-- ==============================================================================

CREATE TABLE verification_tokens
(
    id         UNIQUEIDENTIFIER NOT NULL CONSTRAINT df_verification_tokens_id DEFAULT NEWSEQUENTIALID(),
    user_id    UNIQUEIDENTIFIER NOT NULL,
    purpose    NVARCHAR(20) NOT NULL,
    token_hash NVARCHAR(64) NOT NULL,
    expires_at DATETIME2(3) NOT NULL,
    used_at    DATETIME2(3) NULL,
    created_at DATETIME2(3) NOT NULL CONSTRAINT df_verification_tokens_created_at DEFAULT SYSUTCDATETIME(),
    updated_at DATETIME2(3) NULL,
    deleted_at DATETIME2(3) NULL,

    CONSTRAINT pk_verification_tokens PRIMARY KEY (id),
    CONSTRAINT fk_verification_tokens_user FOREIGN KEY (user_id) REFERENCES users (id),
    CONSTRAINT chk_verification_tokens_purpose CHECK (purpose IN (N'EmailVerification', N'PasswordReset', N'Invitation'))
);
GO

-- ==============================================================================
-- Table:       dormitory_memberships
-- Description: Links students and staff to their dormitory.
-- ==============================================================================

CREATE TABLE dormitory_memberships
(
    id                    UNIQUEIDENTIFIER NOT NULL CONSTRAINT df_dormitory_memberships_id DEFAULT NEWSEQUENTIALID(),
    user_id               UNIQUEIDENTIFIER NOT NULL,
    dormitory_id          UNIQUEIDENTIFIER NOT NULL,
    status                NVARCHAR(20) NOT NULL,
    room_number           NVARCHAR(10) NULL,
    requested_room_number NVARCHAR(10) NULL,
    reviewed_by_id        UNIQUEIDENTIFIER NULL,
    reviewed_at           DATETIME2(3) NULL,
    rejection_reason      NVARCHAR(500) NULL,
    card_number           INT NULL,
    card_key              NVARCHAR(64) NULL,
    created_at            DATETIME2(3) NOT NULL CONSTRAINT df_dormitory_memberships_created_at DEFAULT SYSUTCDATETIME(),
    updated_at            DATETIME2(3) NULL,
    deleted_at            DATETIME2(3) NULL,

    CONSTRAINT pk_dormitory_memberships PRIMARY KEY (id),
    CONSTRAINT fk_dormitory_memberships_user FOREIGN KEY (user_id) REFERENCES users (id),
    CONSTRAINT fk_dormitory_memberships_dormitory FOREIGN KEY (dormitory_id) REFERENCES dormitories (id),
    CONSTRAINT fk_dormitory_memberships_reviewed_by FOREIGN KEY (reviewed_by_id) REFERENCES users (id),
    CONSTRAINT chk_dormitory_memberships_status CHECK (status IN (N'Pending', N'Approved', N'Rejected'))
);
GO

-- ==============================================================================
-- Table:       laundry_rooms
-- Description: Laundry rooms with their grid size and booking rules.
-- ==============================================================================

CREATE TABLE laundry_rooms
(
    id                      UNIQUEIDENTIFIER NOT NULL CONSTRAINT df_laundry_rooms_id DEFAULT NEWSEQUENTIALID(),
    dormitory_id            UNIQUEIDENTIFIER NOT NULL,
    name                    NVARCHAR(100) NOT NULL,
    is_active               BIT NOT NULL CONSTRAINT df_laundry_rooms_is_active DEFAULT (1),
    column_count            TINYINT NOT NULL CONSTRAINT df_laundry_rooms_column_count DEFAULT (6),
    row_count               TINYINT NOT NULL CONSTRAINT df_laundry_rooms_row_count DEFAULT (4),
    wash_duration_minutes   SMALLINT NOT NULL CONSTRAINT df_laundry_rooms_wash_duration_minutes DEFAULT (60),
    dry_duration_minutes    SMALLINT NOT NULL CONSTRAINT df_laundry_rooms_dry_duration_minutes DEFAULT (60),
    max_days_ahead          TINYINT NOT NULL CONSTRAINT df_laundry_rooms_max_days_ahead DEFAULT (7),
    daily_limit             TINYINT NOT NULL CONSTRAINT df_laundry_rooms_daily_limit DEFAULT (1),
    cancel_limit_minutes    SMALLINT NOT NULL CONSTRAINT df_laundry_rooms_cancel_limit_minutes DEFAULT (30),
    check_in_before_minutes SMALLINT NOT NULL CONSTRAINT df_laundry_rooms_check_in_before_minutes DEFAULT (10),
    check_in_after_minutes  SMALLINT NOT NULL CONSTRAINT df_laundry_rooms_check_in_after_minutes DEFAULT (15),
    created_at              DATETIME2(3) NOT NULL CONSTRAINT df_laundry_rooms_created_at DEFAULT SYSUTCDATETIME(),
    updated_at              DATETIME2(3) NULL,
    deleted_at              DATETIME2(3) NULL,

    CONSTRAINT pk_laundry_rooms PRIMARY KEY (id),
    CONSTRAINT fk_laundry_rooms_dormitory FOREIGN KEY (dormitory_id) REFERENCES dormitories (id),
    CONSTRAINT chk_laundry_rooms_column_count CHECK (column_count BETWEEN 1 AND 20),
    CONSTRAINT chk_laundry_rooms_row_count CHECK (row_count BETWEEN 1 AND 20),
    CONSTRAINT chk_laundry_rooms_wash_duration_minutes CHECK (wash_duration_minutes BETWEEN 15 AND 240),
    CONSTRAINT chk_laundry_rooms_dry_duration_minutes CHECK (dry_duration_minutes BETWEEN 15 AND 240),
    CONSTRAINT chk_laundry_rooms_max_days_ahead CHECK (max_days_ahead BETWEEN 1 AND 60),
    CONSTRAINT chk_laundry_rooms_daily_limit CHECK (daily_limit BETWEEN 1 AND 10),
    CONSTRAINT chk_laundry_rooms_cancel_limit_minutes CHECK (cancel_limit_minutes BETWEEN 0 AND 1440),
    CONSTRAINT chk_laundry_rooms_check_in_before_minutes CHECK (check_in_before_minutes BETWEEN 0 AND 60),
    CONSTRAINT chk_laundry_rooms_check_in_after_minutes CHECK (check_in_after_minutes BETWEEN 1 AND wash_duration_minutes AND check_in_after_minutes <= dry_duration_minutes)
);
GO

-- ==============================================================================
-- Table:       laundry_room_hours
-- Description: Local opening hours; a day without a row is closed.
-- ==============================================================================

CREATE TABLE laundry_room_hours
(
    id              UNIQUEIDENTIFIER NOT NULL CONSTRAINT df_laundry_room_hours_id DEFAULT NEWSEQUENTIALID(),
    laundry_room_id UNIQUEIDENTIFIER NOT NULL,
    day_of_week     TINYINT NOT NULL,
    opens_at        TIME(0) NOT NULL,
    closes_at       TIME(0) NOT NULL,
    created_at      DATETIME2(3) NOT NULL CONSTRAINT df_laundry_room_hours_created_at DEFAULT SYSUTCDATETIME(),
    updated_at      DATETIME2(3) NULL,
    deleted_at      DATETIME2(3) NULL,

    CONSTRAINT pk_laundry_room_hours PRIMARY KEY (id),
    CONSTRAINT fk_laundry_room_hours_laundry_room FOREIGN KEY (laundry_room_id) REFERENCES laundry_rooms (id),
    CONSTRAINT chk_laundry_room_hours_day_of_week CHECK (day_of_week BETWEEN 0 AND 6),
    CONSTRAINT chk_laundry_room_hours_range CHECK (closes_at > opens_at)
);
GO

-- ==============================================================================
-- Table:       laundry_room_closures
-- Description: Local days on which a laundry room is closed.
-- ==============================================================================

CREATE TABLE laundry_room_closures
(
    id              UNIQUEIDENTIFIER NOT NULL CONSTRAINT df_laundry_room_closures_id DEFAULT NEWSEQUENTIALID(),
    laundry_room_id UNIQUEIDENTIFIER NOT NULL,
    closed_on       DATE NOT NULL,
    reason          NVARCHAR(200) NOT NULL,
    created_at      DATETIME2(3) NOT NULL CONSTRAINT df_laundry_room_closures_created_at DEFAULT SYSUTCDATETIME(),
    updated_at      DATETIME2(3) NULL,
    deleted_at      DATETIME2(3) NULL,

    CONSTRAINT pk_laundry_room_closures PRIMARY KEY (id),
    CONSTRAINT fk_laundry_room_closures_laundry_room FOREIGN KEY (laundry_room_id) REFERENCES laundry_rooms (id)
);
GO

-- ==============================================================================
-- Table:       machines
-- Description: Washing and drying machines with their grid position.
-- ==============================================================================

CREATE TABLE machines
(
    id              UNIQUEIDENTIFIER NOT NULL CONSTRAINT df_machines_id DEFAULT NEWSEQUENTIALID(),
    laundry_room_id UNIQUEIDENTIFIER NOT NULL,
    code            NVARCHAR(10) NOT NULL,
    type            NVARCHAR(20) NOT NULL,
    status          NVARCHAR(20) NOT NULL CONSTRAINT df_machines_status DEFAULT (N'Available'),
    brand_model     NVARCHAR(100) NULL,
    capacity_kg     TINYINT NULL,
    note            NVARCHAR(500) NULL,
    column_index    TINYINT NOT NULL,
    row_index       TINYINT NOT NULL,
    stack_level     TINYINT NOT NULL CONSTRAINT df_machines_stack_level DEFAULT (0),
    created_at      DATETIME2(3) NOT NULL CONSTRAINT df_machines_created_at DEFAULT SYSUTCDATETIME(),
    updated_at      DATETIME2(3) NULL,
    deleted_at      DATETIME2(3) NULL,

    CONSTRAINT pk_machines PRIMARY KEY (id),
    CONSTRAINT fk_machines_laundry_room FOREIGN KEY (laundry_room_id) REFERENCES laundry_rooms (id),
    CONSTRAINT chk_machines_type CHECK (type IN (N'Washing', N'Drying')),
    CONSTRAINT chk_machines_status CHECK (status IN (N'Available', N'Faulty', N'Maintenance')),
    CONSTRAINT chk_machines_stack_level CHECK (stack_level IN (0, 1))
);
GO

-- ==============================================================================
-- Table:       layout_items
-- Description: Tables on the grid; doors and windows on the walls.
-- ==============================================================================

CREATE TABLE layout_items
(
    id              UNIQUEIDENTIFIER NOT NULL CONSTRAINT df_layout_items_id DEFAULT NEWSEQUENTIALID(),
    laundry_room_id UNIQUEIDENTIFIER NOT NULL,
    type            NVARCHAR(20) NOT NULL,
    column_index    TINYINT NULL,
    row_index       TINYINT NULL,
    wall            NVARCHAR(10) NULL,
    wall_index      TINYINT NULL,
    created_at      DATETIME2(3) NOT NULL CONSTRAINT df_layout_items_created_at DEFAULT SYSUTCDATETIME(),
    updated_at      DATETIME2(3) NULL,
    deleted_at      DATETIME2(3) NULL,

    CONSTRAINT pk_layout_items PRIMARY KEY (id),
    CONSTRAINT fk_layout_items_laundry_room FOREIGN KEY (laundry_room_id) REFERENCES laundry_rooms (id),
    CONSTRAINT chk_layout_items_type CHECK (type IN (N'Table', N'Door', N'Window')),
    CONSTRAINT chk_layout_items_wall CHECK (wall IN (N'Top', N'Right', N'Bottom', N'Left')),
    CONSTRAINT chk_layout_items_position CHECK ((type = N'Table' AND column_index IS NOT NULL AND row_index IS NOT NULL AND wall IS NULL AND wall_index IS NULL) OR (type <> N'Table' AND column_index IS NULL AND row_index IS NULL AND wall IS NOT NULL AND wall_index IS NOT NULL))
);
GO

-- ==============================================================================
-- Table:       machine_faults
-- Description: Faults reported by staff and how they ended.
-- ==============================================================================

CREATE TABLE machine_faults
(
    id             UNIQUEIDENTIFIER NOT NULL CONSTRAINT df_machine_faults_id DEFAULT NEWSEQUENTIALID(),
    machine_id     UNIQUEIDENTIFIER NOT NULL,
    reported_by_id UNIQUEIDENTIFIER NOT NULL,
    problem        NVARCHAR(20) NOT NULL,
    description    NVARCHAR(500) NULL,
    status         NVARCHAR(20) NOT NULL CONSTRAINT df_machine_faults_status DEFAULT (N'Open'),
    resolved_by_id UNIQUEIDENTIFIER NULL,
    resolved_at    DATETIME2(3) NULL,
    created_at     DATETIME2(3) NOT NULL CONSTRAINT df_machine_faults_created_at DEFAULT SYSUTCDATETIME(),
    updated_at     DATETIME2(3) NULL,
    deleted_at     DATETIME2(3) NULL,

    CONSTRAINT pk_machine_faults PRIMARY KEY (id),
    CONSTRAINT fk_machine_faults_machine FOREIGN KEY (machine_id) REFERENCES machines (id),
    CONSTRAINT fk_machine_faults_reported_by FOREIGN KEY (reported_by_id) REFERENCES users (id),
    CONSTRAINT fk_machine_faults_resolved_by FOREIGN KEY (resolved_by_id) REFERENCES users (id),
    CONSTRAINT chk_machine_faults_problem CHECK (problem IN (N'NotHeating', N'NotTakingWater', N'NotDraining', N'DoorStuck', N'Other')),
    CONSTRAINT chk_machine_faults_status CHECK (status IN (N'Open', N'InService', N'Resolved'))
);
GO

-- ==============================================================================
-- Table:       appointments
-- Description: Booked slots, one ticket each, with the rules at booking.
-- ==============================================================================

CREATE TABLE appointments
(
    id                  UNIQUEIDENTIFIER NOT NULL CONSTRAINT df_appointments_id DEFAULT NEWSEQUENTIALID(),
    user_id             UNIQUEIDENTIFIER NOT NULL,
    machine_id          UNIQUEIDENTIFIER NOT NULL,
    local_date          DATE NOT NULL,
    starts_at           DATETIME2(3) NOT NULL,
    ends_at             DATETIME2(3) NOT NULL,
    cancel_until        DATETIME2(3) NOT NULL,
    check_in_opens_at   DATETIME2(3) NOT NULL,
    check_in_closes_at  DATETIME2(3) NOT NULL,
    status              NVARCHAR(20) NOT NULL CONSTRAINT df_appointments_status DEFAULT (N'Booked'),
    ticket_key          NVARCHAR(64) NOT NULL,
    ticket_code         NVARCHAR(8) NOT NULL,
    checked_in_at       DATETIME2(3) NULL,
    checked_in_by_id    UNIQUEIDENTIFIER NULL,
    cancelled_at        DATETIME2(3) NULL,
    cancelled_by_id     UNIQUEIDENTIFIER NULL,
    cancellation_reason NVARCHAR(20) NULL,
    created_at          DATETIME2(3) NOT NULL CONSTRAINT df_appointments_created_at DEFAULT SYSUTCDATETIME(),
    updated_at          DATETIME2(3) NULL,
    deleted_at          DATETIME2(3) NULL,

    CONSTRAINT pk_appointments PRIMARY KEY (id),
    CONSTRAINT fk_appointments_user FOREIGN KEY (user_id) REFERENCES users (id),
    CONSTRAINT fk_appointments_machine FOREIGN KEY (machine_id) REFERENCES machines (id),
    CONSTRAINT fk_appointments_checked_in_by FOREIGN KEY (checked_in_by_id) REFERENCES users (id),
    CONSTRAINT fk_appointments_cancelled_by FOREIGN KEY (cancelled_by_id) REFERENCES users (id),
    CONSTRAINT chk_appointments_status CHECK (status IN (N'Booked', N'CheckedIn', N'Completed', N'Cancelled', N'NoShow')),
    CONSTRAINT chk_appointments_cancellation_reason CHECK (cancellation_reason IN (N'ByStudent', N'ByManager', N'MachineFault', N'MachineRemoved', N'RoomClosed', N'ScheduleChanged')),
    CONSTRAINT chk_appointments_range CHECK (ends_at > starts_at)
);
GO

-- ==============================================================================
-- Table:       appointment_status_logs
-- Description: Every status an appointment has had.
-- ==============================================================================

CREATE TABLE appointment_status_logs
(
    id             UNIQUEIDENTIFIER NOT NULL CONSTRAINT df_appointment_status_logs_id DEFAULT NEWSEQUENTIALID(),
    appointment_id UNIQUEIDENTIFIER NOT NULL,
    status         NVARCHAR(20) NOT NULL,
    changed_by_id  UNIQUEIDENTIFIER NULL,
    created_at     DATETIME2(3) NOT NULL CONSTRAINT df_appointment_status_logs_created_at DEFAULT SYSUTCDATETIME(),
    updated_at     DATETIME2(3) NULL,
    deleted_at     DATETIME2(3) NULL,

    CONSTRAINT pk_appointment_status_logs PRIMARY KEY (id),
    CONSTRAINT fk_appointment_status_logs_appointment FOREIGN KEY (appointment_id) REFERENCES appointments (id),
    CONSTRAINT fk_appointment_status_logs_changed_by FOREIGN KEY (changed_by_id) REFERENCES users (id),
    CONSTRAINT chk_appointment_status_logs_status CHECK (status IN (N'Booked', N'CheckedIn', N'Completed', N'Cancelled', N'NoShow'))
);
GO

-- ==============================================================================
-- Table:       announcements
-- Description: Announcements; without a dormitory they are for everyone.
-- ==============================================================================

CREATE TABLE announcements
(
    id           UNIQUEIDENTIFIER NOT NULL CONSTRAINT df_announcements_id DEFAULT NEWSEQUENTIALID(),
    dormitory_id UNIQUEIDENTIFIER NULL,
    author_id    UNIQUEIDENTIFIER NOT NULL,
    title        NVARCHAR(150) NOT NULL,
    body         NVARCHAR(2000) NOT NULL,
    starts_at    DATETIME2(3) NOT NULL,
    ends_at      DATETIME2(3) NOT NULL,
    sends_email  BIT NOT NULL CONSTRAINT df_announcements_sends_email DEFAULT (0),
    created_at   DATETIME2(3) NOT NULL CONSTRAINT df_announcements_created_at DEFAULT SYSUTCDATETIME(),
    updated_at   DATETIME2(3) NULL,
    deleted_at   DATETIME2(3) NULL,

    CONSTRAINT pk_announcements PRIMARY KEY (id),
    CONSTRAINT fk_announcements_dormitory FOREIGN KEY (dormitory_id) REFERENCES dormitories (id),
    CONSTRAINT fk_announcements_author FOREIGN KEY (author_id) REFERENCES users (id),
    CONSTRAINT chk_announcements_range CHECK (ends_at > starts_at)
);
GO

-- ==============================================================================
-- Table:       announcement_reads
-- Description: Which user has read which announcement.
-- ==============================================================================

CREATE TABLE announcement_reads
(
    id              UNIQUEIDENTIFIER NOT NULL CONSTRAINT df_announcement_reads_id DEFAULT NEWSEQUENTIALID(),
    announcement_id UNIQUEIDENTIFIER NOT NULL,
    user_id         UNIQUEIDENTIFIER NOT NULL,
    created_at      DATETIME2(3) NOT NULL CONSTRAINT df_announcement_reads_created_at DEFAULT SYSUTCDATETIME(),
    updated_at      DATETIME2(3) NULL,
    deleted_at      DATETIME2(3) NULL,

    CONSTRAINT pk_announcement_reads PRIMARY KEY (id),
    CONSTRAINT fk_announcement_reads_announcement FOREIGN KEY (announcement_id) REFERENCES announcements (id),
    CONSTRAINT fk_announcement_reads_user FOREIGN KEY (user_id) REFERENCES users (id)
);
GO

-- ==============================================================================
-- Table:       email_messages
-- Description: Outgoing e-mail queue.
-- ==============================================================================

CREATE TABLE email_messages
(
    id              UNIQUEIDENTIFIER NOT NULL CONSTRAINT df_email_messages_id DEFAULT NEWSEQUENTIALID(),
    recipient       NVARCHAR(254) NOT NULL,
    subject         NVARCHAR(200) NOT NULL,
    body            NVARCHAR(MAX) NOT NULL,
    qr_codes        NVARCHAR(MAX) NULL,
    status          NVARCHAR(20) NOT NULL CONSTRAINT df_email_messages_status DEFAULT (N'Pending'),
    attempt_count   TINYINT NOT NULL CONSTRAINT df_email_messages_attempt_count DEFAULT (0),
    next_attempt_at DATETIME2(3) NOT NULL,
    last_error      NVARCHAR(500) NULL,
    sent_at         DATETIME2(3) NULL,
    created_at      DATETIME2(3) NOT NULL CONSTRAINT df_email_messages_created_at DEFAULT SYSUTCDATETIME(),
    updated_at      DATETIME2(3) NULL,
    deleted_at      DATETIME2(3) NULL,

    CONSTRAINT pk_email_messages PRIMARY KEY (id),
    CONSTRAINT chk_email_messages_status CHECK (status IN (N'Pending', N'Sending', N'Sent', N'Failed')),
    CONSTRAINT chk_email_messages_qr_codes CHECK (qr_codes IS NULL OR ISJSON(qr_codes) = 1)
);
GO

-- ==============================================================================
-- Index:       uq_cities_name
-- Description: A province is listed once.
-- ==============================================================================

CREATE UNIQUE INDEX uq_cities_name
    ON cities (name)
    WHERE deleted_at IS NULL;
GO

-- ==============================================================================
-- Index:       uq_districts_city_id_name
-- Description: A district is listed once in its province.
-- ==============================================================================

CREATE UNIQUE INDEX uq_districts_city_id_name
    ON districts (city_id, name)
    WHERE deleted_at IS NULL;
GO

-- ==============================================================================
-- Index:       uq_dormitories_district_id_name
-- Description: A dormitory name is used once in a district.
-- ==============================================================================

CREATE UNIQUE INDEX uq_dormitories_district_id_name
    ON dormitories (district_id, name)
    WHERE deleted_at IS NULL;
GO

-- ==============================================================================
-- Index:       uq_users_email
-- Description: An e-mail address belongs to one account.
-- ==============================================================================

CREATE UNIQUE INDEX uq_users_email
    ON users (email)
    WHERE deleted_at IS NULL;
GO

-- ==============================================================================
-- Index:       uq_users_national_id_hash
-- Description: A national ID number belongs to one account.
-- ==============================================================================

CREATE UNIQUE INDEX uq_users_national_id_hash
    ON users (national_id_hash)
    WHERE national_id_hash IS NOT NULL AND deleted_at IS NULL;
GO

-- ==============================================================================
-- Index:       uq_external_logins_provider_provider_user_id
-- Description: A provider account is linked to one user.
-- ==============================================================================

CREATE UNIQUE INDEX uq_external_logins_provider_provider_user_id
    ON external_logins (provider, provider_user_id)
    WHERE deleted_at IS NULL;
GO

-- ==============================================================================
-- Index:       uq_external_logins_user_id_provider
-- Description: A user links one account per provider.
-- ==============================================================================

CREATE UNIQUE INDEX uq_external_logins_user_id_provider
    ON external_logins (user_id, provider)
    WHERE deleted_at IS NULL;
GO

-- ==============================================================================
-- Index:       uq_verification_tokens_token_hash
-- Description: A token hash is stored once.
-- ==============================================================================

CREATE UNIQUE INDEX uq_verification_tokens_token_hash
    ON verification_tokens (token_hash)
    WHERE deleted_at IS NULL;
GO

-- ==============================================================================
-- Index:       ix_verification_tokens_user_id_purpose
-- Description: Finds the older links of a user.
-- ==============================================================================

CREATE INDEX ix_verification_tokens_user_id_purpose
    ON verification_tokens (user_id, purpose)
    WHERE deleted_at IS NULL;
GO

-- ==============================================================================
-- Index:       uq_dormitory_memberships_user_id_active
-- Description: A user has one pending or approved membership.
-- ==============================================================================

CREATE UNIQUE INDEX uq_dormitory_memberships_user_id_active
    ON dormitory_memberships (user_id)
    WHERE status IN (N'Pending', N'Approved') AND deleted_at IS NULL;
GO

-- ==============================================================================
-- Index:       uq_dormitory_memberships_dormitory_id_card_number
-- Description: A card number is given once in a dormitory.
-- ==============================================================================

CREATE UNIQUE INDEX uq_dormitory_memberships_dormitory_id_card_number
    ON dormitory_memberships (dormitory_id, card_number)
    WHERE card_number IS NOT NULL AND deleted_at IS NULL;
GO

-- ==============================================================================
-- Index:       uq_dormitory_memberships_card_key
-- Description: A card key belongs to one attendant.
-- ==============================================================================

CREATE UNIQUE INDEX uq_dormitory_memberships_card_key
    ON dormitory_memberships (card_key)
    WHERE card_key IS NOT NULL AND deleted_at IS NULL;
GO

-- ==============================================================================
-- Index:       ix_dormitory_memberships_dormitory_id_status
-- Description: Lists the members of a dormitory.
-- ==============================================================================

CREATE INDEX ix_dormitory_memberships_dormitory_id_status
    ON dormitory_memberships (dormitory_id, status)
    INCLUDE (user_id, room_number)
    WHERE deleted_at IS NULL;
GO

-- ==============================================================================
-- Index:       uq_laundry_rooms_dormitory_id_name
-- Description: A room name is used once in a dormitory.
-- ==============================================================================

CREATE UNIQUE INDEX uq_laundry_rooms_dormitory_id_name
    ON laundry_rooms (dormitory_id, name)
    WHERE deleted_at IS NULL;
GO

-- ==============================================================================
-- Index:       uq_laundry_room_hours_laundry_room_id_day_of_week
-- Description: A weekday has one pair of hours.
-- ==============================================================================

CREATE UNIQUE INDEX uq_laundry_room_hours_laundry_room_id_day_of_week
    ON laundry_room_hours (laundry_room_id, day_of_week)
    WHERE deleted_at IS NULL;
GO

-- ==============================================================================
-- Index:       uq_laundry_room_closures_laundry_room_id_closed_on
-- Description: A day is closed once.
-- ==============================================================================

CREATE UNIQUE INDEX uq_laundry_room_closures_laundry_room_id_closed_on
    ON laundry_room_closures (laundry_room_id, closed_on)
    WHERE deleted_at IS NULL;
GO

-- ==============================================================================
-- Index:       uq_machines_laundry_room_id_code
-- Description: A machine code is used once in a room.
-- ==============================================================================

CREATE UNIQUE INDEX uq_machines_laundry_room_id_code
    ON machines (laundry_room_id, code)
    WHERE deleted_at IS NULL;
GO

-- ==============================================================================
-- Index:       uq_machines_position
-- Description: One machine stands at each place and level.
-- ==============================================================================

CREATE UNIQUE INDEX uq_machines_position
    ON machines (laundry_room_id, row_index, column_index, stack_level)
    WHERE deleted_at IS NULL;
GO

-- ==============================================================================
-- Index:       uq_layout_items_cell
-- Description: One table stands on a cell.
-- ==============================================================================

CREATE UNIQUE INDEX uq_layout_items_cell
    ON layout_items (laundry_room_id, row_index, column_index)
    WHERE type = N'Table' AND deleted_at IS NULL;
GO

-- ==============================================================================
-- Index:       uq_layout_items_wall
-- Description: One door or window is at each wall place.
-- ==============================================================================

CREATE UNIQUE INDEX uq_layout_items_wall
    ON layout_items (laundry_room_id, wall, wall_index)
    WHERE wall IS NOT NULL AND deleted_at IS NULL;
GO

-- ==============================================================================
-- Index:       ix_machine_faults_machine_id
-- Description: Finds the faults of a machine.
-- ==============================================================================

CREATE INDEX ix_machine_faults_machine_id
    ON machine_faults (machine_id)
    WHERE deleted_at IS NULL;
GO

-- ==============================================================================
-- Index:       uq_appointments_machine_id_starts_at_active
-- Description: A machine is booked once for a slot.
-- ==============================================================================

CREATE UNIQUE INDEX uq_appointments_machine_id_starts_at_active
    ON appointments (machine_id, starts_at)
    WHERE status <> N'Cancelled' AND deleted_at IS NULL;
GO

-- ==============================================================================
-- Index:       uq_appointments_ticket_key
-- Description: A QR key belongs to one ticket.
-- ==============================================================================

CREATE UNIQUE INDEX uq_appointments_ticket_key
    ON appointments (ticket_key)
    WHERE deleted_at IS NULL;
GO

-- ==============================================================================
-- Index:       uq_appointments_ticket_code
-- Description: A typed code belongs to one ticket.
-- ==============================================================================

CREATE UNIQUE INDEX uq_appointments_ticket_code
    ON appointments (ticket_code)
    WHERE deleted_at IS NULL;
GO

-- ==============================================================================
-- Index:       ix_appointments_user_id_starts_at
-- Description: Lists the appointments of a student.
-- ==============================================================================

CREATE INDEX ix_appointments_user_id_starts_at
    ON appointments (user_id, starts_at)
    WHERE deleted_at IS NULL;
GO

-- ==============================================================================
-- Index:       ix_appointments_local_date
-- Description: Lists the appointments of a day.
-- ==============================================================================

CREATE INDEX ix_appointments_local_date
    ON appointments (local_date)
    INCLUDE (machine_id, starts_at, status)
    WHERE deleted_at IS NULL;
GO

-- ==============================================================================
-- Index:       ix_appointments_status_check_in_closes_at
-- Description: Finds appointments whose status is out of date.
-- ==============================================================================

CREATE INDEX ix_appointments_status_check_in_closes_at
    ON appointments (status, check_in_closes_at)
    INCLUDE (ends_at)
    WHERE status IN (N'Booked', N'CheckedIn') AND deleted_at IS NULL;
GO

-- ==============================================================================
-- Index:       ix_appointment_status_logs_appointment_id
-- Description: Lists the history of an appointment.
-- ==============================================================================

CREATE INDEX ix_appointment_status_logs_appointment_id
    ON appointment_status_logs (appointment_id, created_at)
    WHERE deleted_at IS NULL;
GO

-- ==============================================================================
-- Index:       ix_announcements_dormitory_id_starts_at
-- Description: Lists the announcements of a dormitory.
-- ==============================================================================

CREATE INDEX ix_announcements_dormitory_id_starts_at
    ON announcements (dormitory_id, starts_at)
    WHERE deleted_at IS NULL;
GO

-- ==============================================================================
-- Index:       uq_announcement_reads_announcement_id_user_id
-- Description: An announcement is read once by a user.
-- ==============================================================================

CREATE UNIQUE INDEX uq_announcement_reads_announcement_id_user_id
    ON announcement_reads (announcement_id, user_id)
    WHERE deleted_at IS NULL;
GO

-- ==============================================================================
-- Index:       ix_email_messages_status_next_attempt_at
-- Description: Finds the messages that are due.
-- ==============================================================================

CREATE INDEX ix_email_messages_status_next_attempt_at
    ON email_messages (status, next_attempt_at)
    WHERE status IN (N'Pending', N'Sending') AND deleted_at IS NULL;
GO
