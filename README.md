# 봉과종 (BongAndJong)

> 전투 → 아이템 획득 → 상점 강화를 반복하며 15개 스테이지를 돌파하는 2D 로그라이크 액션 게임
> **제3회 유니콘(UNICON) 게임 경진대회 출품** (2025.11)

![시작 화면](docs/screenshots/01-start.jpg)

## 프로젝트 정보

| 항목 | 내용 |
|---|---|
| 팀 구성 | 4명 — 기획 1 · 그래픽 2 · **개발 1 (박윤서, 개발 전담)** |
| 소속 | 서강대학교 미래교육원 게임개발 프로젝트 |
| 기간 | 2025.05 ~ 2025.10 |
| 엔진 | Unity 2022.3.23f1 |
| 언어 | C# |
| 규모 | C# 스크립트 62개 · 약 9,900줄 |

## 게임 흐름

| 게임 시작 | 전투 · 리듬 퍼펙트 | 아이템 획득 · 스테이지 이동 |
|---|---|---|
| ![](docs/screenshots/01-start.jpg) | ![](docs/screenshots/02-battle.jpg) | ![](docs/screenshots/03-item.jpg) |
| 새 게임으로 시작 | 리듬바 타이밍에 맞춰 공격하면 데미지 2배 | 스테이지의 적을 모두 처치하면 아이템을 얻고 다음 스테이지로 이동 |

| 상점 강화 | 최종 전투 |
|---|---|
| ![](docs/screenshots/04-shop.jpg) | ![](docs/screenshots/05-boss.jpg) |
| 상점에서 능력치 강화 | 15번째 스테이지 보스전 |

## 핵심 구현

### 1. 오브젝트 풀링 — Queue(FIFO) 자료구조
- 적 3종 · 총알 · 데미지 숫자 · 효과를 미리 만들어 `Queue<GameObject>`에 담아 두고 꺼내 쓴 뒤 돌려놓습니다.
- 넣기·꺼내기가 O(1)이고 어떤 객체든 꺼내면 되기 때문에 Queue를 선택했습니다.
- 매번 생성·삭제하면 GC(메모리 정리)로 프레임이 끊기는 문제를 막습니다.
- 관련 코드: `Scripts/Enemy/EnemyPooler.cs`, `Scripts/Enemy/BulletPooler.cs`, `Scripts/Damage/DamagePopupPooler.cs`

### 2. 상태 기반 적 AI — 유한 상태 머신(FSM)
- 적은 `Idle → Patrol → Chase → Attack → Die` 중 한 상태만 가지며 조건에 따라 전환됩니다 (`enum EnemyState`).
- 레이캐스트(Physics2D Raycast)로 벽 · 낭떠러지 · 같은 층 여부를 판단하고, 끼임 방지 처리를 넣었습니다.
- 관련 코드: `Scripts/Enemy/MeleeEnemyAI.cs`, `RangeEnemyAI.cs`, `BigEnemyAI.cs`

### 3. 능력치 계산 통합
- 상점 · 아이템 · 시너지에서 오는 값을 **더하는 값(Additive)**과 **곱하는 배율(Multiplier)**로 나눠 한곳에서 다시 계산합니다.
- 계산 순서: 초기화 → 상점 → 아이템 → 시너지 (`RecalculateAll`)
- 아이템 수치는 ScriptableObject(코드와 분리된 데이터 파일)로 관리해, 코드 수정 없이 값만 바꿀 수 있습니다.
- 관련 코드: `Scripts/Player/RuntimeStatsAggregator.cs`, `Scripts/Item/ItemData.cs`

### 4. 능력치 범위 제한 · 시너지
- 치명타 확률은 0~100%(`Mathf.Clamp01`), 쿨타임은 최소 60%까지만 줄어들게 제한했습니다.
- 같은 계열 아이템(광폭 · 법보 · 부적)이 2개 이상 모이면 시너지 보너스가 붙습니다.
- 관련 코드: `Scripts/Item/PlayerInventory.cs`

### 5. BPM 리듬 판정
- 음악 박자(BPM)를 기준으로 **±0.06초** 안에 공격하면 퍼펙트 판정 → 데미지 2배, 리듬 더블점프.
- 리듬바 움직임 곡선은 128칸짜리 표(LUT)로 미리 계산해 두고 꺼내 써서 매 프레임 계산을 줄였습니다.
- 관련 코드: `Scripts/Setting/RhythmBar.cs`, `Scripts/Player/Skill/PlayerSkill.cs`

## 폴더 구조

```
Assets/Scripts
├── Enemy      # 적 AI(FSM), 체력, 풀링
├── Player     # 플레이어, 스킬, 능력치 계산
├── Item       # 아이템 데이터(ScriptableObject), 인벤토리, 시너지
├── Shop       # 랜덤 아이템 상점, 능력치 강화
├── Stage      # 스테이지 진행, 적 스폰
├── Setting    # 리듬바, 사운드, 효과 설정
└── Final      # 최종 보스 스테이지
```

## 개선하고 싶은 점
- 근접 · 원거리 · 대형 적 AI에 중복 코드가 많습니다 → 공통 부모 클래스로 묶어 중복을 줄이고 싶습니다.

## 실행 방법
1. Unity Hub에서 **Unity 2022.3.23f1**로 프로젝트 폴더를 엽니다.
2. `Assets/Scenes/BeginScene.unity`를 열고 Play 합니다.
