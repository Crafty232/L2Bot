using L2BotCore;

namespace L2Bot.Client;

public sealed class MainForm : Form
{
    private readonly Label _stateLabel = new();
    private readonly TextBox _processBox = new();
    private readonly Button _startButton = new();
    private readonly Button _stopButton = new();
    private readonly ListBox _logBox = new();
    private BotEngine? _engine;

    public MainForm()
    {
        BuildLayout();
        UpdateState(BotState.Stopped);
    }

    private void BuildLayout()
    {
        Text = "L2Bot Client";
        Width = 660;
        Height = 440;
        MinimumSize = new Size(520, 320);
        StartPosition = FormStartPosition.CenterScreen;

        var processLabel = new Label
        {
            Text = "Process:",
            Left = 12,
            Top = 15,
            Width = 60
        };

        _processBox.Left = 78;
        _processBox.Top = 12;
        _processBox.Width = 180;
        _processBox.Text = "l2.exe";

        _startButton.Text = "Start";
        _startButton.Left = 276;
        _startButton.Top = 10;
        _startButton.Width = 90;
        _startButton.Click += (_, _) => StartBot();

        _stopButton.Text = "Stop";
        _stopButton.Left = 374;
        _stopButton.Top = 10;
        _stopButton.Width = 90;
        _stopButton.Click += async (_, _) => await StopBotAsync();

        _stateLabel.Left = 480;
        _stateLabel.Top = 15;
        _stateLabel.Width = 140;

        _logBox.Left = 12;
        _logBox.Top = 48;
        _logBox.Width = 620;
        _logBox.Height = 340;
        _logBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        _logBox.HorizontalScrollbar = true;

        Controls.Add(processLabel);
        Controls.Add(_processBox);
        Controls.Add(_startButton);
        Controls.Add(_stopButton);
        Controls.Add(_stateLabel);
        Controls.Add(_logBox);
    }

    private void StartBot()
    {
        if (_engine is { State: BotState.Running or BotState.Starting })
        {
            return;
        }

        var engine = new BotEngine(
            new BotOptions(_processBox.Text.Trim(), "TestHero"),
            new MockGameClient());

        engine.Log += (_, message) => AppendLog(message);
        engine.StateChanged += (_, state) => UpdateState(state);
        _engine = engine;

        if (!engine.Start())
        {
            engine.Dispose();
            _engine = null;
        }
    }

    private async Task StopBotAsync()
    {
        if (_engine is null)
        {
            return;
        }

        await _engine.StopAsync();
        _engine.Dispose();
        _engine = null;
    }

    private void AppendLog(string message)
    {
        if (InvokeRequired)
        {
            BeginInvoke(new Action<string>(AppendLog), message);
            return;
        }

        _logBox.Items.Add(message);
        _logBox.TopIndex = Math.Max(0, _logBox.Items.Count - 1);
    }

    private void UpdateState(BotState state)
    {
        if (InvokeRequired)
        {
            BeginInvoke(new Action<BotState>(UpdateState), state);
            return;
        }

        _stateLabel.Text = $"State: {state}";
        _startButton.Enabled = state is BotState.Stopped or BotState.Faulted;
        _stopButton.Enabled = state is BotState.Running;
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _engine?.Dispose();
        _engine = null;
        base.OnFormClosed(e);
    }
}
