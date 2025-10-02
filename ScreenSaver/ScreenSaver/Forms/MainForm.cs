using ScreenSaver.Services;
using Timer = System.Windows.Forms.Timer;

namespace ScreenSaver
{
    /// <summary>
    /// √лавна€ форма
    /// </summary>
    public partial class MainForm : Form
    {
        private readonly Timer timer;
        private readonly SnowfallService snowfallEngine;
        private readonly RenderService renderService;

        private Bitmap buffer;

        /// <summary>
        /// »нициализировать новый экземпл€р
        /// </summary>
        public MainForm()
        {
            FormBorderStyle = FormBorderStyle.None;
            WindowState = FormWindowState.Maximized;
            KeyPreview = true;
            DoubleBuffered = false;

            Image background = Properties.Resources.city;
            Image snowflake = Properties.Resources.snowflake;

            snowfallEngine = new SnowfallService(
                snowflake,
                Screen.PrimaryScreen!.Bounds.Width,
                Screen.PrimaryScreen.Bounds.Height,
                120);

            renderService = new RenderService(background, snowfallEngine);

            buffer = new Bitmap(ClientSize.Width, ClientSize.Height);

            timer = new Timer { Interval = 50 };
            timer.Tick += (_, _) =>
            {
                snowfallEngine.Update();
                OnPaintForm(new PaintEventArgs(CreateGraphics(), ClientRectangle));
            };
            timer.Start();
            KeyDown += (_, _) => Close();
            MouseDown += (_, _) => Close();
        }

        private void OnPaintForm(PaintEventArgs e)
        {

            using (Graphics g = Graphics.FromImage(buffer))
            {
                g.Clear(Color.Black);
                renderService.Render(g, ClientSize.Width, ClientSize.Height);
            }

            e.Graphics.DrawImage(buffer, 0, 0);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            buffer?.Dispose();
            buffer = new Bitmap(ClientSize.Width, ClientSize.Height);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            timer.Stop();
            buffer?.Dispose();
            base.OnFormClosed(e);
        }
    }
}
