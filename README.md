# Cube Runner • Chương 1
Hoàng Anh Tuấn · BIT230468 · Lớp 23IT3  
Phiên bản mục tiêu: Unity 6000.4.5f1 • Windows x64 / Android • com.git.hoanganhtuan

## Mở và chơi
Giải nén, vào Unity Hub → Add → Add project from disk, chọn thư mục chứa Assets, Packages và ProjectSettings. Dùng Editor có module Windows và Android Build Support (SDK, NDK, OpenJDK). Mở Assets/Scenes/Menu.unity, nhấn ▶ trong Editor rồi nhấn Play trong Game. Dùng WASD hoặc mũi tên để nhặt 6 xu. Trên Android, chạm và kéo theo hướng muốn đi, thả để dừng. Nhặt đủ xu sẽ hiện nút về Menu.

## Kiểm tra khi chạy
1. Bấm Play từ Menu, kiểm tra điểm ban đầu 0/6. Chạy vào bốn mép sân để thử tường.
2. Trong Hierarchy chọn Player. Chỉnh Speed từ 4 lên 8 khi đang Play, thử lại cùng quãng đường. Chỉnh trong Play Mode chỉ dùng để demo.
3. Chạy chéo rồi chạy ngang. ClampMagnitude giới hạn độ dài vector để chạy chéo không nhanh hơn.
4. Chạm từng xu. Mỗi xu biến mất và tăng đúng một điểm. Nhặt đủ 6, trở về Menu, chơi lại và kiểm tra điểm về 0.
5. Trên Android kiểm tra kéo bốn hướng, thả tay, nhấn nút về Menu sau chiến thắng.

## Build, chụp bằng chứng và đăng bài
Trong File → Build Profiles kiểm tra Menu là scene đầu, Level1 là scene thứ hai. Trong Edit → Project Settings → Player kiểm tra Company Name, Product Name, Application Identifier. Chọn platform, Switch Platform, đợi import xong. Dùng Cube Runner → Build Windows hoặc Build Android APK. Nếu Unity hỏi khởi động lại khi đổi cấu hình, lưu và mở lại.
- Windows: chạy Build/Windows/CubeRunner.exe. Nén **toàn bộ thư mục Windows**, gồm cả CubeRunner_Data và các DLL đi cùng.
- Android: bật USB debugging, chấp nhận kết nối hoặc mở máy ảo. Dùng lệnh dưới đây trong terminal có Android platform-tools, tại thư mục dự án.
```sh
adb devices
adb install -r Build/Android/CubeRunner.apk
```
Mở Cube Runner trên thiết bị, bấm Play rồi kéo nhân vật. Mở Android Studio → View → Tool Windows → Logcat, chọn thiết bị và lọc theo `package:com.git.hoanganhtuan tag:Unity`. Hai thông báo cần chụp là `[CubeRunner] Level1 started` và `[CubeRunner] Player moving`.
- Chụp Game view đang nhặt xu và cửa sổ Logcat thật. Trên GitHub, sửa README, kéo hai ảnh vào đúng mục bên dưới, xem Preview rồi commit.
- Project chứa lịch sử Git. Để giữ lịch sử commit, tạo repository public rỗng tên CubeRunner_BIT230468. Trong thư mục project dùng `git remote add origin <URL-repository>` rồi `git push -u origin main`. Trong Releases → Draft a new release, tạo tag v1.0, đính kèm ZIP Windows và APK.
- Quay bằng giọng của chính mình, tối thiểu 720p. Tải lên YouTube Public/Unlisted, điền link bên dưới. Mở cả hai link bằng cửa sổ ẩn danh trước khi nộp EduX.

## Minh chứng thực nghiệm
**Ảnh gameplay:** bổ sung ảnh Game view sau khi chạy.  
**Ảnh Logcat:** bổ sung ảnh thiết bị sau khi cài APK.  
**Video thuyết minh:** điền URL sau khi quay.

## Kịch bản quay khoảng 7 phút
| Thời gian | Thao tác và nội dung cần giải thích |
|---|---|
| 0:00–0:30 | Giới thiệu họ tên, mã SV, lớp và phiên bản Editor thực tế. Nêu mục tiêu nhặt sáu xu. |
| 0:30–1:25 | Mở Level1. Scene để bố trí màn, Game là góc camera người chơi nhìn thấy. Chọn Player trong Hierarchy để thấy danh sách Component ở Inspector. Project chứa asset trên đĩa. |
| 1:25–2:15 | Mở bốn thư mục Assets. Scene lưu bố cục, GameObject là đối tượng, Component cung cấp hành vi. Chọn một xu rồi mở prefab gốc. Chỉ ra Position đặt vị trí, Scale đặt kích thước, Rotation đổi hướng. Sprite Renderer vẽ hình. Rigidbody 2D điều khiển vật lý, Gravity Scale bằng 0 cho góc nhìn từ trên. Box Collider 2D xác định hình va chạm. |
| 2:15–3:45 | Mở PlayerMovement.cs. MonoBehaviour cho phép gắn script lên Player. Awake lấy Rigidbody2D một lần. Update chạy mỗi khung hình khi component hoạt động. Hai GetAxis trả hướng ngang và dọc, ghép thành Vector2. FixedUpdate dùng nhịp vật lý. Speed có đơn vị Unity/giây, nhân Time.deltaTime ra quãng đường của bước hiện tại. Trong FixedUpdate giá trị này là bước thời gian vật lý. MovePosition đưa thân vật lý tới vị trí kế tiếp. [SerializeField] private cho phép Inspector lưu/chỉnh speed và giữ quyền truy cập private trong C#. public còn cho code bên ngoài truy cập. |
| 3:45–4:35 | Mở Rotator.cs. transform.Rotate nhận góc quay quanh Z của từng khung. Circle Collider 2D là trigger, khi Player chạm thì xu tắt và báo RoundController cộng điểm. Mở Navigation.cs, chỉ dòng SceneManager.LoadScene và hai tên scene trùng Build Profiles. GameInterface nối nút UI với hàm này trong Awake. |
| 4:35–5:25 | Từ Menu bấm Play. Chạy cùng quãng đường với Speed 4 rồi 8. Cho thấy va chạm với tường và điểm tăng khi nhặt xu. |
| 5:25–6:35 | Mở Player Settings chỉ package name. Giải thích Windows build cần thư mục dữ liệu đi kèm, Android dùng APK. Chạy bản build thật. Mở Android Studio cho thấy log bắt đầu màn và log lúc chuyển từ đứng yên sang di chuyển. |
| 6:35–7:00 | Demo nhặt xu cuối, nút về Menu và điều khiển cảm ứng. |
