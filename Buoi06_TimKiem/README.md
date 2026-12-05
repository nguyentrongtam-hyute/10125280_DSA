# Buổi 06 – Tìm kiếm

Chương trình C# dạng console, gom các bài tập về **tìm kiếm** (Chương 8: tìm tuần tự, tìm nhị phân, cây nhị phân tìm kiếm) vào một menu duy nhất, chia hai phần: **Bài tập áp dụng (1–2)** và **Bài tập tự thực hành (5–6)**, đánh số đúng như trong sách.

## Yêu cầu môi trường

- [.NET SDK 10.0](https://dotnet.microsoft.com/download) trở lên (dự án dùng `net10.0`)
- Hệ điều hành: Windows / Linux / macOS

## Cấu trúc thư mục

```
Buoi06_TimKiem/
├── Buoi06_TimKiem.csproj
├── Program.cs             # Menu chính, gọi Run() của từng bài
├── AD1C8.cs ... AD2C8.cs  # Bài tập áp dụng 1–2
└── TH5C8.cs ... TH6C8.cs  # Bài tập tự thực hành 5–6
```

Quy ước tên file: `AD<số bài>C8.cs` = Bài tập **áp dụng** số đó của Chương 8; `TH<số bài>C8.cs` = Bài tập **tự thực hành** số đó của Chương 8.

## Lệnh chạy

```bash
cd Buoi06_TimKiem

# Biên dịch + chạy
dotnet run

# Hoặc build bản Release rồi chạy
dotnet build -c Release
dotnet bin/Release/net10.0/Buoi06_TimKiem.dll
```

Chương trình hiện menu, nhập số thứ tự (`1`–`4`) để chạy, `0` để thoát. Sau mỗi bài, nhấn Enter để quay lại menu. Các bài quản lý (menu 1, 2, 4) là menu con có mục **Nạp danh sách mẫu**, nhập `0` để quay lại menu chính; menu 3 để trống rồi Enter là dùng dữ liệu mẫu.

## Danh sách bài

| Menu | File       | Loại           | Nội dung                                                                                                                                                |
| :--: | ---------- | -------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------- |
|  1   | `AD1C8.cs` | Áp dụng 1      | Quản lý danh bạ: nhập, tìm tuần tự (theo SĐT, theo tên), sắp xếp theo tên, tìm nhị phân theo tên, thêm/xóa, hiển thị                                    |
|  2   | `AD2C8.cs` | Áp dụng 2      | Quản lý sinh viên bằng cây nhị phân tìm kiếm (khóa là mã sinh viên): thêm, tìm, xóa, hiển thị theo mã tăng dần, kiểm tra tính chất BST sau mỗi thao tác |
|  3   | `TH5C8.cs` | Tự thực hành 5 | Tìm kiếm X trong dãy số bằng Linear Search và Binary Search (khi mảng đã sắp xếp)                                                                       |
|  4   | `TH6C8.cs` | Tự thực hành 6 | Quản lý sinh viên: in danh sách có ĐiểmTB > 7, xây BST theo MaSV, tìm kiếm nhanh theo MaSV trong cây                                                    |

## Kết quả chạy

> Kết quả dưới đây là **kết quả mẫu** tính theo logic của chương trình với dữ liệu mẫu ghi ở từng bài (chưa chạy thật trên .NET). Thứ tự theo tên dùng `CompareTo` nên phụ thuộc culture của máy.

### Menu 1 – Áp dụng 1 – Quản lý danh bạ

Chọn `2` (nạp danh sách mẫu), rồi `3` (hiển thị):

```
Đã nạp 4 người dùng mẫu
STT  Tên                 Số điện thoại
1    Nguyễn Trọng Tâm    0912345678
2    Nguyễn Ngọc Sơn     0987654321
3    Lê Xuân Hoan        0901234567
4    Dương Tấn Lực       0933445566
```

Chọn `4`, nhập `0987654321`:

```
Tìm thấy tại vị trí 2: Nguyễn Ngọc Sơn - 0987654321
```

Chọn `5`, nhập `Lê Xuân Hoan`:

```
Tìm thấy tại vị trí 3: Lê Xuân Hoan - 0901234567
```

Chọn `7` khi chưa sắp xếp:

```
Danh bạ chưa sắp xếp theo tên, hãy chọn 6 trước
```

Chọn `6` (sắp xếp theo tên):

```
STT  Tên                 Số điện thoại
1    Dương Tấn Lực       0933445566
2    Lê Xuân Hoan        0901234567
3    Nguyễn Ngọc Sơn     0987654321
4    Nguyễn Trọng Tâm    0912345678
```

Chọn `7`, nhập `Nguyễn Trọng Tâm`:

```
Tìm thấy tại vị trí 4: Nguyễn Trọng Tâm - 0912345678
```

Chọn `9`, nhập `0901234567`:

```
Đã xóa Lê Xuân Hoan
```

### Menu 2 – Áp dụng 2 – Quản lý sinh viên bằng BST

Chọn `5` (nạp danh sách mẫu), rồi `4` (hiển thị):

```
Đã nạp 4 sinh viên mẫu
Cây vẫn giữ tính chất BST: Đúng
Mã SV   Tên sinh viên           ĐiểmTB
SV001   Nguyễn Ngọc Sơn           9.10
SV002   Dương Tấn Lực             6.85
SV003   Nguyễn Trọng Tâm          8.25
SV004   Lê Xuân Hoan              7.40
```

Chọn `2`, nhập `SV004`:

```
Tìm thấy: SV004 - Lê Xuân Hoan - 7.40
```

Chọn `3`, nhập `SV003` (xóa nút gốc có hai con), rồi `4`:

```
Đã xóa sinh viên SV003
Cây vẫn giữ tính chất BST: Đúng
Mã SV   Tên sinh viên           ĐiểmTB
SV001   Nguyễn Ngọc Sơn           9.10
SV002   Dương Tấn Lực             6.85
SV004   Lê Xuân Hoan              7.40
```

### Menu 3 – Tự thực hành 5 – Tìm kiếm trong dãy số

Để trống mảng và X (dùng mảng `5 11 12 22 25 64 90`, X = 25):

```
Tìm tuần tự (Linear Search): tìm thấy 25 tại chỉ số 4 (vị trí thứ 5)
Tìm nhị phân (Binary Search): tìm thấy 25 tại chỉ số 4 (vị trí thứ 5)
```

Nhập mảng `64 25 12 22 11 90 5`, X = `90`:

```
Tìm tuần tự (Linear Search): tìm thấy 90 tại chỉ số 5 (vị trí thứ 6)
Mảng chưa sắp xếp tăng dần nên không dùng được Binary Search
```

### Menu 4 – Tự thực hành 6 – Quản lý sinh viên (tìm kiếm + BST)

Chọn `2` (nạp danh sách mẫu), rồi `3` (in sinh viên có ĐiểmTB > 7):

```
Đã nạp 4 sinh viên mẫu
Mã SV   Tên                 Ngày sinh    Quê quán      Lớp     ĐiểmTB
SV003   Nguyễn Trọng Tâm    12/05/2005   Hà Nội        CNTT1     8.25
SV001   Nguyễn Ngọc Sơn     03/11/2005   Hải Phòng     CNTT2     9.10
SV004   Lê Xuân Hoan        21/07/2004   Nam Định      CNTT1     7.40
Số sinh viên có ĐiểmTB > 7: 3
```

Chọn `4` (xây BST), rồi `5`, nhập `SV004`:

```
Đã xây BST gồm 4 nút
Mã SV   Tên                 Ngày sinh    Quê quán      Lớp     ĐiểmTB
SV004   Lê Xuân Hoan        21/07/2004   Nam Định      CNTT1     7.40
Số nút đã duyệt: 2
```

Chọn `6` (hiển thị cây, duyệt LNR):

```
Mã SV   Tên                 Ngày sinh    Quê quán      Lớp     ĐiểmTB
SV001   Nguyễn Ngọc Sơn     03/11/2005   Hải Phòng     CNTT2     9.10
SV002   Dương Tấn Lực       30/01/2005   Thái Bình     CNTT3     6.85
SV003   Nguyễn Trọng Tâm    12/05/2005   Hà Nội        CNTT1     8.25
SV004   Lê Xuân Hoan        21/07/2004   Nam Định      CNTT1     7.40
```
