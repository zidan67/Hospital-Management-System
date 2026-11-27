using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace RoundCorner
{
    public class RoundedCorner : Component
    {
        [DllImport("gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn(
            int nLeft, int nTop, int nRight, int nBottom,
            int nWidthEllipse, int nHeightEllipse);

        [DllImport("gdi32.dll", EntryPoint = "DeleteObject")]
        private static extern bool DeleteObject(IntPtr hObject);

        private Control control;
        private int cornerRadius = 25;

        [TypeConverter(typeof(ReferenceConverter))]
        [DefaultValue(null)]
        public Control TargetControl
        {
            get => control;
            set
            {
                if (control != null)
                {
                    control.SizeChanged -= Control_SizeChanged;
                    control.HandleCreated -= Control_HandleCreated;
                }

                control = value;

                if (control != null)
                {
                    control.HandleCreated += Control_HandleCreated;
                    control.SizeChanged += Control_SizeChanged;

                    // Apply immediately (both in designer and runtime)
                    ApplyRoundedCorners();
                }
            }
        }

        [DefaultValue(25)]
        public int CornerRadius
        {
            get => cornerRadius;
            set
            {
                if (value < 0) value = 0;
                cornerRadius = value;
                ApplyRoundedCorners();
            }
        }

        private void Control_HandleCreated(object sender, EventArgs e) => ApplyRoundedCorners();

        private void Control_SizeChanged(object sender, EventArgs e) => ApplyRoundedCorners();

        private void ApplyRoundedCorners()
        {
            if (control == null || control.Width <= 0 || control.Height <= 0)
                return;

            IntPtr hRgn = CreateRoundRectRgn(0, 0, control.Width, control.Height, cornerRadius, cornerRadius);
            control.Region = Region.FromHrgn(hRgn);
            DeleteObject(hRgn); // prevent memory leak
        }
    }
}
