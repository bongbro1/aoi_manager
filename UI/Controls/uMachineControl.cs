using AOIManager.Services;
using AOIManager.UI.Models;
using System;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AOIManager.UI.Controls
{
    public partial class uMachineControl : UserControl
    {
        private readonly VncViewerEmbedder _vncEmbedder;

        public event EventHandler FullScreenRequested;

        // Lưu thông tin kết nối trực tiếp
        public VncMachineInfo MachineInfo { get; private set; }
        public Panel PreviewHost => pnlPreview;
        public string VncExePath { get; set; } = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tvnviewer.exe");

        public uMachineControl()
        {
            InitializeComponent();

            // Nhúng trực tiếp vào pnlPreview
            _vncEmbedder = new VncViewerEmbedder(pnlPreview);

            pnlPreview.Resize += (s, e) =>
            {
                _vncEmbedder?.FitToContainer();
            };
        }


        /// <summary>
        /// Binds thông tin máy vào UI và hiển thị thông tin
        /// </summary>
        public void Bind(VncMachineInfo machineInfo)
        {
            MachineInfo = machineInfo ?? throw new ArgumentNullException(nameof(machineInfo));

            lblMachineName.Text = MachineInfo.MachineName;
            lblIP.Text = MachineInfo.IP;

            SetStatus("Disconnected", Color.Red);
        }

        public async Task ConnectAsync()
        {
            if (MachineInfo == null) return;

            if (!File.Exists(VncExePath))
            {
                MessageBox.Show($"Không tìm thấy file tvnviewer.exe tại:\n{VncExePath}",
                                "Lỗi VNC Viewer", MessageBoxButtons.OK, MessageBoxIcon.Error);
                SetStatus("Error", Color.DarkRed);
                return;
            }

            SetStatus("Connecting...", Color.Orange);

            _vncEmbedder.Connect(
                vncExePath: VncExePath,
                host: MachineInfo.IP,
                port: MachineInfo.Port > 0 ? MachineInfo.Port : 5900,
                password: MachineInfo.Password
            );

            // Cập nhật giao diện sau khi gửi lệnh mở process
            SetStatus("Online", Color.LimeGreen);

            await Task.CompletedTask;
        }

        public async Task DisconnectAsync()
        {
            _vncEmbedder.Stop();
            SetStatus("Offline", Color.Red);
            await Task.CompletedTask;
        }

        private void SetStatus(string text, Color color)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => SetStatus(text, color)));
                return;
            }

            lblStatus.Text = text;
            lblStatus.ForeColor = color;
        }
        private void btnFullscreen_Click(object sender, EventArgs e)
        {
            // 1. Toggle text trên Button
            if (btnFullscreen.Text == "Phóng to")
            {
                btnFullscreen.Text = "Thu nhỏ";
            }
            else
            {
                btnFullscreen.Text = "Phóng to";
            }

            FullScreenRequested?.Invoke(this, EventArgs.Empty);
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            _vncEmbedder?.Dispose();
            base.OnHandleDestroyed(e);
        }

        private async void btnConnect_Click(object sender, EventArgs e)
        {
            if (MachineInfo == null)
            {
                MachineInfo = new VncMachineInfo();
            }

            MachineInfo.IP = txtIP.Text.Trim();
            MachineInfo.Password = txtPassword.Text;

            if (int.TryParse(txtPort.Text.Trim(), out int port))
            {
                MachineInfo.Port = port;
            }

            lblIP.Text = $"IP : {MachineInfo.IP}";

            await ConnectAsync();
        }

        /// <summary>
        /// Chuyển đổi Layout giữa chế độ Lưới (Grid) và Phóng to (Zoom)
        /// </summary>
        public void SetZoomMode(bool isZoomed)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => SetZoomMode(isZoomed)));
                return;
            }

            tblMainLayout.SuspendLayout();

            if (isZoomed)
            {
                // =========================================================
                // --- CHẾ ĐỘ PHÓNG TO (ZOOM MODE): 2 CỘT ---
                // Cột 0 (Trái): Màn hình VNC chiếm 100% không gian lớn
                // Cột 1 (Phải): GroupBox Thông tin/Cấu hình cố định rộng 190px
                // =========================================================
                tblMainLayout.ColumnCount = 2;
                tblMainLayout.RowCount = 2;

                tblMainLayout.ColumnStyles.Clear();
                tblMainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F)); // Cột 0: Tự phình to
                tblMainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190F)); // Cột 1: Cố định 190px

                tblMainLayout.RowStyles.Clear();
                tblMainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));  // Dòng 0: Tên máy
                tblMainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F)); // Dòng 1: Màn VNC + gbConfig

                // Cột 0 (Trái): Tên máy + Màn VNC
                tblMainLayout.SetCellPosition(lblMachineName, new TableLayoutPanelCellPosition(0, 0));
                tblMainLayout.SetCellPosition(pnlPreview, new TableLayoutPanelCellPosition(0, 1));
                tblMainLayout.SetRowSpan(pnlPreview, 1);

                // Cột 1 (Phải): Đẩy gbConfig sang bên phải
                tblMainLayout.SetCellPosition(gbConfig, new TableLayoutPanelCellPosition(1, 1));
                tblMainLayout.SetRowSpan(gbConfig, 1);

                // Sắp xếp lại các nút trong gbConfig thành HÀNG DỌC khi sang cột bên phải
                RearrangeGbConfigLayout(true);
            }
            else
            {
                // =========================================================
                // --- CHẾ ĐỘ MẶC ĐỊNH (GRID MODE): 1 CỘT (Xếp dọc) ---
                // Dòng 0: Tên máy (25px)
                // Dòng 1: Màn VNC (Percent 100F - Hút trọn chiều cao còn lại)
                // Dòng 2: gbConfig (Absolute 82px - Chiều cao vừa đủ)
                // =========================================================
                tblMainLayout.ColumnCount = 1;
                tblMainLayout.RowCount = 3;

                tblMainLayout.ColumnStyles.Clear();
                tblMainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

                tblMainLayout.RowStyles.Clear();
                tblMainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));   // Dòng 0: Tên máy
                tblMainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F)); // Dòng 1: Màn hình VNC cao to tối đa
                tblMainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 82F));  // Dòng 2: Khung thông tin dưới

                // Reset Span
                tblMainLayout.SetColumnSpan(lblMachineName, 1);
                tblMainLayout.SetRowSpan(lblMachineName, 1);
                tblMainLayout.SetColumnSpan(pnlPreview, 1);
                tblMainLayout.SetRowSpan(pnlPreview, 1);
                tblMainLayout.SetColumnSpan(gbConfig, 1);
                tblMainLayout.SetRowSpan(gbConfig, 1);

                // Đặt vị trí
                tblMainLayout.SetCellPosition(lblMachineName, new TableLayoutPanelCellPosition(0, 0));
                tblMainLayout.SetCellPosition(pnlPreview, new TableLayoutPanelCellPosition(0, 1));
                tblMainLayout.SetCellPosition(gbConfig, new TableLayoutPanelCellPosition(0, 2));

                // Khôi phục vị trí HÀNG NGANG cho gbConfig ở chế độ Lưới
                RearrangeGbConfigLayout(false);
            }

            tblMainLayout.ResumeLayout(true);

            // Ép TightVNC Viewer vẽ lại vừa khít khung
            _vncEmbedder?.FitToContainer();
        }

        /// <summary>
        /// Hàm tự động sắp xếp lại vị trí các control bên trong gbConfig tùy theo chế độ Zoom hay Lưới
        /// </summary>
        private void RearrangeGbConfigLayout(bool isVertical)
        {
            if (isVertical)
            {
                // --- CỘT DỌC (Dùng khi Phóng to) ---
                lblIP.Location = new System.Drawing.Point(10, 20);
                lblStatus.Location = new System.Drawing.Point(10, 40);

                lblIpInput.Location = new System.Drawing.Point(10, 65);
                txtIP.Location = new System.Drawing.Point(50, 62);
                txtIP.Size = new System.Drawing.Size(120, 20);

                lblPortInput.Location = new System.Drawing.Point(10, 92);
                txtPort.Location = new System.Drawing.Point(50, 89);
                txtPort.Size = new System.Drawing.Size(120, 20);

                lblPassInput.Location = new System.Drawing.Point(10, 119);
                txtPassword.Location = new System.Drawing.Point(50, 116);
                txtPassword.Size = new System.Drawing.Size(120, 20);

                btnConnect.Location = new System.Drawing.Point(10, 145);
                btnConnect.Size = new System.Drawing.Size(160, 25);

                btnDisconnect.Location = new System.Drawing.Point(10, 175);
                btnDisconnect.Size = new System.Drawing.Size(160, 25);

                btnFullscreen.Location = new System.Drawing.Point(10, 205);
                btnFullscreen.Size = new System.Drawing.Size(160, 25);
            }
            else
            {
                // --- HÀNG NGANG (Dùng khi ở lưới mặc định) ---
                lblIP.Location = new System.Drawing.Point(10, 18);
                lblStatus.Location = new System.Drawing.Point(10, 46);

                lblIpInput.Location = new System.Drawing.Point(132, 16);
                txtIP.Location = new System.Drawing.Point(167, 13);
                txtIP.Size = new System.Drawing.Size(120, 20);

                lblPortInput.Location = new System.Drawing.Point(302, 16);
                txtPort.Location = new System.Drawing.Point(337, 13);
                txtPort.Size = new System.Drawing.Size(50, 20);

                lblPassInput.Location = new System.Drawing.Point(132, 48);
                txtPassword.Location = new System.Drawing.Point(167, 45);
                txtPassword.Size = new System.Drawing.Size(120, 20);

                btnConnect.Location = new System.Drawing.Point(304, 40);
                btnConnect.Size = new System.Drawing.Size(80, 25);

                btnDisconnect.Location = new System.Drawing.Point(394, 40);
                btnDisconnect.Size = new System.Drawing.Size(80, 25);

                btnFullscreen.Location = new System.Drawing.Point(393, 13);
                btnFullscreen.Size = new System.Drawing.Size(81, 21);
            }
        }
        private async void btnDisconnect_Click(object sender, EventArgs e)
        {
            await DisconnectAsync();
        }

        public void ResetFullscreenButton()
        {
            if (btnFullscreen.InvokeRequired)
            {
                btnFullscreen.Invoke(new Action(ResetFullscreenButton));
                return;
            }

            btnFullscreen.Text = "Phóng to";
        }

        public void RefreshVncLayout()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(RefreshVncLayout));
                return;
            }

            _vncEmbedder?.FitToContainer();
        }
    }
}