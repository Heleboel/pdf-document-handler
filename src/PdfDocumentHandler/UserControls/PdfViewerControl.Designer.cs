namespace PdfDocumentHandler.UserControls
{
    partial class PdfViewerControl
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.webViewPdf = new Microsoft.Web.WebView2.WinForms.WebView2();
            ((System.ComponentModel.ISupportInitialize)(this.webViewPdf)).BeginInit();
            this.SuspendLayout();
            // 
            // webViewPdf
            // 
            this.webViewPdf.Dock = System.Windows.Forms.DockStyle.Fill;
            this.webViewPdf.Location = new System.Drawing.Point(0, 0);
            this.webViewPdf.Name = "webViewPdf";
            this.webViewPdf.Size = new System.Drawing.Size(932, 560);
            this.webViewPdf.TabIndex = 0;
            // 
            // PdfViewerControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.webViewPdf);
            this.Name = "PdfViewerControl";
            this.Size = new System.Drawing.Size(932, 560);
            ((System.ComponentModel.ISupportInitialize)(this.webViewPdf)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Web.WebView2.WinForms.WebView2 webViewPdf;
    }
}
