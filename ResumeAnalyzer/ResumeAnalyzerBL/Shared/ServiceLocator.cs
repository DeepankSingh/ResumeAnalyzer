using ResumeAnalyzerBL.Shared;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using ResumeAnalyzerBL.Contracts.Responses;


namespace ResumeAnalyzerBL.Shared
{
	public class ServiceLocator
	{

		private readonly IServiceProvider _serviceProvider;

		public ServiceLocator(IServiceProvider serviceProvider)
		{
			_serviceProvider = serviceProvider;

		}

	public async Task<BaseResponse> Execute(BaseRequest baseRequest)
		{
			try
			{
				Type classType = Type.GetType(baseRequest.BehaviorType);
				using var scope = _serviceProvider.CreateScope();
				BaseBehaviour instance = (BaseBehaviour)scope.ServiceProvider.GetRequiredService(classType);
				BaseResponse baseResponseObj = await instance.Execute(baseRequest);
				return baseResponseObj;
			}
			catch (Exception ex)
			{
				//any exception which occurs in Data Access Layer or in Business Logic Layer
				//will be caught here and a generic error message will be returned to the client. 

				ResumeResponseBL masterDataResponseBl = new ResumeResponseBL{
					BehaviorErrorMessage = "Some error occured.",
					BehaviorFailed = true

				};
				return masterDataResponseBl;


			}

		}

	}
}
