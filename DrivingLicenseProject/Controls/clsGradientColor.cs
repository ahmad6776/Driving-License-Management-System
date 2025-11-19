using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace DrivingLicenseProject
{
    internal class clsGradientColor : Label
    {

        protected override void OnPaint(PaintEventArgs e)
        {
            using (LinearGradientBrush brush = new LinearGradientBrush(this.ClientRectangle,
                                                                       Color.Blue,   // Starting color
                                                                       Color.Red,    // Ending color
                                                                       45F))         // Angle of the gradient
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
                e.Graphics.DrawString(this.Text, this.Font, brush, new PointF(0, 0));
            }
        }


    }
}
