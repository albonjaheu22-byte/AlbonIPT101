CREATE PROCEDURE [dbo].[SelectApplicant]
AS
BEGIN
	SELECT
		ApplicantId,
		FirstName,
		LastName,
		MiddleName
	FROM Applicant;
END