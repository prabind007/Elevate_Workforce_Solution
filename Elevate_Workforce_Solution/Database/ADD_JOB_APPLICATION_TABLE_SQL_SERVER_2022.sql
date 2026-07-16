USE ElevateWorkforceJobPortalDb;
GO

IF OBJECT_ID('dbo.JobApplication', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.JobApplication
    (
        JobApplicationId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        JobDescriptionId INT NOT NULL,
        FullName NVARCHAR(120) NOT NULL,
        EmailAddress NVARCHAR(150) NOT NULL,
        PhoneNumber NVARCHAR(30) NOT NULL,
        ResumeFileName NVARCHAR(255) NULL,
        CoverLetter NVARCHAR(1200) NOT NULL,
        ApplicationStatus NVARCHAR(40) NOT NULL DEFAULT 'Pending',
        Status BIT NOT NULL DEFAULT 1,
        CreatedBy INT NOT NULL DEFAULT 0,
        CreatedDate DATETIME2 NOT NULL DEFAULT GETDATE(),
        UpdatedBy INT NOT NULL DEFAULT 0,
        UpdatedDate DATETIME2 NOT NULL DEFAULT '0001-01-01T00:00:00',
        DeletedBy INT NOT NULL DEFAULT 0,
        DeletedDate DATETIME2 NOT NULL DEFAULT '0001-01-01T00:00:00',
        IsDeleted BIT NOT NULL DEFAULT 0,
        CONSTRAINT FK_JobApplication_JobDescription
            FOREIGN KEY (JobDescriptionId) REFERENCES dbo.JobDescription(JobDescriptionId)
    );
END
GO
