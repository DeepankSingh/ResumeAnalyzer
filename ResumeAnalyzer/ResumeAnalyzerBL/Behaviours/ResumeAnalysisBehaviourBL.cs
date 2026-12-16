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

				cfg.CreateMap<ResumeAnalyzerDAL.Contracts.Responses.ResumeSections, ResumeAnalyzerBL.Contracts.Responses.ResumeSections>();

				cfg.CreateMap<ResumeAnalyzerDAL.Contracts.Responses.JobDescriptionSections,ResumeAnalyzerBL.Contracts.Responses.JobDescriptionSections>();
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


			if (resumeRequestBL.ResumeFileBytes == null || resumeRequestBL.ResumeFileBytes.Length == 0)
			{
				resumeResponseBL.ErrorMessage = "Resume file is empty.";
				return resumeResponseBL;
			}

			if (string.IsNullOrWhiteSpace(resumeRequestBL.JobDescription))
			{
				resumeResponseBL.ErrorMessage = "Job description is empty.";
				return resumeResponseBL;
			}

			// Step 1: Extract raw text from Resume PDF
			string resumeText = await BehaviourObjDAL.ExtractText(resumeRequestBL.ResumeFileBytes);

			// Step 2: Extract Resume Sections
			ResumeAnalyzerDAL.Contracts.Responses.ResumeSections resumeSectionsDAL = BehaviourObjDAL.ExtractResumeSections(resumeText);

			ResumeAnalyzerDAL.Contracts.Responses.JobDescriptionSections jdSectionsDAL = BehaviourObjDAL.ExtractJDSections(resumeRequestBL.JobDescription);

			// Step 4: Assign extracted data to response
			resumeResponseBL.resumeText = resumeText;
			resumeResponseBL.ResumeSections = _ResumeDetailsMapper.Map<ResumeAnalyzerBL.Contracts.Responses.ResumeSections>(resumeSectionsDAL);

			resumeResponseBL.JDSections = _ResumeDetailsMapper.Map<ResumeAnalyzerBL.Contracts.Responses.JobDescriptionSections>(jdSectionsDAL);

			resumeResponseBL.SuccessMessage = "Resume and Job Description sections extracted successfully.";

			return resumeResponseBL;
		}
	}
}
