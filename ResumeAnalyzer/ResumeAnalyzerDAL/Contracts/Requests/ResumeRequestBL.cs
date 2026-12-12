

namespace ResumeAnalyzerDAL.Contracts.Requests
{
	public class ResumeRequestDAL 
	{
		public string? ResumeFile { get; set; }
		public string? FileName { get; set; }
		public string? JobDescription { get; set; }

		public Byte[]? ResumeFileBytes { get; set; }
	}
	
}