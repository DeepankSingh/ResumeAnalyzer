using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using ResumeAnalyzerBL.Contracts.Requests;
using ResumeAnalyzerBL.Contracts.Responses;
using ResumeAnalyzerBL.Shared;
using ResumeAnalyzerDAL.Behaviours;
using ResumeAnalyzerDAL.Contracts.Requests;
using System;
using System.Collections.Generic;
using System.Text;

namespace ResumeAnalyzerBL.Behaviours
{
	public class ResumeAnalysisBehaviourBL : BaseBehaviour
	{

		private readonly IResumeAnalysisInterface BehaviourObjDAL;  // Creating readonly variable of Interface
		private Mapper _ResumeDetailsMapper; //Using automapper to map the RequestBL properties to RequestDAL Properties


		public ResumeAnalysisBehaviourBL(IServiceProvider serviceProvider, IResumeAnalysisInterface resumeAnalysisInterface)
		{
			BehaviourObjDAL = resumeAnalysisInterface;
			MapperConfiguration configuration = new MapperConfiguration(cfg =>
			{
				cfg.CreateMap<ResumeRequestBL, ResumeRequestDAL>();
				cfg.CreateMap<ResumeRequestDAL, ResumeRequestBL>();
			}, NullLoggerFactory.Instance);
			_ResumeDetailsMapper = new Mapper(configuration);
		}
		public override async Task<BaseResponse> Execute(BaseRequest theRequest)
		{
			ResumeRequestBL resumeRequestBL = new ResumeRequestBL();
			ResumeResponseBL resumeResponseBL = new ResumeResponseBL();

			Dictionary<string, Func<ResumeRequestBL, Task<ResumeResponseBL>>> actionDictionary = new Dictionary<string, Func<ResumeRequestBL, Task<ResumeResponseBL>>>{

				{"analyze_resume", AnalyzeResume}
			};

			// Check if the behavior action is present in the dictionary
			if (actionDictionary.TryGetValue(theRequest.BehaviorAction, out var action))
			{
				// If present, execute the corresponding function
				resumeRequestBL = (ResumeRequestBL)theRequest;
				resumeResponseBL = await action(resumeRequestBL);
			}
			else
			{
				// Handle the case where the behavior action is not found
				Console.WriteLine($"Unknown behavior action: {theRequest.BehaviorAction}");
			}

			return resumeResponseBL;
		}


		private async Task<ResumeResponseBL> AnalyzeResume(ResumeRequestBL resumeRequestBL)
		{
			ResumeResponseBL resumeResponseBL = new ResumeResponseBL();
			ResumeRequestDAL resumeRequestDAL = new ResumeRequestDAL();

			resumeRequestDAL = _ResumeDetailsMapper.Map<ResumeRequestBL, ResumeRequestDAL>(resumeRequestBL);
			if (resumeRequestBL.ResumeFileBytes != null)
			{
				resumeResponseBL.resumeText = await BehaviourObjDAL.ExtractText(resumeRequestBL.ResumeFileBytes);
				return resumeResponseBL;
			}
			else
			{
				resumeResponseBL.ErrorMessage = "Resume file is empty.";
				return resumeResponseBL;

			}
		}
	}
}
