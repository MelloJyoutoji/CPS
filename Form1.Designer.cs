namespace CPS;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        startButton = new Button();
        stopButton = new Button();
        statusLabel = new Label();
        SuspendLayout();
        // 
        // startButton
        // 
        startButton.Location = new Point(38, 34);
        startButton.Name = "startButton";
        startButton.Size = new Size(120, 42);
        startButton.TabIndex = 0;
        startButton.Text = "开始";
        startButton.UseVisualStyleBackColor = true;
        startButton.Click += StartButton_Click;
        // 
        // stopButton
        // 
        stopButton.Enabled = false;
        stopButton.Location = new Point(174, 34);
        stopButton.Name = "stopButton";
        stopButton.Size = new Size(120, 42);
        stopButton.TabIndex = 1;
        stopButton.Text = "结束";
        stopButton.UseVisualStyleBackColor = true;
        stopButton.Click += StopButton_Click;
        // 
        // statusLabel
        // 
        statusLabel.AutoSize = false;
        statusLabel.Location = new Point(38, 98);
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new Size(450, 70);
        statusLabel.TabIndex = 2;
        statusLabel.Text = "未开始";
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(526, 197);
        Controls.Add(statusLabel);
        Controls.Add(stopButton);
        Controls.Add(startButton);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "随机播放";
        FormClosing += Form1_FormClosing;
        ResumeLayout(false);
    }

    #endregion

    private Button startButton;
    private Button stopButton;
    private Label statusLabel;
}
