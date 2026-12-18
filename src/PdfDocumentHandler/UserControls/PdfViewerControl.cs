using System.Drawing.Text;


namespace PdfDocumentHandler.UserControls;

public partial class PdfViewerControl : UserControl
{
    public PdfViewerControl()
    {
        InitializeComponent();
    }


    public async void SetPdf(string filename)
    {
        if (!IsValidFilename(filename))
        {
            Clear();
            return;
        }

        try
        {
            await webViewPdf.EnsureCoreWebView2Async();
            webViewPdf.CoreWebView2.Navigate(new Uri(Path.GetFullPath(filename)).AbsoluteUri);
        }
        catch (Exception exception)
        {
            Clear();
            MessageBox.Show(this, exception.Message, "PDF weergeven", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }


    private bool IsValidFilename(string filename)
    {
        if (string.IsNullOrEmpty(filename))
        {
            return false;
        }

        if (!File.Exists(filename))
        {
            return false;
        }

        return true;
    }


    public void Clear()
    {
        if (webViewPdf.CoreWebView2 != null)
        {
            webViewPdf.CoreWebView2.Navigate("about:blank");
        }
    }
}
