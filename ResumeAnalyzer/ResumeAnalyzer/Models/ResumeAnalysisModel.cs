using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using ResumeAnalyzerBL.Contracts.Requests;
using ResumeAnalyzerBL.Contracts.Responses;
using ResumeAnalyzerBL.Shared;

namespace ResumeAnalyzer.Models
{
	public class ResumeAnalysisModel
	{

		private readonly IServiceProvider _serviceProvider;
		private Mapper _resumeMapper;

		public ResumeAnalysisModel(IServiceProvider serviceProvider)
		{
			_serviceProvider = serviceProvider;

			MapperConfiguration configuration = new MapperConfiguration(cfg =>
			{
				cfg.CreateMap<AnalyzeResumeRequest, ResumeRequestBL>();
				cfg.CreateMap<ResumeRequestBL, AnalyzeResumeRequest>();
			}, NullLoggerFactory.Instance);

			_resumeMapper = new Mapper(configuration);
		}

		private void SetBehaviorAttributes(ref ResumeAnalyzerBL.Contracts.Requests.ResumeRequestBL Request, string BheaviorType, string BehaviorAction)
		{
			Request.BehaviorType = BheaviorType;
			Request.BehaviorAction = BehaviorAction;
		}

		public async Task<AnalyzeResumeResponse> AnalyzeResume(AnalyzeResumeRequest request){ 
			ServiceLocator serviceLocator = new ServiceLocator(_serviceProvider);
			ResumeRequestBL resumeRequestBL = new ResumeRequestBL();


			resumeRequestBL = _resumeMapper.Map<AnalyzeResumeRequest, ResumeRequestBL>(request); //Using automapper configuration
			SetBehaviorAttributes(ref resumeRequestBL, "ResumeAnalyzerBL.Behaviours.ResumeAnalysisBehaviourBL", "analyze_resume");
			BaseResponse baseResponse = await serviceLocator.Execute(resumeRequestBL);
			ResumeResponseBL resumeResponseBL = new ResumeResponseBL(); 
			AnalyzeResumeResponse analyzeResumeResponse = new AnalyzeResumeResponse();
			if (!baseResponse.BehaviorFailed){
				resumeResponseBL = (ResumeResponseBL)baseResponse;
				analyzeResumeResponse.ResumeText = resumeResponseBL.resumeText;

			}else{
				analyzeResumeResponse.ErrorMessage = baseResponse.BehaviorErrorMessage;
			}
			return analyzeResumeResponse;
		}

	}

	public class AnalyzeResumeRequest
	{
		public string? ResumeFile { get; set; }
		public string? FileName { get; set; }
		public string? JobDescription { get; set; }

		public Byte[]? ResumeFileBytes { get; set; }
	}
	public class AnalyzeResumeResponse
	{
		public string? SuccessMessage { get; set; }
		public string? ErrorMessage { get; set; }
		public string? ResumeText { get; set; }
	}
}
