using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentMan
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void btnNapDanhSach_Click(object sender, EventArgs e)
        {
            #region Đọc danh sách các đối tượng -> lst
            List<SinhVien> lst = new List<SinhVien>();
            string filename = "C:\\Users\\nvtrung\\source\\repos\\2025-2026\\C7\\Ngay 7\\StudentMan\\Data.txt";

            StreamReader sr = new StreamReader(filename);

            while (true)
            {
                string line = sr.ReadLine();
                if (line == null)
                    break;

                // Mã sinh viên, Mã ngành đào tạo, Họ tên, Giới tính, Ngày sinh, Ghi chú
                string[] info = line.Split(',');
                string maSinhVien = info[0];
                string maNganh = info[1];
                string hoTen = info[2];
                bool gioiTinhNam = (info[3] == "Nam");
                DateTime ngaySinh = DateTime.ParseExact(info[4], "d/M/yyyy", null);
                string ghichu = info[5];

                SinhVien sv = new SinhVien
                {
                    MaNganhDaoTao = maNganh,
                    MaSinhVien = maSinhVien,
                    HoTen = hoTen,
                    GioiTinhNam = gioiTinhNam,
                    NgaySinh = ngaySinh,
                    GhiChu = ghichu
                };

                lst.Add(sv);
            }
            sr.Close();
            #endregion

            #region Trình bày danh sách lên lbx
            lbxSinhVien.Items.Clear();
            for (int i = 0; i < lst.Count; i++)
                lbxSinhVien.Items.Add(lst[i]);

            lbxSinhVien.DisplayMember = "ThongTinTomTat";

            //lbxSinhVien.DataSource = lst;
            #endregion

            #region Hiển thị thông tin thống kê
            lblThongKe.Text = String.Format("Danh sách có {0} sinh viên", lbxSinhVien.Items.Count);
            #endregion

            lbxSinhVien_SelectedIndexChanged(null, null);
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            btnNapDanhSach_Click(null, null);
        }

        private void lbxSinhVien_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Sự kiện xảy ra khi người dùng thay đổi lựa chọn trên listbox
            if (lbxSinhVien.SelectedItem == null)
            {
                // người dùng đang không chọn phần tử nào
                txtMaSinhVien.Text = "";
                txtMaNganhDaoTao.Text = "";
                txtHoTen.Text = "";
                chkGioiTinhNam.Checked = false;
                txtNgaySinh.Text = "";
                txtGhiChu.Text = "";
            }
            else
            {
                // người dùng đang chọn một phần tử sinh viên trong danh sách
                SinhVien x = lbxSinhVien.SelectedItem as SinhVien;
                txtMaSinhVien.Text = x.MaSinhVien;
                txtMaNganhDaoTao.Text = x.MaNganhDaoTao;
                txtHoTen.Text = x.HoTen;
                chkGioiTinhNam.Checked = x.GioiTinhNam;
                txtNgaySinh.Text = x.NgaySinh.ToString();
                txtGhiChu.Text = x.GhiChu;
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            // Sự kiện xảy ra khi người dùng bấm nút xoá
            if (lbxSinhVien.SelectedItem == null)
            {
                // người dùng đang không chọn phần tử nào trên listbox
                MessageBox.Show("Bạn phải chọn một sinh viên trước khi xoá!");
            }
            else
            {
                // người dùng đang chọn -> xoá & save xuống file
                #region Xoá phần tử đang chọn ra khỏi listbox
                #region Cách 1 - Chỉ được khi add danh sách thủ công
                // lbxSinhVien.Items.RemoveAt(lbxSinhVien.SelectedIndex);
                lbxSinhVien.Items.Remove(lbxSinhVien.SelectedItem);
                #endregion

                #endregion

                #region Save danh sách ở listbox xuống file
                string filename = "C:\\Users\\nvtrung\\source\\repos\\2025-2026\\C7\\Ngay 7\\StudentMan\\Data.txt";
                string stNoiDung = "";
                for (int i = 0; i < lbxSinhVien.Items.Count; i++)
                {
                    SinhVien x = lbxSinhVien.Items[i] as SinhVien;
                    //string line =
                    //    x.MaSinhVien + "," +
                    //    x.MaNganhDaoTao + "," +
                    //    x.HoTen + "," +
                    //    (x.GioiTinhNam ? "Nam" : "Nữ") + "," +
                    //    x.NgaySinh.ToString("d/M/yyyy") +
                    //    x.GhiChu;

                    string line = String.Format("{0},{1},{2},{3},{4},{5}",
                        x.MaSinhVien,
                        x.MaNganhDaoTao,
                        x.HoTen,
                        x.GioiTinhNam ? "Nam" : "Nữ",
                        x.NgaySinh.ToString("d/M/yyyy"),
                        x.GhiChu);
                    if (i == 0)
                        stNoiDung += line;
                    else
                        stNoiDung += "\r\n" + line;
                }

                System.IO.File.WriteAllText(filename, stNoiDung);
                #endregion

                #region Cập nhật thông tin thống kê
                lblThongKe.Text = String.Format("Danh sách có {0} sinh viên", lbxSinhVien.Items.Count);
                #endregion
            }
        }

        private void btnThemMoi_Click(object sender, EventArgs e)
        {

        }
    }
}
