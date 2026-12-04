using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Sign_In_GUI
{
    public partial class Timetable_Form : Form
    {
        // was: class Block
        // added 'internal' for testing purpose
        internal class Block
        {
            public string Code, Name, Room;
            public int Day, Start, End, Lane, Lanes, ColorIndex;
        }

        // double-buffered panel so the drawing doesn't flicker
        class BufferedPanel : Panel
        {
            public BufferedPanel() { DoubleBuffered = true; ResizeRedraw = true; }
        }

        static readonly string[] Days = { "Mon", "Tue", "Wed", "Thu", "Fri" };

        static readonly Color[] Light =
        {
            Color.FromArgb(255, 175, 85),  Color.FromArgb(190, 165, 235), Color.FromArgb(120, 100, 180),
            Color.FromArgb(95, 195, 195),  Color.FromArgb(115, 175, 240), Color.FromArgb(135, 205, 115),
            Color.FromArgb(240, 145, 165)
        };
        static readonly Color[] Dark =
        {
            Color.FromArgb(232, 100, 30),  Color.FromArgb(110, 75, 170),  Color.FromArgb(60, 40, 110),
            Color.FromArgb(30, 130, 140),  Color.FromArgb(40, 100, 190),  Color.FromArgb(60, 140, 60),
            Color.FromArgb(190, 70, 100)
        };

        // was: readonly List<Block> blocks = ...
        internal readonly List<Block> blocks = new List<Block>();
        readonly Panel canvas = new BufferedPanel();
        // was: int startHour = 8, endHour = 18;
        internal int startHour = 8, endHour = 18;      // widened automatically if a class falls outside

        public Timetable_Form()
        {
            InitializeComponent();

            // remove the old grid if it is still on the form
            for (int i = Controls.Count - 1; i >= 0; i--)
                if (Controls[i] is DataGridView) Controls.RemoveAt(i);

            Text = "My Timetable";
            Size = new Size(1000, 700);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.White;

            canvas.Dock = DockStyle.Fill;
            canvas.BackColor = Color.White;
            canvas.Paint += Canvas_Paint;
            Controls.Add(canvas);

            LoadBlocks();
        }

        private void LoadBlocks()
        {
            string id = Session.Studentname ?? "";

            // only courses the student has a seat in
            DataRow[] mine = CourseData.Enrollments.Select(
                "StudentId = '" + id.Replace("'", "''") + "' AND Status = 'Registered'");

            foreach (DataRow en in mine)
            {
                string code = en["CourseCode"].ToString();
                DataRow[] c = CourseData.Courses.Select("Code = '" + code + "'");
                if (c.Length == 0) continue;

                int day = Array.IndexOf(Days, c[0]["Day"].ToString());
                if (day < 0) continue;

                int start, end;
                if (!TryParseRange(c[0]["Time"].ToString(), out start, out end)) continue;

                blocks.Add(new Block
                {
                    Code = code,
                    Name = c[0]["Name"].ToString(),
                    Room = c[0]["Room"].ToString(),
                    Day = day,
                    Start = start,
                    End = end,
                    ColorIndex = blocks.Count
                });

                startHour = Math.Min(startHour, start / 60);
                endHour = Math.Max(endHour, (end + 59) / 60);
            }

            AssignLanes();
        }

        // classes that overlap on the same day are drawn side by side
        private void AssignLanes()
        {
            for (int d = 0; d < Days.Length; d++)
            {
                List<Block> today = blocks.FindAll(b => b.Day == d);
                today.Sort((a, b) => a.Start.CompareTo(b.Start));

                List<int> laneEnds = new List<int>();
                foreach (Block b in today)
                {
                    int lane = laneEnds.FindIndex(end => end <= b.Start);
                    if (lane < 0) { laneEnds.Add(b.End); lane = laneEnds.Count - 1; }
                    else laneEnds[lane] = b.End;
                    b.Lane = lane;
                }
                foreach (Block b in today) b.Lanes = Math.Max(1, laneEnds.Count);
            }
        }

        private void Canvas_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.White);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            int w = canvas.ClientSize.Width, h = canvas.ClientSize.Height;
            const int left = 60, top = 50;
            int colW = (w - left - 1) / Days.Length;
            int hours = endHour - startHour;
            float hourH = (h - top - 1) / (float)hours;
            if (colW <= 20 || hourH <= 10) return;

            using (Font headFont = new Font("Segoe UI", 12f))
            using (Font timeFont = new Font("Segoe UI", 8.5f))
            using (Font codeFont = new Font("Segoe UI", 10f, FontStyle.Bold))
            using (Font textFont = new Font("Segoe UI", 8.5f))
            using (Pen hourPen = new Pen(Color.FromArgb(218, 218, 218)))
            using (Pen halfPen = new Pen(Color.FromArgb(240, 240, 240)))
            using (StringFormat center = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            using (StringFormat right = new StringFormat { Alignment = StringAlignment.Far })
            {
                // day headers
                for (int d = 0; d < Days.Length; d++)
                {
                    int x = left + d * colW;

                    using (var brush = new SolidBrush(Color.FromArgb(70, 70, 70)))
                        g.DrawString(Days[d], headFont, brush, new RectangleF(x, 4, colW, top - 8), center);
                }

                // hour lines, half-hour lines, time labels
                for (int i = 0; i <= hours; i++)
                {
                    float y = top + i * hourH;
                    g.DrawLine(hourPen, left, y, left + colW * Days.Length, y);

                    if (i < hours)
                    {
                        g.DrawLine(halfPen, left, y + hourH / 2, left + colW * Days.Length, y + hourH / 2);
                        g.DrawString(string.Format("{0:00}:00", startHour + i), timeFont, Brushes.Gray,
                            new RectangleF(0, y + 1, left - 6, 16), right);
                    }
                }
                for (int d = 0; d <= Days.Length; d++)
                    g.DrawLine(hourPen, left + d * colW, top, left + d * colW, h);

                // class blocks
                foreach (Block b in blocks)
                {
                    float y1 = top + (b.Start - startHour * 60) / 60f * hourH;
                    float y2 = top + (b.End - startHour * 60) / 60f * hourH;
                    float laneW = (colW - 6f) / b.Lanes;
                    float x = left + b.Day * colW + 3 + b.Lane * laneW;

                    RectangleF r = new RectangleF(x, y1 + 1, laneW - 2, y2 - y1 - 2);
                    if (r.Height < 4 || r.Width < 4) continue;

                    Color light = Light[b.ColorIndex % Light.Length];
                    Color dark = Dark[b.ColorIndex % Dark.Length];

                    using (var fill = new LinearGradientBrush(r, light, dark, 90f))
                        g.FillRectangle(fill, r);
                    using (var stripe = new SolidBrush(Color.FromArgb(120, 0, 0, 0)))
                        g.FillRectangle(stripe, r.X, r.Y, 5, r.Height);       // dark left edge
                    using (var border = new Pen(dark))
                        g.DrawRectangle(border, r.X, r.Y, r.Width, r.Height);

                    g.SetClip(r);
                    RectangleF tr = new RectangleF(r.X + 9, r.Y + 4, r.Width - 12, r.Height - 6);
                    g.DrawString(b.Code, codeFont, Brushes.White, tr);

                    float codeH = g.MeasureString(b.Code, codeFont).Height;
                    string details = b.Name + "\n" + Hm(b.Start) + " - " + Hm(b.End) + "\nRoom " + b.Room;
                    g.DrawString(details, textFont, Brushes.White,
                        new RectangleF(tr.X, tr.Y + codeH, tr.Width, tr.Height - codeH));
                    g.ResetClip();
                }

                if (blocks.Count == 0)
                    g.DrawString("No registered courses yet.", headFont, Brushes.Gray,
                        new RectangleF(left, top, colW * Days.Length, h - top), center);
            }
        }
        // was: private static string Hm(int minutes)
        internal static string Hm(int minutes)
        {
            return string.Format("{0:00}:{1:00}", minutes / 60, minutes % 60);
        }

        // was: private static bool TryParseRange(...)
        internal static bool TryParseRange(string text, out int startMin, out int endMin) // "09:00-10:30" -> 540 and 630 (minutes since midnight)
        {
            startMin = 0;
            endMin = 0;

            string[] p = text.Split('-');
            if (p.Length != 2) return false;

            TimeSpan from, to;
            if (!TimeSpan.TryParse(p[0].Trim(), out from)) return false;
            if (!TimeSpan.TryParse(p[1].Trim(), out to)) return false;

            startMin = (int)from.TotalMinutes;
            endMin = (int)to.TotalMinutes;
            return true;
        }
    }
}