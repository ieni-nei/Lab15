using System.Net;

namespace Lab15
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private string GetFtpUrl(string remotePathOrFileName)
        {
            string host = tbHost.Text.Trim();

            if (!host.StartsWith("ftp://"))
                host = "ftp://" + host;

            host = host.TrimEnd('/');

            string path = remotePathOrFileName.TrimStart('/');

            return host + "/" + path;
        }
        private void btnConnect_Click(object sender, EventArgs e)
        {
            treeViewFTP.Nodes.Clear();
            string host = tbHost.Text.Trim();

            if (!host.StartsWith("ftp://"))
            {
                host = "ftp://" + host;
            }

            FtpWebRequest request =
                (FtpWebRequest)WebRequest.Create(host);

            request.Credentials =
                new NetworkCredential(tbUser.Text, tbPass.Text);

            request.Method = WebRequestMethods.Ftp.ListDirectoryDetails;

            FtpWebResponse response =
                (FtpWebResponse)request.GetResponse();

            StreamReader reader =
                new StreamReader(response.GetResponseStream());

            TreeNode root = new TreeNode(tbHost.Text);
            treeViewFTP.Nodes.Add(root);

            while (!reader.EndOfStream)
            {
                string line = reader.ReadLine();

                root.Nodes.Add(line);
            }

            reader.Close();
            response.Close();

            MessageBox.Show(response.WelcomeMessage);
        }
        private void btnUpload_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();

            if (ofd.ShowDialog() != DialogResult.OK)
                return;

            string filePath = ofd.FileName;
            string fileName = Path.GetFileName(filePath);

            string url = GetFtpUrl(fileName);

            FtpWebRequest request =
                (FtpWebRequest)WebRequest.Create(new Uri(url));

            request.Method = WebRequestMethods.Ftp.UploadFile;
            request.Credentials = new NetworkCredential(tbUser.Text, tbPass.Text);

            byte[] data = File.ReadAllBytes(filePath);

            using (Stream s = request.GetRequestStream())
                s.Write(data, 0, data.Length);

            MessageBox.Show("Uploaded");
        }

        private void btnCreateDir_Click(object sender, EventArgs e)
        {
            try
            {
                string folderName = tbPath.Text.Trim();

                if (string.IsNullOrWhiteSpace(folderName))
                {
                    MessageBox.Show("Enter folder name first.");
                    return;
                }

                string url = GetFtpUrl(folderName);

                MessageBox.Show("Creating:\n" + url);

                FtpWebRequest request =
                    (FtpWebRequest)WebRequest.Create(new Uri(url));

                request.Method = WebRequestMethods.Ftp.MakeDirectory;

                request.Credentials =
                    new NetworkCredential(tbUser.Text, tbPass.Text);

                using (FtpWebResponse response =
                    (FtpWebResponse)request.GetResponse())
                {
                    MessageBox.Show("Folder created:\n" +
                        response.StatusDescription);
                }
            }
            catch (WebException ex)
            {
                if (ex.Response is FtpWebResponse resp)
                {
                    MessageBox.Show(
                        $"FTP ERROR:\n{resp.StatusDescription}");
                }
                else
                {
                    MessageBox.Show(ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (treeViewFTP.SelectedNode == null)
            {
                MessageBox.Show("Select file first");
                return;
            }

            string file = treeViewFTP.SelectedNode.Text;
            string url = GetFtpUrl(file);

            FtpWebRequest request =
                (FtpWebRequest)WebRequest.Create(new Uri(url));

            request.Method = WebRequestMethods.Ftp.DeleteFile;
            request.Credentials = new NetworkCredential(tbUser.Text, tbPass.Text);

            request.GetResponse().Close();

            MessageBox.Show("Deleted");
        }
        private void btnDownload_Click(object sender, EventArgs e)
        {
            if (treeViewFTP.SelectedNode == null)
            {
                MessageBox.Show("Select file first");
                return;
            }

            string fileName = treeViewFTP.SelectedNode.Text;
            string url = GetFtpUrl(fileName);

            FtpWebRequest request =
                (FtpWebRequest)WebRequest.Create(new Uri(url));

            request.Method = WebRequestMethods.Ftp.DownloadFile;
            request.Credentials = new NetworkCredential(tbUser.Text, tbPass.Text);
            
            using (FtpWebResponse response =
                (FtpWebResponse)request.GetResponse())
            using (Stream stream = response.GetResponseStream())
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.FileName = fileName;

                if (sfd.ShowDialog() != DialogResult.OK)
                    return;

                using (FileStream fs =
                    new FileStream(sfd.FileName, FileMode.Create))
                {
                    stream.CopyTo(fs);
                }
            }

            MessageBox.Show("Downloaded");
        }
        private void btnRename_Click(object sender, EventArgs e)
        {
            try
            {
                if (treeViewFTP.SelectedNode == null)
                {
                    MessageBox.Show("Select file first");
                    return;
                }

                string newName = tbPath.Text.Trim();

                if (string.IsNullOrWhiteSpace(newName))
                {
                    MessageBox.Show("Enter new name");
                    return;
                }

                string oldName =
                    treeViewFTP.SelectedNode.Tag.ToString();

                string url = GetFtpUrl(oldName);

                FtpWebRequest request =
                    (FtpWebRequest)WebRequest.Create(new Uri(url));

                request.Method = WebRequestMethods.Ftp.Rename;

                request.RenameTo = newName;

                request.Credentials =
                    new NetworkCredential(tbUser.Text, tbPass.Text);

                using (FtpWebResponse response =
                    (FtpWebResponse)request.GetResponse())
                {
                    MessageBox.Show(response.StatusDescription);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ShowFtpError(WebException ex)
        {
            if (ex.Response is FtpWebResponse resp)
            {
                MessageBox.Show(
                    $"FTP ERROR: {(int)resp.StatusCode}\n{resp.StatusDescription}");
            }
            else
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void btnNLST_Click(object sender, EventArgs e)
        {
            try
            {
                string url = GetFtpUrl("");

                FtpWebRequest request =
                    (FtpWebRequest)WebRequest.Create(new Uri(url));

                request.Method = WebRequestMethods.Ftp.ListDirectory;
                request.Credentials = new NetworkCredential(tbUser.Text, tbPass.Text);

                using (FtpWebResponse response =
                    (FtpWebResponse)request.GetResponse())
                using (StreamReader reader =
                    new StreamReader(response.GetResponseStream()))
                {
                    MessageBox.Show(reader.ReadToEnd(), "NLST");
                }
            }
            catch (WebException ex)
            {
                ShowFtpError(ex);
            }
        }
        private void btnLIST_Click(object sender, EventArgs e)
        {
            try
            {
                string url = GetFtpUrl("");

                FtpWebRequest request =
                    (FtpWebRequest)WebRequest.Create(new Uri(url));

                request.Method = WebRequestMethods.Ftp.ListDirectoryDetails;
                request.Credentials = new NetworkCredential(tbUser.Text, tbPass.Text);

                using (FtpWebResponse response =
                    (FtpWebResponse)request.GetResponse())
                using (StreamReader reader =
                    new StreamReader(response.GetResponseStream()))
                {
                    MessageBox.Show(reader.ReadToEnd(), "LIST");
                }
            }
            catch (WebException ex)
            {
                ShowFtpError(ex);
            }
        }
        private void btnSize_Click(object sender, EventArgs e)
        {
            try
            {
                if (treeViewFTP.SelectedNode == null)
                {
                    MessageBox.Show("Select a file first");
                    return;
                }

                if (treeViewFTP.SelectedNode.Tag == null)
                {
                    MessageBox.Show("This item has no FTP path assigned");
                    return;
                }

                string file = treeViewFTP.SelectedNode.Tag.ToString();

                string url = GetFtpUrl(file);

                FtpWebRequest request =
                    (FtpWebRequest)WebRequest.Create(new Uri(url));

                request.Method = WebRequestMethods.Ftp.GetFileSize;
                request.Credentials = new NetworkCredential(tbUser.Text, tbPass.Text);

                using (FtpWebResponse response =
                    (FtpWebResponse)request.GetResponse())
                {
                    MessageBox.Show(response.ContentLength.ToString());
                }
            }
            catch (WebException ex)
            {
                ShowFtpError(ex);
            }
        }
        private void btnMDTM_Click(object sender, EventArgs e)
        {
            try
            {
                if (treeViewFTP.SelectedNode == null)
                {
                    MessageBox.Show("Select a file first");
                    return;
                }

                if (treeViewFTP.SelectedNode.Tag == null)
                {
                    MessageBox.Show("This item has no FTP path assigned");
                    return;
                }

                string file = treeViewFTP.SelectedNode.Tag.ToString();

                string url = GetFtpUrl(file);

                FtpWebRequest request =
                    (FtpWebRequest)WebRequest.Create(new Uri(url));

                request.Method = WebRequestMethods.Ftp.GetDateTimestamp;
                request.Credentials = new NetworkCredential(tbUser.Text, tbPass.Text);

                using (FtpWebResponse response =
                    (FtpWebResponse)request.GetResponse())
                {
                    MessageBox.Show(response.LastModified.ToString());
                }
            }
            catch (WebException ex)
            {
                ShowFtpError(ex);
            }
        }
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            treeViewFTP.Nodes.Clear();

            LoadFTPStructure();
        }
        private void LoadFTPStructure()
        {
            treeViewFTP.Nodes.Clear();

            string url = GetFtpUrl("");

            FtpWebRequest request =
                (FtpWebRequest)WebRequest.Create(new Uri(url));

            request.Method = WebRequestMethods.Ftp.ListDirectory;

            request.Credentials =
                new NetworkCredential(tbUser.Text, tbPass.Text);

            using (FtpWebResponse response =
                (FtpWebResponse)request.GetResponse())
            using (StreamReader reader =
                new StreamReader(response.GetResponseStream()))
            {
                TreeNode root = new TreeNode("FTP");

                while (!reader.EndOfStream)
                {
                    string item = reader.ReadLine();

                    TreeNode node = new TreeNode(item);

                    // IMPORTANT
                    node.Tag = item;

                    root.Nodes.Add(node);
                }

                treeViewFTP.Nodes.Add(root);

                root.Expand();
            }
        }
        private void btnSaveSettings_Click(object sender, EventArgs e)
        {
            string data =
                tbHost.Text + "\n" +
                tbUser.Text + "\n" +
                tbPass.Text;

            File.WriteAllText("ftp_settings.txt", data);

            MessageBox.Show("Settings saved");
        }
        private void LoadSettings()
        {
            string[] lines = File.ReadAllLines("ftp_settings.txt");

            if (lines.Length >= 1)
                tbHost.Text = lines[0];

            if (lines.Length >= 2)
                tbUser.Text = lines[1];

            if (lines.Length >= 3)
                tbPass.Text = lines[2];
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            LoadSettings();
        }
    }
}
