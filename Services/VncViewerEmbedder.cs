using AOIManager.Native;
using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AOIManager.Services
{
    public class VncViewerEmbedder : IDisposable
    {
        private Process _vncProcess;
        private IntPtr _vncWindowHandle = IntPtr.Zero;
        private readonly Panel _targetPanel;

        public bool IsConnected => _vncProcess != null && !_vncProcess.HasExited;

        public VncViewerEmbedder(Panel targetPanel)
        {
            _targetPanel = targetPanel ?? throw new ArgumentNullException(nameof(targetPanel));
            _targetPanel.Resize += TargetPanel_Resize;
        }
        public void Connect(string vncExePath, string host, int port, string password)
        {
            try
            {
                if (IsConnected) return;

                int vncPort = port > 0 ? port : 5900;
                // CÚ PHÁP CHUẨN TIGHTVNC VIEWER 2.X (Tuyệt đối không thêm -showtoolbar=0)
                string arguments = $"-host={host} -port={vncPort} -password={password} -scale=auto";

                System.Diagnostics.Debug.WriteLine($"[VNC COMMAND]: \"{vncExePath}\" {arguments}");

                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = vncExePath,
                    Arguments = arguments,
                    UseShellExecute = false,
                    CreateNoWindow = false,
                    WindowStyle = ProcessWindowStyle.Minimized
                };

                _vncProcess = Process.Start(psi);

                ThreadPool.QueueUserWorkItem(_ => AttachVncWindow());
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[VNC ERROR]: {ex.Message}");
            }
        }
        private void AttachVncWindow()
        {
            try
            {
                if (_vncProcess == null || _vncProcess.HasExited) return;

                // Chờ VNC khởi tạo cửa sổ chính
                int timeout = 0;
                while (_vncProcess.MainWindowHandle == IntPtr.Zero && !_vncProcess.HasExited && timeout < 100)
                {
                    Thread.Sleep(50);
                    _vncProcess.Refresh();
                    timeout++;
                }

                if (_vncProcess.HasExited || _vncProcess.MainWindowHandle == IntPtr.Zero) return;

                // Cập nhật Handle mới
                _vncWindowHandle = _vncProcess.MainWindowHandle;

                if (_targetPanel != null && !_targetPanel.IsDisposed && _targetPanel.IsHandleCreated)
                {
                    _targetPanel.Invoke(new Action(async () =>
                    {
                        // 1. Nhúng vào Panel
                        NativeMethods.SetParent(_vncWindowHandle, _targetPanel.Handle);

                        // 2. Loại bỏ viền và thanh tiêu đề
                        int style = NativeMethods.GetWindowLong(_vncWindowHandle, NativeMethods.GWL_STYLE);
                        style &= ~NativeMethods.WS_BORDER;
                        style &= ~NativeMethods.WS_THICKFRAME;
                        style &= ~NativeMethods.WS_CAPTION;
                        NativeMethods.SetWindowLong(_vncWindowHandle, NativeMethods.GWL_STYLE, style);

                        // 3. THÊM MỚI: ẨN THANH TOOLBAR MẶC ĐỊNH CỦA TIGHTVNC
                        IntPtr hToolbar = NativeMethods.FindWindowEx(_vncWindowHandle, IntPtr.Zero, "ReBarWindow32", null);
                        if (hToolbar == IntPtr.Zero)
                        {
                            hToolbar = NativeMethods.FindWindowEx(_vncWindowHandle, IntPtr.Zero, "ToolbarWindow32", null);
                        }

                        if (hToolbar != IntPtr.Zero)
                        {
                            NativeMethods.ShowWindow(hToolbar, NativeMethods.SW_HIDE); // Ẩn hoàn toàn Toolbar
                        }

                        // 4. Scale lần 1
                        FitToContainer();

                        // 5. Delay nhẹ 150ms để TightVNC Viewer ổn định luồng Render rồi Scale lại lần 2
                        await Task.Delay(150);
                        FitToContainer();
                    }));
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ATTACH ERROR]: {ex.Message}");
            }
        }
        public void Stop()
        {
            try
            {
                if (_vncProcess != null && !_vncProcess.HasExited)
                {
                    _vncProcess.Kill();
                    _vncProcess.Dispose();
                }
            }
            catch { }
            finally
            {
                // RẤT QUAN TRỌNG: Reset hoàn toàn biến Handle cũ về Zero
                _vncProcess = null;
                _vncWindowHandle = IntPtr.Zero;
            }
        }
        public void FitToContainer()
        {
            if (_vncWindowHandle == IntPtr.Zero || _targetPanel == null || _targetPanel.IsDisposed)
                return;

            try
            {
                // 1. Ép lại Style cửa sổ về dạng CHILD (Con của Panel)
                int style = NativeMethods.GetWindowLong(_vncWindowHandle, NativeMethods.GWL_STYLE);
                style &= ~NativeMethods.WS_BORDER;
                style &= ~NativeMethods.WS_THICKFRAME;
                style &= ~NativeMethods.WS_POPUP; // Xóa cờ POPUP do Fullscreen tạo ra
                style |= NativeMethods.WS_CHILD;   // Ép lại cờ CHILD
                NativeMethods.SetWindowLong(_vncWindowHandle, NativeMethods.GWL_STYLE, style);

                // 2. Tước quyền TOPMOST nếu TightVNC cố gắng trồi lên trên cùng
                NativeMethods.SetWindowPos(
                    _vncWindowHandle,
                    NativeMethods.HWND_NOTOPMOST,
                    0, 0,
                    _targetPanel.Width,
                    _targetPanel.Height,
                    NativeMethods.SWP_FRAMECHANGED | NativeMethods.SWP_NOACTIVATE
                );

                // 3. Căn chỉnh vị trí và kích thước về đúng gốc (0,0) của Panel
                NativeMethods.MoveWindow(_vncWindowHandle, 0, 0, _targetPanel.Width, _targetPanel.Height, true);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[FitToContainer Error]: {ex.Message}");
            }
        }

        private void TargetPanel_Resize(object sender, EventArgs e)
        {
            FitToContainer();
        }


        public void Dispose()
        {
            if (_targetPanel != null)
            {
                _targetPanel.Resize -= TargetPanel_Resize;
            }
            Stop();
        }
    }
}
