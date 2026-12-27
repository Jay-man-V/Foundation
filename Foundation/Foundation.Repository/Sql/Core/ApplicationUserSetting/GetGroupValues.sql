/*
--DECLARE @ApplicationConfigurationKey NVARCHAR = '1862e708-4b46-4cb8-a6a2-7aa751174146-Test_GroupValues';
--DECLARE @ApplicationConfigurationApplicationId INT = 1;
--DECLARE @ApplicationConfigurationCreatedByUserProfileId INT = 1;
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
            aus.[Key] LIKE @ApplicationUserSettingKey + '%' AND
            COALESCE ( aus.[ApplicationId], ( SELECT [dbo].[ufn_Default_CoreSystemApplicationId] () ) ) IN ( ( SELECT [dbo].[ufn_Default_CoreSystemApplicationId] () ), @ApplicationUserSettingApplicationId ) AND
            aus.[CreatedByUserProfileId] = @ApplicationUserSettingCreatedByUserProfileId
    ) s
WHERE
    Rnk = 1
ORDER BY
    [Key] ASC
