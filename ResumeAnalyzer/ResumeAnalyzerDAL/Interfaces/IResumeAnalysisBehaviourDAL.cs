namespace ResumeAnalyzerBL.Behaviours
{
	public interface IResumeAnalysisInterface
	{
		public Task<string> ExtractText(byte[] fileBytes);
	}
}