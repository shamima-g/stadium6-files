using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using Twenty57.Stadium.Core.Extensions;
using Twenty57.Stadium.Core.Helpers;
using Twenty57.Stadium.WebApp.Spa.Administration.Interfaces;
using Twenty57.Stadium.WebApp.Spa.Core;
using Twenty57.Stadium.WebApp.Spa.Core.Entities.FileTokens;
using Twenty57.Stadium.WebApp.Spa.Core.Interfaces;
using Twenty57.Stadium.WebApp.Spa.Core.Services.Configuration;
using Twenty57.Stadium.WebApp.Spa.Core.Services.WebService;
using Twenty57.Stadium.WebApp.Spa.Template.Services.Authorization;
using Twenty57.Stadium.WebApp.Spa.Template.Services.DebugLogger;

namespace Twenty57.Stadium.WebApp.Spa.Template.Areas.Documents.Controllers.Pages
{
	[ApiController]
	[Authorize(Policies.RolesAccess)]
	[Area("Documents")]
	
	[Route("api/[area]/Pages/[controller]/[action]")]
	public class StartPageController : ControllerBase
	{
		private readonly Config config;
		private readonly IValueResolver valueResolver;
		private readonly IUserService userService;
		private readonly ISettingStore settingStore;
		private readonly IConnectorsService connectorsService;
		private readonly IDatabase database;
		private readonly IWebService webService;
		private readonly IFilesService filesService;
		private readonly ICodeInterpreter codeInterpreter;
		private readonly IHubContext<DebugLoggerHub, IDebugLoggerClient> debugLoggerHubContext;

		public StartPageController(
			IOptionsSnapshot<Config> configOptions,
			IHubContext<DebugLoggerHub, IDebugLoggerClient> debugLoggerHubContext,
			IValueResolver valueResolver,
			IUserService userService,
			ISettingStore settingStore,
			IConnectorsService connectorsService,
			IDatabase database,
			IWebService webService,
			IFilesService filesService,
			ICodeInterpreter codeInterpreter
		)
		{
			this.config = configOptions.Value;
			this.valueResolver = valueResolver;
			this.userService = userService;
			this.settingStore = settingStore;
			this.connectorsService = connectorsService;
			this.database = database;
			this.webService = webService;
			this.filesService = filesService;
			this.codeInterpreter = codeInterpreter;
			this.debugLoggerHubContext = debugLoggerHubContext;
		}

		


[HttpPost]
[Authorize(Policies.UserExistsAccess)]
public async Task<IActionResult> StartPage_46Load_46AdventureWorks2019_95Query(object parameters)
{
	string logGroupId = null;
	IDebugLoggerClient debugLogger = null;
	if (AppSettingsHelper.GetInstance().AppSettings.Config.Debug)
	{
		logGroupId = this.valueResolver.ResolveParameter<System.String>((JObject)parameters, "logGroupId", resolveFileTokenValue: true);
		string connectionId = this.valueResolver.ResolveParameter<System.String>((JObject)parameters, "connectionId", resolveFileTokenValue: true);
		if (connectionId != null)
			debugLogger = this.debugLoggerHubContext.Clients.Client(connectionId);
	}

	object resultsContainer;

	try
	{
		var dbProviderFactory = DbProviderFactories.GetFactory("Microsoft.Data.SqlClient");


string commandText = @"SELECT top 100 BusinessEntityID
      ,PersonType
      ,NameStyle
      ,Title
      ,FirstName
      ,MiddleName
      ,LastName
      ,Suffix
      ,EmailPromotion
      ,AdditionalContactInfo
      ,Demographics
      ,rowguid
      ,ModifiedDate
  FROM Person.Person;
";
int commandTimeout = 0;

if (debugLogger != null)
	this.database.EnableDebugLogger(debugLogger);

IQueryResult queryResult;
try
{
	
queryResult = await this.database.ExecuteQuery(
					dbProviderFactory.CreateConnection(),
					this.connectorsService.GetConnectionString("181067a4-57de-445a-bff9-889ff94c64fc"),
					commandText,
					CommandType.Text,
					commandTimeout,
					new DbParameter[] {  },
					logGroupId
				);

}
catch (Exception exception)
{
	throw new Exception("The query AdventureWorks2019.Query caused an error", exception);
}

resultsContainer = new {
	results = queryResult.ResultSet.Select(row => new Dictionary<string, object>()
{
	{ "BusinessEntityID", row[0] },
{ "PersonType", row[1] },
{ "NameStyle", row[2] },
{ "Title", row[3] },
{ "FirstName", row[4] },
{ "MiddleName", row[5] },
{ "LastName", row[6] },
{ "Suffix", row[7] },
{ "EmailPromotion", row[8] },
{ "AdditionalContactInfo", row[9] },
{ "Demographics", row[10] },
{ "rowguid", row[11] },
{ "ModifiedDate", row[12] }
})
};

		string resultsJson = JsonConvert.SerializeObject(resultsContainer);
		int resultsSizeInBytes = System.Text.Encoding.UTF8.GetByteCount(resultsJson);

		var webConfigHelper = WebConfigHelper.GetInstance();
		uint maxFileUploadSizeInBytes = webConfigHelper.GetMaxAllowedContentLength();

		if (resultsSizeInBytes > maxFileUploadSizeInBytes)
		{
			string sizeLimitErrorMessage = $"The amount of data to be transferred exceeds the allowed limit of {maxFileUploadSizeInBytes / 1024} KB. Current result set size: {resultsSizeInBytes / 1024} KB";
			Twenty57.Stadium.Core.Log.Instance.Warning(sizeLimitErrorMessage);

			if (debugLogger != null)
				await debugLogger.Error(logGroupId, sizeLimitErrorMessage);

			return Problem(
				statusCode: (int)System.Net.HttpStatusCode.RequestEntityTooLarge,
				title: "Payload Too Large"
			);
		}
	}
	catch (Exception exception)
	{
		if (debugLogger != null)
			await debugLogger.Error(logGroupId, $"Error: {exception.GetDisplayMessage(": ")}");

		throw;
	}

	return Ok(resultsContainer);
}

	}
}
