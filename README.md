# un_2612

Unity 6 기반 싱글 플레이 레이싱 게임 프로젝트입니다.
플레이어 한 명과 AI 레이서들이 같은 차량 Prefab을 공유하고, 차마다 주어지는 seed로 페인트 색상과 성능 수치가 정해집니다.

> **현재 단계:** 주행 프로토타입. 차량 한 대를 Terrain에서 조종할 수 있습니다. AI 레이서와 레이스 진행은 아직 없습니다.

## 조종법

| 동작 | 키보드 | 게임패드 | Input Action (`Player` 맵) |
|---|---|---|---|
| 가속 | `W` / `↑` | 왼쪽 스틱 위 | `Move` (y+) |
| 브레이크 / 후진 | `S` / `↓` | 왼쪽 스틱 아래 | `Move` (y−) |
| 조향 | `A` `D` / `←` `→` | 왼쪽 스틱 좌우 | `Move` (x) |
| 핸드브레이크 (드리프트) | `Space` | 아래 버튼 (A / ✕) | `Handbrake` |
| 부스트 | `Left Shift` | 왼쪽 스틱 누르기 | `Boost` |
| 차량 리셋 | `E` | 위 버튼 (Y / △) | `Recover` |

- 멈춘 상태에서 `S`를 계속 누르면 후진합니다.
- **드리프트:** 속도가 붙은 상태에서 방향키와 `Space`를 함께 누르거나, 코너에서 가속을 유지해 뒤가 미끄러지면 시작됩니다. 드리프트 중에는 방향키가 슬라이드 각도를 조절합니다.
- **부스트:** 게이지가 15% 이상일 때 시작되고, 키를 떼거나 게이지가 바닥나면 끝납니다. 사용하지 않는 동안 다시 충전됩니다.
- 차가 뒤집힌 채 2.5초가 지나면 자동으로 다시 세워집니다.

화면 왼쪽 위에 속도, 차량 상태, 부스트 게이지, 드리프트 각도, seed가 표시됩니다.

## 실행 방법

### 요구 사항

- Unity **6000.6.6f1** (HDRP 17.6)
- 차량 모델 에셋을 `Assets/Assets/Car/`에 직접 넣어야 합니다. 저장소에는 포함되어 있지 않습니다([차량 에셋](#차량-에셋) 참고).

### 에디터에서 실행

1. `Assets/Scenes/DebugScene.unity`를 엽니다.
2. Play를 누릅니다.

씬에 따로 설정할 것은 없습니다. 실행되면 [`DebugSceneBootstrap`](Assets/Scripts/Debugging/DebugSceneBootstrap.cs)이 씬에서 차 모델을 찾아 조종 가능한 차로 만들고, 메인 카메라를 붙입니다.

### 실행파일 빌드

- 에디터 메뉴: **Racing → Build Windows**
- 결과물: `Builds/Windows/un_2612.exe` (`Builds/`는 git에서 제외)
- 명령줄 빌드(에디터를 닫은 상태):

  ```
  Unity.exe -batchmode -quit -projectPath . -executeMethod Racing.EditorTools.BuildMenu.BuildWindows
  ```

### 직접 씬에 배치하고 싶다면

자동 설정은 씬에 `Player`가 없을 때만 동작합니다. 직접 배치할 때는 아래처럼 붙입니다.

| 오브젝트 | 컴포넌트 | 연결 |
|---|---|---|
| 차량 (`488_PARENT`) | `CarController` | — |
| `Main Camera` | `CarCameraRig` | — |
| 빈 오브젝트 (`Local Player`) | `Player`, `DebugHud`(선택) | Controller ← 차량, Camera Rig ← Main Camera |

Rigidbody, WheelCollider, 충돌 박스, `CarPaint`는 실행할 때 자동으로 만들어지므로 미리 붙이지 않습니다.
`Player`의 **Car Seed**를 0이 아닌 값으로 고정하면 같은 차로 반복 테스트할 수 있습니다.

## 진행 상황

### 완료

- [x] 차량 모델을 실행 중에 물리 차량으로 조립 (LODGroup, Rigidbody, 차체 충돌 박스, WheelCollider)
- [x] 후륜구동 주행 물리: 속도 감응 조향, 트랙션 컨트롤, 앤티롤바, 다운포스, 공중 자세 보정
- [x] 드리프트 시스템 (진입 쉬움 / 각도 제어 / 속도 보존)
- [x] 부스트 게이지
- [x] 차량 물리 상태 판정 (`CarPhysicsState`)
- [x] seed 기반 성능 수치·색상 생성, 포인트 예산 방식으로 밸런스 유지
- [x] `InputSystem_Actions`의 `Player` 맵으로 입력 처리 (`Move` / `Handbrake` / `Boost` / `Recover`)
- [x] 추적 카메라와 연출 효과 (충돌·노면 진동, 속도·부스트 FOV, 드리프트 기울임)
- [x] 디버그 HUD, Windows 빌드 메뉴

### 예정

- [ ] 실제 주행 감각에 맞춘 튜닝 값 조정
- [ ] 게임패드 트리거로 가속·브레이크
- [ ] 트랙과 경로(웨이포인트 / 스플라인)
- [ ] AI 레이서: 경로를 따라가는 `ICarInput` 구현
- [ ] 레이서 스포너 (`DebugSceneBootstrap` 대체), 차량 Prefab Variant
- [ ] 레이스 진행 (카운트다운, 랩, 순위)

## 구조

### 어셈블리

| 어셈블리 | 폴더 | 포함되는 빌드 | 내용 |
|---|---|---|---|
| `Racing` | `Assets/Scripts` (Editor 제외) | 게임 | 차량, 입력, 카메라, 플레이어, 디버그 도구 |
| `Racing.Editor` | `Assets/Scripts/Editor` | 에디터 | 빌드 메뉴 (namespace `Racing.EditorTools`) |

`Racing.Editor`의 namespace가 `Racing.EditorTools`인 것은, `Racing.Editor`로 하면 Unity의 `Editor` 클래스와 이름이 겹치기 때문입니다.

### 폴더

```
Assets/
├─ Scenes/            DebugScene
├─ Scripts/           namespace = Racing.<폴더명>
│  ├─ Core/           DeterministicRandom
│  ├─ Vehicles/       Car, CarPhysicsState, TireCompound, CarPaint
│  │  ├─ Stats/       CarStats, DriftCharacteristics, BoostCharacteristics, CarStatRanges, CarStatsGenerator
│  │  └─ Dynamics/    CarController, CarRigBuilder, CarRig, Wheel, CarTuning, DriftSystem, BoostSystem, CarStateEvaluator
│  ├─ Inputs/         ICarInput, PlayerCarInput
│  ├─ Players/        Player
│  ├─ Cameras/        CarCameraRig, Effects/ (CameraShake, SpeedFovEffect, DriftTiltEffect)
│  ├─ Debugging/      DebugSceneBootstrap, DebugHud
│  └─ Editor/         BuildMenu
├─ Terrain/           DebugTerrain, Layers/ (TL_*), Textures/ (T_*, git 제외)
├─ Settings/          HDRP 품질 프로필, Sky & Fog
├─ InputSystem_Actions.inputactions
└─ Assets/            외부 에셋 (git 제외: Car, Asphalt_materials 등)
```

AI 코드는 `Scripts/AI/`(namespace `Racing.AI`)에 두면 이 규칙과 맞습니다.

### 주요 클래스 관계

```
Player
 ├─ Car              ← new Car(seed): Stats, PaintColor, State
 ├─ ICarInput        ← PlayerCarInput (내 차) / AI 입력으로 교체 가능
 ├─ CarController    ← Car.Stats와 입력으로 Rigidbody·WheelCollider를 움직이고 Car.State를 갱신
 └─ CarCameraRig     ← 차를 따라가며 ICameraEffect 목록을 합성
```

`CarController`는 입력이 어디서 오는지 모르고 `ICarInput`만 읽습니다. AI 레이서는 `ICarInput`을 구현한 클래스를 `CarController.Initialize(car, aiInput)`에 넘기면 플레이어와 같은 물리로 달립니다.

### 이름 규칙

| 대상 | 규칙 | 예 |
|---|---|---|
| 차량 데이터 / 컴포넌트 | `Car` = 데이터 모델, `CarController` = 물리 컴포넌트 | `Player.Car`, `Player.Controller` |
| Terrain Layer | `TL_<재질><번호>` | `TL_Grass06` |
| 텍스처 | `T_<출처>_<이름>_<채널>` (d 색, n 노멀, s 스페큘러, m 마스크) | `T_YFGM_Ground01_n` |

## 차량 성능 수치

차량을 만들 때 `new Car(seed)`가 [`CarStatsGenerator`](Assets/Scripts/Vehicles/Stats/CarStatsGenerator.cs)로 수치를 정합니다.

- 7개 능력치(최고 속도, 가속, 핸들링, 제동, 접지력, 드리프트, 부스트)의 **합은 모든 차에서 같고**, 각 능력치는 0.2~0.8 범위에서만 움직입니다.
- 가속과 제동은 m/s² 단위라서 차량 무게와 관계없이 비교할 수 있습니다.
- 무게와 타이어 컴파운드는 장단점이 맞바뀝니다.
  - **Soft:** 접지력 +8%, 드리프트 진입 어려움
  - **Hard:** 접지력 −8%, 드리프트 진입 쉬움
  - 무거운 차일수록 드리프트 진입이 어렵습니다.
- 수치 범위는 `Create → Racing → Car Stat Ranges` 에셋을 만들어 `Player`에 지정하면 바꿀 수 있습니다. 지정하지 않으면 코드의 기본값을 씁니다.
- seed가 같으면 항상 같은 차가 나옵니다. **난수를 뽑는 순서를 바꾸면 모든 seed의 결과가 달라지므로**, 저장해 둔 seed(테스트용 차, AI 레이서 목록 등)도 함께 바뀝니다.

주행 느낌(서스펜션, 브레이크 배분, 보조 장치 등)은 `CarController`의 **Tuning** 항목에서 조정합니다. 이 값은 모든 차에 공통입니다.

## 에셋

### 차량 에셋

`Assets/Assets/` 폴더는 외부 에셋이라 `.gitignore`로 제외되어 있습니다. 저장소를 clone한 경우:

- `Assets/Assets/Car/`에 차량 모델을 직접 넣어야 합니다. 넣지 않으면 `DebugScene`의 차량이 Missing Prefab으로 표시됩니다.
- 다른 차량 모델을 쓰려면 바퀴 본 이름이 `BONE_WHEEL_FL/FR/RL/RR`이어야 합니다. 캘리퍼 본 `BONE_CALIPER_*`는 선택이고, LOD는 이름 끝의 `_LOD0`, `_LOD1` … 으로 인식합니다.
- 페인트 색상은 이름이 `_PAINT`로 끝나는 렌더러에 적용됩니다.

### 지형 에셋

`Assets/Terrain/`의 Terrain 데이터와 레이어(`Layers/`)는 저장소에 포함되지만, 텍스처(`Textures/`)는 용량 때문에 `.gitignore`로 제외되어 있습니다.
clone한 경우 `Assets/Terrain/Textures/`를 **`.meta` 파일과 함께** 직접 복사해야 레이어와 연결됩니다(GUID가 같아야 하기 때문).

| 레이어 | 텍스처 | 용도 |
|---|---|---|
| `TL_Ground01` | 노멀 `T_YFGM_Ground01_n`, 마스크 `T_YFGM_Ground01_m` (diffuse 비어 있음) | `DebugTerrain`에 사용 중 |
| `TL_Grass06` | diffuse `T_YFGM_Grass06_d`, 노멀 `T_YFGM_Grass06_n` | `DebugTerrain`에 사용 중 |
| `TL_Asphalt06`, `TL_Asphalt10` | `Assets/Assets/Asphalt_materials/` | 보관용 |

텍스처 출처는 Yughues Free Ground Materials(HDRP)입니다.
