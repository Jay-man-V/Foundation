MERGE
    core.ApplicationUserSetting target
USING
    (
        SELECT
            (SELECT [dbo].[ufn_EntityStatus_Active]()) AS [StatusId],
            @ApplicationUserSettingCreatedByUserProfileId AS [CreatedByUserProfileId],
            @ApplicationUserSettingLastUpdatedByUserProfileId AS [LastUpdatedByUserProfileId],
            GETDATE() AS [CreatedOn],
            GETDATE() AS [LastUpdatedOn],

            @ApplicationUserSettingApplicationId AS [ApplicationId],
            @ApplicationUserSettingKey AS [Key],
            @ApplicationUserSettingValue AS [Value]
    ) AS source
ON
    (
        target.[StatusId] = source.[StatusId] AND
        target.[ApplicationId] = source.[ApplicationId] AND
        target.[Key] = source.[Key]
    )
WHEN MATCHED THEN UPDATE SET
        target.[LastUpdatedByUserProfileId] = source.[LastUpdatedByUserProfileId],
        target.[LastUpdatedOn] = source.[LastUpdatedOn],
        target.[Value] = source.[Value]
WHEN NOT MATCHED THEN INSERT
    (
        StatusId,
        CreatedByUserProfileId,
        LastUpdatedByUserProfileId,
        CreatedOn,
        LastUpdatedOn,

        ApplicationId,
        [Key],
        Value
    )
VALUES
    (
        source.StatusId,
        source.CreatedByUserProfileId,
        source.LastUpdatedByUserProfileId,
        source.CreatedOn,
        source.LastUpdatedOn,

        source.ApplicationId,
        source.[Key],
        source.Value
    );
