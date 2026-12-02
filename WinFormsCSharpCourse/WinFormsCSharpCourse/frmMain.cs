namespace WinFormsCSharpCourse
{
    //WinForms
    //Windows Forms App (not .NET Framework)

    //note: frmMain.Designer.cs also contains partial class: frmMain
    public partial class frmMain : Form
    {
        public static int counter = 0;

        public frmMain()
        {
            InitializeComponent();
        }

        private void btnClickMe_Click(object sender, EventArgs e)
        {
            string msg = $"Click Me clicked {++counter} time{(counter != 1 ? "s" : "")}!";
            //MessageBox.Show(msg);
            lblText.Text = msg;
        }

        private void btnResetLabel_Click(object sender, EventArgs e)
        {
            counter = 0;
            lblText.Text = "Hi and welcome. I'm your code monkey!";

            Random rnd = new();
            lblText.BackColor = Color.FromArgb(
                rnd.Next(256),
                rnd.Next(256),
                rnd.Next(256)
            );
            lblText.ForeColor = Color.FromArgb(
                rnd.Next(256),
                rnd.Next(256),
                rnd.Next(256)
            );
        }
    }
}
