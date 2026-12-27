//-----------------------------------------------------------------------
// <copyright file="ApplicationUserSettingViewModel.cs" company="JDV Software Ltd">
//     Copyright (c) JDV Software Ltd. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

using System.Diagnostics;

using Foundation.Common;
using Foundation.Interfaces;

namespace Foundation.ViewModels.Core
{
    /// <summary>
    /// The User Interface interaction logic for Application User Setting maintenance
    /// </summary>
    /// <seealso cref="GenericDataGridViewModel{IApplicationUserSetting}" />
    [DependencyInjectionTransient]
    public class ApplicationUserSettingViewModel : GenericDataGridViewModel<IApplicationUserSetting>, IApplicationUserSettingViewModel
    {
        /// <summary>
        /// Initialises a new instance of the <see cref="ApplicationUserSettingViewModel"/> class.
        /// </summary>
        /// <param name="core">The Foundation Core service.</param>
        /// <param name="runTimeEnvironmentSettings">The runtime environment settings.</param>
        /// <param name="dateTimeService">The date time service.</param>
        /// <param name="wpfApplicationObjects">The wpf application objects collection.</param>
        /// <param name="fileApi">The file service.</param>
        /// <param name="applicationUserSettingProcess">The application user setting process</param>
        /// <param name="applicationProcess">The application process.</param>
        public ApplicationUserSettingViewModel
        (
            ICore core,
            IRunTimeEnvironmentSettings runTimeEnvironmentSettings,
            IDateTimeService dateTimeService,
            IWpfApplicationObjects wpfApplicationObjects,
            IFileApi fileApi,
            IApplicationUserSettingProcess applicationUserSettingProcess,
            IApplicationProcess applicationProcess
        ) :
            base
            (
                core,
                runTimeEnvironmentSettings,
                dateTimeService,
                wpfApplicationObjects,
                fileApi,
                applicationUserSettingProcess
            )
        {
            LoggingHelpers.TraceCallEnter(core, runTimeEnvironmentSettings, dateTimeService, wpfApplicationObjects, fileApi, applicationUserSettingProcess, applicationProcess);

            ApplicationUserSettingProcess = applicationUserSettingProcess;
            ApplicationProcess = applicationProcess;

            AllApplicationUserSettings = [];

            // Enable loading of a group of values
            Action1CommandEnabled = true;

            LoggingHelpers.TraceCallReturn();
        }

        /// <summary>
        /// Gets the application user setting process
        /// </summary>
        /// <value>
        /// The application user setting process.
        /// </value>
        private IApplicationUserSettingProcess ApplicationUserSettingProcess { get; }

        /// <summary>
        /// Gets the application process
        /// </summary>
        /// <value>
        /// The application process.
        /// </value>
        private IApplicationProcess ApplicationProcess { get; }

        /// <summary>
        /// Gets or sets all application configurations.
        /// </summary>
        /// <value>
        /// All application configurations.
        /// </value>
        private List<IApplicationUserSetting> AllApplicationUserSettings { get; set; }

        /// <inheritdoc cref="Initialise()"/>
        public override void Initialise()
        {
            LoggingHelpers.TraceCallEnter();

            List<IApplication> applications = ApplicationProcess.GetAll();
            ApplicationProcess.AddFilterOptionsAdditional(applications);
            Filter1DataSource = applications;
            Filter1SelectedItem = applications[0];

            List<IUserProfile> userProfiles = UserProfileProcess.GetAll();
            UserProfileProcess.AddFilterOptionsAdditional(userProfiles);
            Filter2DataSource = userProfiles;
            Filter2SelectedItem = userProfiles[0];

            base.Initialise();

            LoggingHelpers.TraceCallReturn();
        }

        /// <inheritdoc cref="RefreshData()"/>
        protected override List<IApplicationUserSetting> RefreshData()
        {
            LoggingHelpers.TraceCallEnter();

            AllApplicationUserSettings = base.RefreshData();

            LoggingHelpers.TraceCallReturn(AllApplicationUserSettings);

            return AllApplicationUserSettings;
        }

        /// <inheritdoc cref="ApplyFilter1(Object)"/>
        protected override void ApplyFilter1(Object? selectedFilter)
        {
            LoggingHelpers.TraceCallEnter(selectedFilter);

            if(selectedFilter is IApplication application &&
               Filter2SelectedItem is IUserProfile userProfile)
            {
                List<IApplicationUserSetting> filteredData = ApplicationUserSettingProcess.ApplyFilter(AllApplicationUserSettings, application, userProfile);

                GridDataSource = filteredData;
            }

            LoggingHelpers.TraceCallReturn();
        }

        /// <inheritdoc cref="ApplyFilter2(Object)"/>
        protected override void ApplyFilter2(Object? selectedFilter)
        {
            LoggingHelpers.TraceCallEnter(selectedFilter);

            if (Filter1SelectedItem is IApplication application &&
                selectedFilter is IUserProfile userProfile)
            {
                List<IApplicationUserSetting> filteredData = ApplicationUserSettingProcess.ApplyFilter(AllApplicationUserSettings, application, userProfile);

                GridDataSource = filteredData;
            }

            LoggingHelpers.TraceCallReturn();
        }

        /// <inheritdoc cref="ExecuteAction1()"/>
        protected override void ExecuteAction1()
        {
            Debug.WriteLine("ExecuteAction1");
        }
    }
}
