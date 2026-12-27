//-----------------------------------------------------------------------
// <copyright file="ApplicationUserSettingRepository.cs" company="JDV Software Ltd">
//     Copyright (c) JDV Software Ltd. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

using System.Data;

using Foundation.Common;
using Foundation.DataAccess.Database;
using Foundation.Interfaces;

using FDC = Foundation.Resources.Constants.DataColumns;

namespace Foundation.Repository.Core
{
    /// <summary>
    /// Defines the Application User Setting Repository class
    /// </summary>
    /// <see cref="IApplicationUserSetting" />
    [DependencyInjectionTransient]
    public class ApplicationUserSettingRepository : FoundationModelRepository<IApplicationUserSetting>, IApplicationUserSettingRepository
    {
        /// <summary>
        /// Initialises a new instance of the <see cref="ApplicationUserSettingRepository"/> class.
        /// </summary>
        /// <param name="core">The Foundation Core service.</param>
        /// <param name="runTimeEnvironmentSettings">The run time environment settings.</param>
        /// <param name="systemConfigurationService">The system configuration service.</param>
        /// <param name="coreDataProvider">The core data provider.</param>
        /// <param name="dateTimeService">The date/time service.</param>
        public ApplicationUserSettingRepository
        (
            ICore core,
            IRunTimeEnvironmentSettings runTimeEnvironmentSettings,
            ISystemConfigurationService systemConfigurationService,
            ICoreDataProvider coreDataProvider,
            IDateTimeService dateTimeService
        ) :
            base
            (
                core,
                runTimeEnvironmentSettings,
                systemConfigurationService,
                coreDataProvider,
                dateTimeService
            )
        {
            LoggingHelpers.TraceCallEnter(core, runTimeEnvironmentSettings, systemConfigurationService, coreDataProvider, dateTimeService);

            LoggingHelpers.TraceCallReturn();
        }

        /// <inheritdoc cref="FoundationModelRepository{TModel}.EntityKey"/>
        protected override String EntityKey => FDC.ApplicationUserSetting.Key;

        /// <inheritdoc cref="FoundationModelRepository{TModel}.EntityName"/>
        protected override String EntityName => FDC.ApplicationUserSetting.EntityName;

        /// <inheritdoc cref="FoundationModelRepository{TModel}.TableName"/>
        protected override String TableName => FDC.TableNames.ApplicationUserSetting;

        /// <inheritdoc cref="FoundationModelRepository{TModel}.HasValidityPeriodColumns"/>
        public override Boolean HasValidityPeriodColumns => false;

        /// <inheritdoc cref="IApplicationConfigurationRepository.SetValue(AppId, IUserProfile, ConfigurationScope, Boolean, String, String)"/>
        public void SetValue(AppId applicationId, IUserProfile userProfile, String key, String newValue)
        {
            LoggingHelpers.TraceCallEnter(applicationId, userProfile, key, newValue);

            String sql = GetSqlFromFile();

            DatabaseParameters databaseParameters =
            [
                FoundationDataAccess.CreateParameter($"{FDC.ApplicationUserSetting.EntityName}{FDC.ApplicationUserSetting.CreatedByUserProfileId}", userProfile.Id),
                FoundationDataAccess.CreateParameter($"{FDC.ApplicationUserSetting.EntityName}{FDC.ApplicationUserSetting.LastUpdatedByUserProfileId}", userProfile.Id),

                FoundationDataAccess.CreateParameter($"{FDC.ApplicationUserSetting.EntityName}{FDC.ApplicationUserSetting.ApplicationId}", applicationId),
                FoundationDataAccess.CreateParameter($"{FDC.ApplicationUserSetting.EntityName}{FDC.ApplicationUserSetting.Key}", key),
                FoundationDataAccess.CreateParameter($"{FDC.ApplicationUserSetting.EntityName}{FDC.ApplicationUserSetting.Value}", newValue),
            ];

            Int32 rowsAffected = FoundationDataAccess.ExecuteNonQuery(sql, CommandType.Text, databaseParameters);

            if (rowsAffected != 1)
            {
                throw new Exception();
            }

            LoggingHelpers.TraceCallReturn();
        }

        /// <inheritdoc cref="IApplicationUserSettingRepository.Get(AppId, IUserProfile, String)"/>
        public IApplicationUserSetting? Get(AppId applicationId, IUserProfile userProfile, String key)
        {
            LoggingHelpers.TraceCallEnter(applicationId, userProfile, key);

            IApplicationUserSetting? retVal = null;

            String sql = GetSqlFromFile();

            DatabaseParameters databaseParameters =
            [
                FoundationDataAccess.CreateParameter($"{FDC.ApplicationUserSetting.EntityName}{FDC.ApplicationUserSetting.Key}", key),
                FoundationDataAccess.CreateParameter($"{FDC.ApplicationUserSetting.EntityName}{FDC.ApplicationUserSetting.ApplicationId}", applicationId),
                FoundationDataAccess.CreateParameter($"{FDC.ApplicationUserSetting.EntityName}{FDC.ApplicationUserSetting.CreatedByUserProfileId}", userProfile.Id),
            ];

            using (IDataReader dataReader = FoundationDataAccess.ExecuteReader(sql, CommandType.Text, databaseParameters))
            {
                while (dataReader.Read())
                {
                    // TODO: Consider whether an exception should be thrown if more than one record is returned, as this would indicate a data integrity issue.
                    retVal = PopulateEntity<IApplicationUserSetting>(dataReader);
                    break;
                }

                dataReader.Close();
            }

            LoggingHelpers.TraceCallReturn(retVal);

            return retVal;
        }

        /// <inheritdoc cref="IApplicationUserSettingRepository.GetGroupValues(AppId, IUserProfile, String)"/>
        public List<IApplicationUserSetting> GetGroupValues(AppId applicationId, IUserProfile userProfile, String key)
        {
            LoggingHelpers.TraceCallEnter(applicationId, userProfile, key);

            List<IApplicationUserSetting> retVal = [];

            String sql = GetSqlFromFile();

            DatabaseParameters databaseParameters =
            [
                FoundationDataAccess.CreateParameter($"{FDC.ApplicationUserSetting.EntityName}{FDC.ApplicationUserSetting.Key}", key + "%"),
                FoundationDataAccess.CreateParameter($"{FDC.ApplicationUserSetting.EntityName}{FDC.ApplicationUserSetting.ApplicationId}", applicationId),
                FoundationDataAccess.CreateParameter($"{FDC.ApplicationUserSetting.EntityName}{FDC.ApplicationUserSetting.CreatedByUserProfileId}", userProfile.Id),
            ];

            using (IDataReader dataReader = FoundationDataAccess.ExecuteReader(sql, CommandType.Text, databaseParameters))
            {
                while (dataReader.Read())
                {
                    IApplicationUserSetting entity = PopulateEntity<IApplicationUserSetting>(dataReader);
                    retVal.Add(entity);
                }

                dataReader.Close();
            }

            LoggingHelpers.TraceCallReturn(retVal);

            return retVal;
        }
    }
}
