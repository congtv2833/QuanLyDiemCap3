using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace QLDiem.Models;

/// <summary>
/// Bản ghi tổng kết học kỳ / cả năm của một học sinh.
/// Được tính lại từ bảng điểm và lưu lại để tra cứu nhanh.
/// </summary>
public class KetQuaHocKy
{
    public int Id { get; set; }

    public int HocSinhId { get; set; }
    [ValidateNever]
    public HocSinh HocSinh { get; set; } = null!;

    public int NamHocId { get; set; }
    [ValidateNever]
    public NamHoc NamHoc { get; set; } = null!;

    public HocKy HocKy { get; set; }

    /// <summary>Null khi lớp chưa chốt tổng kết (bản ghi chỉ mới có kết quả rèn luyện).</summary>
    public MucDanhGia? XepLoaiHocTap { get; set; }

    /// <summary>Kết quả rèn luyện do GVCN nhập (Thông tư 22, Điều 8); null khi chưa đánh giá.</summary>
    public MucDanhGia? XepLoaiRenLuyen { get; set; }

    public DanhHieu DanhHieu { get; set; } = DanhHieu.KhongDat;

    /// <summary>Số môn tính điểm đã có đủ dữ liệu để tổng kết.</summary>
    public int SoMonTinhDiem { get; set; }

    public string? NhanXetCuaGVCN { get; set; }
    public DateTime NgayTongKet { get; set; } = DateTime.Now;
}
