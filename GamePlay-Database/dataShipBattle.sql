-- ==========================================================
-- 1. TẠO DATABASE (Chuẩn T-SQL cho SQL Server)
-- ==========================================================
USE master;
GO

-- Kiểm tra nếu DB đã tồn tại thì xóa đi để tạo lại (Reset)
IF EXISTS (SELECT * FROM sys.databases WHERE name = 'battleship')
BEGIN
    ALTER DATABASE battleship SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE battleship;
END
GO

CREATE DATABASE battleship;
GO

USE battleship;
GO

-- ==========================================================
-- 2. NHÓM QUẢN LÝ USER & SERVER
-- ==========================================================

CREATE TABLE Users (
    user_id INT PRIMARY KEY IDENTITY(1,1),
    username NVARCHAR(50) NOT NULL UNIQUE,
    password_hash NVARCHAR(255) NOT NULL,
    email NVARCHAR(100),
    created_at DATETIME DEFAULT GETDATE()
);
GO

CREATE TABLE Groups (
    group_id INT PRIMARY KEY IDENTITY(1,1),
    group_name NVARCHAR(100) NOT NULL, 
    status NVARCHAR(20) DEFAULT 'Active',
    -- Giả lập ENUM bằng Check Constraint
    CONSTRAINT CK_Group_Status CHECK (status IN ('Active', 'Maintenance'))
);
GO

CREATE TABLE Players (
    player_id INT PRIMARY KEY IDENTITY(1,1),
    user_id INT NOT NULL,
    group_id INT NOT NULL,
    display_name NVARCHAR(50) NOT NULL,
    current_elo INT DEFAULT 1000,
    exp_points INT DEFAULT 0,
    created_at DATETIME DEFAULT GETDATE(),
    
    FOREIGN KEY (user_id) REFERENCES Users(user_id) ON DELETE CASCADE,
    FOREIGN KEY (group_id) REFERENCES Groups(group_id) ON DELETE CASCADE,
    
    -- Mỗi User chỉ 1 Player mỗi Server
    CONSTRAINT UQ_User_Group UNIQUE (user_id, group_id)
);
GO

-- ==========================================================
-- 3. NHÓM CẤU HÌNH GAME (META DATA)
-- ==========================================================

CREATE TABLE GameLevels (
    level_id INT PRIMARY KEY IDENTITY(1,1),
    level_name NVARCHAR(50) NOT NULL,
    board_size INT DEFAULT 10, -- Kích thước bàn cờ
    time_limit INT DEFAULT 30  -- Thời gian mỗi lượt (giây)
);
GO

CREATE TABLE ShipTypes (
    ship_type_id INT PRIMARY KEY IDENTITY(1,1),
    ship_name NVARCHAR(50) NOT NULL,
    size INT NOT NULL,
    model_code NVARCHAR(50) -- Mã asset 3D
);
GO

CREATE TABLE Level_Ship_Configs (
    config_id INT PRIMARY KEY IDENTITY(1,1),
    level_id INT NOT NULL,
    ship_type_id INT NOT NULL,
    quantity INT DEFAULT 1,
    
    FOREIGN KEY (level_id) REFERENCES GameLevels(level_id) ON DELETE CASCADE,
    FOREIGN KEY (ship_type_id) REFERENCES ShipTypes(ship_type_id) ON DELETE CASCADE
);
GO

-- ==========================================================
-- 4. NHÓM GAMEPLAY (DỮ LIỆU TRẬN ĐẤU)
-- ==========================================================

CREATE TABLE Games (
    game_id INT PRIMARY KEY IDENTITY(1,1),
    level_id INT NOT NULL,           -- Link để biết luật chơi của ván này
    player1_id INT NOT NULL,         -- Người chơi 1 (Chủ phòng)
    player2_id INT NOT NULL,         -- Người chơi 2 (Đối thủ)
    current_turn_player_id INT,      -- Đến lượt ai bắn?
    
    start_time DATETIME DEFAULT GETDATE(),
    end_time DATETIME,
    winner_id INT,                   -- NULL nếu chưa xong
    
    status NVARCHAR(20) DEFAULT 'Setup', -- Trạng thái game
    
    room_password NVARCHAR(20) NULL, -- Mật khẩu phòng. Nếu NULL -> Phòng công khai (Public).
    viewer_count INT DEFAULT 0,      -- Số lượng khán giả đang xem (FE Web dùng để hiển thị độ hot)
    
    -- Ràng buộc trạng thái game
    CONSTRAINT CK_Game_Status CHECK (status IN ('Setup', 'Ongoing', 'Finished', 'Aborted')),

    -- Khóa ngoại (Giữ nguyên logic T-SQL: Không dùng CASCADE DELETE lung tung)
    FOREIGN KEY (level_id) REFERENCES GameLevels(level_id),
    FOREIGN KEY (player1_id) REFERENCES Players(player_id),
    FOREIGN KEY (player2_id) REFERENCES Players(player_id),
    FOREIGN KEY (winner_id) REFERENCES Players(player_id)
);
GO

CREATE TABLE ShipPlacements (
    placement_id BIGINT PRIMARY KEY IDENTITY(1,1),
    game_id INT NOT NULL,
    player_id INT NOT NULL,
    ship_type_id INT NOT NULL,
    x_coord INT NOT NULL,
    y_coord INT NOT NULL,
    orientation NVARCHAR(20) NOT NULL,
    current_health INT NOT NULL, 
    is_sunk BIT DEFAULT 0, -- 0: False, 1: True
    
    CONSTRAINT CK_Orientation CHECK (orientation IN ('Horizontal', 'Vertical')),
    
    FOREIGN KEY (game_id) REFERENCES Games(game_id) ON DELETE CASCADE,
    FOREIGN KEY (player_id) REFERENCES Players(player_id), 
    FOREIGN KEY (ship_type_id) REFERENCES ShipTypes(ship_type_id)
);
GO

CREATE TABLE Turns (
    turn_id BIGINT PRIMARY KEY IDENTITY(1,1),
    game_id INT NOT NULL,
    player_id INT NOT NULL, -- Người bắn
    x_coord INT NOT NULL,
    y_coord INT NOT NULL,
    result NVARCHAR(20) NOT NULL,
    created_at DATETIME DEFAULT GETDATE(),
    
    CONSTRAINT CK_Turn_Result CHECK (result IN ('Miss', 'Hit', 'Sunk')),

    FOREIGN KEY (game_id) REFERENCES Games(game_id) ON DELETE CASCADE,
    FOREIGN KEY (player_id) REFERENCES Players(player_id)
);
GO

-- Thông báo thành công
PRINT N'Đã khởi tạo Database battleship thành công trên SQL Server!';