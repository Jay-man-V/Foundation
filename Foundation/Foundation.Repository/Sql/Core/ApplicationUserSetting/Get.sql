/*
--DECLARE @ApplicationUserSettingKey NVARCHAR = ''
--DECLARE @ApplicationUserSettingApplicationId INT = 1
--DECLARE @ApplicationUserSettingCreatedByUserProfileId INT = 1
*/

SELECT
    *
FROM
    (
        SELECT
            aus.*,
            RANK() OVER (PARTITION BY aus.[Key] ORDER BY aus.[ApplicationId] DESC, cs.[UsageSequence] ASC) AS Rnk
        FROM
            [core].[ApplicationUserSetting] aus
        WHERE
            aus.[StatusId] IN ( SELECT [Id] FROM [dbo].[ufn_GetListOfActiveStatuses](0) ) AND
            aus.[Key] = @ApplicationUserSettingKey AND
            COALESCE ( aus.[ApplicationId], ( SELECT [dbo].[ufn_Default_CoreSystemApplicationId] () ) ) IN ( ( SELECT [dbo].[ufn_Default_CoreSystemApplicationId] () ), /* Core System Application */ @ApplicationUserSettingApplicationId ) AND
            aus.[CreatedByUserProfileId] = @ApplicationUserSettingCreatedByUserProfileId
    ) s
WHERE
    Rnk = 1
ORDER BY
    [Key] ASC
