using ResumeAnalyzerBL.Shared;

namespace ResumeAnalyzerBL.Contracts.Requests
{
	public class ResumeRequestBL : BaseRequest
	{
		public string? ResumeFile { get; set; }
		public string? FileName { get; set; }
		public string? JobDescription { get; set; }
		public Byte[]? ResumeFileBytes { get; set; }
	}
	
}