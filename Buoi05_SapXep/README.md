# Buổi 05 – Sắp xếp

Chương trình C# dạng console, gom các bài tập về **sắp xếp** (Chương 7) vào một menu duy nhất, chia hai phần: **Bài tập áp dụng (1–2)** (mục 7.7.2) và **Bài tập tự thực hành (3–4)** (mục 5.3, không làm bài 5), đánh số đúng như trong sách.

## Yêu cầu môi trường

- [.NET SDK 10.0](https://dotnet.microsoft.com/download) trở lên (dự án dùng `net10.0`)
- Hệ điều hành: Windows / Linux / macOS

## Cấu trúc thư mục

```
Buoi05_SapXep/
├── Buoi05_SapXep.csproj
├── Program.cs             # Menu chính, gọi Run() của từng bài
├── AD1C7.cs ... AD2C7.cs  # Bài tập áp dụng 1–2
└── TH3C7.cs ... TH4C7.cs  # Bài tập tự thực hành 3–4
```

Quy ước tên file: `AD<số bài>C7.cs` = Bài tập **áp dụng** số đó của Chương 7; `TH<số bài>C7.cs` = Bài tập **tự thực hành** số đó của Chương 7.

## Lệnh chạy

```bash
cd Buoi05_SapXep

# Biên dịch + chạy
dotnet run

# Hoặc build bản Release rồi chạy
dotnet build -c Release
dotnet bin/Release/net10.0/Buoi05_SapXep.dll
```

Chương trình hiện menu, nhập số thứ tự (`1`–`4`) để chạy, `0` để thoát. Sau mỗi bài, nhấn Enter để quay lại menu. Các bài đều có dữ liệu mẫu: **để trống rồi Enter** (hoặc nhập `0` ở áp dụng 1, 2) để dùng dữ liệu mẫu; tự thực hành 4 là menu con, nhập `0` để quay lại menu chính.

## Danh sách bài

| Menu | File       | Loại           | Nội dung                                                                             |
| :--: | ---------- | -------------- | ------------------------------------------------------------------------------------ |
|  1   | `AD1C7.cs` | Áp dụng 1      | Sắp xếp điểm trung bình của sinh viên từ cao xuống thấp (3 điểm môn, Selection Sort) |
|  2   | `AD2C7.cs` | Áp dụng 2      | Sắp xếp danh sách sinh viên theo họ tên (Bubble Sort, `string.CompareTo`)            |
|  3   | `TH3C7.cs` | Tự thực hành 3 | Sắp xếp dãy số nguyên tăng dần, chọn Bubble / Insertion / Selection Sort             |
|  4   | `TH4C7.cs` | Tự thực hành 4 | Quản lý sinh viên (`struct SinhVien`): sắp xếp theo Tên, MaSV, ĐiểmTB                |

## Kết quả chạy

> Kết quả dưới đây là **kết quả mẫu** tính theo logic của chương trình với dữ liệu mẫu ghi ở từng bài (chưa chạy thật trên .NET). Thứ tự theo họ tên dùng `string.CompareTo` nên phụ thuộc culture của máy.

### Menu 1 – Bài tập áp dụng 1 – Sắp xếp điểm trung bình

Để trống ô nhập số sinh viên (dùng danh sách mẫu):

```
Danh sách ban đầu:
Mã SV   Họ tên                   Môn 1   Môn 2   Môn 3       ĐTB
SV01    Trần Thị Bình             6.50    7.00    7.50      7.00
SV02    Nguyễn Văn An             8.00    7.00    9.00      8.00
SV03    Lê Hoàng Cường            9.00    9.50    8.50      9.00
SV04    Phạm Minh Đức             5.00    6.00    4.00      5.00
SV05    Vũ Thu Hà                 7.00    8.00    8.00      7.67
Danh sách sau khi sắp xếp điểm trung bình từ cao xuống thấp:
Mã SV   Họ tên                   Môn 1   Môn 2   Môn 3       ĐTB
SV03    Lê Hoàng Cường            9.00    9.50    8.50      9.00
SV02    Nguyễn Văn An             8.00    7.00    9.00      8.00
SV05    Vũ Thu Hà                 7.00    8.00    8.00      7.67
SV01    Trần Thị Bình             6.50    7.00    7.50      7.00
SV04    Phạm Minh Đức             5.00    6.00    4.00      5.00
```

### Menu 2 – Bài tập áp dụng 2 – Sắp xếp theo họ tên

Để trống ô nhập số sinh viên (dùng danh sách mẫu):

```
Danh sách ban đầu:
Mã SV   Họ tên                   Môn 1   Môn 2   Môn 3       ĐTB
SV01    Trần Thị Bình             6.50    7.00    7.50      7.00
SV02    Nguyễn Văn An             8.00    7.00    9.00      8.00
SV03    Lê Hoàng Cường            9.00    9.50    8.50      9.00
SV04    Phạm Minh Đức             5.00    6.00    4.00      5.00
SV05    Vũ Thu Hà                 7.00    8.00    8.00      7.67
Danh sách sau khi sắp xếp theo họ tên:
Mã SV   Họ tên                   Môn 1   Môn 2   Môn 3       ĐTB
SV03    Lê Hoàng Cường            9.00    9.50    8.50      9.00
SV02    Nguyễn Văn An             8.00    7.00    9.00      8.00
SV04    Phạm Minh Đức             5.00    6.00    4.00      5.00
SV01    Trần Thị Bình             6.50    7.00    7.50      7.00
SV05    Vũ Thu Hà                 7.00    8.00    8.00      7.67
```

### Menu 3 – Tự thực hành 3 – Sắp xếp dãy số nguyên

Nhập `64 25 12 22 11 90 5`, chọn `2` (Insertion Sort):

```
Mảng sau khi sắp xếp tăng dần: 5 11 12 22 25 64 90
```

### Menu 4 – Tự thực hành 4 – Quản lý sinh viên

Chọn `2` (nạp danh sách mẫu), rồi `3` (hiển thị):

```
Đã nạp 5 sinh viên mẫu
Mã SV   Tên                 Ngày sinh    Quê quán      Lớp     ĐiểmTB
SV003   Nguyễn Văn An       12/05/2005   Hà Nội        CNTT1     8.25
SV001   Trần Thị Bình       03/11/2005   Hải Phòng     CNTT2     9.10
SV005   Lê Hoàng Cường      21/07/2004   Nam Định      CNTT1     7.40
SV002   Phạm Minh Đức       30/01/2005   Thái Bình     CNTT3     6.85
SV004   Vũ Thu Hà           17/09/2005   Hưng Yên      CNTT2     8.25
```

Từ danh sách mẫu ban đầu, chọn `4` (sắp xếp theo Tên):

```
Mã SV   Tên                 Ngày sinh    Quê quán      Lớp     ĐiểmTB
SV005   Lê Hoàng Cường      21/07/2004   Nam Định      CNTT1     7.40
SV003   Nguyễn Văn An       12/05/2005   Hà Nội        CNTT1     8.25
SV002   Phạm Minh Đức       30/01/2005   Thái Bình     CNTT3     6.85
SV001   Trần Thị Bình       03/11/2005   Hải Phòng     CNTT2     9.10
SV004   Vũ Thu Hà           17/09/2005   Hưng Yên      CNTT2     8.25
```

Từ danh sách mẫu ban đầu, chọn `5` (sắp xếp theo MaSV tăng dần):

```
Mã SV   Tên                 Ngày sinh    Quê quán      Lớp     ĐiểmTB
SV001   Trần Thị Bình       03/11/2005   Hải Phòng     CNTT2     9.10
SV002   Phạm Minh Đức       30/01/2005   Thái Bình     CNTT3     6.85
SV003   Nguyễn Văn An       12/05/2005   Hà Nội        CNTT1     8.25
SV004   Vũ Thu Hà           17/09/2005   Hưng Yên      CNTT2     8.25
SV005   Lê Hoàng Cường      21/07/2004   Nam Định      CNTT1     7.40
```

Từ danh sách mẫu ban đầu, chọn `6` (sắp xếp theo ĐiểmTB giảm dần):

```
Mã SV   Tên                 Ngày sinh    Quê quán      Lớp     ĐiểmTB
SV001   Trần Thị Bình       03/11/2005   Hải Phòng     CNTT2     9.10
SV003   Nguyễn Văn An       12/05/2005   Hà Nội        CNTT1     8.25
SV004   Vũ Thu Hà           17/09/2005   Hưng Yên      CNTT2     8.25
SV005   Lê Hoàng Cường      21/07/2004   Nam Định      CNTT1     7.40
SV002   Phạm Minh Đức       30/01/2005   Thái Bình     CNTT3     6.85
```
