using ResumeAnalyzerDAL.Contracts.Responses;
namespace ResumeAnalyzerBL.Behaviours

{
	public interface IResumeAnalysisInterface
	{
		public  Task<string> ExtractText(byte[] fileBytes);
		 Task<ResumeSections> ExtractResumeSections(string resumeText);

		 Task<JobDescriptionSections> ExtractJDSections(string jobDescription);
	}
}