# Bếp Trưởng Giữa Rừng Thẳm

Game quản lý nhà hàng 2.5D pixel art (Unity 6, URP 2D) — đồ án môn Thiết kế Game.
Bạn là đầu bếp mắc nợ rồng **Ignarok**. Trong 5 ngày, mỗi ngày phải kiếm đủ doanh thu
để trả nợ, nếu không quán sẽ bị thiêu rụi.

---

## 1. Cách chơi

| Phím | Chức năng |
|------|-----------|
| `Space` / `Enter` | Ở **menu chính**: bắt đầu vào quán. Trong game: bắt đầu ngày / sang ngày / chơi lại |
| `W A S D` / phím mũi tên | Di chuyển đầu bếp trong khu bếp |
| `E` | Tương tác với trạm đang đứng gần (lấy nguyên liệu, cho vào chảo/nồi/lò, bày món, đặt lên quầy) |
| `Esc` | Thoát game (trong bản build) |
| `F12` | Chụp ảnh màn hình (chỉ có khi bật DevTools — xem mục 5) |

### Menu chính

Bản build mở ra **menu chính** (`Assets/Scenes/Menu.unity`, build index 0): nền là **ảnh làng/rừng do người
dùng cung cấp** (`Assets/Art/Free/Menu/`, 1104×624). Ảnh gốc có rồng và ngôi nhà ở hai bên; bản dựng chỉ giữ
lại khung cảnh làng — rồng và nhà đã được xoá — rồi phủ thêm lớp trời tối + sương mù phía trên để chữ dễ đọc.
Tiêu đề game, dòng giới thiệu và nhắc phím nằm trên nền trời.

- `Space` / `Enter`: vào quán, chơi thẳng **ngày 1** (bỏ qua màn tiêu đề).
- `Esc`: thoát.

Muốn bỏ qua menu khi test trong Editor: mở thẳng `Restaurant.unity` và bấm Play — scene đó vẫn
có màn tiêu đề riêng, bấm `Space` để bắt đầu.

### Vòng lặp chơi

1. Khách (hiệp sĩ, pháp sư, cung thủ, người lùn) đi vào quán, ngồi vào bàn và **gọi món** —
   vé gọi món hiện ở cột bên trái kèm thanh kiên nhẫn.
2. Khu bếp chia **hai vùng rõ ràng**, không phải một hàng ngang:
   - **Kho nguyên liệu (bên trái, trên sàn đá phiến)**: 4 thùng xếp thành khối 2×2, mỗi thùng có
     **biển gỗ vẽ icon nguyên liệu** ở mặt trước nên nhìn là biết ngay — thịt · nấm (hàng sát tường),
     bánh mì · táo (hàng trước). Sàn dưới kho là **đá phiến vẽ theo phối cảnh** (phiến lớn dần về phía
     trước, tối dần về chân tường) + bóng đổ chân thùng, nên thùng đọc là "đặt trên sàn" chứ không phải
     dựng trước một tấm ván.
   - **Dãy chế biến (bên phải, sát tường)**: thớt → chảo gang → nồi → lò gạch → bàn bày món.
     - **Thớt**: thái nguyên liệu (một số món cần thái trước khi nấu).
     - **Chảo gang**: áp chảo (thịt).
     - **Nồi**: nấu súp/hầm (nấm, thịt).
     - **Lò gạch**: nướng (bánh mì, nấm, táo).
     - **Bàn bày món**: đặt món đã chín lên đĩa (bước cuối, bắt buộc với mọi món).
   - **2 thùng rác** đặt ở **hai đầu dãy chế biến** để vứt món hỏng cho nhanh.
3. Mang đĩa ra **quầy phục vụ** (dải gỗ giữa màn hình), đặt vào một trong **5 khay**.
4. Khách tự đứng dậy, đi tới đúng khay có món mình gọi, bưng về bàn ăn rồi trả tiền.
5. Hết giờ trong ngày: nếu doanh thu đạt chỉ tiêu thì sang ngày mới, không đạt thì mất 1 trái tim.
   Mất hết 3 tim hoặc hết 5 ngày là kết thúc.

### Chỉ tiêu từng ngày

| Ngày | Chỉ tiêu | Thời gian |
|------|----------|-----------|
| 1 | 40 vàng | 150 giây |
| 2 | 60 vàng | 155 giây |
| 3 | 85 vàng | 165 giây |
| 4 | 110 vàng | 175 giây |
| 5 | 140 vàng | 185 giây |

### Công thức món ăn

| Món | Công thức | Giá |
|-----|-----------|-----|
| Thịt nướng xiên | Thịt → chảo → đĩa | 12 |
| Súp nấm rừng | Nấm → thớt → nồi → đĩa | 14 |
| Bánh mì nướng | Bánh mì → lò → đĩa | 8 |
| Nấm nướng | Nấm → thớt → lò → đĩa | 10 |
| Táo nướng | Táo → lò → đĩa | 9 |
| Thịt hầm | Thịt → thớt → nồi → đĩa | 16 |

> Món để quá lâu trên bếp sẽ **cháy** — mang ra **thùng rác** (2 thùng ở hai đầu dãy chế biến) để vứt.
> Thùng rác nhận mọi thứ đang cầm trên tay; nếu đang cầm món cháy thì nút `E` sẽ ưu tiên hiện gợi ý vứt.

### HUD (thanh thông tin trên)

HUD dựng hoàn toàn bằng code (`Assets/Scripts/UI/Hud.cs`) theo kiểu **thẻ giấy da**: khung gỗ nâu,
chỉ đồng, 9-slice (1 pixel art = 3 pixel UI). Có 5 thẻ, chia hai cụm ở hai mép trên:

| Thẻ | Nội dung |
|---|----------|
| ☀ Ngày (trái) | `NGÀY 1/5` + dòng phụ `chỉ tiêu 40 vàng` |
| 🕐 Giờ (cạnh thẻ ngày) | đồng hồ đếm ngược `MM:SS` + **thanh thời gian** ở đáy thẻ (xanh → vàng → đỏ, chữ đỏ khi còn dưới 20 giây) |
| 🪙 Vàng (phải) | số vàng đang có |
| ✦ Điểm | điểm thành tích |
| ♥ Tim | 3 icon tim (mất 1 tim thì tim đó chuyển sang rỗng) |

Các thành phần khác của HUD:

- **Vé gọi món**: cột dọc bên trái, ngay dưới kho nguyên liệu (tối đa 5 vé, sắp theo thời gian chờ;
  vé thứ 6 trở đi gộp thành `+N đơn khác…`). Mỗi vé có icon món, tên, giá và thanh kiên nhẫn.
- **Đang cầm**: thẻ ở góc dưới-trái (icon + tên món + gợi ý bước tiếp theo).
- **Gợi ý tương tác**: viên thuốc ở giữa dưới, kèm phím `E` vẽ như keycap.
- **Thông báo**: dải giấy da nhỏ dưới thẻ giờ (tự ẩn khi không có gì).
- **Màn tổng kết**: tấm giấy da lớn giữa màn hình khi hết ngày / kết thúc game.

Chữ dùng font pixel **VT323** (Google Fonts, OFL) — xem mục 4.

---

## 2. Mở project

1. Mở **Unity Hub** → *Add project from disk* → chọn thư mục này.
2. Unity phiên bản: **6000.6.6f1** (Unity 6), template URP 2D.
3. Mở scene `Assets/Scenes/Menu.unity` (menu chính) hoặc `Assets/Scenes/Restaurant.unity` → bấm **Play**.

Nếu scene bị trống hoặc muốn dựng lại từ đầu:

- **Tools ▸ BepTruong ▸ Build Game** — sinh lại toàn bộ pixel art, dựng lại scene nhà hàng, prefab, HUD, Build Settings.
- **Tools ▸ BepTruong ▸ Build Menu** — dựng lại `Menu.unity` (nền làng + tiêu đề + nút bấm).

Cả hai lệnh đều cập nhật Build Settings: `Menu` (index 0) → `Restaurant` (index 1).

---

## 3. Build bản Windows

- Menu **Tools ▸ BepTruong ▸ Build Windows** → file chạy tại `Builds/Windows/BepTruong.exe`.
- Hoặc **File ▸ Build Profiles / Build Settings** → chọn *Windows* → *Build*.

---

## 4. Thay pixel art bằng tranh tự vẽ

Toàn bộ ảnh nằm trong **`Assets/Resources/Art/`** và được nạp lúc chạy bằng tên file
(`Art.Get("chef_front")` → `Resources/Art/chef_front.png`). Muốn thay art:

1. Vẽ đè file PNG **cùng tên, cùng kích thước** (hoặc bội số nguyên của lưới 16 px).
2. Trong Unity chọn file → Inspector:
   - *Texture Type*: **Sprite (2D and UI)**
   - *Pixels Per Unit*: **16**
   - *Filter Mode*: **Point (no filter)**
   - *Compression*: **None**
3. Giữ nguyên pivot như bảng dưới, nếu không nhân vật sẽ bị lệch chân.

| Nhóm file | Kích thước gợi ý | Pivot |
|-----------|------------------|-------|
| `chef_idle_*`, `chef_walk_*`, `customer_<loại>_idle_*`, `customer_<loại>_walk_*` | 28×26 (2× từ ô 32×32 của pack) | Bottom Center |
| `chef_*`, `customer_*` (sprite tĩnh cũ, không còn dùng) | 16×24 | Bottom Center |
| `food_*`, `dish_*`, `fx_*`, `prop_*` | 16×16 (vài prop lớn hơn) | Center |
| `tile_*` | 16×16 | Center |
| `bg_scene` | 640×352 | Center |
| `menu_bg` (nền menu chính) | 640×360 (PPU 16 → 40×22.5 unit) | Center |
| `ui_card` | 48×48 (9-slice, border 5) | Center |
| `ui_panel` | 16×16 (9-slice, border 5) | Center |
| `ui_pill` · `ui_key` · `ui_pin` | 9-slice (viên thuốc / phím / đinh) | Center |
| `ui_icon_sun` / `_clock` / `_coin` / `_star` / `_heart` / `_heart_empty` | 16×16 | Center |
| `ui_bar_*` | 16×4 | Center (fill: Left Center) |

Danh sách đầy đủ: thùng nguyên liệu `station_bin_*`, trạm `station_chopping_board`,
`station_stove_pan`, `station_stove_pot`, `station_oven`, `station_prep`, thùng rác `station_trash`;
nội thất `prop_table`, `prop_chair`, `prop_counter_*`, `prop_door`, `prop_barrel`,
`prop_crate`, `prop_shelf`, `prop_fireplace`, `prop_rug`, `prop_plant`, `prop_torch`, `prop_window`,
`prop_slot_tray` (khay trên quầy);
món ăn `food_<nguyên liệu>_<raw|chop|cook>`, `food_burnt`, `dish_<tên món>`.

> **Font chữ**: `Assets/Resources/Fonts/VT323-Regular.ttf` (font pixel của Google Fonts, giấy phép OFL,
> có đủ dấu tiếng Việt). HUD và menu nạp bằng `Resources.Load<Font>("Fonts/VT323-Regular")`.
> Muốn đổi font khác: bỏ file TTF vào cùng thư mục, sửa tên trong `Hud.Awake()` và `GameBuilder.LoadUiFont()`.
> Font động được bật `FilterMode.Point` (qua `Font.textureRebuilt`) để không bị nhoè khi phóng to.

> **Nhân vật dùng animation**: mỗi nhân vật có 2 bộ frame — `*_idle_0..3` (4 frame đứng thở) và
> `*_walk_0..5` (6 frame đi bộ), cắt từ sheet Minifolks (ô 32×32, hàng 0 = idle, **hàng 1 = walk** cho
> cả 5 nhân vật), phóng 2× nearest cho cao ~26 px. Khung cắt lấy theo **trục chân** (đối xứng qua tâm
> bàn chân, đáy = hàng pixel thấp nhất) nên khi lật ngang nhân vật không bị giật và chân luôn chạm đất.
> `CharacterAnimator` tự đổi bộ frame theo việc nhân vật có đang di chuyển hay không, và lật ngang
> (`flipX`) khi đi sang trái/phải.

> Ảnh hiện tại là **placeholder** do script `Assets/Editor/GameArt.cs` sinh ra (16×16, palette
> gỗ/đá/đồng), riêng nguyên liệu/món ăn lấy từ pack FreePixelFood. Bạn có thể vẽ lại từng file,
> hoặc sửa trực tiếp hàm vẽ trong `GameArt.cs` rồi chạy lại *Build Game*.
>
> ⚠️ Nếu bạn **vẽ đè file PNG** trong `Assets/Resources/Art/` thì đừng chạy *Build Game* nữa
> (lệnh đó sinh lại toàn bộ art và sẽ ghi đè tranh của bạn) — chỉ cần bấm Play hoặc *Build Windows*.
> Riêng `menu_bg.png` thì *Build Menu* an toàn: lệnh này chỉ sinh lại khi file chưa có.

### Art tham khảo có sẵn

`Assets/Art/Free/Kenney_TinyDungeon/` — bộ tile **Kenney Tiny Dungeon** (giấy phép CC0),
dùng làm tài liệu tham khảo về tỉ lệ/kỹ thuật pixel.

`Assets/Art/Free/FreePixelFood/` — 16×16 food sprite của **FreePixelFood** (Ben Henry), đang được
dùng thật cho nguyên liệu và món ăn:

| File trong game | Lấy từ |
|-----------------|--------|
| `food_meat_raw` / `_chop` / `_cook` | `Steak.png` / `Bacon.png` / `Ribs.png` |
| `food_bread_raw` / `_cook` | `Bread.png` / `Roll.png` |
| `food_apple_raw` / `_cook` | `Apple.png` / `PieApple.png` |
| `dish_grilled_meat` / `dish_toast` / `dish_baked_apple` | đĩa trắng + `Ribs` / `Roll` / `PieApple` |

Cơ chế: `GameArt.GenerateAll()` vẽ placeholder trước, rồi `ApplyFoodPack()` đọc PNG trong
`Assets/Art/Free/…`, cắt viền trong suốt, thu/phóng nearest cho vừa ô 16×16 và **ghi đè** file
trong `Resources/Art`. Muốn đổi món khác: sửa bảng trong `ApplyFoodPack()`.

Nấm và 2 món súp vẫn giữ art tự sinh vì pack không có nấm 16×16 (bộ `Pixel_Mart` là icon
32×32, thu nhỏ xuống 16×16 bị nhoè) và nồi súp tự vẽ đọc rõ hơn.

`Assets/Art/Free/Minifolks/` — sheet nhân vật **Minifolks Villagers** và **Minifolks Villagers 2**
(bản gốc + bản recolour `Blue`), đang dùng thật cho đầu bếp và 4 loại khách:

| Nhân vật trong game | Sheet nguồn | Hàng walk |
|---------------------|-------------|-----------|
| Đầu bếp (player) | `MiniWorker.png` | 1 |
| Khách hiệp sĩ | `MiniLumberjack.png` | 1 |
| Khách pháp sư | `MiniSuspiciousMerchantB.png` (bản Blue) | 1 |
| Khách cung thủ | `MiniHunter.png` | 1 |
| Khách người lùn | `MiniMiner.png` | 1 |

Cơ chế: `ApplyVillagerPack()` cắt từng ô 32×32, dùng **một khung cắt chung cho cả idle + walk**
(để chân không lệch giữa các frame), phóng 2× nearest rồi ghi ra `Resources/Art`. Muốn đổi nhân vật
khác: sửa 5 dòng trong `ApplyVillagerPack()` (tên file + hàng walk).

`Assets/Art/Free/Menu/` — ảnh nền menu do người dùng cung cấp: `village_bg.png` (1104×624 — làng trong rừng).
`MenuBackground()` thu nearest về 640×360 rồi phủ gradient tối ở mép trên/dưới cho chữ dễ đọc. Hai ảnh
`dragon.jpg` và `house.png` vẫn để trong thư mục làm tư liệu, nhưng **không còn ghép vào menu** (đã bỏ rồng
và ngôi nhà để nền chỉ còn khung cảnh làng).


---

## 5. Cấu trúc code

```
Assets/
├─ Scripts/
│  ├─ Core/       GameData.cs (nguyên liệu, công thức, Item) · GameManager.cs (5 ngày, tiền, tim)
│  │              · CharacterAnimator.cs (idle/walk từ sheet Minifolks) · Art.cs (nạp sprite theo tên)
│  ├─ Player/     PlayerController.cs (WASD, chọn trạm gần nhất, mang đồ)
│  ├─ Stations/   StationBase.cs · BinStation.cs · ChopStation.cs · CookStation.cs
│  │              · PlateStation.cs · ServiceSlot.cs · TrashStation.cs (nhận mọi món đang cầm)
│  ├─ Customers/  Customer.cs (A* + máy trạng thái) · CustomerSpawner.cs · TableSeat.cs
│  ├─ UI/         Hud.cs (dựng UI bằng code: ngày, giờ, tiền, vé gọi món, gợi ý, tổng kết)
│  │              · MenuController.cs (menu chính: Space vào game, Esc thoát)
│  ├─ World/      NavGrid.cs (lưới 40×22 + A*) · Interactable.cs
│  └─ Dev/        DevCapture.cs (tự chơi thử + chụp ảnh — mặc định tắt)
├─ Editor/
│  ├─ GameArt.cs     sinh toàn bộ PNG + cấu hình import + áp art pack FreePixelFood
│  ├─ GameBuilder.cs dựng scene/prefab/menu (Tools ▸ BepTruong)
│  └─ MapPreview.cs  chụp ảnh scene / màn hình game
├─ Art/Free/      art người dùng cung cấp: FreePixelFood, Pixel_Mart, Minifolks, Menu
└─ Scenes/Menu.unity · Restaurant.unity
```

**Kỹ thuật đáng chú ý**

- Bản đồ 40×22 tile, 1 tile = 16 px, PPU = 16 → **camera orthographic size 8.4**, đứng yên tại `(20.5, 13.2)`
  (khung nhìn ~32.3×16.8 unit) để thấy trọn khu bếp + quầy phục vụ + bàn ăn mà không bị rỗng hai bên.
- Khu bếp bố trí **theo vùng** chứ không dàn một hàng: kho nguyên liệu 2×2 ở trái (trên sàn đá phiến),
  dãy 5 trạm chế biến sát tường phải, thùng rác kẹp hai đầu dãy; lối đi giữa quầy và bếp rộng ~2 ô.
- Sàn đá khu bếp được vẽ **trực tiếp vào nền** (`StoneFloor()` trong `GameArt.cs`) theo từng hàng có
  phối cảnh: hàng gần phiến cao/rộng hơn, mạch so le, tối dần về chân tường + bóng tường đổ xuống sàn.
- Sắp xếp chiều sâu bằng **Y-sort** (`Transparency Sort Mode = Custom Axis (0,1,0)` trên `Renderer2D`).
- Khách hàng tìm đường bằng **A\*** trên `NavGrid`; lưới được đánh dấu chặn ngay khi dựng scene.
- Công thức món là **data-driven**: mỗi `Item` mang danh sách công thức ứng viên và tự lọc theo từng bước,
  nên một nguyên liệu có thể rẽ nhánh (nấm thái → nồi = súp, → lò = nấm nướng).
- **Mỗi file .cs chỉ nên chứa một lớp MonoBehaviour và trùng tên file** (`BinStation.cs` → `class BinStation`).
  Nếu gộp nhiều MonoBehaviour vào một file, Unity không tạo được "script asset" cho các lớp phụ,
  scene sẽ lưu tham chiếu script tạm và **bản build bị lỗi/crash** khi nạp màn chơi.

### Bật lại DevTools (tự chơi thử)

Trong `Assets/Editor/GameBuilder.cs` đổi `IncludeDevTools = true`, chạy *Build Game*.
Scene sẽ có object `DevTools`: tự bấm bắt đầu, tự nấu món đầu tiên khách gọi, đặt lên quầy
và chụp ảnh từng bước vào thư mục `Captures/`. **Nhớ đổi lại `false` trước khi nộp.**

---

## 6. Hạn chế hiện tại

- **Chưa có âm thanh** (nhạc nền, tiếng băm, tiếng lửa, tiếng khách).
- Nhân vật dùng sprite **Minifolks** (4 frame idle + 6 frame walk). Pack chỉ vẽ hướng chính diện nên khi
  đi lên/xuống dùng chung bộ walk, đi trái/phải chỉ lật ngang — chưa có 4 hướng riêng.
- Nội thất / trạm bếp vẫn là placeholder sinh bằng code.
- Nền menu (`menu_bg`) hiện là **ảnh làng trong rừng** do người dùng cung cấp, thu nearest về 640×360 —
  muốn đẹp hơn nữa có thể thay bằng tranh vẽ tay cùng kích thước, giữ nguyên tên file là được.
- Bộ `Pixel_Mart` (32×32 icon siêu thị) chưa dùng cho gameplay vì thu nhỏ xuống lưới 16 px bị nhoè;
  file vẫn để trong `Assets/Art/Free/PixelMart/` nếu cần dùng cho UI cỡ lớn.
- Chưa có màn hình cài đặt / tạm dừng; độ khó cố định.
- Tài liệu thiết kế (`Phân tích thiết kế game Bếp Trưởng Giữa Rừng Thẳm.md`) phần §8 mô tả
  bố cục 3D (XZ) — bản dựng thực tế dùng **2.5D top-down + Y-sort**, cần cập nhật lại mục này.

---

## 7. Credit

- Code, pixel art placeholder, thiết kế màn chơi: đồ án cá nhân.
- Nhân vật: **Minifolks Villagers** & **Minifolks Villagers 2** (bản gốc + recolour `Blue`) — sheet 32×32,
  cắt frame idle/walk bằng `ApplyVillagerPack()`.
- Ảnh nền menu (làng trong rừng): do người dùng cung cấp (`Assets/Art/Free/Menu/village_bg.png`).
- Tile tham khảo: [Kenney](https://kenney.nl/) — *Tiny Dungeon* (CC0 1.0).
- Food sprites: **FreePixelFood** — Ben Henry (`benmhenry@gmail.com`), 64 sprite 16×16.
- Icon tham khảo: **Pixel Mart** (bộ icon 32×32 do người dùng cung cấp).
- Engine: Unity 6 + Universal Render Pipeline (2D Renderer).
