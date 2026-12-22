using System;
using System.Collections.Specialized;
using System.Net;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Windows.Forms;

namespace ThanNgocHuan_2023606980_Call
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Hienthi();
        }

        private void Hienthi()
        {
            try
            {
                string link = "http://localhost:61288/api/th/ds";
                HttpWebRequest req = HttpWebRequest.CreateHttp(link);
                using (WebResponse res = req.GetResponse())
                {
                    DataContractJsonSerializer js = new DataContractJsonSerializer(typeof(Sinhvien[]));
                    object data = js.ReadObject(res.GetResponseStream());
                    dataGridView1.DataSource = data;
                }
            }
            catch (WebException)
            {
                MessageBox.Show("Không tải được danh sách. Hãy kiểm tra Web API.", "Thông báo");
            }
        }

        private void btnDanhsach_Click(object sender, EventArgs e)
        {
            Hienthi();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (txthoten.Text.Trim() == "" || (txtmalop.Text.Trim() != "" && !int.TryParse(txtmalop.Text, out _)))
            {
                MessageBox.Show("Kiểm tra lại họ tên và mã lớp.", "Thông báo");
                return;
            }

            string url = "http://localhost:61288/api/th/themsv";
            using (var client = new WebClient())
            {
                var sv = new NameValueCollection();
                sv["hoten"] = txthoten.Text;
                sv["diachi"] = txtdiachi.Text;
                sv["dienthoai"] = txtdienthoai.Text;
                sv["malop"] = txtmalop.Text;
                sv["anh"] = txtanh.Text;
                try
                {
                    var response = client.UploadValues(url, sv);
                    string msg = Encoding.UTF8.GetString(response);
                    MessageBox.Show("Kết quả thêm: " + msg);
                    Hienthi();
                }
                catch (WebException)
                {
                    MessageBox.Show("Không gọi được API thêm sinh viên.", "Thông báo");
                }
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtmasv.Text, out int masv))
            {
                MessageBox.Show("Nhập mã sinh viên cần xóa.", "Thông báo");
                return;
            }

            string str = string.Format("?masv={0}", masv);
            string url = "http://localhost:61288/api/th/xoasv" + str;
            WebRequest req = WebRequest.CreateHttp(url);
            req.Method = "DELETE";
            try
            {
                using (HttpWebResponse res = (HttpWebResponse)req.GetResponse())
                {
                    DataContractJsonSerializer js = new DataContractJsonSerializer(typeof(bool));
                    bool ketqua = (bool)js.ReadObject(res.GetResponseStream());
                    if (ketqua)
                        MessageBox.Show("Đã xóa sinh viên có mã " + masv, "Thông báo");
                    else
                        MessageBox.Show("Không có sinh viên có mã " + masv, "Thông báo");
                }
                Hienthi();
            }
            catch (WebException)
            {
                MessageBox.Show("Không gọi được API xóa sinh viên.", "Thông báo");
            }
        }

        private void btnKetthuc_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
