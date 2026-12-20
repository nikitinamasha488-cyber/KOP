
using System.ComponentModel;

namespace WinFormsControlLibrary1
{
    public partial class MyImageLoader : UserControl
    {
        private event EventHandler? _avatarChanged;
        private event Action? _errorOccured;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Error { get; private set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string AvatarPath { get; private set; } = string.Empty;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Image? Avatar
        {
            get => pictureBoxAvatar.Image;
            set => pictureBoxAvatar.Image = value;
        }

        public event EventHandler AvatarChanged
        {
            add { _avatarChanged += value; }
            remove { _avatarChanged -= value; }
        }
        public MyImageLoader()
        {
            InitializeComponent();
            Error = string.Empty;
        }

        private void ButtonLoad_Click(object sender, EventArgs e)
        {
            var ofd = new OpenFileDialog();
            ofd.Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    pictureBoxAvatar.Image = Image.FromFile(ofd.FileName);
                    AvatarPath = ofd.FileName;
                    _avatarChanged?.Invoke(this, e);
                }
                catch (Exception ex)
                {
                    Error = ex.Message;
                    _errorOccured?.Invoke();
                }
            }
        }

        private void pictureBoxAvatar_Click(object sender, EventArgs e)
        {
        }
    }
}
