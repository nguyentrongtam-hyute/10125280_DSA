# Buổi 04 – Cây nhị phân

Chương trình C# dạng console, gom các bài tập về **cây nhị phân / cây nhị phân tìm kiếm** (Chương 6) vào một menu duy nhất, chia hai phần: **Bài tập áp dụng (1–8)** (mục 6.7.2) và **Bài tập tự thực hành (3–8)** (mục 4.3), đánh số đúng như trong sách.

## Yêu cầu môi trường

- [.NET SDK 10.0](https://dotnet.microsoft.com/download) trở lên (dự án dùng `net10.0`)
- Hệ điều hành: Windows / Linux / macOS

## Cấu trúc thư mục

```
Buoi04_Cay/
├── Buoi04_Cay.csproj
├── Program.cs             # Menu chính, gọi Run() của từng bài
├── AD1C6.cs ... AD8C6.cs  # Bài tập áp dụng 1–8
└── TH3C6.cs ... TH8C6.cs  # Bài tập tự thực hành 3–8
```

Quy ước tên file: `AD<số bài>C6.cs` = Bài tập **áp dụng** số đó của Chương 6; `TH<số bài>C6.cs` = Bài tập **tự thực hành** số đó của Chương 6.

## Lệnh chạy

```bash
cd Buoi04_Cay

# Biên dịch + chạy
dotnet run

# Hoặc build bản Release rồi chạy
dotnet build -c Release
dotnet bin/Release/net10.0/Buoi04_Cay.dll
```

Chương trình hiện menu, nhập số thứ tự (`1`–`14`) để chạy, `0` để thoát. Sau mỗi bài, nhấn Enter để quay lại menu.

Nhập các số cách nhau bởi dấu cách, hoặc **để trống rồi Enter** để dùng cây mẫu `8 3 10 1 6 14 4 7 13`.

## Cây mẫu

Chèn lần lượt `8 3 10 1 6 14 4 7 13` vào cây nhị phân tìm kiếm (nhỏ hơn sang trái, còn lại sang phải):

```
            8
          /   \
         3     10
        / \      \
       1   6      14
          / \    /
         4   7  13
```

## Danh sách bài

| Menu | File       | Loại           | Nội dung                                                                        |
| :--: | ---------- | -------------- | ------------------------------------------------------------------------------- |
|  1   | `AD1C6.cs` | Áp dụng 1      | Đếm số nút trên cây nhị phân                                                    |
|  2   | `AD2C6.cs` | Áp dụng 2      | Tính tổng giá trị các nút                                                       |
|  3   | `AD3C6.cs` | Áp dụng 3      | Hiển thị giá trị các nút (vẽ hình dạng cây xoay ngang + duyệt LNR)              |
|  4   | `AD4C6.cs` | Áp dụng 4      | Hiển thị các nút có giá trị chẵn                                                |
|  5   | `AD5C6.cs` | Áp dụng 5      | Đếm số nút có giá trị chẵn                                                      |
|  6   | `AD6C6.cs` | Áp dụng 6      | Đếm số con của một nút (tìm nút theo giá trị)                                   |
|  7   | `AD7C6.cs` | Áp dụng 7      | Hiển thị các nút trên cây con trái của gốc                                      |
|  8   | `AD8C6.cs` | Áp dụng 8      | Duyệt cây theo các thứ tự NLR, LNR, LRN                                         |
|  9   | `TH3C6.cs` | Tự thực hành 3 | `Count(T)`: đếm số nút trên cây                                                 |
|  10  | `TH4C6.cs` | Tự thực hành 4 | Hiển thị giá trị các nút theo NLR / LNR / LRN; tạo cây thủ công hoặc ngẫu nhiên |
|  11  | `TH5C6.cs` | Tự thực hành 5 | `Sum(T)`: tổng giá trị các nút                                                  |
|  12  | `TH6C6.cs` | Tự thực hành 6 | `PrintEven(T)`: in giá trị chẵn theo NLR, không dùng mảng tạm                   |
|  13  | `TH7C6.cs` | Tự thực hành 7 | `CountEven(T)`: đếm số nút có giá trị chẵn                                      |
|  14  | `TH8C6.cs` | Tự thực hành 8 | `PrintLeftSubtree(T)`: in cây con trái của gốc theo LNR                         |

## Kết quả mẫu

> Tất cả ví dụ dùng cây mẫu `8 3 10 1 6 14 4 7 13` (nhấn Enter để trống khi được hỏi dãy). Kết quả dưới đây được tính theo đúng thuật toán của từng bài; riêng menu 10 chọn tạo ngẫu nhiên thì số liệu **khác nhau giữa các lần chạy**.

### Menu 1 – Áp dụng 1 – Đếm số nút

```
Số nút trên cây: 9
```

### Menu 2 – Áp dụng 2 – Tổng giá trị các nút

```
Tổng giá trị các nút: 66
```

### Menu 3 – Áp dụng 3 – Hiển thị giá trị các nút

```
Hình dạng cây (xoay ngang, gốc ở bên trái, nhánh phải ở trên):
        14
            13
    10
8
            7
        6
            4
    3
        1
Giá trị các nút (LNR): 1 3 4 6 7 8 10 13 14
```

### Menu 4 – Áp dụng 4 – Các nút có giá trị chẵn

```
Các nút có giá trị chẵn (LNR): 4 6 8 10 14
```

### Menu 5 – Áp dụng 5 – Đếm số nút chẵn

```
Số nút có giá trị chẵn: 5
```

### Menu 6 – Áp dụng 6 – Đếm số con của một nút

Nhập `6`; nhập `1`; nhập `99`:

```
Nút 6 có 2 con
Con trái: 4
Con phải: 7
Nút 1 có 0 con
Không tìm thấy nút 99
```

### Menu 7 – Áp dụng 7 – Cây con trái của gốc

```
Các nút trên cây con trái của gốc (LNR): 1 3 4 6 7
```

### Menu 8 – Áp dụng 8 – Duyệt cây

```
NLR (Pre-order):  8 3 1 6 4 7 10 14 13
LNR (In-order):   1 3 4 6 7 8 10 13 14
LRN (Post-order): 1 4 7 6 3 13 14 10 8
```

### Menu 9 – Tự thực hành 3 – Count(T)

```
Tổng số nút của cây: 9
```

### Menu 10 – Tự thực hành 4 – Duyệt cây NLR / LNR / LRN

Chọn `1` (tạo thủ công), để trống dãy:

```
NLR (Pre-order):  8 3 1 6 4 7 10 14 13
LNR (In-order):   1 3 4 6 7 8 10 13 14
LRN (Post-order): 1 4 7 6 3 13 14 10 8
```

Chọn `2` (ngẫu nhiên) sẽ hỏi số nút `n`, in các giá trị sinh ra (1–99) rồi duyệt theo ba thứ tự trên.

### Menu 11 – Tự thực hành 5 – Sum(T)

```
Tổng giá trị các nút: 66
```

### Menu 12 – Tự thực hành 6 – PrintEven(T)

```
Các giá trị chẵn (NLR): 8 6 4 10 14
```

### Menu 13 – Tự thực hành 7 – CountEven(T)

```
Số nút có giá trị chẵn: 5
```

### Menu 14 – Tự thực hành 8 – PrintLeftSubtree(T)

```
Các giá trị trên cây con trái của gốc (LNR):
1 3 4 6 7
```
