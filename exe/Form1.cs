namespace exe;

using test_aspnetcore_mvc_winforms;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void openServerControlButton_Click(object sender, EventArgs e)
    {
        var serverControlForm = ServerControlFormFactory.Create();
        serverControlForm.Show();
    }
}
