//-----------------------------------------------------------------------
// <copyright file="ISecretProviderRepository.cs" company="JDV Software Ltd">
//     Copyright (c) JDV Software Ltd. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Foundation.Interfaces.Repository.Sec
{
    /// <summary>
    /// Defines the behaviour of the Secret Provider Repository
    /// </summary>
    public interface ISecretProviderRepository
    {
        /// <summary>
        /// Retrieves a secret by its name and application id
        /// </summary>
        /// <param name="applicationId"></param>
        /// <param name="secretName"></param>
        /// <returns></returns>
        String GetSecretString(AppId applicationId, String secretName);

        /// <summary>
        /// Retrieves a secret by its name and application id
        /// </summary>
        /// <param name="applicationId"></param>
        /// <param name="secretName"></param>
        /// <returns></returns>
        Byte[] GetSecretBytes(AppId applicationId, String secretName);
    }
}
