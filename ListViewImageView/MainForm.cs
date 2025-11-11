using System.IO;
using System.Linq;

namespace ListViewImageView
{
    public partial class MainForm : Form
    {
        private ImageList largeImageList;

        public MainForm()
        {
            InitializeComponent(); 

            largeImageList = new ImageList();
            largeImageList.ImageSize = new Size(128, 128); 
            largeImageList.ColorDepth = ColorDepth.Depth32Bit;

            myLv.LargeImageList = largeImageList;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    myLv.Items.Clear();
                    largeImageList.Images.Clear();

                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".bmp", ".gif" };
                    var imageFiles = Directory.GetFiles(fbd.SelectedPath)
                        .Where(file => allowedExtensions.Contains(Path.GetExtension(file).ToLower()));

                    foreach (string file in imageFiles)
                    {
                        try
                        {
                            Image img = Image.FromFile(file);
                            string fileName = Path.GetFileName(file);

                            largeImageList.Images.Add(fileName, img);

                            myLv.Items.Add(new ListViewItem(fileName, fileName));
                        }
                        catch (Exception)
                        {
                            
                        }
                    }
                }
            }
        }
    }
}