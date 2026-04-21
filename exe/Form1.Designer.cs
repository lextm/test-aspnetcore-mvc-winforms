namespace exe;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;
    private Button openServerControlButton;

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
        openServerControlButton = new Button();
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 450);
        Controls.Add(openServerControlButton);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Form1";

        openServerControlButton.Location = new Point(285, 190);
        openServerControlButton.Name = "openServerControlButton";
        openServerControlButton.Size = new Size(230, 40);
        openServerControlButton.TabIndex = 0;
        openServerControlButton.Text = "Open Server Control";
        openServerControlButton.UseVisualStyleBackColor = true;
        openServerControlButton.Click += openServerControlButton_Click;
    }

    #endregion
}
