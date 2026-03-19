using InternProject.Debugging;

namespace InternProject;

public class InternProjectConsts
{
    public const string LocalizationSourceName = "InternProject";

    public const string ConnectionStringName = "Default";

    public const bool MultiTenancyEnabled = true;


    /// <summary>
    /// Default pass phrase for SimpleStringCipher decrypt/encrypt operations
    /// </summary>
    public static readonly string DefaultPassPhrase =
        DebugHelper.IsDebug ? "gsKxGZ012HLL3MI5" : "a563a724bbb64298a1c4a6fb7f5e7f51";
}
