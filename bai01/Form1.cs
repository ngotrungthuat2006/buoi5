namespace bai01
{
    public partial class Form1 : Form
    {
        private int soLanBam = 0;

        public Form1()
        {
            InitializeComponent();
        }

    
        private void btnDongBo_Click(object sender, EventArgs e)
        {
            soLanBam = 0;
            lblDemClick.Text = "Số lần bấm nút 'Click thử' trong lúc chờ: 0";

            lblTrangThai.Text = "Đang tải (đồng bộ)...";
            lblTrangThai.Refresh(); 

            Thread.Sleep(3000); 

            lblTrangThai.Text = "Đã tải xong (đồng bộ)!";
        }

       
        private async void btnBatDongBo_Click(object sender, EventArgs e)
        {
            soLanBam = 0;
            lblDemClick.Text = "Số lần bấm nút 'Click thử' trong lúc chờ: 0";

            lblTrangThai.Text = "Đang tải (bất đồng bộ)...";

            await Task.Delay(3000);

            lblTrangThai.Text = "Đã tải xong (bất đồng bộ)!";
        }

        private void btnClickThu_Click(object sender, EventArgs e)
        {
            soLanBam++;
            lblDemClick.Text = $"Số lần bấm nút 'Click thử' trong lúc chờ: {soLanBam}";
        }
    }
}
