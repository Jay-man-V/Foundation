//-----------------------------------------------------------------------
// <copyright file="ApplicationUserSettingProcess.cs" company="JDV Software Ltd">
//     Copyright (c) JDV Software Ltd. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

using Foundation.Common;
using Foundation.Interfaces;

using FDC = Foundation.Resources.Constants.DataColumns;

namespace Foundation.BusinessProcess.Core
{
    /// <summary>
    /// The Application User Setting Business Process
    /// </summary>
    [DependencyInjectionTransient]
    public class ApplicationUserSettingProcess : CommonBusinessProcess<IApplicationUserSetting, IApplicationUserSettingRepository>, IApplicationUserSettingProcess
    {
        /// <summary>
        /// Initialises a new instance of the <see cref="ApplicationUserSettingProcess" /> class.
        /// </summary>
        /// <param name="core">The Foundation Core service</param>
        /// <param name="runTimeEnvironmentSettings">The runtime environment settings</param>
        /// <param name="dateTimeService">The date time service</param>
        /// <param name="loggingService">The logging service</param>
        /// <param name="repository">The data access</param>
        /// <param name="statusRepository">The status data access</param>
        /// <param name="userProfileRepository">The user profile data access</param>
        /// <param name="applicationProcess">The application process</param>
        /// <param name="userProfileProcess">The user profile process</param>
        /// <param name="reportGenerator">The report generator service</param>
        public ApplicationUserSettingProcess
        (
            ICore core,
            IRunTimeEnvironmentSettings runTimeEnvironmentSettings,
            IDateTimeService dateTimeService,
            ILoggingService loggingService,
            IApplicationUserSettingRepository repository,
            IStatusRepository statusRepository,
            IUserProfileRepository userProfileRepository,
            IReportGenerator reportGenerator,
            IApplicationProcess applicationProcess,
            IUserProfileProcess userProfileProcess
        )
            : base
            (
                core,
                runTimeEnvironmentSettings,
                dateTimeService,
                loggingService,
                repository,
                statusRepository,
                userProfileRepository,
                reportGenerator
            )
        {
            LoggingHelpers.TraceCallEnter(core, runTimeEnvironmentSettings, dateTimeService, loggingService, repository, statusRepository, userProfileRepository, reportGenerator, applicationProcess, userProfileProcess);

            ApplicationProcess = applicationProcess;
            UserProfileProcess = userProfileProcess;

            LoggingHelpers.TraceCallReturn();
        }

        /// <summary>
        /// Gets the application process.
        /// </summary>
        /// <value>
        /// The application process.
        /// </value>
        private IApplicationProcess ApplicationProcess { get; }

        /// <summary>
        /// Gets the user profile process.
        /// </summary>
        /// <value>
        /// The user profile process.
        /// </value>
        private IUserProfileProcess UserProfileProcess { get; }

        /// <inheritdoc cref="ICommonBusinessProcess.ScreenTitle"/>
        public override String ScreenTitle => "Application User Settings";

        /// <inheritdoc cref="ICommonBusinessProcess.StatusBarText"/>
        public override String StatusBarText => "Number of Application User Settings:";


        /// <inheritdoc cref="ICommonBusinessProcess.HasOptionalDropDownParameter1"/>
        public override Boolean HasOptionalDropDownParameter1 => true;

        /// <inheritdoc cref="ICommonBusinessProcess.Filter1Name"/>
        public override String Filter1Name => "Application Name:";

        /// <inheritdoc cref="ICommonBusinessProcess.Filter1DisplayMemberPath"/>
        public override String Filter1DisplayMemberPath => ApplicationProcess.ComboBoxDisplayMember;

        /// <inheritdoc cref="ICommonBusinessProcess.Filter1SelectedValuePath"/>
        public override String Filter1SelectedValuePath => ApplicationProcess.ComboBoxValueMember;


        /// <inheritdoc cref="ICommonBusinessProcess.HasOptionalDropDownParameter2"/>
        public override Boolean HasOptionalDropDownParameter2 => true;

        /// <inheritdoc cref="ICommonBusinessProcess.Filter2Name"/>
        public override String Filter2Name => "User:"; 

        /// <inheritdoc cref="ICommonBusinessProcess.Filter2DisplayMemberPath"/>
        public override String Filter2DisplayMemberPath => UserProfileProcess.ComboBoxDisplayMember;

        /// <inheritdoc cref="ICommonBusinessProcess.Filter2SelectedValuePath"/>
        public override String Filter2SelectedValuePath => UserProfileProcess.ComboBoxValueMember;


        /// <inheritdoc cref="ICommonBusinessProcess.ComboBoxDisplayMember" />
        public override String ComboBoxDisplayMember => FDC.ApplicationUserSetting.Key;

        /// <inheritdoc cref="ICommonBusinessProcess.GetColumnDefinitions()" />
        public override List<IGridColumnDefinition> GetColumnDefinitions()
        {
            LoggingHelpers.TraceCallEnter();

            List<IGridColumnDefinition> retVal = GetStandardEntityColumnDefinitions();
            IGridColumnDefinition gridColumnDefinition;

            gridColumnDefinition = new GridColumnDefinition(150, FDC.ApplicationUserSetting.ApplicationId, "Application", typeof(String))
            {
                TextAlignment = TextAlignment.Centre,
                DataSource = ApplicationProcess.GetAll(excludeDeleted: false),
                ValueMember = ApplicationProcess.ComboBoxValueMember,
                DisplayMember = ApplicationProcess.ComboBoxDisplayMember,
            };
            retVal.Add(gridColumnDefinition);

            gridColumnDefinition = new GridColumnDefinition(300, FDC.ApplicationUserSetting.Key, "Key", typeof(String));
            retVal.Add(gridColumnDefinition);

            gridColumnDefinition = new GridColumnDefinition(500, FDC.ApplicationUserSetting.Value, "Value", typeof(String));
            retVal.Add(gridColumnDefinition);

            LoggingHelpers.TraceCallReturn(retVal);

            return retVal;
        }

        /// <inheritdoc cref="IApplicationUserSettingProcess.ApplyFilter(List{IApplicationUserSetting}, IApplication?, IUserProfile?)"/>
        public List<IApplicationUserSetting> ApplyFilter(List<IApplicationUserSetting> applicationUserSettings, IApplication? application, IUserProfile? userProfile)
        {
            LoggingHelpers.TraceCallEnter(applicationUserSettings, application, userProfile);

            List<IApplicationUserSetting> retVal = applicationUserSettings;

            if (application != null)
            {
                retVal = retVal.Where(ac => (ac.ApplicationId == application.Id) ||                         // Matching Application
                                            (application.Id == ApplicationProcess.AllId) ||                 // All records
                                            (application.Id == ApplicationProcess.NoneId &&
                                             ac.ApplicationId == ApplicationProcess.NullId)                 // No Application
                ).ToList();
            }

            if (userProfile != null)
            {
                retVal = retVal.Where(ac => (ac.CreatedByUserProfileId == userProfile.Id) ||                // Matching User
                                            (userProfile.Id == UserProfileProcess.AllId) ||                 // All records
                                            (userProfile.Id == UserProfileProcess.NoneId &&
                                             ac.CreatedByUserProfileId == UserProfileProcess.NullId)        // No User
                ).ToList();
            }

            LoggingHelpers.TraceCallReturn(retVal);

            return retVal;
        }

        /// <inheritdoc cref="IApplicationUserSettingProcess.Get(String)" />
        public IApplicationUserSetting? Get(String key)
        {
            LoggingHelpers.TraceCallEnter(key);

            IApplicationUserSetting? retVal = EntityRepository.Get(key);

            LoggingHelpers.TraceCallReturn(retVal);

            return retVal;
        }
    }
}
