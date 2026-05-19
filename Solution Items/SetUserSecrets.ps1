#dotnet user-secrets init
dotnet user-secrets set "TEST_TENANT_URL" "TenantUrl"
dotnet user-secrets set "TEST_REST_API_KEY" "API key"
dotnet user-secrets set "TEST_ENVIRONMENT_VARIABLE" "This is a secret"
dotnet user-secrets list 