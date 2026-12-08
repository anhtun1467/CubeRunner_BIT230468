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
