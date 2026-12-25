# Board Game Cards

Bộ ba trò chơi bài **UNO, Poker Texas Hold’em Limit và Tiến Lên miền Nam** viết bằng C# trên Unity. Bạn chơi ngoại tuyến với 1–3 bot trên cùng một máy. Mỗi trò có luật riêng và dùng chung sảnh, màn hình thiết lập bàn cùng hệ thống quản lý lượt.

Dự án thuộc học phần **MI4160 – Lập trình hướng đối tượng**, Khoa Toán – Tin, Đại học Bách khoa Hà Nội.

## Chạy dự án

1. Cài Unity Hub và Unity Editor **6000.3.29f1** theo [ProjectVersion.txt](ProjectSettings/ProjectVersion.txt).
2. Tải mã nguồn bằng Git hoặc chọn **Code → Download ZIP** trên GitHub rồi giải nén.

   ```bash
   git clone https://github.com/thanhdat14052006-tech/Board-game-cards.git
   ```

3. Trong Unity Hub, chọn **Projects → Add → Add project from disk**. Chọn thư mục gốc chứa cả `Assets`, `Packages` và `ProjectSettings`.
4. Đợi Unity nhập tài nguyên và tải các gói trong [manifest.json](Packages/manifest.json). Lần mở đầu tiên có thể cần kết nối Internet.
5. Trong cửa sổ **Project**, mở [Assets/Scenes/SampleScene.unity](Assets/Scenes/SampleScene.unity), nhấn **Play** rồi chuyển sang tab **Game**.

Khi thấy sảnh **BỘ TRÒ CHƠI BÀI**, chọn **Chơi ngay** dưới trò bạn muốn thử. Nhập tên, chọn số bot và nhấn **Vào bàn**. Nếu để trống tên, trò chơi sẽ gọi bạn là “Bạn”.

> Giao diện được tạo khi chạy. Nếu chưa thấy bàn chơi trong cửa sổ **Scene** trước khi nhấn **Play**, đó là hành vi bình thường.

## Cách chơi

### UNO

- Bấm một lá hợp lệ trên tay để đánh. Với lá đổi màu, chọn màu cho lượt tiếp theo.
- Nếu cần thêm bài, nhấn **Rút bài**. Sau khi rút, bạn có thể đánh lá vừa rút nếu hợp lệ hoặc chọn **Bỏ lượt**.
- Khi còn một lá, nhấn **UNO!** trước khi bot đi. Nếu bot phát hiện bạn quên hô, bạn phải rút thêm hai lá.

### Poker Texas Hold’em Limit

Mỗi người bắt đầu với **300 chip ảo**. Bàn chơi đi qua bốn vòng cược, lần lượt là Pre-flop, Flop, Turn và River.

| Tình huống | Thao tác |
| --- | --- |
| Đã góp đủ mức cược hiện tại | Chọn **Xem** để tiếp tục mà không góp thêm chip. |
| Còn thiếu chip so với mức cược hiện tại | Chọn **Theo** để góp phần chênh lệch hoặc **Bỏ bài** để rời ván. |
| Muốn tăng mức cược khi luật cho phép | Chọn **Cược** hoặc **Tố thêm**. Mức tăng là 10 chip ở hai vòng đầu và 20 chip ở hai vòng cuối. |

Nếu chỉ còn một người chưa bỏ bài, người đó thắng. Khi có nhiều người đến bước lật bài, trò chơi so sánh bộ năm lá mạnh nhất của từng người từ hai lá riêng và năm lá chung.

### Tiến Lên miền Nam

- Mỗi người nhận 13 lá. Ở ván đầu, người giữ **3♠** đi trước và phải đánh một bộ có lá này. Từ ván tiếp theo, người thắng ván trước được mở bài.
- Bấm các lá muốn ghép, xem gợi ý trên bàn rồi chọn **Đánh bài**. Dùng **Bỏ chọn** để chọn lại hoặc **Bỏ lượt** nếu không muốn chặn.
- Ván kết thúc ngay khi một người đánh hết bài.

## Cấu trúc mã nguồn

Các đường dẫn dưới đây nằm trong [Assets/Scripts](Assets/Scripts).

| Thư mục | Trách nhiệm | Tệp nên đọc trước |
| --- | --- | --- |
| [Core](Assets/Scripts/Core) | Quản lý người chơi, ghế, bộ bài, tay bài và lượt đi. | [VanBai.cs](Assets/Scripts/Core/VanBai.cs) |
| [BaiTay](Assets/Scripts/BaiTay) | Biểu diễn lá bài và bộ 52 lá dùng chung cho Poker và Tiến Lên. | [BoBai52.cs](Assets/Scripts/BaiTay/BoBai52.cs) |
| [Uno](Assets/Scripts/Uno) | Xử lý màu hiện tại, hiệu ứng lá đặc biệt và việc hô UNO. | [VanUno.cs](Assets/Scripts/Uno/VanUno.cs) |
| [Poker](Assets/Scripts/Poker) | Điều phối vòng cược, quản lý chip và chấm bài. | [VanPoker.cs](Assets/Scripts/Poker/VanPoker.cs), [DiemPoker.cs](Assets/Scripts/Poker/DiemPoker.cs) |
| [TienLen](Assets/Scripts/TienLen) | Nhận dạng bộ bài, kiểm tra nước chặn và chọn nước đi cho bot. | [BoTienLen.cs](Assets/Scripts/TienLen/BoTienLen.cs), [GheTienLen.cs](Assets/Scripts/TienLen/GheTienLen.cs) |
| [GiaoDien](Assets/Scripts/GiaoDien) | Tạo sảnh và bàn chơi, nhận thao tác, điều phối lượt bot và phát âm thanh. | [GiaoDien.cs](Assets/Scripts/GiaoDien/GiaoDien.cs), [GiaoDienBoTroChoi.cs](Assets/Scripts/GiaoDien/GiaoDienBoTroChoi.cs) |

### Theo dõi một nước đi trong mã

Ví dụ, khi người chơi chọn bài trong Tiến Lên:

1. [ManHinhTienLen.cs](Assets/Scripts/GiaoDien/ManHinhTienLen.cs) lưu các lá đang chọn và hiển thị gợi ý. Khi người chơi nhấn **Đánh bài**, màn hình gọi `VanTienLen.Danh(...)`.
2. [VanTienLen.cs](Assets/Scripts/TienLen/VanTienLen.cs) kiểm tra bộ bài theo trạng thái của ván, cập nhật tay bài và xác định người đi tiếp hoặc người thắng.
3. [ManHinhBan.cs](Assets/Scripts/GiaoDien/ManHinhBan.cs) nhận sự kiện `ThayDoi` để vẽ lại bàn. Khi rời bàn, màn hình hủy đăng ký sự kiện với ván cũ.

Cả ba trò cùng triển khai giao diện `IVanBai` qua lớp cơ sở `VanBai<TGhe>`. Nhờ đó, phần điều phối có thể kiểm tra lượt và gọi `ChoBotDi()` mà không cần biết cách chấm bài Poker hay cách chặn bài Tiến Lên.

## Tùy chỉnh trong Unity

Mở `SampleScene`, chọn đối tượng **GiaoDien** trong **Hierarchy** rồi chỉnh các trường của component `GiaoDien` trong **Inspector** trước khi nhấn **Play**.

| Trường trong mã | Giá trị trong scene | Công dụng |
| --- | --- | --- |
| `doTreBot` | 1 giây | Thời gian chờ trước lượt bot. |
| `doTreHoUno` | 2 giây | Thời gian chờ để người chơi hô UNO. |
| `amLuong` | 1 | Âm lượng hiệu ứng. |
| `nhacNen` | Chưa gán | Vị trí gán AudioClip cho nhạc nền. |
| `amLuongNhacNen` | 0,4 | Âm lượng khi đã gán nhạc nền. |

## Kiểm tra nhanh sau khi sửa mã

- **Sảnh và bàn chơi:** thử mỗi trò với 1, 2 và 3 bot. Kiểm tra số ghế luôn bằng số bot cộng một.
- **UNO:** thử đánh lá đổi màu và kiểm tra màu mới sau khi chọn.
- **Poker:** khi có chênh lệch cược, kiểm tra số chip hiển thị trên nút **Theo** đúng bằng phần còn thiếu.
- **Tiến Lên:** ở ván đầu, kiểm tra nước mở có 3♠. Sau khi chơi lại, kiểm tra người thắng ván trước được đi đầu.
- **Chuyển màn hình:** về sảnh trong lúc chờ bot, chọn trò khác và kiểm tra bàn mới không nhận hành động từ ván cũ.
