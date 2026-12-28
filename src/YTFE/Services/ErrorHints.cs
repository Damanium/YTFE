using YTFE.Localization;

namespace YTFE.Services;

/// <summary>Traduce los errores típicos de yt-dlp a un mensaje comprensible con la acción sugerida.</summary>
public static class ErrorHints
{
    /// <summary>yt-dlp terminó bien pero el archivo final no existe: no pudo unir vídeo y audio con ffmpeg.</summary>
    public const string OutputMissing = "ERROR: ffmpeg not found: the downloaded formats were not merged";

    /// <summary>¿El fallo es que no se pudieron leer las cookies del navegador (no instalado, bloqueadas, cifradas)?</summary>
    public static bool IsCookieReadError(string? raw) =>
        !string.IsNullOrWhiteSpace(raw) &&
        new[] { "cookies database", "cookie database", "could not copy", "decrypt", "dpapi", "cookies from browser", "cookies-from-browser" }
            .Any(n => raw.Contains(n, StringComparison.OrdinalIgnoreCase));

    /// <param name="raw">Texto de error de yt-dlp (en inglés).</param>
    /// <param name="cookiesActive">¿Hay un navegador elegido para las cookies?</param>
    /// <param name="cookiesSkipped">¿Se reintentó sin cookies porque no se pudieron leer?</param>
    public static string Describe(string? raw, bool cookiesActive, bool cookiesSkipped = false)
    {
        if (string.IsNullOrWhiteSpace(raw)) return "";

        bool Has(params string[] needles) =>
            needles.Any(n => raw.Contains(n, StringComparison.OrdinalIgnoreCase));

        // El orden importa: de lo más específico a lo más genérico.
        if (cookiesActive && IsCookieReadError(raw)) return Loc.T("ErrCookiesDb");

        if (Has("ffmpeg not found", "ffprobe not found", "ffprobe and ffmpeg not found", "ffmpeg is not installed",
                "audio codec with ffprobe"))
            return Loc.T("ErrFfmpeg");
        // Antes que el inicio de sesión: el mensaje también dice "Sign in", pero suele ser temporal.
        if (Has("not a bot")) return Loc.T("ErrBot");
        if (Has("drm")) return Loc.T("ErrDrm");
        if (Has("unsupported url")) return Loc.T("ErrUnsupported");
        if (Has("geo restrict", "geo-restrict", "not available in your country", "from your location"))
            return Loc.T("ErrGeo");
        if (Has("sign in", "log in", "login", "logged in", "authentication", "private video", "members-only",
                "confirm your age", "age-restricted", "age restricted", "cookies"))
            return Loc.T(cookiesSkipped ? "ErrCookiesDb" : cookiesActive ? "ErrLoginWithCookies" : "ErrLogin");
        if (Has("429", "too many requests", "rate limit", "rate-limit")) return Loc.T("ErrRate");
        if (Has("video unavailable", "has been removed", "no longer available", "does not exist", "404",
                "no video could be found"))
            return Loc.T("ErrUnavailable");
        if (Has("unable to download webpage", "getaddrinfo", "timed out", "connection", "network is unreachable"))
            return Loc.T("ErrNetwork");

        return raw;
    }
}
