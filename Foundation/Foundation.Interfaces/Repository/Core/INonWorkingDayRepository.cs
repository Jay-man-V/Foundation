//-----------------------------------------------------------------------
// <copyright file="INonWorkingDayRepository.cs" company="JDV Software Ltd">
//     Copyright (c) JDV Software Ltd. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

using Foundation.Interfaces.BusinessProcess.Core.NonWorkingDaySupport;

namespace Foundation.Interfaces
{
    /// <summary>
    /// The Non-Working Day Data Access interface
    /// </summary>
    public interface INonWorkingDayRepository : IFoundationModelDataAccess<INonWorkingDay>
    {
        /// <summary>Gets the specified country identifier.</summary>
        /// <param name="countryId">The country identifier.</param>
        /// <param name="date">The date.</param>
        /// <returns>
        ///   The non-working day
        /// </returns>
        INonWorkingDay? Get(EntityId countryId, DateTime date);

        /// <summary>
        /// Updates Bank Holiday calendar
        /// </summary>
        /// <param name="country"></param>
        /// <param name="bankHolidaysData"></param>
        void UpdateBankHolidayCalendar(ICountry country, RootObject? bankHolidaysData);
    }
}
