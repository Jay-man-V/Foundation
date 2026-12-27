//-----------------------------------------------------------------------
// <copyright file="GetTests.cs" company="JDV Software Ltd">
//     Copyright (c) JDV Software Ltd. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

using NSubstitute;

using Foundation.Core;
using Foundation.Interfaces;
using Foundation.Models.Core;
using Foundation.Services.Application;

using Foundation.Tests.Unit.BaseClasses;

namespace Foundation.Tests.Unit.Foundation.Services.Application.ApplicationConfigurationServiceTests
{
    /// <summary>
    /// Summary description for ApplicationConfigurationServiceTests
    /// </summary>
    [TestFixture]
    public class GetSecretValueTests : UnitTestBase
    {
        private IApplicationConfigurationService? TheService { get; set; }
        private IApplicationConfigurationRepository? TheRepository { get; set; }
        private ISecretProviderService SecretProviderService { get; set; }
        private IEncryptionService EncryptionService { get; set; }
        private IUserProfile UserProfile { get; set; }

        private AppId ApplicationId => new AppId(0);

        public override void TestInitialise()
        {
            base.TestInitialise();

            UserProfile = Substitute.For<IUserProfile>();

            ICore core = Substitute.For<ICore>();
            core.ApplicationId.Returns(ApplicationId);
            core.CurrentLoggedOnUser.Returns(new CurrentUser(UserProfile));

            TheRepository = Substitute.For<IApplicationConfigurationRepository>();
            SecretProviderService = Substitute.For<ISecretProviderService>();
            EncryptionService = Substitute.For<IEncryptionService>();

            TheService = new ApplicationConfigurationService(core, TheRepository, SecretProviderService, EncryptionService);
        }

        public override void TestCleanup()
        {
            TheRepository!.Dispose();
            TheRepository = null;

            TheService = null;

            base.TestCleanup();
        }

        [TestCase]
        public void Test_GetValue_NoValue_Exception()
        {
            const String key = "value";
            const IApplicationConfiguration? expectedValueFromDatabase = null;

            String errorMessage = $"Configuration value with Key '{key}' for application id '{ApplicationId.TheAppId}' not found. Null value retrieved from database.";
            NullValueException actualException = Assert.Throws<NullValueException>(() =>
            {
                TheRepository!.Get(Arg.Any<AppId>(), Arg.Any<IUserProfile>(), key).Returns(expectedValueFromDatabase);
                TheService!.Get<String>(ApplicationId, UserProfile, key);
            });

            Assert.That(actualException, Is.Not.EqualTo(null));
            Assert.That(actualException.Message, Is.EqualTo(errorMessage));
        }

        [TestCase]
        public void Test_GetValue_Null_Exception()
        {
            const String key = "value";
            IApplicationConfiguration expectedValueFromDatabase = new ApplicationConfiguration();

            String errorMessage = $"Configuration value with Key '{key}' for application id '{ApplicationId.TheAppId}' is null. Null value retrieved from database.";
            NullValueException actualException = Assert.Throws<NullValueException>(() =>
            {
                TheRepository!.Get(Arg.Any<AppId>(), Arg.Any<IUserProfile>(), key).Returns(expectedValueFromDatabase);
                TheService!.Get<String>(ApplicationId, UserProfile, key);
            });

            Assert.That(actualException, Is.Not.EqualTo(null));
            Assert.That(actualException.Message, Is.EqualTo(errorMessage));
        }

        [TestCase]
        public void Test_GetValue_Empty_Exception()
        {
            const String key = "value";
            IApplicationConfiguration expectedValueFromDatabase = new ApplicationConfiguration {Value = String.Empty};

            String errorMessage = $"Configuration value with Key '{key}' for application id '{ApplicationId.TheAppId}' could not be read as a string.";
            NullValueException actualException = Assert.Throws<NullValueException>(() =>
            {
                TheRepository!.Get(Arg.Any<AppId>(), Arg.Any<IUserProfile>(), key).Returns(expectedValueFromDatabase);
                TheService!.Get<String>(ApplicationId, UserProfile, key);
            });

            Assert.That(actualException, Is.Not.EqualTo(null));
            Assert.That(actualException.Message, Is.EqualTo(errorMessage));
        }

        [TestCase(true, true)]
        [TestCase(true, false)]
        [TestCase(false, true)]
        [TestCase(false, false)]
        public void Test_Get_String(Boolean encrypted, Boolean isSecret)
        {
            const String key = "value";
            const String value = "{0B368339-E43E-4AFF-9FBC-C9F0074FD068}";
            IApplicationConfiguration expectedValueFromDatabase = new ApplicationConfiguration { Value = value, IsEncrypted = encrypted, IsSecret = isSecret };
            String expectedValue = $"{expectedValueFromDatabase.Value}";

            if (isSecret)
            {
                SecretProviderService.GetSecretString(Arg.Any<AppId>(), key).Returns(expectedValue);
            }

            if (encrypted)
            {
                EncryptionService.DecryptData(key, expectedValueFromDatabase.Value!.ToString()!).Returns(value);
            }

            TheRepository!.Get(Arg.Any<AppId>(), Arg.Any<IUserProfile>(), key).Returns(expectedValueFromDatabase);

            String actualValue = TheService!.Get<String>(ApplicationId, UserProfile, key);

            Assert.That(actualValue, Is.EqualTo(expectedValue));
        }
    }
}
