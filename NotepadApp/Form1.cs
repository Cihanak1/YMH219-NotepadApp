namespace NotepadApp;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();

        // Çıkış menü öğesi için temel olay
        tsmiCikis.Click += (s, e) => Close();
    }
}
