using ComputerStore.BLL.Services;
using ComputerStore.DTO.Entities;

namespace ComputerStore.GUI.Forms.Products
{
    public partial class FrmDanhMuc : Form
    {
        private readonly DanhMucBLL service = new();
        private string? selectedId;

        public FrmDanhMuc()
        {
            InitializeComponent();
        }

        private void FrmDanhMuc_Load(object? sender, EventArgs e)
        {
            LoadData();
            ClearFields();
        }

        private void LoadData(string keyword = "")
        {
            try
            {
                List<DanhMucDTO> items = service.Search(keyword);
                grid.DataSource = items;
                SetColumnHeader(nameof(DanhMucDTO.MaDanhMuc), "Mã danh mục");
                SetColumnHeader(nameof(DanhMucDTO.TenDanhMuc), "Tên danh mục");
                SetColumnHeader(nameof(DanhMucDTO.MoTa), "Mô tả");
                if (grid.Columns[nameof(DanhMucDTO.MaDanhMuc)] is DataGridViewColumn maColumn)
                    maColumn.FillWeight = 18;
                if (grid.Columns[nameof(DanhMucDTO.TenDanhMuc)] is DataGridViewColumn tenColumn)
                    tenColumn.FillWeight = 32;
                if (grid.Columns[nameof(DanhMucDTO.MoTa)] is DataGridViewColumn moTaColumn)
                    moTaColumn.FillWeight = 50;
                lblTongSP.Text = $"{items.Count} danh mục";
                selectedId = null;
                lblDangChon.Text = "-";
                grid.ClearSelection();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void SetColumnHeader(string property, string title)
        {
            if (grid.Columns[property] is DataGridViewColumn column)
                column.HeaderText = title;
        }

        private DanhMucDTO BuildItem() => new()
        {
            MaDanhMuc = txtId.Text,
            TenDanhMuc = txtName.Text,
            MoTa = txtDescription.Text
        };

        private void BtnTimKiem_Click(object? sender, EventArgs e) => LoadData(txtSearch.Text);

        private void BtnTaiLai_Click(object? sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadData();
            ClearFields();
        }

        private void BtnLamMoi_Click(object? sender, EventArgs e) => ClearFields();

        private void Add_Click(object? sender, EventArgs e)
        {
            try
            {
                if (!service.Insert(BuildItem()))
                    throw new InvalidOperationException("Không thêm được danh mục.");

                LoadData(txtSearch.Text);
                ClearFields();
                MessageBox.Show(this, "Thêm danh mục thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void Update_Click(object? sender, EventArgs e)
        {
            try
            {
                if (selectedId is null)
                    throw new InvalidOperationException("Hãy chọn danh mục cần cập nhật.");

                DanhMucDTO item = BuildItem();
                item.MaDanhMuc = selectedId;
                if (!service.Update(item))
                    throw new InvalidOperationException("Không tìm thấy danh mục để cập nhật.");

                LoadData(txtSearch.Text);
                ClearFields();
                MessageBox.Show(this, "Cập nhật danh mục thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void Delete_Click(object? sender, EventArgs e)
        {
            try
            {
                if (selectedId is null)
                    throw new InvalidOperationException("Hãy chọn danh mục cần xóa.");
                if (MessageBox.Show(this, "Bạn chắc chắn muốn xóa danh mục đã chọn?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                    return;
                if (!service.Delete(selectedId))
                    throw new InvalidOperationException("Không tìm thấy danh mục để xóa.");

                LoadData(txtSearch.Text);
                ClearFields();
                MessageBox.Show(this, "Xóa danh mục thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void Grid_SelectionChanged(object? sender, EventArgs e)
        {
            if (grid.CurrentRow?.DataBoundItem is not DanhMucDTO item || !grid.CurrentRow.Selected)
                return;

            selectedId = item.MaDanhMuc;
            txtId.Text = item.MaDanhMuc;
            txtId.ReadOnly = true;
            txtName.Text = item.TenDanhMuc;
            txtDescription.Text = item.MoTa ?? string.Empty;
            lblDangChon.Text = item.TenDanhMuc;
        }

        private void ClearFields()
        {
            selectedId = null;
            txtId.ReadOnly = false;
            txtId.Clear();
            txtName.Clear();
            txtDescription.Clear();
            lblDangChon.Text = "-";
            grid.ClearSelection();
        }

        private void btnDong_Click(object? sender, EventArgs e) => Close();

        private void ShowError(Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Lỗi quản lý danh mục", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}