using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DentalSystemDomain.Common
{
    public static class AppConfig
    {
        public static string Enviroment { get => Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT"); }

        public static string DatabaseConnectionString { get => Environment.GetEnvironmentVariable("DATABASE_CONNECTION_STRING"); }

        public static string UserConnectionString { get => Environment.GetEnvironmentVariable("USERS_CONNECTION_STRING"); }

        public static string AuditConnectionString { get => Environment.GetEnvironmentVariable("AUDIT_DATABASE_STRING"); }

        public static string FileProvider { get => Environment.GetEnvironmentVariable("FILE_PROVIDER"); }

        public static string LogProvider { get => Environment.GetEnvironmentVariable("LOG_PROVIDER"); }

        public static string AzureBlobStorageKey { get => Environment.GetEnvironmentVariable("AZURE_STORAGE_ACCOUNT_ACCESS_KEY"); }

        public static string AzureFilesContainer { get => Environment.GetEnvironmentVariable("AZURE_FILES_CONTAINER"); }

        public static string MailJetApiKeyPublic { get => Environment.GetEnvironmentVariable("MJ_APIKEY_PUBLIC"); }

        public static string MailJetApiKeyPrivate { get => Environment.GetEnvironmentVariable("MJ_APIKEY_PRIVATE"); }

        public static string MailSender { get => Environment.GetEnvironmentVariable("MAIL_SENDER"); }
    }
}
