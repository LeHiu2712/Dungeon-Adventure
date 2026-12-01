# DUNGEON ADVENTURE — 2D Top-Down Roguelite Game

> **Đồ án Học kỳ 1 (Project 1)**  
> **Học viện Công nghệ Thông tin & Thiết kế VTC Academy (TP. Hồ Chí Minh)**

---

## 1. Thông tin Dự án & Nhóm Thực hiện

### Thông tin chung
* **Tên dự án:** Dungeon Adventure (2D Top-Down Roguelite Game)
* **Môn học:** Đồ án Học kỳ 1 (Project 1)
* **Ngành:** Information Technology
* **Chuyên ngành:** Pro – AI-Integrated Game Development Engineering
* **Lớp:** `K26ISTGF01`
* **Giảng viên hướng dẫn:** Thầy Bùi Trần Anh Trí
* **Nền tảng hỗ trợ:** PC (Windows 64-bit & macOS)
* **Công nghệ sử dụng:** Unity Engine, Ngôn ngữ lập trình C#, TextMeshPro, lưu trữ JSON cục bộ

### Danh sách Thành viên

| STT | Họ và Tên | Mã số Học viên (MSHV) | Lớp | Vai trò |
| :-: | :--- | :---: | :---: | :--- |
| 1 | **Lê Trung Hiếu** | `124010126002` | K26ISTGF01 | Nhóm trưởng |
| 2 | **Trần Thịnh** | `125020125031` | K26ISTGF01 | Thành viên |
| 3 | **Trần Minh Lộc** | `124010126007` | K26ISTGF01 | Thành viên |
| 4 | **Nguyễn Minh Quy** | `1240101256644` | K26ISTGF01 | Thành viên |

---

## 2. Mô tả Dự án

**Dungeon Adventure** là trò chơi điện tử 2D thuộc thể loại **Hành động – Sinh tồn & Khám phá (2D Top-Down Action Roguelite)** phát triển trên nền tảng PC bằng công cụ **Unity Engine** và ngôn ngữ **C#**.

Trong trò chơi, người chơi hóa thân thành nhà thám hiểm tiến vào các khu vực hầm ngục bí ẩn, chiến đấu chống lại nhiều đợt quái vật (cận chiến, tầm xa) và các Trùm (Boss) có sức mạnh vượt trội. Trò chơi tập trung xây dựng vòng lặp trải nghiệm cốt lõi (*Core Loop*) đặc trưng của dòng game Roguelite: **Khám phá & Chiến đấu $\rightarrow$ Thu thập Kinh nghiệm (EXP) & Vàng $\rightarrow$ Thăng cấp & Lựa chọn Nâng cấp $\rightarrow$ Hạ gục Boss & Qua màn $\rightarrow$ Nâng cấp vĩnh viễn**.

### Các tính năng nổi bật
* **Hệ thống Lưu/Tải đa hồ sơ (4 Save Slots):** Hỗ trợ tạo mới, tiếp tục hoặc xóa riêng từng ô lưu, tự động ghi nhận tiến trình (số lượt chơi, điểm cao nhất, vàng tích lũy, thời gian chơi và chỉ số nâng cấp vĩnh viễn).
* **Cơ chế Chiến đấu & Di chuyển mượt mà:** Điều khiển nhân vật đa hướng có chuẩn hóa vector, hỗ trợ kỹ năng lướt nhanh (*Dash*), tấn công tầm xa định hướng theo con trỏ chuột và đòn đánh diện rộng (*Area Attack*).
* **Hệ thống Nâng cấp phân bậc độ hiếm:** Khi lên cấp trong màn chơi, người chơi được chọn 1 trong 3 thẻ nâng cấp ngẫu nhiên theo 5 bậc độ hiếm (*Common, Rare, Epic, Legendary, Heroic*) giúp đa dạng hóa lối chơi.
* **Cửa hàng Nâng cấp Vĩnh viễn (Permanent Upgrade Shop):** Sử dụng Vàng thu thập được sau mỗi lượt chơi để gia tăng vĩnh viễn các chỉ số nền tại khu vực chuẩn bị (*Home Scene*).
* **Hệ thống Kẻ địch, Boss & Môi trường tương tác:** Kẻ địch đa dạng hành vi AI (truy đuổi, giữ khoảng cách bắn tên, tìm đường vượt vật cản), hệ thống Tinh thạch hồi máu (*Healing Crystal*) xuất hiện ngẫu nhiên và mũi tên chỉ hướng viền màn hình (*Off-screen Indicator*) dẫn đường tới Boss hoặc cổng qua màn.

---

## 3. Hướng dẫn Cài đặt (Installation)

Sản phẩm được đóng gói thành bộ cài đặt độc lập cho cả hai hệ điều hành **Windows** và **macOS**, không yêu cầu cài đặt thêm môi trường hay thư viện bên ngoài.

### 3.1. Đối với hệ điều hành Windows (File Setup `.exe`)
1. Tải tệp cài đặt `DungeonAdventure_Setup.exe` (từ thư mục phát hành / mục Releases).
2. Nhấp đúp chuột vào tệp `DungeonAdventure_Setup.exe` để khởi chạy trình cài đặt.
   * *Lưu ý:* Nếu **Windows Defender SmartScreen** hiển thị thông báo cảnh báo ứng dụng chưa được chứng thực, nhấn **More info (Thông tin thêm)** $\rightarrow$ chọn **Run anyway (Vẫn chạy)**.
3. Chọn thư mục cài đặt mong muốn (mặc định: `C:\Program Files\Dungeon Adventure`) và nhấn **Next**.
4. Tích chọn **Create a desktop shortcut** nếu muốn tạo biểu tượng truy cập nhanh ngoài màn hình chính, sau đó nhấn **Install**.
5. Chờ quá trình cài đặt hoàn tất và nhấn **Finish** để bắt đầu trải nghiệm trò chơi.

### 3.2. Đối với hệ điều hành macOS (File `.dmg`)
1. Tải tệp ảnh đĩa `DungeonAdventure.dmg`.
2. Nhấp đúp vào tệp `DungeonAdventure.dmg` để mở cửa sổ cài đặt.
3. Kéo thả biểu tượng ứng dụng **Dungeon Adventure** vào thư mục **Applications** hiển thị bên cạnh.
4. Mở thư mục **Applications** (hoặc dùng Launchpad) để khởi chạy trò chơi.
   * *Lưu ý về bảo mật (Gatekeeper):* Trong lần mở đầu tiên, nếu macOS hiển thị cảnh báo không thể mở ứng dụng từ nhà phát triển chưa xác định, vui lòng thực hiện một trong hai cách sau:
     * **Cách 1:** Nhấn chuột phải (hoặc `Control + Click`) vào biểu tượng **Dungeon Adventure** $\rightarrow$ chọn **Open (Mở)** $\rightarrow$ xác nhận **Open**.
     * **Cách 2:** Vào **System Settings (Cài đặt hệ thống)** $\rightarrow$ **Privacy & Security (Quyền riêng tư & Bảo mật)** $\rightarrow$ kéo xuống phần Bảo mật và nhấn **Open Anyway (Vẫn mở)**.

---

## 4. Hướng dẫn Thao tác Chơi cơ bản (How to Play)

*(Do phiên bản hiện tại chưa tích hợp màn hình hướng dẫn trực tiếp trong game, quý Thầy/Cô và người chơi vui lòng tham khảo bảng phím điều khiển và quy trình chơi dưới đây)*

### 4.1. Bảng phím điều khiển

| Phím / Thao tác | Chức năng |
| :--- | :--- |
| **`W` `A` `S` `D`** hoặc **Phím mũi tên** | Di chuyển nhân vật theo 8 hướng trên bản đồ. |
| **Di chuyển chuột** | Điều chỉnh tâm ngắm để định hướng tấn công. |
| **Tấn công (Tự động)** | Nhân vật tự động bắn đạn về phía con trỏ chuột theo tốc độ đánh; đòn đánh diện rộng (*Area Attack*) tự động kích hoạt quanh nhân vật khi được mở khóa. |
| **`Space`** | **Lướt nhanh (Dash):** Lướt vượt qua quái vật và né tránh đòn tấn công (có thời gian hồi chiêu). |
| **`F`** | **Tương tác:** Mở Cửa hàng nâng cấp tại Bức tượng (*Home Scene*), hoặc kích hoạt Bàn thờ (*Altar*) để vào hầm ngục / chuyển sang màn chơi tiếp theo. |
| **`Esc`** | Tạm dừng trò chơi (*Pause Menu*): Tiếp tục chơi, từ bỏ lượt chơi (*Abandon Run*) hoặc quay về Menu chính. |
| **Chuột trái** | Chọn thẻ nâng cấp khi lên cấp, mua vật phẩm trong Cửa hàng và thao tác trên các nút giao diện. |

### 4.2. Quy trình trải nghiệm một lượt chơi (Core Loop)
1. **Chọn Hồ sơ lưu (Save Slots):** Tại màn hình chính (*Main Menu*), nhấn **PLAY GAME**, sau đó chọn một **Empty Slot** để tạo hồ sơ mới hoặc chọn hồ sơ đã có để tiếp tục.
2. **Chuẩn bị tại Khu vực an toàn (Home Scene):**
   * Di chuyển đến gần **Bức tượng (Statue)** và nhấn **`F`** để mở **Cửa hàng Nâng cấp Vĩnh viễn** (dùng Vàng đã tích lũy để tăng vĩnh viễn chỉ số gốc).
   * Di chuyển đến **Bàn thờ (Altar)** và nhấn **`F`** để chính thức tiến vào Hầm ngục (Màn 1).
3. **Chiến đấu & Sinh tồn trong Hầm ngục:**
   * Liên tục di chuyển, kết hợp phím **`Space`** để né tránh vòng vây quái vật và các mũi tên từ quái tầm xa.
   * Thu thập **Ngọc Kinh Nghiệm (EXP)** để lên cấp và **Tiền Vàng (Gold)** rơi ra từ quái vật.
   * Khi lượng máu (HP) xuống thấp, hãy tìm và bắn vỡ các **Tinh thạch hồi máu (Healing Crystal)** mọc ngẫu nhiên trên bản đồ để hồi phục.
4. **Thăng cấp & Chọn Nâng cấp:**
   * Mỗi khi thanh EXP đầy, trò chơi sẽ tự động tạm dừng và hiển thị **3 thẻ nâng cấp ngẫu nhiên**. Nhấp chuột trái vào 1 thẻ để cộng dồn sức mạnh cho lượt chơi hiện tại.
5. **Đối đầu Boss & Chuyển màn:**
   * Theo dõi đồng hồ đếm ngược **Boss Arrive in** ở góc trên bên phải. Khi Boss xuất hiện, mũi tên đỏ ở viền màn hình sẽ chỉ hướng vị trí của Boss.
   * Sau khi hạ gục Boss, toàn bộ quái thường sẽ bị quét sạch và **Bàn thờ thoát màn (Altar)** sẽ phát sáng (kèm mũi tên xanh chỉ đường). Tiến đến Bàn thờ và nhấn **`F`** để bước sang màn chơi tiếp theo (hoặc hoàn thành màn cuối để giành **Chiến thắng – Victory**).

---

*Tài liệu này được biên soạn phục vụ công tác nộp và đánh giá Đồ án Học kỳ 1 (Project 1) — VTC Academy TP. Hồ Chí Minh, năm 2026.*