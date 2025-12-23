using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QualtricsOfflineSurvey
{
    public static class AppConfig
    {
        public static string ApiToken => System.Configuration.ConfigurationManager.AppSettings["API_KEY"] ?? "";
        public static string SurveyId => System.Configuration.ConfigurationManager.AppSettings["SURVEY_ID"] ?? "";
        public static string DataCenter => System.Configuration.ConfigurationManager.AppSettings["DATA_CENTER"] ?? "";

        public static string ProgramName = AppDomain.CurrentDomain.FriendlyName;

        public static string ExecutableDirectory = AppContext.BaseDirectory;

        public static string LogPath = Path.Combine(ExecutableDirectory,$"{AppConfig.ProgramName}.log");
        public static void Initialize()
        {
            if (ApiToken == null || SurveyId == null || DataCenter == null)
                throw new Exception("Please provide an API key, survey ID, and data center in the app.config file.");
            if(ApiToken == null || ApiToken == "")
                throw new Exception("API_KEY is missing or empty in app.config.");
            if (SurveyId == null || SurveyId == "")
                throw new Exception("SURVEY_ID is missing or empty in app.config.");
            if (DataCenter == null || DataCenter == "")
                throw new Exception("DATA_CENTER is missing or empty in app.config.");
        }
    }

}
