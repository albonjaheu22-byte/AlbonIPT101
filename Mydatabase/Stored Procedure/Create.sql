CREATE PROCEDURE [dbo].[CreateApplicants]
	@ApplicantId INT,
	@FirstName VARCHAR(10),
	@LastName VARCHAR(10),
	@MiddleName VARCHAR(10)
AS
BEGIN
	INSERT INTO [dbo].Applicant (ApplicantId,FirstName, LastName, MiddleName)
	VALUES (@ApplicantId, @FirstName, @LastName, @MiddleName);
END