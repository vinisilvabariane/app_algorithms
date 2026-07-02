using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Algoritimos.Algorithms;
using Algoritimos.Models;
using Algoritimos.Services;

namespace Algoritimos.Forms
{
    public partial class MainForm : Form
    {
        private static readonly Color ColorPrimary = Color.FromArgb(79, 70, 229);
        private static readonly Color ColorPrimaryHover = Color.FromArgb(99, 102, 241);
        private static readonly Color ColorPrimaryDown = Color.FromArgb(67, 56, 202);
        private static readonly Color ColorDanger = Color.FromArgb(220, 38, 38);
        private static readonly Color ColorDangerHover = Color.FromArgb(239, 68, 68);
        private static readonly Color ColorDangerDown = Color.FromArgb(185, 28, 28);
        private static readonly Color ColorDisabled = Color.FromArgb(203, 213, 225);
        private static readonly Color ColorHeaderBg = Color.FromArgb(30, 41, 59);
        private static readonly Color ColorPageBg = Color.FromArgb(243, 244, 246);
        private static readonly Color ColorBorder = Color.FromArgb(226, 232, 240);
        private static readonly Color ColorTextMuted = Color.FromArgb(100, 116, 139);
        private static readonly Color ColorTextDark = Color.FromArgb(30, 41, 59);

        private CancellationTokenSource? _cancellationTokenSource;
        private int _selectedSampleSize = 1_000;

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            UpdateSampleSizeButtonStyles();
        }

        #region Custom title bar (FormBorderStyle.None replacement)

        private const int ResizeBorderThickness = 6;

        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int WM_NCHITTEST = 0x0084;
        private const int WM_GETMINMAXINFO = 0x0024;
        private const int HTCAPTION = 0x2;
        private const int HTLEFT = 10;
        private const int HTRIGHT = 11;
        private const int HTTOP = 12;
        private const int HTTOPLEFT = 13;
        private const int HTTOPRIGHT = 14;
        private const int HTBOTTOM = 15;
        private const int HTBOTTOMLEFT = 16;
        private const int HTBOTTOMRIGHT = 17;

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

        [StructLayout(LayoutKind.Sequential)]
        private struct POINT
        {
            public int X;
            public int Y;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct MINMAXINFO
        {
            public POINT ptReserved;
            public POINT ptMaxSize;
            public POINT ptMaxPosition;
            public POINT ptMinTrackSize;
            public POINT ptMaxTrackSize;
        }

        /// <summary>
        /// Dragging the header (an empty area, or the title/subtitle text) moves the
        /// window exactly like a native title bar, including Aero Snap — Windows
        /// treats this the same as a real WM_NCLBUTTONDOWN on HTCAPTION.
        /// </summary>
        private void TitleBar_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                return;
            }

            ReleaseCapture();
            SendMessage(Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
        }

        private void TitleBar_DoubleClick(object? sender, EventArgs e)
        {
            ToggleMaximizeRestore();
        }

        private void MinimizeButton_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }

        private void MaximizeRestoreButton_Click(object sender, EventArgs e)
        {
            ToggleMaximizeRestore();
        }

        private void CloseButton_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void ToggleMaximizeRestore()
        {
            WindowState = WindowState == FormWindowState.Maximized
                ? FormWindowState.Normal
                : FormWindowState.Maximized;
        }

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);

            switch (m.Msg)
            {
                case WM_GETMINMAXINFO:
                    // FormBorderStyle.None drops the OS logic that keeps a maximized
                    // window inside the working area, so it would otherwise cover the
                    // taskbar. Recompute the maximized bounds ourselves.
                    FixMaximizedBounds(ref m);
                    break;
                case WM_NCHITTEST:
                    // Recreate the resize-border hit zones the native frame used to
                    // provide. Interior points (including the header) are left as
                    // whatever base.WndProc already resolved (HTCLIENT), so child
                    // controls and the drag handler above keep working normally.
                    ApplyResizeBorderHitTest(ref m);
                    break;
            }
        }

        private void FixMaximizedBounds(ref Message m)
        {
            var mmi = Marshal.PtrToStructure<MINMAXINFO>(m.LParam);

            Screen screen = Screen.FromHandle(Handle);
            Rectangle workingArea = screen.WorkingArea;
            Rectangle bounds = screen.Bounds;

            mmi.ptMaxPosition.X = workingArea.Left - bounds.Left;
            mmi.ptMaxPosition.Y = workingArea.Top - bounds.Top;
            mmi.ptMaxSize.X = workingArea.Width;
            mmi.ptMaxSize.Y = workingArea.Height;
            mmi.ptMinTrackSize.X = MinimumSize.Width;
            mmi.ptMinTrackSize.Y = MinimumSize.Height;

            Marshal.StructureToPtr(mmi, m.LParam, true);
        }

        private void ApplyResizeBorderHitTest(ref Message m)
        {
            if (WindowState != FormWindowState.Normal)
            {
                return;
            }

            int lParam = m.LParam.ToInt32();
            var screenPoint = new Point((short)(lParam & 0xFFFF), (short)((lParam >> 16) & 0xFFFF));
            Point p = PointToClient(screenPoint);

            bool onLeft = p.X <= ResizeBorderThickness;
            bool onRight = p.X >= ClientSize.Width - ResizeBorderThickness;
            bool onTop = p.Y <= ResizeBorderThickness;
            bool onBottom = p.Y >= ClientSize.Height - ResizeBorderThickness;

            if (onTop && onLeft) m.Result = (IntPtr)HTTOPLEFT;
            else if (onTop && onRight) m.Result = (IntPtr)HTTOPRIGHT;
            else if (onBottom && onLeft) m.Result = (IntPtr)HTBOTTOMLEFT;
            else if (onBottom && onRight) m.Result = (IntPtr)HTBOTTOMRIGHT;
            else if (onLeft) m.Result = (IntPtr)HTLEFT;
            else if (onRight) m.Result = (IntPtr)HTRIGHT;
            else if (onTop) m.Result = (IntPtr)HTTOP;
            else if (onBottom) m.Result = (IntPtr)HTBOTTOM;
        }

        #endregion

        private void SampleSizeButton_Click(object? sender, EventArgs e)
        {
            if (sender is not Button clicked)
            {
                return;
            }

            _selectedSampleSize = clicked == Sample1kButton ? 1_000
                : clicked == Sample10kButton ? 10_000
                : 100_000;

            UpdateSampleSizeButtonStyles();
        }

        private void UpdateSampleSizeButtonStyles()
        {
            foreach (var (button, size) in new (Button Button, int Size)[]
                     {
                         (Sample1kButton, 1_000),
                         (Sample10kButton, 10_000),
                         (Sample100kButton, 100_000),
                     })
            {
                bool selected = _selectedSampleSize == size;
                button.BackColor = selected ? ColorPrimary : Color.White;
                button.ForeColor = selected ? Color.White : ColorTextDark;
            }
        }

        private void CancelSortButton_Click(object sender, EventArgs e)
        {
            _cancellationTokenSource?.Cancel();
        }

        private async void BubbleSortButton_Click(object sender, EventArgs e) => await RunSortAsync(new BubbleSortAlgorithm());

        private async void ImprovedBubbleSortButton_Click(object sender, EventArgs e) => await RunSortAsync(new ImprovedBubbleSortAlgorithm());

        private async void InsertionSortButton_Click(object sender, EventArgs e) => await RunSortAsync(new InsertionSortAlgorithm());

        private async void SelectionSortButton_Click(object sender, EventArgs e) => await RunSortAsync(new SelectionSortAlgorithm());

        private async void MergeSortButton_Click(object sender, EventArgs e) => await RunSortAsync(new MergeSortAlgorithm());

        private async void QuickSortButton_Click(object sender, EventArgs e) => await RunSortAsync(new QuickSortAlgorithm());

        private async void HeapSortButton_Click(object sender, EventArgs e) => await RunSortAsync(new HeapSortAlgorithm());

        private async void RadixSortButton_Click(object sender, EventArgs e) => await RunSortAsync(new RadixSortAlgorithm());

        private async Task RunSortAsync(ISortAlgorithm algorithm)
        {
            int[] array = ArrayGenerator.CreateRandom(_selectedSampleSize);

            SetControlsEnabled(running: true);
            sortChart.SetData(null);
            lblStatus.Text = $"Executando {algorithm.Name}...";
            lblTimeValue.Text = "—";
            lblComparisonsValue.Text = "—";
            lblSwapsValue.Text = "—";
            progressBar1.Style = algorithm.HasDeterministicProgress ? ProgressBarStyle.Continuous : ProgressBarStyle.Marquee;
            progressBar1.Value = 0;

            _cancellationTokenSource = new CancellationTokenSource();
            var uiProgress = new Progress<int>(percent =>
                progressBar1.Value = Math.Clamp(percent, progressBar1.Minimum, progressBar1.Maximum));

            try
            {
                var token = _cancellationTokenSource.Token;
                var progressReporter = algorithm.HasDeterministicProgress ? uiProgress : null;
                SortResult result = await Task.Run(() => algorithm.Sort(array, progressReporter, token), token);

                sortChart.SetData(array);

                lblStatus.Text = $"{algorithm.Name} concluído.";
                lblTimeValue.Text = $"{result.ElapsedMilliseconds} ms";
                lblComparisonsValue.Text = result.Comparisons.ToString("N0");
                lblSwapsValue.Text = result.Swaps.ToString("N0");
            }
            catch (OperationCanceledException)
            {
                lblStatus.Text = "Operação cancelada.";
            }
            finally
            {
                progressBar1.Style = ProgressBarStyle.Continuous;
                progressBar1.Value = 0;
                SetControlsEnabled(running: false);
                _cancellationTokenSource?.Dispose();
                _cancellationTokenSource = null;
            }
        }

        private void SetControlsEnabled(bool running)
        {
            bool enabled = !running;

            foreach (var button in new[]
                     {
                         BubbleButton, ImprovedBubbleButton, InsertionButton, SelectionButton,
                         MergeButton, QuickButton, HeapButton, RadixButton,
                     })
            {
                button.Enabled = enabled;
                button.BackColor = enabled ? ColorPrimary : ColorDisabled;
            }

            foreach (var button in new[] { Sample1kButton, Sample10kButton, Sample100kButton })
            {
                button.Enabled = enabled;
            }

            if (enabled)
            {
                UpdateSampleSizeButtonStyles();
            }
            else
            {
                foreach (var button in new[] { Sample1kButton, Sample10kButton, Sample100kButton })
                {
                    button.BackColor = ColorDisabled;
                    button.ForeColor = Color.White;
                }
            }

            CancelSortButton.Enabled = running;
            CancelSortButton.BackColor = running ? ColorDanger : ColorDisabled;
        }
    }
}
