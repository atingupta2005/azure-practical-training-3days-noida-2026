-- Replace APP_IDENTITY with your group App Service name (e.g. grp01-nd26-app).
-- Execute in orderdeskdb using an Entra ID admin before M05 step 3.
CREATE USER [APP_IDENTITY] FROM EXTERNAL PROVIDER;
GRANT SELECT ON OBJECT::dbo.Orders TO [APP_IDENTITY];
