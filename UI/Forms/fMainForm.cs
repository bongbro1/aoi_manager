using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using AOIManager.UI.Controls;
using AOIManager.UI.Models;

namespace AOIManager.UI.Forms
{
    public partial class fMainForm : Form
    {
        private readonly List<uMachineControl> _machineControls = new List<uMachineControl>();
        private uMachineControl _fullScreenMachine = null;

        public fMainForm()
        {
            InitializeComponent();
        }

        private void fMainForm_Load(object sender, EventArgs e)
        {
            CreateMachineControls();
        }

        private async void CreateMachineControls()
        {
            tableLayoutPanelMachine.SuspendLayout();

            tableLayoutPanelMachine.Controls.Clear();
            _machineControls.Clear();

            // Cấu hình lưới 3x2 (6 máy)
            tableLayoutPanelMachine.ColumnCount = 3;
            tableLayoutPanelMachine.RowCount = 2;

            tableLayoutPanelMachine.ColumnStyles.Clear();
            tableLayoutPanelMachine.RowStyles.Clear();

            for (int i = 0; i < 3; i++)
            {
                tableLayoutPanelMachine.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333f));
            }

            for (int i = 0; i < 2; i++)
            {
                tableLayoutPanelMachine.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            }

            // Danh sách các tác vụ kết nối song song
            var connectTasks = new List<Task>();

            for (int i = 0; i < 6; i++)
            {
                //if (i > 0)
                //    continue;
                var machine = new uMachineControl
                {
                    Dock = DockStyle.Fill,
                    Margin = new Padding(3),
                };

                // Đăng ký sự kiện phóng to màn hình
                machine.FullScreenRequested += Machine_FullScreenRequested;

                tableLayoutPanelMachine.Controls.Add(machine);
                _machineControls.Add(machine);

                // Dữ liệu mẫu (Bạn có thể load từ File/Database ở đây)
                var info = new VncMachineInfo
                {
                    MachineName = $"Machine {i + 1}",
                    IP = (i == 0) ? "192.168.101.115" : $"192.168.101.{116 + i}",
                    Port = 5900,
                    Password = "1"
                };

                machine.Bind(info);

                // Kết nối VNC cho từng máy
                connectTasks.Add(machine.ConnectAsync());
            }

            tableLayoutPanelMachine.ResumeLayout();

            // Chờ tất cả tiến trình VNC khởi chạy
            await Task.WhenAll(connectTasks);
        }

        /// <summary>
        /// Xử lý sự kiện bấm nút FullScreen / Zoom trên uMachineControl
        /// </summary>
        private void Machine_FullScreenRequested(object sender, EventArgs e)
        {
            if (sender is uMachineControl machine)
            {
                if (_fullScreenMachine == null)
                {
                    EnterFullScreen(machine);
                }
                else
                {
                    ExitFullScreen();
                }
            }
        }
        private void EnterFullScreen(uMachineControl machine)
        {
            _fullScreenMachine = machine;

            tableLayoutPanelMachine.SuspendLayout();

            // Ẩn tất cả các máy khác trong lưới
            foreach (Control ctrl in tableLayoutPanelMachine.Controls)
            {
                if (ctrl != machine)
                {
                    ctrl.Visible = false;
                }
            }

            // Cho ô chọn chiếm full bảng
            tableLayoutPanelMachine.SetColumnSpan(machine, tableLayoutPanelMachine.ColumnCount);
            tableLayoutPanelMachine.SetRowSpan(machine, tableLayoutPanelMachine.RowCount);

            // Xoay Layout của uMachineControl: Chuyển Thông tin/Cấu hình sang BÊN PHẢI
            machine.SetZoomMode(true);

            tableLayoutPanelMachine.ResumeLayout();
        }

        private void ExitFullScreen()
        {
            if (_fullScreenMachine == null) return;

            tableLayoutPanelMachine.SuspendLayout();

            // 1. Trả Layout của ô vừa phóng to về dạng dọc mặc định
            _fullScreenMachine.SetZoomMode(false);
            _fullScreenMachine.ResetFullscreenButton();

            // 2. Reset lại Span của máy vừa phóng to về 1 cell duy nhất
            tableLayoutPanelMachine.SetColumnSpan(_fullScreenMachine, 1);
            tableLayoutPanelMachine.SetRowSpan(_fullScreenMachine, 1);

            // 3. ÉP LẠI TỶ LỆ CỘT VÀ HÀNG CHUẨN CỦA TABLELAYOUTPANEL
            // (Đảm bảo 3 cột = 33.33%, 2 hàng = 50% bằng nhau tuyệt đối)
            tableLayoutPanelMachine.ColumnStyles.Clear();
            for (int i = 0; i < tableLayoutPanelMachine.ColumnCount; i++)
            {
                tableLayoutPanelMachine.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / tableLayoutPanelMachine.ColumnCount));
            }

            tableLayoutPanelMachine.RowStyles.Clear();
            for (int i = 0; i < tableLayoutPanelMachine.RowCount; i++)
            {
                tableLayoutPanelMachine.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / tableLayoutPanelMachine.RowCount));
            }

            // 4. Hiện lại tất cả các máy trong lưới
            foreach (Control ctrl in tableLayoutPanelMachine.Controls)
            {
                ctrl.Visible = true;
            }

            tableLayoutPanelMachine.ResumeLayout(true);

            // 5. Căn chỉnh lại kích thước hiển thị VNC của TẤT CẢ các ô về đúng khung mới
            foreach (var machine in _machineControls)
            {
                machine.RefreshVncLayout(); // Bổ sung hàm gọi Scale bên dưới
            }

            _fullScreenMachine = null;
        }


        /// <summary>
        /// Đảm bảo dọn dẹp sạch sẽ toàn bộ các tiến trình tvnviewer.exe khi đóng Form
        /// </summary>
        private async void fMainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            var disconnectTasks = new List<Task>();

            foreach (var machine in _machineControls)
            {
                disconnectTasks.Add(machine.DisconnectAsync());
            }

            await Task.WhenAll(disconnectTasks);
        }
    }
}