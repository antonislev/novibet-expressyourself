-- Create the DB (1 Step)

CREATE DATABASE ExpressYourself

-- End of creation DB (Top left make sure you selected in the drop down the correct DB

-- Create Table Country (2 Step)
CREATE TABLE Country(
      TwoLetterCode VARCHAR(2)  NOT NULL,
      CountryThreeLetterCode VARCHAR(3) NOT NULL UNIQUE,
      CountryName VARCHAR(50) NOT NULL UNIQUE,
      LastUpdatedAt  DATETIME2(3) NOT NULL DEFAULT SYSDATETIME(),  --This SYSDATETIME stores the current time in a format 2026-07-19 14:35:27.123
      PRIMARY KEY(TwoLetterCode)
);
-- End of Creating the Table Country 
-- I put a secure way of 2 UNIQUE so no duplicate values can be made



-- Create Table IpAddress
CREATE TABLE IpAddress(
      TwoLetterCode VARCHAR(2)  NOT NULL,
       IpAddress VARCHAR(15) NOT NULL,
      FOREIGN KEY (TwoLetterCode) REFERENCES Country(TwoLetterCode) ON DELETE CASCADE --This if some how the Table Country deletes for example GR it will delete automatically all the data foreign key of GR
);
-- End Table IpAddress

-- Trigger (3 Step)
CREATE TRIGGER trg_IpAddress_UpdateCountryTime
ON IpAddress
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Country
    SET LastUpdatedAt = SYSDATETIME()
    FROM Country
    INNER JOIN inserted
        ON Country.TwoLetterCode = inserted.TwoLetterCode;
END;

--Inserts (4 Step)
INSERT INTO Country (TwoLetterCode, CountryThreeLetterCode, CountryName)
VALUES ('GR', 'GRE', 'Greece');

INSERT INTO Country (TwoLetterCode, CountryThreeLetterCode, CountryName)
VALUES ('FR', 'FRA', 'France');


-- See the Country (5 Step)
SELECT * FROM Country;


-- Again Insert  (6 Step)
INSERT INTO IpAddress
VALUES ('GR', '8.8.8.8')

-- See the changed value of the  (7 Step)

INSERT INTO IpAddress
VALUES ('FR', '8.2.8.8')

--Query question 3-- (8 Step)

SELECT
    C.CountryName,
    COUNT(*) AS AddressesCount,
    C.LastUpdatedAt
FROM Country C
JOIN IpAddress IA
    ON C.TwoLetterCode = IA.TwoLetterCode
GROUP BY
    C.TwoLetterCode,
    C.CountryName,
    C.LastUpdatedAt;
 --  ============= RESULT =============
    --France	2	2026-07-19 00:30:16.297
    --Greece	1	2026-07-19 00:26:52.061
   