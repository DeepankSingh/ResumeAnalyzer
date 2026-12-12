using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ResumeAnalyzer.Models;
using System.Text.Json.Serialization;
using System.Xml;

namespace ResumeAnalyzer.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class ResumeAnalysis : ControllerBase
	{
		//this is a test endpoint to check if the API is running
		[HttpGet("test")]
		public async Task<IActionResult> UploadPdf()
		{
			return Ok(new
			{
				message = "Resume Analyzer API is running."
			});
		}

		[HttpPost("analyze")]
		public async Task<IActionResult> AnalyzeResume(AnalyzeResumeRequest req)
		{
			if (req == null)
			{
				return BadRequest("No resume file or JD uploaded.");
			}


			//decoding base64 
			byte[] fileBytes = Convert.FromBase64String(req.ResumeFile);

			AnalyzeResumeRequest analyzeResumeRequest = new AnalyzeResumeRequest();
			analyzeResumeRequest.ResumeFileBytes = fileBytes;
			AnalyzeResumeResponse analyzeResumeResponse = new AnalyzeResumeResponse();
			var serviceProvider = HttpContext.RequestServices;
			ResumeAnalysisModel resumeAnalysisModel = new ResumeAnalysisModel(serviceProvider);
			analyzeResumeResponse = await resumeAnalysisModel.AnalyzeResume(analyzeResumeRequest);
			string jsonString = JsonConvert.SerializeObject(analyzeResumeResponse, Newtonsoft.Json.Formatting.Indented);
			JsonResult jsonResult = new JsonResult(jsonString);
			return jsonResult;
		}


	}
}
