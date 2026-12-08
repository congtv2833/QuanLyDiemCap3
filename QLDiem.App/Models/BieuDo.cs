using System.Globalization;
using QLDiem.Models.ViewModels;

namespace QLDiem.Models;

/// <summary>Một chuỗi dữ liệu (một mức xếp loại, một khoảng điểm) và màu cố định của nó.</summary>
/// <param name="ChuToi">True khi nền màu sáng, chữ đặt bên trong phải là màu tối.</param>
public record ChuoiBieuDo(string Ten, string Mau, bool ChuToi = false);

public record DoanBieuDo(ChuoiBieuDo Chuoi, int SoLuong, double TyLe);

/// <summary>Một thanh của biểu đồ cột chồng 100%.</summary>
public class HangBieuDo
{
    public string Nhan { get; set; } = string.Empty;
    public string? DuongDan { get; set; }
    public int Tong { get; set; }

    /// <summary>Số liệu chính in ở cuối thanh (ví dụ tỷ lệ từ Đạt trở lên).</summary>
    public string? NhanCuoi { get; set; }
    public List<DoanBieuDo> Doan { get; set; } = new();

    /// <summary>Khác null thì không vẽ thanh mà hiện dòng ghi chú (ví dụ lớp chưa đủ môn để xếp loại).</summary>
    public string? GhiChu { get; set; }
}

public class BieuDoXepChongVM
{
    /// <summary>Mô tả ngắn cho trình đọc màn hình.</summary>
    public string MoTa { get; set; } = string.Empty;
    public IReadOnlyList<ChuoiBieuDo> ChuoiDuLieu { get; set; } = Array.Empty<ChuoiBieuDo>();
    public List<HangBieuDo> Hang { get; set; } = new();
    public string DonVi { get; set; } = "học sinh";

    /// <summary>Tiêu đề cột số liệu ở cuối mỗi thanh.</summary>
    public string? TieuDeCotCuoi { get; set; }

    /// <summary>Ẩn chú giải khi ngay phía trên đã có chú giải cùng các mức (ví dụ thanh tổng hợp).</summary>
    public bool AnChuGiai { get; set; }
}

/// <summary>Một thanh của biểu đồ cột đơn (thang điểm 0 - 10).</summary>
public record CotDiem(string Nhan, decimal GiaTri, string? GhiChu = null);

/// <summary>
/// Màu và cách dựng dữ liệu cho biểu đồ. Các mức có thứ bậc nên dùng một thang xanh từ đậm (tốt nhất)
/// đến nhạt, mức chưa đạt dùng đỏ; các mức khác nhau rõ về độ sáng nên người mù màu vẫn phân biệt được.
/// </summary>
public static class BieuDo
{
    private static readonly CultureInfo ViVn = CultureInfo.GetCultureInfo("vi-VN");

    public static readonly ChuoiBieuDo Tot = new("Tốt", "#184f95");
    public static readonly ChuoiBieuDo Kha = new("Khá", "#2a78d6");
    public static readonly ChuoiBieuDo Dat = new("Đạt", "#86b6ef", ChuToi: true);
    public static readonly ChuoiBieuDo ChuaDat = new("Chưa đạt", "#e34948");

    public static readonly IReadOnlyList<ChuoiBieuDo> XepLoai = new[] { Tot, Kha, Dat, ChuaDat };

    public static readonly IReadOnlyList<ChuoiBieuDo> PhoDiem = new[]
    {
        new ChuoiBieuDo("Từ 8,0", "#184f95"),
        new ChuoiBieuDo("6,5 – 7,9", "#2a78d6"),
        new ChuoiBieuDo("5,0 – 6,4", "#86b6ef", ChuToi: true),
        new ChuoiBieuDo("3,5 – 4,9", "#ee8584", ChuToi: true),
        new ChuoiBieuDo("Dưới 3,5", "#c23030")
    };

    /// <summary>Tỷ lệ phần trăm kiểu Việt Nam: 34,5%.</summary>
    public static string PhanTram(double giaTri) => giaTri.ToString("0.#", ViVn) + "%";

    /// <summary>Số thực dùng trong thuộc tính style: luôn dấu chấm.</summary>
    public static string So(double giaTri) => giaTri.ToString("0.###", CultureInfo.InvariantCulture);

    public static HangBieuDo TaoHang(string nhan, IReadOnlyList<ChuoiBieuDo> chuoi, IReadOnlyList<int> soLuong)
    {
        var tong = soLuong.Sum();
        var hang = new HangBieuDo { Nhan = nhan, Tong = tong };

        for (var i = 0; i < chuoi.Count; i++)
        {
            if (soLuong[i] <= 0) continue; // mức bằng 0 thì không vẽ gì
            hang.Doan.Add(new DoanBieuDo(chuoi[i], soLuong[i], Math.Round(soLuong[i] * 100.0 / tong, 1)));
        }

        return hang;
    }

    /// <summary>Tổng xếp loại của mọi lớp đã đủ môn để xếp loại.</summary>
    public static HangBieuDo TongXepLoai(IEnumerable<ThongKeLopVM> lops)
    {
        var duMon = lops.Where(l => l.DuSoMonXepLoai).ToList();
        return TaoHang("Tổng", XepLoai, new[]
        {
            duMon.Sum(l => l.SoTot), duMon.Sum(l => l.SoKha), duMon.Sum(l => l.SoDat), duMon.Sum(l => l.SoChuaDat)
        });
    }

    public static BieuDoXepChongVM XepLoaiTheoLop(IEnumerable<ThongKeLopVM> lops) => new()
    {
        MoTa = "Tỷ lệ xếp loại học tập của từng lớp",
        ChuoiDuLieu = XepLoai,
        TieuDeCotCuoi = "Từ Đạt",
        Hang = lops.Select(l => l.DuSoMonXepLoai && l.SiSo > 0
                ? GanNhanCuoi(TaoHang(l.TenLop, XepLoai, new[] { l.SoTot, l.SoKha, l.SoDat, l.SoChuaDat }),
                    l.TyLeTuDatTroLen)
                : new HangBieuDo
                {
                    Nhan = l.TenLop,
                    GhiChu = l.SiSo == 0
                        ? "Lớp chưa có học sinh"
                        : $"Chưa xếp loại – chưa phân công đủ {Services.QuyCheDanhGia.SoMonToiThieuDatNguong} môn tính điểm"
                })
            .ToList()
    };

    public static BieuDoXepChongVM PhoDiemTheoMon(IEnumerable<ThongKeMonVM> mons) => new()
    {
        MoTa = "Phổ điểm trung bình môn của học sinh theo từng môn",
        ChuoiDuLieu = PhoDiem,
        TieuDeCotCuoi = "Từ 5,0",
        Hang = mons.Select(m => m.SoHocSinhCoDiem > 0
                ? GanNhanCuoi(TaoHang(m.TenMon, PhoDiem, new[] { m.SoGioi, m.SoKha, m.SoTrungBinh, m.SoYeu, m.SoKem }),
                    m.TyLeTuTrungBinh)
                : new HangBieuDo { Nhan = m.TenMon, GhiChu = "Chưa có điểm" })
            .ToList()
    };

    public static List<CotDiem> DiemTrungBinhTheoMon(IEnumerable<ThongKeMonVM> mons) => mons
        .Select(m => m.DiemTrungBinh is { } d
            ? new CotDiem(m.TenMon, d)
            : new CotDiem(m.TenMon, 0, "Chưa có điểm"))
        .ToList();

    private static HangBieuDo GanNhanCuoi(HangBieuDo hang, double tyLe)
    {
        hang.NhanCuoi = PhanTram(tyLe);
        return hang;
    }
}
