CREATE PROCEDURE [dbo].[Delete]
	@Applicant INT
AS
BEGIN
	IF EXISTS (SELECT 1 FROM Applicant WHERE @Applicant = @Applicant)
	BEGIN
		DELETE FROM Applicant
		WHERE @Applicant = @Applicant;

		PRINT 'Applicant deleted successfully'
	END
	ELSE
	BEGIN
		PRINT 'Applicant not found.';
	END
END