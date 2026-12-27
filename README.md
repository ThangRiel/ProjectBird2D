# The Ugly Bird

**The Ugly Bird** là game platformer 2D phong cách pixel, lấy cảm hứng từ hành trình sinh tồn của một chú chim trong thế giới đầy chướng ngại vật, quái vật và boss.

## Nội dung

- Thám hiểm các vùng map khác nhau.
- Nhảy, di chuyển, né trap và chiến đấu với kẻ địch.
- Sử dụng kỹ năng dash và các vật phẩm hỗ trợ.
- Gặp và đánh bại các boss trong màn chơi.
- Tích điểm, thu thập vật phẩm và xem bảng xếp hạng.

## Công nghệ

- Unity `6000.3.15f1`
- C#
- Universal Render Pipeline
- Unity 2D Toolkit
- Unity Input System
- Unity Gaming Services Leaderboards

## Điều khiển

| Phím | Hành động |
| --- | --- |
| `A` / `←` | Di chuyển sang trái |
| `D` / `→` | Di chuyển sang phải |
| `W` / `↑` hoặc `Space` | Nhảy |
| Chuột trái | Đánh hoặc bắn |
| `F` | Kích hoạt kỹ năng dash |

Lưu ý: Phép điều khiển có thể thay đổi tùy theo scene và nhân vật đang được sử dụng.

## Chạy dự án trong Unity

### Yêu cầu

- Unity Hub
- Unity Editor `6000.3.15f1`

### Các bước

1. Clone repository:

   ```bash
   git clone https://github.com/ThangRiel/ProjectBird2D.git
   ```

2. Mở Unity Hub và chọn **Add**.
3. Chọn thư mục `ProjectBird2D`.
4. Mở project bằng Unity `6000.3.15f1`.
5. Mở scene `Assets/Scenes/UI.unity`.
6. Bấm **Play** trong Unity Editor để bắt đầu.

### Các scene chính

- `UI.unity`: màn hình menu chính.
- `MapLava.unity`: khu vực dung nham.
- `MapIce.unity`: khu vực băng.
- `BossFireScenes.unity`: boss vùng lửa.
- `BossGolemScene.unity`: boss Golem.
- `MapEndGame.unity`: màn kết thúc.

## Chơi trên web

- [Unity Play - The Ugly Bird](https://play.unity.com/en/games/68269a24-826b-4938-ba9f-19c2f0f3d093/build)

## Cấu trúc thư mục

```text
Assets/
├── Scripts/
│   ├── Core/          # Trạng thái và quản lý game
│   ├── Enemy/         # Quái và boss
│   ├── LevelDesign/   # Sinh map theo chunk và cấu hình zone
│   ├── Player/        # Di chuyển, kỹ năng và sát thương
│   ├── Trap/          # Bẫy và chướng ngại vật
│   ├── UI/            # Giao diện và leaderboard
│   └── World/         # Vật phẩm và tương tác trong thế giới
├── Scenes/            # Các scene gameplay và UI
├── Prefabs/           # Nhân vật, quái, boss và vật phẩm
└── Settings/          # Cấu hình render và Unity
```

## Tác giả

- [thangriel](https://github.com/thangriel)
- [dothanhloi0902](https://github.com/dothanhloi0902)
- [Ho Ngoc Bao Tran (hngbtran)](https://github.com/hngbtran)
- [mhuy605-max](https://github.com/mhuy605-max)
