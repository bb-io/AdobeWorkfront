namespace Apps.AdobeWorkfront.Constants;

public static class ImsConstants
{
    private const string BaseUrl = "https://ims-na1.adobelogin.com/ims";
    
    public const string AuthorizeUrl = $"{BaseUrl}/authorize/v2";
    public const string TokenUrl = $"{BaseUrl}/token/v3";
    public const string Scopes = "openid,profile,offline_access,additional_info.projectedProductContext,additional_info.roles";
}