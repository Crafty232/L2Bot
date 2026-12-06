using L2BotCore;

namespace L2BotDll;

public static class Bootstrap
{
    private static BotEngine? _engine;
    private static readonly object Sync = new();

    public static BotState State
    {
        get
        {
            lock (Sync)
            {
                return _engine?.State ?? BotState.Stopped;
            }
        }
    }

    public static bool Initialize(string processName = "l2.exe")
    {
        lock (Sync)
        {
            if (_engine is not null)
            {
                return false;
            }

            var engine = new BotEngine(
                new BotOptions(processName, "TestHero"),
                new MockGameClient());

            _engine = engine;
            return engine.Start();
        }
    }

    public static void Shutdown()
    {
        lock (Sync)
        {
            if (_engine is null)
            {
                return;
            }

            _engine.StopAsync().GetAwaiter().GetResult();
            _engine.Dispose();
            _engine = null;
        }
    }
}