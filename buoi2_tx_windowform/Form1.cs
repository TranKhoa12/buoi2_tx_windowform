namespace buoi2_tx_windowform
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // hàm thực thi
        private void Form1_Load(object sender, EventArgs e)
        {
            rdoNam.Checked = true; // radioButton Nam được chọn khi load trang
        }
    }
}
