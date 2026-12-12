using ResumeAnalyzerBL.Behaviours;
using System;
using System.Collections.Generic;
using System.Text;
using UglyToad.PdfPig;

namespace ResumeAnalyzerDAL.Behaviours
{
	public class ResumeAnalysisBehaviourDAL: IResumeAnalysisInterface
	{

		public Task<string> ExtractText(byte[] fileBytes)
		{

			if (fileBytes == null || fileBytes.Length == 0)
			{
				return Task.FromResult("PDF file cannot be empty.");
			}

			StringBuilder pageText = new StringBuilder();
			using Stream stream = new MemoryStream(fileBytes);
			using PdfDocument document = PdfDocument.Open(stream);
			foreach (var page in document.GetPages())
			{

				String extractedText = page.Text;
				pageText.AppendLine(extractedText);
			}

			return Task.FromResult(pageText.ToString());
		}

	}
}
