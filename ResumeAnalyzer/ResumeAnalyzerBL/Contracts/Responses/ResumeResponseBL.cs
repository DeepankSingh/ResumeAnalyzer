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
		public ResumeSections? ResumeSections { get; set; }
		public JobDescriptionSections? JDSections { get; set; }
	}

	public class ResumeSections
	{
		public string? Header { get; set; }
		public string? Summary { get; set; }
		public string? Skills { get; set; }
		public string? Experience { get; set; }
		public string? Projects { get; set; }
		public string? Education { get; set; }
		public string? Certifications { get; set; }
	}

	public class JobDescriptionSections
	{
		public string? JobTitle { get; set; }
		public string? JobOverview { get; set; }
		public string? Responsibilities { get; set; }
		public string? RequiredSkills { get; set; }
		public string? PreferredSkills { get; set; }
		public string? ExperienceRequirements { get; set; }
		public string? EducationRequirements { get; set; }
		public string? Benefits { get; set; }
	}
}
