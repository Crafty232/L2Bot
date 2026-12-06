namespace L2BotCore;

public sealed record BotOptions(string ProcessName, string CharacterName, int TickIntervalMs = 500);
