namespace Core.CPQ.Framework.Api.Authorization;

public static class CpqAuthorizationPolicies
{
    public const string CompanyAccess = "CompanyAccess";

    private const string CompanyPermissionPrefix = "CompanyPermission:";
    private const string CompanyFeaturePrefix = "CompanyFeature:";

    public static string CompanyPermission(string permissionId)
    {
        return $"{CompanyPermissionPrefix}{permissionId}";
    }

    public static string CompanyFeature(string featureId)
    {
        return $"{CompanyFeaturePrefix}{featureId}";
    }

    public static bool TryGetCompanyPermission(string policyName, out string permissionId)
    {
        return TryGetValue(policyName, CompanyPermissionPrefix, out permissionId);
    }

    public static bool TryGetCompanyFeature(string policyName, out string featureId)
    {
        return TryGetValue(policyName, CompanyFeaturePrefix, out featureId);
    }

    private static bool TryGetValue(string policyName, string prefix, out string value)
    {
        if (policyName.StartsWith(prefix, StringComparison.Ordinal))
        {
            value = policyName[prefix.Length..];
            return !string.IsNullOrWhiteSpace(value);
        }

        value = string.Empty;
        return false;
    }
}
