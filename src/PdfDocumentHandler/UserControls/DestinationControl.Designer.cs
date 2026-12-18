namespace PdfDocumentHandler.UserControls
{
    partial class DestinationControl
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DestinationControl));
            listViewDestinations = new ListView();
            contextMenuStrip1 = new ContextMenuStrip(components);
            AddToolStripMenuItem = new ToolStripMenuItem();
            CopyToolStripMenuItem = new ToolStripMenuItem();
            EditToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem1 = new ToolStripSeparator();
            DeleteToolStripMenuItem = new ToolStripMenuItem();
            imageList1 = new ImageList(components);
            buttonAddDestination = new Button();
            buttonEditDestination = new Button();
            buttonDeleteDestination = new Button();
            buttonCopyDestination = new Button();
            contextMenuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // listViewDestinations
            // 
            listViewDestinations.AllowDrop = true;
            listViewDestinations.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            listViewDestinations.ContextMenuStrip = contextMenuStrip1;
            listViewDestinations.LargeImageList = imageList1;
            listViewDestinations.Location = new Point(4, 3);
            listViewDestinations.Margin = new Padding(4, 3, 4, 3);
            listViewDestinations.MultiSelect = false;
            listViewDestinations.Name = "listViewDestinations";
            listViewDestinations.ShowGroups = false;
            listViewDestinations.ShowItemToolTips = true;
            listViewDestinations.Size = new Size(554, 314);
            listViewDestinations.SmallImageList = imageList1;
            listViewDestinations.Sorting = SortOrder.Ascending;
            listViewDestinations.TabIndex = 4;
            listViewDestinations.UseCompatibleStateImageBehavior = false;
            listViewDestinations.View = View.Tile;
            listViewDestinations.DragDrop += ListViewDestinations_DragDrop;
            listViewDestinations.DragOver += ListViewDestinations_DragOver;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { AddToolStripMenuItem, CopyToolStripMenuItem, EditToolStripMenuItem, toolStripMenuItem1, DeleteToolStripMenuItem });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(136, 98);
            contextMenuStrip1.Opening += contextMenuStrip1_Opening;
            // 
            // AddToolStripMenuItem
            // 
            AddToolStripMenuItem.Name = "AddToolStripMenuItem";
            AddToolStripMenuItem.Size = new Size(135, 22);
            AddToolStripMenuItem.Text = "Toevoegen";
            AddToolStripMenuItem.Click += AddToolStripMenuItem_Click;
            // 
            // CopyToolStripMenuItem
            // 
            CopyToolStripMenuItem.Name = "CopyToolStripMenuItem";
            CopyToolStripMenuItem.Size = new Size(135, 22);
            CopyToolStripMenuItem.Text = "Kopieren";
            CopyToolStripMenuItem.Click += CopyToolStripMenuItem_Click;
            // 
            // EditToolStripMenuItem
            // 
            EditToolStripMenuItem.Name = "EditToolStripMenuItem";
            EditToolStripMenuItem.Size = new Size(135, 22);
            EditToolStripMenuItem.Text = "Bewerken";
            EditToolStripMenuItem.Click += EditToolStripMenuItem_Click;
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(132, 6);
            // 
            // DeleteToolStripMenuItem
            // 
            DeleteToolStripMenuItem.Name = "DeleteToolStripMenuItem";
            DeleteToolStripMenuItem.Size = new Size(135, 22);
            DeleteToolStripMenuItem.Text = "Verwijderen";
            DeleteToolStripMenuItem.Click += DeleteToolStripMenuItem_Click;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth8Bit;
            imageList1.ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream");
            imageList1.TransparentColor = Color.Transparent;
            imageList1.Images.SetKeyName(0, "Folder.ico");
            // 
            // buttonAddDestination
            // 
            buttonAddDestination.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonAddDestination.Location = new Point(4, 323);
            buttonAddDestination.Margin = new Padding(4, 3, 4, 3);
            buttonAddDestination.Name = "buttonAddDestination";
            buttonAddDestination.Size = new Size(88, 27);
            buttonAddDestination.TabIndex = 0;
            buttonAddDestination.Text = "Toevoegen";
            buttonAddDestination.UseVisualStyleBackColor = true;
            buttonAddDestination.Click += ButtonAddDestination_Click;
            // 
            // buttonEditDestination
            // 
            buttonEditDestination.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonEditDestination.Location = new Point(192, 323);
            buttonEditDestination.Margin = new Padding(4, 3, 4, 3);
            buttonEditDestination.Name = "buttonEditDestination";
            buttonEditDestination.Size = new Size(88, 27);
            buttonEditDestination.TabIndex = 2;
            buttonEditDestination.Text = "Bewerken";
            buttonEditDestination.UseVisualStyleBackColor = true;
            buttonEditDestination.Click += ButtonEditDestination_Click;
            // 
            // buttonDeleteDestination
            // 
            buttonDeleteDestination.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonDeleteDestination.Location = new Point(287, 323);
            buttonDeleteDestination.Margin = new Padding(4, 3, 4, 3);
            buttonDeleteDestination.Name = "buttonDeleteDestination";
            buttonDeleteDestination.Size = new Size(88, 27);
            buttonDeleteDestination.TabIndex = 3;
            buttonDeleteDestination.Text = "Verwijderen";
            buttonDeleteDestination.UseVisualStyleBackColor = true;
            buttonDeleteDestination.Click += ButtonDeleteDestination_Click;
            // 
            // buttonCopyDestination
            // 
            buttonCopyDestination.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonCopyDestination.Location = new Point(98, 323);
            buttonCopyDestination.Margin = new Padding(4, 3, 4, 3);
            buttonCopyDestination.Name = "buttonCopyDestination";
            buttonCopyDestination.Size = new Size(88, 27);
            buttonCopyDestination.TabIndex = 1;
            buttonCopyDestination.Text = "Kopiëren";
            buttonCopyDestination.UseVisualStyleBackColor = true;
            buttonCopyDestination.Click += ButtonCopyDestination_Click;
            // 
            // DestinationControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(buttonCopyDestination);
            Controls.Add(buttonDeleteDestination);
            Controls.Add(buttonEditDestination);
            Controls.Add(buttonAddDestination);
            Controls.Add(listViewDestinations);
            Margin = new Padding(4, 3, 4, 3);
            Name = "DestinationControl";
            Size = new Size(561, 357);
            contextMenuStrip1.ResumeLayout(false);
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListView listViewDestinations;
        private System.Windows.Forms.Button buttonAddDestination;
        private System.Windows.Forms.Button buttonEditDestination;
        private System.Windows.Forms.Button buttonDeleteDestination;
        private System.Windows.Forms.Button buttonCopyDestination;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem AddToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem CopyToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem EditToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem DeleteToolStripMenuItem;
    }
}
