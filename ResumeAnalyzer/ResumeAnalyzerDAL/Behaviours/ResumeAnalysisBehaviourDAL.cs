using ResumeAnalyzerBL.Behaviours;
using ResumeAnalyzerDAL.Contracts.Responses;
using System;
using System.Collections.Generic;
using System.Text;
using UglyToad.PdfPig;
using UglyToad.PdfPig.DocumentLayoutAnalysis.TextExtractor;

namespace ResumeAnalyzerDAL.Behaviours
{
	public class ResumeAnalysisBehaviourDAL: IResumeAnalysisInterface
	{

		public async Task<string> ExtractText(byte[] fileBytes)
		{

			if (fileBytes == null || fileBytes.Length == 0)
			{
				return "PDF file cannot be empty.";
			}

			StringBuilder pageText = new StringBuilder();
			using Stream stream = new MemoryStream(fileBytes);
			using PdfDocument document = PdfDocument.Open(stream);
			foreach (var page in document.GetPages())
			{

				String extractedText = ContentOrderTextExtractor.GetText(page);
				pageText.AppendLine(extractedText);
			}

			return pageText.ToString();
		}

		Task<JobDescriptionSections> IResumeAnalysisInterface.ExtractJDSections(string jobDescription)
		{
			throw new NotImplementedException();
		}

		Task<ResumeSections> IResumeAnalysisInterface.ExtractResumeSections(string resumeText)
		{
			throw new NotImplementedException();
		}
	}
}
