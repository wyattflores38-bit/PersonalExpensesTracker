-- Personal Expenses Tracker MySQL Database Schema
-- Compatible with XAMPP (MariaDB/MySQL) and MySQL Workbench

CREATE DATABASE IF NOT EXISTS personal_expenses_db
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE personal_expenses_db;

CREATE TABLE IF NOT EXISTS budget_settings (
    id INT PRIMARY KEY,
    total_budget DOUBLE NOT NULL DEFAULT 0,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
);

INSERT IGNORE INTO budget_settings (id, total_budget) VALUES (1, 0);

CREATE TABLE IF NOT EXISTS expenses (
    id INT AUTO_INCREMENT PRIMARY KEY,
    expense_date DATE NOT NULL,
    description VARCHAR(255) NOT NULL,
    category VARCHAR(100) NOT NULL,
    amount DOUBLE NOT NULL,
    payment VARCHAR(50) NOT NULL DEFAULT 'Cash',
    recurring TINYINT(1) NOT NULL DEFAULT 0,
    notes TEXT NOT NULL,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
);

