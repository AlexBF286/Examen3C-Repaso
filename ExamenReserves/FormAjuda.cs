//using System;
//using System.IO;
//using System.Windows.Forms;

//public partial class FormAjuda : Form
//{
//    public FormAjuda()
//    {
//        InitializeComponent();
//    }

//    private async void FormAjuda_Load(object sender, EventArgs e)
//    {
//        await visorWeb.EnsureCoreWebView2Async(null);
//        string ruta = Path.Combine(Application.StartupPath, "instruccions.html");
//        if (File.Exists(ruta))
//        {
//            visorWeb.CoreWebView2.Navigate(new Uri(ruta).AbsoluteUri);
//        }
//    }
//}