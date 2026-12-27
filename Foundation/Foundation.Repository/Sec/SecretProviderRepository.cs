//-----------------------------------------------------------------------
// <copyright file="SecretProviderRepository.cs" company="JDV Software Ltd">
//     Copyright (c) JDV Software Ltd. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

using Foundation.Common;
using Foundation.Interfaces;

namespace Foundation.Repository.Sec
{
    /// <summary>
    /// Defines the Secret Provider Repository class
    /// </summary>
    /// <see cref="ISecretProviderRepository" />
    [DependencyInjectionTransient]
    public class SecretProviderRepository : ISecretProviderRepository, IDisposable
    {
        /// <summary>
        /// Initialises a new instance of the <see cref="RoleRepository"/> class.
        /// </summary>
        /// <param name="core">The Foundation Core service.</param>
        /// <param name="runTimeEnvironmentSettings">The run time environment settings.</param>
        /// <param name="systemConfigurationService">The system configuration service.</param>
        /// <param name="dateTimeService">The date/time service.</param>
        /// <param name="secretDataProvider">The secret data provider.</param>
        public SecretProviderRepository
        (
            ICore core,
            IRunTimeEnvironmentSettings runTimeEnvironmentSettings,
            ISystemConfigurationService systemConfigurationService,
            IDateTimeService dateTimeService,
            ISecretDataProvider secretDataProvider
        )
        {
            LoggingHelpers.TraceCallEnter(core, runTimeEnvironmentSettings, systemConfigurationService, dateTimeService, secretDataProvider);

            Core = core;
            RunTimeEnvironmentSettings = runTimeEnvironmentSettings;
            SystemConfigurationService = systemConfigurationService;
            DateTimeService = dateTimeService;
            SecretDataProvider = secretDataProvider;

            LoggingHelpers.TraceCallReturn();
        }

        private ICore Core { get; }
        private IRunTimeEnvironmentSettings RunTimeEnvironmentSettings { get; }
        private ISystemConfigurationService SystemConfigurationService { get; }
        private IDateTimeService DateTimeService { get; }
        private ISecretDataProvider SecretDataProvider { get; }

        /// <inheritdoc cref="IDisposable.Dispose()"/>
        public void Dispose()
        {
            // TODO release managed resources here
        }

        /// <inheritdoc cref="ISecretProviderRepository.GetSecretString(AppId, String)"/>
        public String GetSecretString(AppId applicationId, String secretName)
        {
            LoggingHelpers.TraceCallEnter(applicationId, secretName);

            String retVal = "<Not implemented>";

            LoggingHelpers.TraceCallReturn($"{nameof(retVal)} not logged");

            return retVal;
        }

        /// <inheritdoc cref="ISecretProviderRepository.GetSecretBytes(AppId, String)"/>
        public Byte[] GetSecretBytes(AppId applicationId, String secretName)
        {
            LoggingHelpers.TraceCallEnter(applicationId, secretName);

            Byte[] retVal = [0];

            LoggingHelpers.TraceCallReturn($"{nameof(retVal)} not logged");

            return retVal;
        }
    }
}
