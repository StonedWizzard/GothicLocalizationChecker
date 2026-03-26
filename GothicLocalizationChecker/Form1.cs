using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GothicLocalizationChecker
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void SelectSourceTextBtn_Click(object sender, EventArgs e)
        {
            SelectSourceTextPathTxtBox.Text = GetFilePath("Select original text file...");
        }

        private void SelectLocalizationTextBtn_Click(object sender, EventArgs e)
        {
            SelectLocalizationTextPathTxtBox.Text = GetFilePath("Select localization text file...");
        }

        private string GetFilePath(string title)
        {
            FileSelectDialog.Title = title;
            FileSelectDialog.RestoreDirectory = true;

            if (FileSelectDialog.ShowDialog() == DialogResult.OK)
            {
                return FileSelectDialog.FileName;
            }
            return string.Empty;
        }

        private void AnalyseBtn_Click(object sender, EventArgs e)
        {
            if(String.IsNullOrEmpty(SelectLocalizationTextPathTxtBox.Text))
            {
                MessageBox.Show("Localization text not selected!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (String.IsNullOrEmpty(SelectSourceTextPathTxtBox.Text))
            {
                MessageBox.Show("Source text not selected!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            FilesAnalyser filesAnalyser = new FilesAnalyser(SelectSourceTextPathTxtBox.Text, SelectLocalizationTextPathTxtBox.Text);
            ResultBox.Text = filesAnalyser.CheckFiles();
        }
    }
}
