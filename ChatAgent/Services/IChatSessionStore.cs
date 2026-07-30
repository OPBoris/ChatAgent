using ChatAgent.Models;

namespace ChatAgent.Services;

public interface IChatSessionStore
{
    /// <summary>Gibt die Session mit der gegebenen Id zurück, oder legt eine neue an (wenn sessionId leer/unbekannt ist).</summary>
    ChatSession GetOrCreate(string? sessionId);

    bool TryGet(string sessionId, out ChatSession? session);
}
