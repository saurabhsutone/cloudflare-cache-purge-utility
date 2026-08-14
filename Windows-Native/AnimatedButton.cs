using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace CloudflareCachePurge
{
    public class AnimatedButton : Button
    {
        private Color _normalColor = Color.FromArgb(235, 235, 235); // Standard light gray
        private Color _hoverColor = Color.FromArgb(215, 215, 215); // Slightly darker
        private Color _downColor = Color.FromArgb(195, 195, 195); // Darker
        
        private Color _currentColor;
        private Color _targetColor;
        
        private Timer _animationTimer;
        private int _borderRadius = 5;

        public Color NormalColor { get { return _normalColor; } set { _normalColor = value; _currentColor = value; Invalidate(); } }
        public Color HoverColor { get { return _hoverColor; } set { _hoverColor = value; } }
        public Color DownColor { get { return _downColor; } set { _downColor = value; } }
        public int BorderRadius { get { return _borderRadius; } set { _borderRadius = value; Invalidate(); } }

        public AnimatedButton()
        {
            this.FlatStyle = FlatStyle.Flat;
            this.FlatAppearance.BorderSize = 0;
            this.BackColor = Color.Transparent;
            this.ForeColor = Color.Black; // Standard dark text
            this.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.Cursor = Cursors.Hand;
            
            _currentColor = _normalColor;
            _targetColor = _normalColor;

            _animationTimer = new Timer();
            _animationTimer.Interval = 15;
            _animationTimer.Tick += AnimationTimer_Tick;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _targetColor = _hoverColor;
            _animationTimer.Start();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _targetColor = _normalColor;
            _animationTimer.Start();
        }

        protected override void OnMouseDown(MouseEventArgs mevent)
        {
            base.OnMouseDown(mevent);
            _targetColor = _downColor;
            _animationTimer.Start();
        }

        protected override void OnMouseUp(MouseEventArgs mevent)
        {
            base.OnMouseUp(mevent);
            _targetColor = this.ClientRectangle.Contains(mevent.Location) ? _hoverColor : _normalColor;
            _animationTimer.Start();
        }

        private void AnimationTimer_Tick(object sender, EventArgs e)
        {
            bool rDone = StepColor(ref _currentColor, _targetColor);
            Invalidate();

            if (rDone)
            {
                _animationTimer.Stop();
            }
        }

        private bool StepColor(ref Color current, Color target)
        {
            int step = 15;
            int r = StepChannel(current.R, target.R, step);
            int g = StepChannel(current.G, target.G, step);
            int b = StepChannel(current.B, target.B, step);
            
            current = Color.FromArgb(current.A, r, g, b);
            
            return r == target.R && g == target.G && b == target.B;
        }

        private int StepChannel(int current, int target, int step)
        {
            if (current < target) return Math.Min(current + step, target);
            if (current > target) return Math.Max(current - step, target);
            return current;
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            // Do not call base.OnPaint to fully take over rendering
            pevent.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = new Rectangle(0, 0, this.Width, this.Height);
            
            using (GraphicsPath path = GetRoundedRectangle(rect, _borderRadius))
            using (SolidBrush brush = new SolidBrush(this.Enabled ? _currentColor : Color.FromArgb(240, 240, 240)))
            {
                pevent.Graphics.FillPath(brush, path);
                
                // Add a very subtle standard border
                using (Pen pen = new Pen(Color.FromArgb(200, 200, 200), 1))
                {
                    pevent.Graphics.DrawPath(pen, path);
                }
            }

            // Draw text
            TextRenderer.DrawText(pevent.Graphics, this.Text, this.Font, rect, this.Enabled ? this.ForeColor : Color.Gray, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private GraphicsPath GetRoundedRectangle(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            float r2 = radius * 2f;

            if (radius <= 0)
            {
                path.AddRectangle(rect);
                return path;
            }

            path.AddArc(rect.X, rect.Y, r2, r2, 180, 90);
            path.AddArc(rect.Right - r2 - 1, rect.Y, r2, r2, 270, 90);
            path.AddArc(rect.Right - r2 - 1, rect.Bottom - r2 - 1, r2, r2, 0, 90);
            path.AddArc(rect.X, rect.Bottom - r2 - 1, r2, r2, 90, 90);
            path.CloseFigure();

            return path;
        }
    }
}
