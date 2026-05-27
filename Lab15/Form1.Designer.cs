namespace Lab15
{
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            tbHost = new TextBox();
            tbUser = new TextBox();
            tbPass = new TextBox();
            tbPath = new TextBox();
            treeViewFTP = new TreeView();
            groupBox1 = new GroupBox();
            btnMDTM = new Button();
            btnSIZE = new Button();
            btnNLST = new Button();
            btnLIST = new Button();
            btnSettings = new Button();
            btnRefresh = new Button();
            btnCreateDir = new Button();
            btnRename = new Button();
            btnDelete = new Button();
            btnDownload = new Button();
            btnUpload = new Button();
            btnConnect = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(32, 12);
            label1.Name = "label1";
            label1.Size = new Size(32, 15);
            label1.TabIndex = 0;
            label1.Text = "Host";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(32, 54);
            label2.Name = "label2";
            label2.Size = new Size(63, 15);
            label2.TabIndex = 1;
            label2.Text = "User name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(32, 92);
            label3.Name = "label3";
            label3.Size = new Size(57, 15);
            label3.TabIndex = 2;
            label3.Text = "Password";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(32, 374);
            label4.Name = "label4";
            label4.Size = new Size(31, 15);
            label4.TabIndex = 3;
            label4.Text = "Path";
            // 
            // tbHost
            // 
            tbHost.Location = new Point(106, 12);
            tbHost.Name = "tbHost";
            tbHost.Size = new Size(407, 23);
            tbHost.TabIndex = 5;
            // 
            // tbUser
            // 
            tbUser.Location = new Point(106, 54);
            tbUser.Name = "tbUser";
            tbUser.Size = new Size(407, 23);
            tbUser.TabIndex = 6;
            // 
            // tbPass
            // 
            tbPass.Location = new Point(106, 92);
            tbPass.Name = "tbPass";
            tbPass.Size = new Size(407, 23);
            tbPass.TabIndex = 7;
            // 
            // tbPath
            // 
            tbPath.Location = new Point(106, 374);
            tbPath.Name = "tbPath";
            tbPath.Size = new Size(682, 23);
            tbPath.TabIndex = 8;
            // 
            // treeViewFTP
            // 
            treeViewFTP.Location = new Point(519, 12);
            treeViewFTP.Name = "treeViewFTP";
            treeViewFTP.Size = new Size(269, 338);
            treeViewFTP.TabIndex = 10;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnMDTM);
            groupBox1.Controls.Add(btnSIZE);
            groupBox1.Controls.Add(btnNLST);
            groupBox1.Controls.Add(btnLIST);
            groupBox1.Controls.Add(btnSettings);
            groupBox1.Controls.Add(btnRefresh);
            groupBox1.Controls.Add(btnCreateDir);
            groupBox1.Controls.Add(btnRename);
            groupBox1.Controls.Add(btnDelete);
            groupBox1.Controls.Add(btnDownload);
            groupBox1.Controls.Add(btnUpload);
            groupBox1.Controls.Add(btnConnect);
            groupBox1.Location = new Point(32, 157);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(481, 183);
            groupBox1.TabIndex = 11;
            groupBox1.TabStop = false;
            groupBox1.Text = "FTP operations";
            // 
            // btnMDTM
            // 
            btnMDTM.Location = new Point(337, 146);
            btnMDTM.Name = "btnMDTM";
            btnMDTM.Size = new Size(138, 23);
            btnMDTM.TabIndex = 11;
            btnMDTM.Text = "MDTM";
            btnMDTM.UseVisualStyleBackColor = true;
            btnMDTM.Click += btnMDTM_Click;
            // 
            // btnSIZE
            // 
            btnSIZE.Location = new Point(337, 103);
            btnSIZE.Name = "btnSIZE";
            btnSIZE.Size = new Size(138, 23);
            btnSIZE.TabIndex = 10;
            btnSIZE.Text = "SIZE";
            btnSIZE.UseVisualStyleBackColor = true;
            btnSIZE.Click += btnSize_Click;
            // 
            // btnNLST
            // 
            btnNLST.Location = new Point(337, 61);
            btnNLST.Name = "btnNLST";
            btnNLST.Size = new Size(138, 23);
            btnNLST.TabIndex = 9;
            btnNLST.Text = "NLST";
            btnNLST.UseVisualStyleBackColor = true;
            btnNLST.Click += btnNLST_Click;
            // 
            // btnLIST
            // 
            btnLIST.Location = new Point(337, 22);
            btnLIST.Name = "btnLIST";
            btnLIST.Size = new Size(138, 23);
            btnLIST.TabIndex = 8;
            btnLIST.Text = "LIST";
            btnLIST.UseVisualStyleBackColor = true;
            btnLIST.Click += btnLIST_Click;
            // 
            // btnSettings
            // 
            btnSettings.Location = new Point(170, 146);
            btnSettings.Name = "btnSettings";
            btnSettings.Size = new Size(158, 23);
            btnSettings.TabIndex = 7;
            btnSettings.Text = "Settings";
            btnSettings.UseVisualStyleBackColor = true;
            btnSettings.Click += btnSaveSettings_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(6, 146);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(158, 23);
            btnRefresh.TabIndex = 6;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnCreateDir
            // 
            btnCreateDir.Location = new Point(173, 103);
            btnCreateDir.Name = "btnCreateDir";
            btnCreateDir.Size = new Size(158, 23);
            btnCreateDir.TabIndex = 5;
            btnCreateDir.Text = "Create Dir";
            btnCreateDir.UseVisualStyleBackColor = true;
            btnCreateDir.Click += btnCreateDir_Click;
            // 
            // btnRename
            // 
            btnRename.Location = new Point(6, 103);
            btnRename.Name = "btnRename";
            btnRename.Size = new Size(158, 23);
            btnRename.TabIndex = 4;
            btnRename.Text = "Rename";
            btnRename.UseVisualStyleBackColor = true;
            btnRename.Click += btnRename_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(173, 61);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(158, 23);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnDownload
            // 
            btnDownload.Location = new Point(6, 61);
            btnDownload.Name = "btnDownload";
            btnDownload.Size = new Size(158, 23);
            btnDownload.TabIndex = 2;
            btnDownload.Text = "Download";
            btnDownload.UseVisualStyleBackColor = true;
            btnDownload.Click += btnDownload_Click;
            // 
            // btnUpload
            // 
            btnUpload.Location = new Point(173, 22);
            btnUpload.Name = "btnUpload";
            btnUpload.Size = new Size(158, 23);
            btnUpload.TabIndex = 1;
            btnUpload.Text = "Upload";
            btnUpload.UseVisualStyleBackColor = true;
            btnUpload.Click += btnUpload_Click;
            // 
            // btnConnect
            // 
            btnConnect.Location = new Point(6, 22);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(158, 23);
            btnConnect.TabIndex = 0;
            btnConnect.Text = "Connect";
            btnConnect.UseVisualStyleBackColor = true;
            btnConnect.Click += btnConnect_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox1);
            Controls.Add(treeViewFTP);
            Controls.Add(tbPath);
            Controls.Add(tbPass);
            Controls.Add(tbUser);
            Controls.Add(tbHost);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox tbHost;
        private TextBox tbUser;
        private TextBox tbPass;
        private TextBox tbPath;
        private TextBox tbUpload;
        private TreeView treeViewFTP;
        private GroupBox groupBox1;
        private Button btnSettings;
        private Button btnRefresh;
        private Button btnCreateDir;
        private Button btnRename;
        private Button btnDelete;
        private Button btnDownload;
        private Button btnUpload;
        private Button btnConnect;
        private Button btnMDTM;
        private Button btnSIZE;
        private Button btnNLST;
        private Button btnLIST;
    }
}
