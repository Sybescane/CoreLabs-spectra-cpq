using Microsoft.Extensions.Options;

namespace Core.CPQ.Framework.Config;

public class AppSettingsValidator 
    : IValidateOptions<AppSettingsConfig>
{
    public ValidateOptionsResult Validate(
        string? name,
        AppSettingsConfig options)
    {
        if (string.IsNullOrWhiteSpace(options.AppName))
            return ValidateOptionsResult.Fail("AppSettings.AppName is required");

        if (string.IsNullOrWhiteSpace(options.SupportEmail))
            return ValidateOptionsResult.Fail("AppSettings.SupportEmail is required");

        if (string.IsNullOrWhiteSpace(options.FrontendUrl))
            return ValidateOptionsResult.Fail("AppSettings.FrontendUrl is required");

        return ValidateOptionsResult.Success;
    }
}