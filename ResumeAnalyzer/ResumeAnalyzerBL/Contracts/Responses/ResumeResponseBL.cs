using System;
using System.Collections.Generic;
using System.Text;
using ResumeAnalyzerBL.Shared;

namespace ResumeAnalyzerBL.Contracts.Responses
{
	public class ResumeResponseBL: BaseResponse
	{
		public string? SuccessMessage { get; set; }
		public string? ErrorMessage { get; set; }

		public string? resumeText { get; set; }
	}
}
