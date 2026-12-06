namespace L2BotCore;

public sealed class MockGameClient : IGameClient
{
    private readonly Random _random = new();

    public bool IsAttached { get; private set; }

    public string CharacterName { get; private set; } = "TestHero";

    public int HealthPercent { get; private set; } = 100;

    public int ManaPercent { get; private set; } = 100;

    public bool TryAttach(string processName)
    {
        if (string.IsNullOrWhiteSpace(processName))
        {
            return false;
        }

        IsAttached = true;
        Poll();
        return true;
    }

    public void Poll()
    {
        if (!IsAttached)
        {
            return;
        }

        HealthPercent = Math.Clamp(HealthPercent + _random.Next(-5, 6), 0, 100);
        ManaPercent = Math.Clamp(ManaPercent + _random.Next(-7, 8), 0, 100);
    }

    public void Detach() => IsAttached = false;
}
