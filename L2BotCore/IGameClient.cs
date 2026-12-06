namespace L2BotCore;

public interface IGameClient
{
    bool IsAttached { get; }

    string CharacterName { get; }

    int HealthPercent { get; }

    int ManaPercent { get; }

    bool TryAttach(string processName);

    void Poll();

    void Detach();
}
