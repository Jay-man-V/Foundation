//-----------------------------------------------------------------------
// <copyright file="RunTimeEnvironmentSettingsTests.cs" company="JDV Software Ltd">
//     Copyright (c) JDV Software Ltd. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

using System.Security.Principal;

using Foundation.Interfaces;
using Foundation.Services.Application;

using Foundation.Tests.Unit.BaseClasses;

namespace Foundation.Tests.Unit.Foundation.Services.Application
{
    /// <summary>
    /// UnitTests for RunTimeEnvironmentSettings
    /// </summary>
    [TestFixture]
    public class RunTimeEnvironmentSettingsTests : UnitTestBase
    {
        [TestCase]
        public void Test_Properties()
        {
            IRunTimeEnvironmentSettings service = new RunTimeEnvironmentSettings();
            Assert.That(service, Is.Not.EqualTo(null));

            String[] arguments = service.Arguments;
            Assert.That(arguments, Is.Not.EqualTo(null));

            service.RootLogId = new LogId(123);
            Assert.That(service.RootLogId, Is.Not.EqualTo(null));
            Assert.That(service.RootLogId, Is.EqualTo(new LogId(123)));

            String standardCountryCode = service.StandardCountryCode;
            Assert.That(standardCountryCode, Is.Not.EqualTo(null));
            Assert.That(standardCountryCode, Is.EqualTo("GB"));

            String userName = service.UserName;
            Assert.That(userName, Is.Not.EqualTo(null));
            Assert.That(userName, Is.EqualTo(Environment.UserName));

            String userDomainName = service.UserDomainName;
            Assert.That(userDomainName, Is.Not.EqualTo(null));
            Assert.That(userDomainName, Is.EqualTo(Environment.UserDomainName));

            String userLogonName = service.UserFullLogonName;
            Assert.That(userLogonName, Is.Not.EqualTo(null));
            Assert.That(userLogonName, Is.EqualTo($@"{Environment.UserDomainName}\{Environment.UserName}"));

            String machineName = service.MachineName;
            Assert.That(machineName, Is.Not.EqualTo(null));
            Assert.That(machineName, Is.EqualTo(Environment.MachineName));

            String securityIdentifier = service.SecurityIdentifier;
            Assert.That(securityIdentifier, Is.Not.EqualTo(null));
            Assert.That(securityIdentifier, Is.EqualTo(WindowsIdentity.GetCurrent().User!.Value));
        }
    }
}
