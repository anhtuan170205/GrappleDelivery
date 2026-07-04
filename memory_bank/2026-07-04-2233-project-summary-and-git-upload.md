# Tong hop thay doi va lenh up GitHub
Date: 2026-07-04 22:33

## Cac viec da hoan thanh


### 4. Implement Kenney Platformer art

- Doc folder `kenney_new-platformer-pack-1.1`.
- Copy subset asset can dung vao `Assets/Resources/KenneyPlatformer/`.
- Bo qua full source pack trong git bang `.gitignore`.
- Them runtime art bootstrap:
  - `KenneySceneArt`
  - `KenneyCharacterAnimator`
  - `KenneySpriteAnimator`
- Apply art runtime cho:
  - character
  - package
  - platforms
  - walls
  - water / blocked street
  - spike hazard
  - fan lift
  - delivery zone
  - props: fence, bush, rock, sign, torch, coins, bridge, flag
  - saw hazard

### 5. Fix art mat sau khi bam R reset

- Nguyen nhan: art bootstrap chi chay luc vao Play Mode, khong chay lai sau `SceneManager.LoadScene(...)`.
- Sua `KenneySceneArt` de dang ky `SceneManager.sceneLoaded`.
- Moi lan `SampleScene` reload, art duoc gan lai vao scene.
- Them guard de tranh bat nham object trong `DontDestroyOnLoad`.

### 6. Cai thien do hoa

- Thu gon va lam trong HUD de khong che man hinh qua nhieu.
- Them camera sky color va sky gradient runtime.
- Don background:
  - bo cac PNG vuong bi scale/chong nhau
  - chi dung scenic bands da crop tu Kenney background
  - giam hien tuong rectangle/scale loi
- Them shadow va sorting order cho props/character/package/platforms.
- Cai thien platform tiles:
  - horizontal platform dung terrain block top tiles
  - vertical wall dung top/middle/bottom vertical tiles
- Them animation nhe:
  - flag
  - torch
  - saw

### 7. Sua cum grapple anchor/fan lift trong anh

- Bo `bridge_logs` bi keo doc lam cot, vi sprite nay co bong den nen tao vet den.
- `Grapple Pole` duoc ghep bang nhieu tile `block_planks`.
- Clamp chieu cao cot de khong loi len tren `Upper Beam`.
- `Upper Beam` dung nhieu tile `bridge.png`, khong con mang shadow xam lon.
- `Fan Lift` khong con o xanh lon; thay bang 3 dai song gio nho.
- Them `Assets/Resources/KenneyPlatformer/Tiles/bridge.png`.

## File/thu muc chinh da thay doi

- `.gitignore`
- `Assets/Resources/KenneyPlatformer/`
- `Assets/Scripts/Runtime/GameplayHud.cs`
- `Assets/Scripts/Runtime/KenneySceneArt.cs`
- `Assets/Scripts/Runtime/KenneyCharacterAnimator.cs`
- `Assets/Scripts/Runtime/KenneySpriteAnimator.cs`
- `Assets/Scripts/Runtime/Package.cs`
- `memory_bank/`
