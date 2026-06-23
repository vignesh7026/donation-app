
CREATE DATABASE donationdb;
USE donationdb;

CREATE TABLE donors (
    id INT AUTO_INCREMENT PRIMARY KEY,
    name VARCHAR(100),
    email VARCHAR(100)
);

CREATE TABLE donations (
    id INT AUTO_INCREMENT PRIMARY KEY,
    donor_id INT,
    amount DECIMAL(10,2),
    purpose VARCHAR(200),
    date DATETIME,
    FOREIGN KEY (donor_id) REFERENCES donors(id)
);
