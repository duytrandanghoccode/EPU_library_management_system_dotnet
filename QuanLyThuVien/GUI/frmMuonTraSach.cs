using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QuanLyThuVien.BUS;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.GUI
{
    public partial class frmMuonTraSach : Form
    {
        private MuonTraBUS bus = new MuonTraBUS();
        private BindingList<ChiTietMuonDTO> gioSach = new BindingList<ChiTietMuonDTO>();

        public frmMuonTraSach()
        {
            InitializeComponent();
            this.Load += FrmMuonTraSach_Load;
            dgvDocGia.CellClick += DgvDocGia_CellClick;
            dgvPhieuDangMuon.CellClick += DgvPhieuDangMuon_CellClick;
        }

        private void FrmMuonTraSach_Load(object sender, EventArgs e)
        {
            this.Text = "QUẢN LÝ ĐỘC GIẢ - MƯỢN & TRẢ SÁCH THƯ VIỆN";
            this.StartPosition = FormStartPosition.CenterScreen;

            dtpNgayHetHan.Value = DateTime.Now.AddYears(1);
            dtpHanTra.Value = DateTime.Now.AddDays(14);
            dgvGioSach.DataSource = gioSach;

            cboTinhTrangTra.Items.Clear();
            cboTinhTrangTra.Items.AddRange(new string[] { "Bình thường", "Hư hỏng nhẹ", "Mất sách" });
            cboTinhTrangTra.SelectedIndex = 0;

            LoadAllData();
            dgvGioSach.ReadOnly = false;
            dgvGioSach.Columns["MaSach"].ReadOnly = true;
            dgvGioSach.Columns["TenSach"].ReadOnly = true;
            dgvGioSach.Columns["SoLuongMuon"].ReadOnly = false;
            
            dgvGioSach.CellValidating += (s, ev) =>
            {
                if (dgvGioSach.Columns[ev.ColumnIndex].Name == "SoLuongMuon")
                {
                    if (!int.TryParse(ev.FormattedValue?.ToString(), out int slMoi) || slMoi <= 0)
                    {
                        MessageBox.Show("Số lượng mượn phải là số nguyên lớn hơn 0!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        ev.Cancel = true;
                    }
                }
            };
        }

        private void LoadAllData()
        {
            try
            {
                // Tab 1: Độc giả
                DataTable dtDG = bus.GetAllDocGia();
                dgvDocGia.DataSource = dtDG;

                // Tab 2: ComboBox Độc giả, Sách & Lịch sử phiếu mượn (dataGridView2)
                cboDocGia.DataSource = dtDG.Copy();
                cboDocGia.DisplayMember = "HoTen";
                cboDocGia.ValueMember = "MaDocGia";

                cboSach.DataSource = bus.GetSachConTrongKho();
                cboSach.DisplayMember = "TenSach";
                cboSach.ValueMember = "MaSach";

                dgvLichSuMuon.DataSource = bus.GetPhieuMuonAll();

                // Tab 3: Phiếu đang mượn
                dgvPhieuDangMuon.DataSource = bus.GetPhieuDangMuon();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối MySQL: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================= TAB 1: MÀN HÌNH 4 - QUẢN LÝ ĐỘC GIẢ =================
        private void DgvDocGia_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvDocGia.CurrentRow == null || dgvDocGia.CurrentRow.Index < 0) return;
            var r = dgvDocGia.CurrentRow;
            txtMaDG.Text = r.Cells["MaDocGia"].Value.ToString();
            txtHoTen.Text = r.Cells["HoTen"].Value.ToString();
            dtpNgaySinh.Value = Convert.ToDateTime(r.Cells["NgaySinh"].Value);
            txtSDT.Text = r.Cells["SDT"].Value.ToString();
            txtEmail.Text = r.Cells["Email"].Value.ToString();
            dtpNgayCap.Value = Convert.ToDateTime(r.Cells["NgayCapThe"].Value);
            dtpNgayHetHan.Value = Convert.ToDateTime(r.Cells["NgayHetHan"].Value);
        }

        private void btnThemDG_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaDG.Text) || string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã độc giả và Họ tên!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DocGiaDTO dg = new DocGiaDTO
                {
                    MaDocGia = txtMaDG.Text.Trim(),
                    HoTen = txtHoTen.Text.Trim(),
                    NgaySinh = dtpNgaySinh.Value,
                    SDT = txtSDT.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    NgayCapThe = dtpNgayCap.Value,
                    NgayHetHan = dtpNgayHetHan.Value
                };

                if (bus.ThemDocGia(dg))
                {
                    MessageBox.Show("Thêm độc giả thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadAllData();
                }
            }
            catch (MySql.Data.MySqlClient.MySqlException ex)
            {
                // Mã lỗi 1062 trong MySQL là trùng khóa chính (Duplicate entry)
                if (ex.Number == 1062)
                {
                    MessageBox.Show($"Mã độc giả [{txtMaDG.Text.Trim()}] đã tồn tại! Vui lòng nhập mã khác.", "Trùng mã độc giả", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Lỗi cơ sở dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSuaDG_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaDG.Text)) return;

            DocGiaDTO dg = new DocGiaDTO
            {
                MaDocGia = txtMaDG.Text.Trim(),
                HoTen = txtHoTen.Text.Trim(),
                NgaySinh = dtpNgaySinh.Value,
                SDT = txtSDT.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                NgayCapThe = dtpNgayCap.Value,
                NgayHetHan = dtpNgayHetHan.Value
            };

            if (bus.SuaDocGia(dg))
            {
                MessageBox.Show("Cập nhật thông tin độc giả thành công!");
                LoadAllData();
            }
        }

        private void btnXoaDG_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaDG.Text)) return;
            if (MessageBox.Show("Bạn có chắc muốn xóa độc giả này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    if (bus.XoaDocGia(txtMaDG.Text.Trim()))
                    {
                        MessageBox.Show("Đã xóa độc giả!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadAllData();
                    }
                }
                catch (MySql.Data.MySqlClient.MySqlException ex)
                {
                    if (ex.Number == 1451)
                    {
                        MessageBox.Show("Không thể xóa độc giả này vì đã có lịch sử phiếu mượn trong hệ thống!", "Ràng buộc dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        MessageBox.Show("Lỗi cơ sở dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnGiaHan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaDG.Text))
            {
                MessageBox.Show("Vui lòng chọn 1 độc giả từ bảng bên dưới để gia hạn!");
                return;
            }

            if (bus.GiaHanThe(txtMaDG.Text.Trim()))
            {
                MessageBox.Show("Đã gia hạn thẻ thêm 1 năm thành công!");
                LoadAllData();
            }
        }

        // ================= TAB 2: MÀN HÌNH 5 - LẬP PHIẾU MƯỢN =================
        private void btnThemSachGio_Click(object sender, EventArgs e)
        {
            if (cboSach.SelectedValue == null) return;
            string maSach = cboSach.SelectedValue.ToString();
            string tenSach = cboSach.Text;
            int sl = (int)nmSoLuongMuon.Value;

            foreach (var item in gioSach)
            {
                if (item.MaSach == maSach)
                {
                    item.SoLuongMuon += sl;
                    dgvGioSach.Refresh();
                    return;
                }
            }
            gioSach.Add(new ChiTietMuonDTO { MaSach = maSach, TenSach = tenSach, SoLuongMuon = sl });
        }

        private void btnLuuPhieuMuon_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaPhieu.Text) || cboDocGia.SelectedValue == null || gioSach.Count == 0)
            {
                MessageBox.Show("Vui lòng nhập Mã phiếu, chọn Độc giả và thêm ít nhất 1 cuốn sách vào giỏ!");
                return;
            }

            string err;
            bool ok = bus.LapPhieuMuon(
                txtMaPhieu.Text.Trim(),
                cboDocGia.SelectedValue.ToString(),
                "NV01",
                dtpHanTra.Value,
                new List<ChiTietMuonDTO>(gioSach),
                out err
            );

            if (ok)
            {
                MessageBox.Show("Lập phiếu mượn & Trừ số lượng sách trong kho thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                gioSach.Clear();
                txtMaPhieu.Clear();
                LoadAllData();
            }
            else
            {
                MessageBox.Show("Không thể lập phiếu mượn (Rollback Transaction)!\nLý do: " + err, "Cảnh báo nghiệp vụ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ================= TAB 3: MÀN HÌNH 6 - QUẢN LÝ TRẢ SÁCH =================
        private void DgvPhieuDangMuon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvPhieuDangMuon.CurrentRow == null || dgvPhieuDangMuon.CurrentRow.Index < 0) return;

            string maPM = dgvPhieuDangMuon.CurrentRow.Cells["MaPhieu"].Value.ToString();
            DateTime ngayMuon = Convert.ToDateTime(dgvPhieuDangMuon.CurrentRow.Cells["NgayMuon"].Value);
            DateTime hanTra = Convert.ToDateTime(dgvPhieuDangMuon.CurrentRow.Cells["HanTra"].Value);

            // Load danh sách sách thuộc phiếu đang chọn xuống bảng dưới
            dgvChiTietTra.DataSource = bus.GetChiTietPhieu(maPM);

            // Tính số ngày đã mượn & kiểm tra quá hạn
            int soNgayMuon = Math.Max(1, (DateTime.Now.Date - ngayMuon.Date).Days);
            int quaHan = (DateTime.Now.Date - hanTra.Date).Days;

            lblSoNgayMuon.Text = $"Số ngày đã mượn: {soNgayMuon} ngày";
            if (quaHan > 0)
            {
                lblTrangThaiHan.Text = $"Tình trạng: QUÁ HẠN {quaHan} NGÀY!";
                lblTrangThaiHan.ForeColor = Color.Red;
            }
            else
            {
                lblTrangThaiHan.Text = "Tình trạng: Trả đúng hạn";
                lblTrangThaiHan.ForeColor = Color.Green;
            }
        }

        private void btnXacNhanTra_Click(object sender, EventArgs e)
        {
            if (dgvPhieuDangMuon.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn 1 phiếu đang mượn ở bảng trên để trả sách!");
                return;
            }

            string maPM = dgvPhieuDangMuon.CurrentRow.Cells["MaPhieu"].Value.ToString();
            string tinhTrang = cboTinhTrangTra.SelectedItem.ToString();

            string err;
            if (bus.XacNhanTraSach(maPM, tinhTrang, out err))
            {
                MessageBox.Show($"Đã xác nhận trả sách cho phiếu [{maPM}] và cộng lại số lượng vào kho!", "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dgvChiTietTra.DataSource = null;
                lblSoNgayMuon.Text = "Số ngày đã mượn: 0 ngày";
                lblTrangThaiHan.Text = "Tình trạng: --";
                lblTrangThaiHan.ForeColor = Color.Black;
                LoadAllData();
            }
            else
            {
                MessageBox.Show("Lỗi trả sách: " + err);
            }
        }

        // ================= GIỮ LẠI CÁC SỰ KIỆN RỖNG CỦA DESIGNER =================
        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void txtMaDG_TextChanged(object sender, EventArgs e) { }
        private void txtHoTen_TextChanged(object sender, EventArgs e) { }
        private void dtpNgaySinh_ValueChanged(object sender, EventArgs e) { }
        private void txtSDT_TextChanged(object sender, EventArgs e) { }
        private void txtEmail_TextChanged(object sender, EventArgs e) { }
        private void dtpNgayCap_ValueChanged(object sender, EventArgs e) { }
        private void dtpNgayHetHan_ValueChanged(object sender, EventArgs e) { }
        private void dgvDocGia_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void txtMaPhieu_TextChanged(object sender, EventArgs e) { }
        private void cboDocGia_SelectedIndexChanged(object sender, EventArgs e) { }
        private void dtpHanTra_ValueChanged(object sender, EventArgs e) { }
        private void cboSach_SelectedIndexChanged(object sender, EventArgs e) { }
        private void nmSoLuongMuon_ValueChanged(object sender, EventArgs e) { }
        private void dgvGioSach_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void dgvPhieuDangMuon_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void lblSoNgayMuon_Click(object sender, EventArgs e) { }
        private void lblTrangThaiHan_Click(object sender, EventArgs e) { }
        private void cboTinhTrangTra_SelectedIndexChanged(object sender, EventArgs e) { }
        private void dgvChiTietTra_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        private void btnChuyenManCuoi_Click(object sender, EventArgs e)
        {
            frmQuanLyNhanVien f = new frmQuanLyNhanVien();
            this.Hide();
            f.ShowDialog();
            this.Show();
        }
    }
}