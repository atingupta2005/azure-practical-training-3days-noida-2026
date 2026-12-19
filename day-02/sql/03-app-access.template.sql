-- Trainer only. Replace APP_IDENTITY with the exact unique managed identity display name.
-- Execute in the dedicated learner database using Entra admin; confirm identity resolution.
CREATE USER [APP_IDENTITY] FROM EXTERNAL PROVIDER;
GRANT SELECT ON OBJECT::dbo.Orders TO [APP_IDENTITY];
