namespace PlantillaDesktopAppAndroidIOS.Classes;

public static class AuthService
{
    // Claves para SecureStorage. Funcionan como strings en todas las plataformas.
    private const string UserTokenKey = "AuthToken";
    private const string UserIdKey = "CurrentUserId";
    private const string UserNameKey = "CurrentUserName";

    /// <summary>
    /// Se Comprueba si hay una sesión activa verificando la existencia del token.
    /// Es asíncrono y compatible con todas las plataformas.
    /// </summary>
    public static async Task<bool> IsLoggedInAsync()
    {
        try
        {
            // SecureStorage.Default.GetAsync() utiliza las APIs nativas y el token para acceso.
            string token = await SecureStorage.Default.GetAsync(UserTokenKey);
            return !string.IsNullOrEmpty(token);
        }
        catch (Exception ex)
        {
            // Manejar errores de plataforma (ej. KeyChain o KeyStore inaccesible)
            Console.WriteLine($"Error al verificar sesión: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Inicia la sesión y guarda los datos de usuario de forma segura.
    /// Utiliza SetAsync, que encripta los datos para cada OS.
    /// </summary>
    public static async Task LoginAsync(string token, string userId, string userName)
    {
        try
        {
            // Guardar los datos de forma segura
            await SecureStorage.Default.SetAsync(UserTokenKey, token);
            await SecureStorage.Default.SetAsync(UserIdKey, userId);
            await SecureStorage.Default.SetAsync(UserNameKey, userName);
        }
        catch (Exception ex)
        {
            // Manejar si el guardado falla (raro, pero posible)
            Console.WriteLine($"Error al guardar datos de login: {ex.Message}");
            throw;
        }
    }

    /// <summary>
    /// Cierra la sesión y elimina todos los datos almacenados de forma segura.
    /// </summary>
    public static void Logout()
    {
        // Remove() funciona sincrónicamente y es compatible con todas las plataformas
        SecureStorage.Default.Remove(UserTokenKey);
        SecureStorage.Default.Remove(UserIdKey);
        SecureStorage.Default.Remove(UserNameKey);
    }

    /// <summary>
    /// Obtiene el nombre de usuario de SecureStorage. Es asíncrono y compatible.
    /// </summary>
    public static async Task<string> GetCurrentUserNameAsync()
    {
        // Se puede hacer un 'return await' simplificado
        return await SecureStorage.Default.GetAsync(UserNameKey);
    }

    /// <summary>
    /// Obtiene el ID del usuario de SecureStorage. Es asíncrono y compatible.
    /// </summary>
    public static async Task<string> GetCurrentUserIdAsync()
    {
        return await SecureStorage.Default.GetAsync(UserIdKey);
    }
}