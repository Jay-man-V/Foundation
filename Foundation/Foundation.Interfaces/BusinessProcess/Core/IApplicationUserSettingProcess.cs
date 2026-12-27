//-----------------------------------------------------------------------
// <copyright file="IApplicationUserSettingProcess.cs" company="JDV Software Ltd">
//     Copyright (c) JDV Software Ltd. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Foundation.Interfaces
{
    /// <summary>
    /// Defines the behaviour of the Application User Setting process
    /// </summary>
    public interface IApplicationUserSettingProcess : ICommonBusinessProcess<IApplicationUserSetting>
    {
        /// <summary>
        /// Applies the given filter criteria (<paramref name="application"/>) to the supplied
        /// <paramref name="applicationUserSettings"/> and returns the result
        /// </summary>
        /// <param name="applicationUserSettings">The <see cref="IApplicationUserSetting"/> list to filter</param>
        /// <param name="application">The <see cref="IApplication"/> to filter by</param>
        /// <param name="userProfile">The <see cref="IUserProfile"/> to filter by</param>
        /// <returns>Filtered <see cref="List{TValue}"/></returns>
        List<IApplicationUserSetting> ApplyFilter(List<IApplicationUserSetting> applicationUserSettings, IApplication? application, IUserProfile? userProfile);

        /// <summary>
        /// Gets the <see cref="IApplicationUserSetting"/> for the given <paramref name="key"/>
        /// </summary>
        /// <param name="key">The key of the configuration to retrieve</param>
        /// <returns>The matching <see cref="IApplicationUserSetting"/>, or null if not found</returns>
        IApplicationUserSetting? Get(String key);
    }
}
