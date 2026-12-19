namespace bai01
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblTieuDe = new Label();
            lblHuongDan = new Label();
            btnDongBo = new Button();
            btnBatDongBo = new Button();
            lblTrangThai = new Label();
            btnClickThu = new Button();
            lblDemClick = new Label();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTieuDe.Location = new Point(20, 15);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(480, 35);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "DEMO: ĐỒNG BỘ vs BẤT ĐỒNG BỘ";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblHuongDan
            // 
            lblHuongDan.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblHuongDan.ForeColor = Color.DimGray;
            lblHuongDan.Location = new Point(30, 55);
            lblHuongDan.Name = "lblHuongDan";
            lblHuongDan.Size = new Size(460, 65);
            lblHuongDan.TabIndex = 1;
            lblHuongDan.Text = "Bấm 1 trong 2 nút bên dưới (mỗi nút chờ 3 giây), rồi NGAY LẬP TỨC thử bấm nút 'Click thử' nhiều lần để xem Form có phản hồi không.";
            // 
            // btnDongBo
            // 
            btnDongBo.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDongBo.Location = new Point(30, 125);
            btnDongBo.Name = "btnDongBo";
            btnDongBo.Size = new Size(220, 42);
            btnDongBo.TabIndex = 2;
            btnDongBo.Text = "Tải dữ liệu (Đồng bộ)";
            btnDongBo.UseVisualStyleBackColor = true;
            btnDongBo.Click += btnDongBo_Click;
            // 
            // btnBatDongBo
            // 
            btnBatDongBo.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBatDongBo.Location = new Point(270, 125);
            btnBatDongBo.Name = "btnBatDongBo";
            btnBatDongBo.Size = new Size(220, 42);
            btnBatDongBo.TabIndex = 3;
            btnBatDongBo.Text = "Tải dữ liệu (Bất đồng bộ)";
            btnBatDongBo.UseVisualStyleBackColor = true;
            btnBatDongBo.Click += btnBatDongBo_Click;
            // 
            // lblTrangThai
            // 
            lblTrangThai.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTrangThai.ForeColor = Color.DarkBlue;
            lblTrangThai.Location = new Point(20, 182);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(480, 32);
            lblTrangThai.TabIndex = 4;
            lblTrangThai.Text = "Sẵn sàng. Hãy bấm 1 trong 2 nút bên dưới.";
            lblTrangThai.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnClickThu
            // 
            btnClickThu.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClickThu.Location = new Point(155, 222);
            btnClickThu.Name = "btnClickThu";
            btnClickThu.Size = new Size(210, 40);
            btnClickThu.TabIndex = 5;
            btnClickThu.Text = "Click thử (xem Form)";
            btnClickThu.UseVisualStyleBackColor = true;
            btnClickThu.Click += btnClickThu_Click;
            // 
            // lblDemClick
            // 
            lblDemClick.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDemClick.ForeColor = Color.SeaGreen;
            lblDemClick.Location = new Point(20, 272);
            lblDemClick.Name = "lblDemClick";
            lblDemClick.Size = new Size(480, 28);
            lblDemClick.TabIndex = 6;
            lblDemClick.Text = "Số lần bấm nút 'Click thử' trong lúc chờ: 0";
            lblDemClick.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(520, 315);
            Controls.Add(lblDemClick);
            Controls.Add(btnClickThu);
            Controls.Add(lblTrangThai);
            Controls.Add(btnBatDongBo);
            Controls.Add(btnDongBo);
            Controls.Add(lblHuongDan);
            Controls.Add(lblTieuDe);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Demo Async/Await";
            ResumeLayout(false);
        }

        #endregion

        private Label lblTieuDe;
        private Label lblHuongDan;
        private Button btnDongBo;
        private Button btnBatDongBo;
        private Label lblTrangThai;
        private Button btnClickThu;
        private Label lblDemClick;
    }
}
