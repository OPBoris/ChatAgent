using System.Collections.Concurrent;
using ChatAgent.Models;

namespace ChatAgent.Services;

/// <summary>Hält Chat-Sessions im Arbeitsspeicher (pro Prozesslaufzeit, kein Neustart-Persist).</summary>
public class InMemoryChatSessionStore : IChatSessionStore
{
    private readonly ConcurrentDictionary<string, ChatSession> _sessions = new();

    public ChatSession GetOrCreate(string? sessionId)
    {
        if (!string.IsNullOrWhiteSpace(sessionId) && _sessions.TryGetValue(sessionId, out var existing))
        {
            return existing;
        }

        var newSessionId = string.IsNullOrWhiteSpace(sessionId) ? Guid.NewGuid().ToString() : sessionId;
        var session = new ChatSession { SessionId = newSessionId };
        _sessions[newSessionId] = session;
        return session;
    }

    public bool TryGet(string sessionId, out ChatSession? session) => _sessions.TryGetValue(sessionId, out session);
}
