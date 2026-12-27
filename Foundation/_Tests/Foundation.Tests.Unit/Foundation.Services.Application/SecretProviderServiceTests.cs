//-----------------------------------------------------------------------
// <copyright file="SecretProviderServiceTests.cs" company="JDV Software Ltd">
//     Copyright (c) JDV Software Ltd. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

using NSubstitute;

using Foundation.Interfaces;
using Foundation.Services.Application;

using Foundation.Tests.Unit.BaseClasses;

namespace Foundation.Tests.Unit.Foundation.Services.Application
{
    public class SecretProviderServiceTests : UnitTestBase
    {
        private AppId ApplicationId => new AppId(1);
        private ISecretProviderService? TheService { get; set; }
        private ISecretProviderRepository? TheRepository { get; set; }
        private IUserProfile UserProfile { get; set; }

        public override void TestInitialise()
        {
            base.TestInitialise();

            TheRepository = Substitute.For<ISecretProviderRepository>();

            TheService = new SecretProviderService(TheRepository);

            UserProfile = Substitute.For<IUserProfile>();
        }

        public override void TestCleanup()
        {
            TheRepository!.Dispose();
            TheRepository = null;

            TheService = null;

            base.TestCleanup();
        }

        [TestCase("ABC123", "TestSecret1")]
        public void Test_GetSecret_String(String expected, String secretName)
        {
            TheRepository!.GetSecretString(Arg.Any<AppId>(), secretName).Returns(expected);

            String actual = TheService!.GetSecretString(ApplicationId, secretName);

            Assert.That(actual, Is.EqualTo(expected));
        }

        [TestCase]
        public void Test_GetSecret_ByteArray()
        {
            TheRepository!.GetSecretBytes(Arg.Any<AppId>(), "TestSecret1").Returns(Array.Empty<Byte>());
            TheRepository!.GetSecretBytes(Arg.Any<AppId>(), "TestSecret2").Returns([1, 2, 3]);

            Byte[] actual1 = TheService!.GetSecretBytes(ApplicationId, "TestSecret1");
            Assert.That(actual1, Is.EqualTo(Array.Empty<Byte>()));

            Byte[] actual2 = TheService!.GetSecretBytes(ApplicationId, "TestSecret2");
            Assert.That(actual2, Is.EqualTo(new Byte[] { 1, 2, 3 }));
        }
    }
}