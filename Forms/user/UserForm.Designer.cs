using System.Windows.Forms;

namespace emlakci.Forms
{
    partial class UserForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.Name = "UserForm";
            this.Text = "Kullanıcı Paneli";
            this.ResumeLayout(false);
        }
    }
}