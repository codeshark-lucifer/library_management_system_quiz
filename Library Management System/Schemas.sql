CREATE DATABASE IF NOT EXISTS library_management_system_db;

USE library_management_system_db;

CREATE TABLE IF NOT EXISTS tb_books (
    book_id INT PRIMARY KEY NOT NULL AUTO_INCREMENT,
    title VARCHAR(200) NULL,
    author VARCHAR(200) NULL,
    category_id VARCHAR(200) NULL,
    quantity INT NOT NULL DEFAULT 1,
    price DECIMAL(10, 2) NOT NULL DEFAULT 0.00,
    cover_path VARCHAR(500) NULL,
    create_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    update_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
        ON UPDATE CURRENT_TIMESTAMP
);

-- Run this for databases created before the price column was added.
ALTER TABLE tb_books
    ADD COLUMN IF NOT EXISTS price DECIMAL(10, 2) NOT NULL DEFAULT 0.00
    AFTER quantity;

INSERT INTO tb_books (title, author, category_id, quantity, price, cover_path)
VALUES
    ('C# Programming', 'John Sharp', 'Programming', 10, 29.99, ''),
    ('Python Basics', 'Eric Matthes', 'Programming', 8, 24.99, ''),
    ('Database System', 'Raghu Ramakrishnan', 'Database', 6, 39.99, ''),
    ('Web Development', 'Jon Duckett', 'Web Development', 7, 34.99, ''),
    ('Computer Network', 'Andrew S. Tanenbaum', 'Networking', 5, 44.99, '');
