//-----------------------------------------------------------------------
// <copyright file="SecretProviderServer.cs" company="JDV Software Ltd">
//     Copyright (c) JDV Software Ltd. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

using Foundation.Common;
using Foundation.Interfaces;

namespace Foundation.Services.Application
{
    /// <ineritdoc cref="ISecretProviderService" />
    [DependencyInjectionTransient]
    public class SecretProviderService : ServiceBase, ISecretProviderService
    {
        /// <summary>
        /// Initialises a new instance of the <see cref="SecretProviderService"/> class.
        /// </summary>
        /// <param name="secretProviderRepository"></param>
        public SecretProviderService
        (
            ISecretProviderRepository secretProviderRepository
        ) :
            base
            (
            )
        {
            LoggingHelpers.TraceCallEnter(secretProviderRepository);

            SecretProviderRepository = secretProviderRepository;

            LoggingHelpers.TraceCallReturn();
        }

        private ISecretProviderRepository SecretProviderRepository { get; }

        /// <inheritdoc cref="ISecretProviderService.GetSecretString(AppId, String)"/>
        public String GetSecretString(AppId applicationId, String secretName)
        {
            LoggingHelpers.TraceCallEnter(applicationId, secretName);

            String retVal = SecretProviderRepository.GetSecretString(applicationId, secretName);

            LoggingHelpers.TraceCallReturn($"{nameof(retVal)} not logged");

            return retVal;
        }

        /// <inheritdoc cref="ISecretProviderService.GetSecretBytes(AppId, String)"/>
        public Byte[] GetSecretBytes(AppId applicationId, String secretName)
        {
            LoggingHelpers.TraceCallEnter(applicationId, secretName);

            Byte[] retVal = SecretProviderRepository.GetSecretBytes(applicationId, secretName);

            LoggingHelpers.TraceCallReturn($"{nameof(retVal)} not logged");

            return retVal;
        }
    }
}
