using System.IO;

namespace CPS;

public partial class Form1 : Form
{
    private static readonly TimeSpan RunDuration = TimeSpan.FromMinutes(15);
    private const int PlayCount = 6;

    private readonly Random random = new();
    private CancellationTokenSource? runCancellation;
    private System.Windows.Media.MediaPlayer? player;

    public Form1()
    {
        InitializeComponent();
    }

    private async void StartButton_Click(object? sender, EventArgs e)
    {
        if (runCancellation != null)
        {
            return;
        }

        runCancellation = new CancellationTokenSource();
        SetRunningState(true, "已开始：每 15 分钟随机播放 6 次，将持续循环。");

        try
        {
            await RunRandomPlaybackAsync(runCancellation.Token);
        }
        catch (OperationCanceledException)
        {
            SetRunningState(false, "已结束。");
        }
        catch (Exception ex)
        {
            SetRunningState(false, "发生错误：" + ex.Message);
        }
        finally
        {
            runCancellation?.Dispose();
            runCancellation = null;
        }
    }

    private void StopButton_Click(object? sender, EventArgs e)
    {
        runCancellation?.Cancel();
        player?.Stop();
        SetRunningState(false, "正在结束...");
    }

    private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
    {
        runCancellation?.Cancel();
        player?.Close();
    }

    private async Task RunRandomPlaybackAsync(CancellationToken cancellationToken)
    {
        int cycle = 1;

        while (true)
        {
            DateTime startTime = DateTime.Now;
            TimeSpan[] playTimes = CreateRandomPlayTimes();

            for (int i = 0; i < playTimes.Length; i++)
            {
                TimeSpan waitTime = startTime + playTimes[i] - DateTime.Now;
                if (waitTime > TimeSpan.Zero)
                {
                    statusLabel.Text = $"第 {cycle} 轮：等待第 {i + 1} 次播放"; // ，剩余约 {FormatDuration(waitTime)}。
                    await Task.Delay(waitTime, cancellationToken);
                }

                cancellationToken.ThrowIfCancellationRequested();
                PlayAudio();
                statusLabel.Text = $"第 {cycle} 轮：第 {i + 1} 次播放完成，共 {PlayCount} 次。";
            }

            cancellationToken.ThrowIfCancellationRequested();
            cycle++;
            statusLabel.Text = "已完成一轮，开始下一个 15 分钟。";
        }
    }

    private TimeSpan[] CreateRandomPlayTimes()
    {
        double totalMilliseconds = RunDuration.TotalMilliseconds;

        return Enumerable.Range(0, PlayCount)
            .Select(_ => TimeSpan.FromMilliseconds(random.NextDouble() * totalMilliseconds))
            .Order()
            .ToArray();
    }

    private void PlayAudio()
    {
        string audioPath = Path.Combine(AppContext.BaseDirectory, "13864.mp3");
        if (!File.Exists(audioPath))
        {
            throw new FileNotFoundException("找不到音频文件 13864.mp3。", audioPath);
        }

        player?.Close();
        player = new System.Windows.Media.MediaPlayer();
        player.Open(new Uri(audioPath));
        player.Play();
    }

    private void SetRunningState(bool isRunning, string message)
    {
        startButton.Enabled = !isRunning;
        stopButton.Enabled = isRunning;
        statusLabel.Text = message;
    }

    private static string FormatDuration(TimeSpan duration)
    {
        if (duration.TotalMinutes >= 1)
        {
            return $"{(int)duration.TotalMinutes} 分 {duration.Seconds} 秒";
        }

        return $"{Math.Max(1, duration.Seconds)} 秒";
    }
}
