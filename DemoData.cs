namespace BadmintonCourtManager;

internal sealed record CourtInfo(
    int Number,
    string? Customer,
    string? StartTime,
    string? Duration,
    string? ServiceCount,
    string? Estimate)
{
    internal bool IsOccupied => Customer != null;
}

internal sealed record InvoiceInfo(string Code, string Customer, string Court, string Time, string Amount);

internal static class DemoData
{
    internal static readonly CourtInfo[] Courts =
    [
        new(1, null, null, null, null, null),
        new(2, "Minh Anh", "07:10", "01 giờ 24 phút", "3 món", "126.000 ₫"),
        new(3, null, null, null, null, null),
        new(4, "Nguyễn Hoàng Minh Hiếu", "07:56", "38 phút", "1 món", "50.000 ₫"),
        new(5, null, null, null, null, null),
        new(6, "Hoàng Gia Bảo", "06:24", "02 giờ 10 phút", "2 món", "172.000 ₫"),
        new(7, null, null, null, null, null),
        new(8, null, null, null, null, null),
        new(9, "Trần Ngọc Hà", "07:29", "01 giờ 05 phút", "2 món", "92.000 ₫"),
        new(10, null, null, null, null, null),
        new(11, "Phạm Đức Long", "08:06", "28 phút", "0 món", "28.000 ₫"),
        new(12, null, null, null, null, null)
    ];

    internal static readonly InvoiceInfo[] Invoices =
    [
        new("HD-001", "Nguyễn Gia Hân", "Sân 01", "08:20", "126.000 ₫"),
        new("HD-002", "Võ Thanh Tâm", "Sân 03", "08:02", "284.000 ₫"),
        new("HD-003", "Lê Hải Đăng", "Sân 05", "07:45", "197.000 ₫"),
        new("HD-004", "Nguyễn Khánh Linh", "Sân 07", "07:10", "325.000 ₫"),
        new("HD-005", "Trần Quốc Bảo", "Sân 08", "06:40", "550.000 ₫")
    ];
}
