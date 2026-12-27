//-----------------------------------------------------------------------
// <copyright file="ApplicationUserSettingViewModelTests.cs" company="JDV Software Ltd">
//     Copyright (c) JDV Software Ltd. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

using NSubstitute;

using Foundation.Interfaces;
using Foundation.Models.Core;
using Foundation.ViewModels.Core;

using Foundation.Tests.Unit.Foundation.ViewModels.BaseClasses;

namespace Foundation.Tests.Unit.Foundation.ViewModels.CoreTests
{
    /// <summary>
    /// Summary description for ApplicationUserSettingViewModelTests
    /// </summary>
    [TestFixture]
    public class ApplicationUserSettingViewModelTests : GenericDataGridViewModelTests<IApplicationUserSetting, IApplicationUserSettingViewModel, IApplicationUserSettingProcess>
    {
        protected override Boolean ExpectedAction1Enabled => true;

        private IApplicationProcess? ApplicationProcess { get; set; }

        protected override IApplicationUserSettingProcess CreateBusinessProcess()
        {
            ApplicationProcess = Substitute.For<IApplicationProcess>();

            IApplicationUserSettingProcess process = Substitute.For<IApplicationUserSettingProcess>();

            return process;
        }

        protected override IApplicationUserSetting CreateBlankModel(Int32 entityId)
        {
            IApplicationUserSetting retVal = new ApplicationUserSetting();

            retVal.Id = new EntityId(entityId);

            return retVal;
        }

        protected override IApplicationUserSetting CreateModel(Int32 entityId)
        {
            IApplicationUserSetting retVal = base.CreateModel(entityId);

            retVal.Key = Guid.NewGuid().ToString();
            retVal.Value = Guid.NewGuid().ToString();

            return retVal;
        }

        protected override IApplicationUserSettingViewModel CreateViewModel(IDateTimeService dateTimeService)
        {
            IApplicationUserSettingViewModel viewModel = new ApplicationUserSettingViewModel(CoreInstance, RunTimeEnvironmentSettings, dateTimeService, WpfApplicationObjects, FileApi, BusinessProcess, ApplicationProcess!);

            return viewModel;
        }

        protected override void SetupForRefreshData()
        {
            base.SetupForRefreshData();

            List<IApplication> applications =
            [
                Substitute.For<IApplication>(),
                Substitute.For<IApplication>(),
            ];
            ApplicationProcess!.GetAll().Returns(applications);

            List<IApplicationUserSetting> filteredData = [];
            BusinessProcess.ApplyFilter(Arg.Any<List<IApplicationUserSetting>>(), Arg.Any<IApplication>(), Arg.Any<IUserProfile>()).Returns(filteredData);
        }

        protected override Object CreateModelForDropDown1()
        {
            return Substitute.For<IApplication>();
        }

        protected override Object CreateModelForDropDown2()
        {
            return Substitute.For<IUserProfile>();
        }
    }
}
