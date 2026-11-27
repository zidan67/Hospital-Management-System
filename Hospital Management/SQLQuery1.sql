CREATE TABLE LogIn1 (
    id NVARCHAR(50) NOT NULL PRIMARY KEY,  -- username (unique)
    password NVARCHAR(255) NOT NULL,       -- password (currently plaintext)
    role INT NOT NULL                      -- role: 1=Admin, 2=User, 3=Manager (etc.)
);
INSERT INTO LogIn1 (id, password, role)
VALUES 
('admin', 'admin', 1); 

select * from LogIn1