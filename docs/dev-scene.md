# 개발용 실행 씬 구성 (Unity 처음 쓰는 사람용)

3레인 러너, 혈당바, 측정기 버튼, 4단계 선택 패널로 코어 루프를 에디터에서 확인하는 씬을 만든다. 개발용 임시 설정(실제 수치 아님)으로 실행한다. 단축키는 macOS 기준이다(Windows는 Cmd 대신 Ctrl).

- 이 씬은 `Assets/Scenes/Game.unity`(예전 이름 `DevRun`)이고 정식 게임 씬이다. 빌드에는 이 씬 하나만 들어간다([build.md](build.md) 4절).
- 에디터에서 Play하면 개발용 임시 설정을 쓰고, APK에서는 정식 설정(`game-config.json`, `game-config.type2.json`, `level-config.json`)을 쓴다. 에디터에서도 정식 설정으로 해 보려면 `Bootstrapper`의 `Use Dev Config In Editor` 체크를 끈다(시험 뒤 다시 켠다).

> **이미 `Game` 씬이 있는 경우**: 처음부터 다시 만들 필요 없다. 아래 순서만 하면 된다.
> 1. 0절을 다시 훑어본다.
> 2. Hierarchy에서 `Canvas > Hud > DevSnackButton`이 남아 있으면 선택해 Delete 키로 지운다(러너의 트랙 간식이 대신한다).
> 3. `Player`, `Track`, `Input`이 없으면 7절(러너)을 따라 만들고, 8절 3번 표의 `Player`, `Track`, `Input` 칸을 연결한다.
> 4. Hierarchy에서 `Canvas > Hud > RetryButton`을 선택해 Delete 키로 지운다(`다시하기`는 결과 화면이 맡는다).
> 5. 6.5절(결과 화면)을 따라 만들고, 8절 3번 표의 `Result Screen` 칸에 `ResultScreen`을 끌어다 놓는다.
> 6. 결과 화면을 이미 만들었으면 6.5.3절만 따라 한다.
> 7. 점수 표시가 없는 씬이면 5.2절 표대로 `Hud` 아래에 `ScoreText`를 만들고 5.3절대로 `Hud Presenter`의 `Score Text` 칸에 연결한다. 예전에 만든 `HeartsText`가 있으면 선택해 Delete 키로 지운다(하트는 없어졌다). 결과 화면은 씬 변경이 없다.
> 8. 유형 선택·2형을 더한 뒤라면 6.6~6.8절을 따라 화면 오브젝트를 만들고, 6.5.4절대로 `ResultScreen`에 `그만하기` 버튼을 더한다. 8절 3번 표에서 새로 생긴 칸(`Build Config Type2`, `Title Screen`, `Type Select`, `Settings`, `Character State`, `Notice Signal`)을 연결한다.
> 9. 튜토리얼을 더한 뒤라면 6.6.3절 표대로 `Settings > Root` 아래에 `TutorialButton`을 만들어 연결하고 `BackButton`을 아래로 옮긴다. 6.11절을 따라 `TutorialPrompt`를 만들고, 8절 3번 표의 `Tutorial Prompt` 칸을 연결한다.
> 10. 튜토리얼 화면 터치·레인 강조를 더한 뒤라면 6.11.4절(이미 예전 안내대로 만든 경우)대로 `TutorialPrompt`를 고치고, 6.12절대로 `TutorialLaneHighlight`를 만들어 8절 3번 표의 `Lane Highlight` 칸을 연결한다.
> 11. 2구간 2-B(혈당 재기 습관 순간)를 더한 뒤라면 6.13절대로 `HabitPrompt` 프리팹을 만들고 8절 3번 표의 `Habit Prompt` 칸을 연결한다.
> 12. 일시정지 메뉴·탈락 장면을 더한 뒤라면 6.14~6.16절대로 `PauseMenu`, `EliminationSpeech` 프리팹과 `GuardianArrival` 오브젝트를 만들고 8절 3번 표의 `Pause Menu`, `Elimination Speech`, `Guardian Arrival` 칸을 연결한다.
> 13. 화면 전환 덮개를 더한 뒤라면 6.17절대로 `ScreenFade`를 `Canvas`의 맨 아래에 두고 8절 3번 표의 `Screen Fade` 칸을 연결한다.
> 14. 장애물 패턴을 더한 뒤라면 7절 6번대로 `Track`의 `Patterns` 칸에 `TrackPatterns`를 연결한다.
> 15. Cmd+S로 저장하고 9절 순서로 확인한다.

## 0. 화면 구성과 기본 조작

Unity 에디터 기본 배치:

| 창 | 위치 | 하는 일 |
| --- | --- | --- |
| Hierarchy | 왼쪽 | 지금 열린 씬에 있는 오브젝트 목록. 들여쓰기된 것은 위 오브젝트의 자식이다 |
| Scene / Game | 가운데 | Scene은 편집용 화면, Game은 실행했을 때 보이는 화면 |
| Inspector | 오른쪽 | Hierarchy나 Project에서 선택한 것의 속성. 컴포넌트를 붙이고 값을 바꾸는 곳 |
| Project | 아래 | `Assets` 폴더 안의 파일 목록(디스크의 실제 파일) |
| Console | Project 옆 탭 | 로그와 에러. 안 보이면 `Window > General > Console` (Cmd+Shift+C) |

자주 쓰는 조작:
- **오브젝트 만들기**: Hierarchy 빈 곳(또는 부모로 삼을 오브젝트 위)에서 오른쪽 클릭 → 메뉴에서 고른다. 어떤 오브젝트 위에서 오른쪽 클릭하면 그 오브젝트의 **자식**으로 생긴다.
- **이름 바꾸기**: 오브젝트를 선택하고 Enter를 누르거나, Inspector 맨 위 이름 칸을 고친다.
- **컴포넌트 붙이기**: 오브젝트를 선택 → Inspector 맨 아래 `Add Component` 버튼 → 검색창에 이름 입력(예: `HudPresenter`) → 목록에서 클릭.
- **필드 연결**: Inspector의 빈 칸(예: `Glucose Bar  None (Slider)`)에 Hierarchy의 오브젝트나 Project의 파일을 끌어다 놓는다. 칸 오른쪽 작은 동그라미(⊙)를 눌러 목록에서 골라도 된다. 필드 이름은 띄어쓰기된 형태로 보인다(`glucoseBar` → `Glucose Bar`).
- **저장**: Cmd+S. 씬 이름 옆에 `*`가 있으면 저장 안 된 변경이 있다는 뜻이다.
- **주의**: 실행(Play) 중에 바꾼 값은 실행을 멈추면 모두 되돌아간다. 편집은 반드시 실행을 멈춘 상태에서 한다.

## 1. 씬 만들고 저장하기

`File > New Scene`으로 만든 씬은 **저장하기 전까지 파일이 없다**. Hierarchy 맨 위에 `Untitled`라고 보이면 아직 저장 안 된 씬이다.

1. 메뉴 `File > New Scene` (Cmd+N).
2. 뜨는 `New Scene` 창 왼쪽 목록에서 **`Basic (URP)`**를 고르고 오른쪽 아래 `Create`를 누른다.
   - 이전 씬을 저장할지 물으면 `Don't Save`를 누른다(이미 두 번 만든 빈 씬은 버려도 된다).
3. 메뉴 `File > Save As...` (Cmd+Shift+S).
4. 저장 창에서 프로젝트의 `Assets` → `Scenes` 폴더로 이동하고, 이름을 `Game`으로 적은 뒤 `Save`.
5. Project 창에서 `Assets > Scenes`를 열어 `Game` 파일이 보이는지 확인한다. Hierarchy 맨 위 이름도 `Game`으로 바뀐다.

## 2. 실행 화면 비율 맞추기 (세로 화면)

1. 가운데 위쪽 `Game` 탭을 누른다.
2. Game 탭 바로 아래 왼쪽의 비율 목록(처음엔 `Free Aspect`)을 누른다.
3. 목록 맨 아래 `+`를 누른다 → Type은 `Fixed Resolution`, Width `1080`, Height `1920`, Label은 `Portrait` → `OK`.
4. 목록에서 방금 만든 `Portrait`를 고른다.
5. 다시 `Scene` 탭으로 돌아간다.

## 3. Canvas (UI를 올려놓는 판)

1. Hierarchy 빈 곳 오른쪽 클릭 → `UI > Canvas`. `Canvas`와 `EventSystem` 두 개가 생긴다.
2. `EventSystem`을 선택한다. Inspector에 `Replace with InputSystemUIInputModule` 버튼이 보이면 누른다. 안 보이면 이미 맞게 되어 있는 것이다.
3. `Canvas`를 선택하고 Inspector의 `Canvas Scaler` 컴포넌트에서:
   - `UI Scale Mode`: `Scale With Screen Size`
   - `Reference Resolution`: X `1080`, Y `1920`
4. Scene 창에서 UI가 잘 안 보이면 Hierarchy에서 `Canvas`를 더블클릭하면 화면이 Canvas에 맞춰진다.

### 3.1 화면 프리팹

`Canvas` 아래 화면은 화면마다 프리팹으로 나뉘어 있다. `Game` 씬에는 프리팹 인스턴스가 놓여 있다(Hierarchy에서 파란 글자로 보인다).

| 화면 | 프리팹 | 만든 절 |
| --- | --- | --- |
| `Hud` | `Assets/_Project/Art/UI/Screens/Hud.prefab` | 5절 |
| `HypoChoice` | `Assets/_Project/Art/UI/Screens/HypoChoice.prefab` | 6절 |
| `ResultScreen` | `Assets/_Project/Art/UI/Screens/ResultScreen.prefab` | 6.5절 |
| `TitleScreen` | `Assets/_Project/Art/UI/Screens/TitleScreen.prefab` | 6.6.1절 |
| `TypeSelect` | `Assets/_Project/Art/UI/Screens/TypeSelect.prefab` | 6.6.2절 |
| `Settings` | `Assets/_Project/Art/UI/Screens/Settings.prefab` | 6.6.3절 |
| `NoticeSignal` | `Assets/_Project/Art/UI/Screens/NoticeSignal.prefab` | 6.7절 |
| `TutorialPrompt` | `Assets/_Project/Art/UI/Screens/TutorialPrompt.prefab` | 6.11절 |
| `SleepTransition` | `Assets/_Project/Art/UI/Screens/SleepTransition.prefab` | 6.10절 |
| `HabitPrompt` | `Assets/_Project/Art/UI/Screens/HabitPrompt.prefab` | 6.13절 |
| `EliminationSpeech` | `Assets/_Project/Art/UI/Screens/EliminationSpeech.prefab` | 6.15절 |
| `PauseMenu` | `Assets/_Project/Art/UI/Screens/PauseMenu.prefab` | 6.14절 |
| `ScreenFade` | `Assets/_Project/Art/UI/Screens/ScreenFade.prefab` | 6.17절 |

- 나타나는 연출: `HabitPrompt`·`EliminationSpeech`의 `Root`, `PauseMenu`의 `MenuRoot`, `TutorialPrompt`의 `Box`에 `ScreenPopIn`(과 함께 붙는 `CanvasGroup`)이 있다. 켜질 때 0.2초 동안 흐릿하고 조금 작은 상태에서 또렷해진다(메뉴는 크기 그대로 또렷해지기만). 시간과 처음 크기는 Inspector 값이다.
- `NoticeSignal`은 흰 말풍선(`Bubble`) 안에 신호 글자를 보여 주고, 높음 신호면 말풍선째 1초 주기로 흐려졌다 밝아진다(`Blink Period Sec`, `Blink Min Alpha`). `Settings`는 지금 유형 버튼을 `Current Type Color`로 칠한다.

- **모양 고치기**: Project 창에서 프리팹을 더블클릭하면 Prefab Mode로 열린다. 거기서 고치고 저장한다(Prefab Mode는 자동 저장이 켜져 있으면 바로 저장된다). 씬은 고치지 않는다.
- 화면에 오브젝트나 스크립트 칸을 더할 때는 Prefab Mode에서 프리팹 안에 더하고, 프리팹 안의 칸도 프리팹 안에서 연결한다. 씬에 있는 칸(`Bootstrapper`의 칸)만 씬에서 연결한다. 씬의 인스턴스에서 직접 바꾸는 것(인스턴스 오버라이드, Inspector에서 굵은 글자로 보인다)은 만들지 않는다.
- 5~6.11절의 처음부터 만드는 순서로 이 오브젝트들을 만들었다. 참고용으로 남겨 둔다. 새로 만든다면 같은 순서를 Prefab Mode 안에서 하면 된다.
- **지금 모양의 기준은 프리팹이다.** 표의 위치·크기·글자 크기·색은 처음 만들 때 값이고, 시안을 옮기면서 바뀌었다(그림 칸, 말풍선 꼬리, 달·해 같은 오브젝트도 더해졌다). 지금 값은 프리팹을 열어 보고, 색·모양 규칙은 [ui-style.md](ui-style.md)를 본다.
- 프리팹 안에서 프리팹 밖(다른 화면이나 씬 오브젝트)을 가리키는 칸은 지금 없다. 나중에 생기면 씬 오버라이드로만 남으므로 지우지 않는다.

### 3.2 글꼴

화면 글자는 모두 주아(`Assets/_Project/Art/Fonts/Jua-Regular.ttf`, 라이선스는 README 5절)를 쓴다.

- 새 글자(`UI > Legacy > Text`)를 만들면 Inspector `Text`의 `Font` 칸에 `Jua-Regular`를 끌어다 놓는다. 비워 두면 Unity 기본 글꼴이 쓰여 한글이 기기마다 다르게 보인다.

## 4. UI 요소 공통 설정 방법

아래 단계에서 글자(Text)와 버튼(Button)은 **Legacy** 메뉴로 만든다. TextMeshPro 기본 글꼴에는 한글이 없다.
- 글자: 오른쪽 클릭 → `UI > Legacy > Text`
- 버튼: 오른쪽 클릭 → `UI > Legacy > Button`

위치와 크기는 Inspector 맨 위 `Rect Transform`에서 `Pos X`, `Pos Y`, `Width`, `Height` 칸에 숫자를 적는다. 화면 가운데가 (0, 0)이고, 위쪽 끝이 Y = 960, 아래쪽 끝이 Y = -960이다.

글자 설정은 `Text (Legacy)` 컴포넌트에서 한다:
- `Text`: 보일 문구
- `Font Size`: 글자 크기
- `Alignment`: 가로 가운데 버튼(가운데 정렬 아이콘)과 세로 가운데 버튼을 누른다
- `Color`: 글자 색

버튼의 글자는 버튼의 자식에 있다. Hierarchy에서 버튼 왼쪽 ▶를 눌러 펼치면 `Text (Legacy)` 자식이 보인다. 그것을 선택해 글자를 바꾼다.

## 5. HUD (혈당바, 측정기)

### 5.1 HUD 오브젝트
1. Hierarchy의 `Canvas` 위에서 오른쪽 클릭 → `Create Empty`. 이름을 `Hud`로 바꾼다.
2. `Hud`를 선택하고 `Add Component` → `HudPresenter`.

### 5.2 Hud 아래에 만들 것
모두 `Hud` 위에서 오른쪽 클릭해 만든다(그래야 `Hud`의 자식이 된다). 만든 뒤 이름을 표의 이름으로 바꾸고 값을 적는다.

| 이름 | 만드는 메뉴 | Pos X, Pos Y | Width × Height | 그 밖의 설정 |
| --- | --- | --- | --- | --- |
| `GlucoseBar` | `UI > Slider` | 0, 850 | 900 × 60 | 자식 `Handle Slide Area`를 선택해 Delete 키로 지운다(선택 사항) |
| `GlucoseText` | `UI > Legacy > Text` | 0, 760 | 900 × 80 | Text 비움, Font Size 48, 가운데 정렬 |
| `WarningText` | `UI > Legacy > Text` | 0, 670 | 900 × 80 | Text `혈당 경고!`, Font Size 48, 가운데 정렬, Color 빨강 |
| `MeterText` | `UI > Legacy > Text` | 0, 580 | 900 × 80 | Text 비움, Font Size 44, 가운데 정렬 |
| `ScoreText` | `UI > Legacy > Text` | 225, 770 | 450 × 60 | Text `점수 0`, Font Size 40, Alignment는 가로 오른쪽·세로 가운데. 혈당바 오른쪽 아래에 보인다. 실행하면 점수로 바뀐다 |
| `StatusText` | `UI > Legacy > Text` | 0, 0 | 900 × 120 | Text 비움, Font Size 60, 가운데 정렬. 빈 간식 가방 뒤 3-2-1 동안 `다음엔 빠른 당을 챙겨요`를 보여 준다(`잠시 멈춤`은 일시정지 메뉴가 보여 준다) |
| `MeterButton` | `UI > Legacy > Button` | 0, -800 | 600 × 150 | 자식 글자: Text `측정기`, Font Size 48 |
| `CountdownText` | `UI > Legacy > Text` | 0, 300 | 600 × 300 | Text 비움(칸의 글자를 모두 지운다), Font Size 200, 가운데 정렬. 대처를 마친 뒤 다시 달리기 전에 화면 가운데에 `3`, `2`, `1`이 크게 나온다 |

이미 HUD를 만들어 두었다면 `CountdownText`만 새로 만든다. `Hud` 위에서 오른쪽 클릭 → `UI > Legacy > Text`를 고르고, 생긴 `Text (Legacy)`의 이름을 `CountdownText`로 바꾼 뒤 위 표의 값을 적는다. 그다음 5.3의 `Countdown Text` 칸을 연결한다. 연결하지 않으면 숫자만 안 보이고 나머지는 그대로 동작한다.

### 5.3 HudPresenter 필드 연결
`Hud`를 선택하고 Inspector의 `Hud Presenter` 칸에 Hierarchy에서 끌어다 놓는다.

| 필드 | 끌어다 놓을 것 |
| --- | --- |
| Glucose Bar | `GlucoseBar` |
| Glucose Text | `GlucoseText` |
| Warning Text | `WarningText` |
| Meter Button | `MeterButton` |
| Meter Text | `MeterText` |
| Score Text | `ScoreText` |
| Status Text | `StatusText` |
| Countdown Text | `CountdownText` |

## 6. 선택 패널 (2~4단계 선택지)

`HypoChoicePanel`이 붙은 오브젝트는 항상 켜져 있어야 한다(꺼지면 동작하지 않는다). 그래서 보였다 숨었다 하는 부분은 그 아래 `Root`로 따로 만든다.

패널 동작:
- 버튼을 누르면(또는 제한 시간이 지나면) 다음 화면으로 바로 가지 않고, 약 1초 동안 제목에 무엇을 골랐는지만 보여 준다(예: 2단계 간식은 `주스를 골랐어요`, 3단계 양은 `주스를 알맞게 마셨어요`·`크래커를 조금 먹었어요`, `시간이 다 됐어요`). 이때 버튼은 없다. 맞았는지 틀렸는지는 말하지 않는다.
- 이 1초는 다음 단계의 제한 시간에 들어가지 않는다. 1초가 지나면 다음 단계 제목과 버튼이 나온다.
- 대처를 마치면 같은 방식으로 문구를 1초 보여 준 뒤 패널이 닫히고, 화면 가운데에 `3`, `2`, `1`이 크게 나온다(5.2의 `CountdownText`). 숫자가 사라지면 다시 달린다.

### 6.1 오브젝트 만들기
1. `Canvas` 위에서 오른쪽 클릭 → `Create Empty`. 이름 `HypoChoice`. `Add Component` → `HypoChoicePanel`.
2. `HypoChoice` 위에서 오른쪽 클릭 → `UI > Panel`. 이름 `Root`.
   - Panel은 화면 전체를 덮도록 만들어진다. `Root`의 `Rect Transform`에서 `Left` 60, `Top` 450, `Right` 60, `Bottom` 350으로 바꿔 가운데만 덮게 한다.
3. `Root` 아래에 다음을 만든다(`Root` 위에서 오른쪽 클릭).

| 이름 | 만드는 메뉴 | Pos X, Pos Y | Width × Height | 그 밖의 설정 |
| --- | --- | --- | --- | --- |
| `TitleText` | `UI > Legacy > Text` | 0, 450 | 900 × 100 | Text 비움, Font Size 52, 가운데 정렬 |
| `RecheckText` | `UI > Legacy > Text` | 0, 350 | 900 × 80 | Text 비움, Font Size 40, 가운데 정렬 |
| `Buttons` | `Create Empty` | 0, -150 | 800 × 700 | 아래 6.2 참고 |

### 6.2 버튼을 세로로 늘어놓는 `Buttons`
1. `Buttons`를 선택하고 `Add Component` → `Vertical Layout Group`.
2. `Vertical Layout Group`에서:
   - `Spacing`: 20
   - `Child Alignment`: `Upper Center`
   - `Control Child Size`: Width만 체크(Height는 체크 해제)
   - `Child Force Expand`: Width만 체크(Height는 체크 해제)
3. `Buttons` 위에서 오른쪽 클릭 → `UI > Legacy > Button`. 이름 `ButtonTemplate`.
   - `Height` 110
   - 자식 글자: Font Size 40 (Text 내용은 실행 중에 바뀌므로 그대로 둬도 된다)

실행하면 `ButtonTemplate`은 숨겨지고, 이것을 복제해 선택지 버튼을 만든다. 복제한 버튼의 글자는 코드가 선택지 이름으로 바꾼다. 프리팹에서는 `ButtonTemplate`을 꺼 두고(Inspector 이름 왼쪽 체크 해제) 자식 글자를 `선택지`로 둔다. 모양을 고칠 때만 잠깐 켜서 보고 다시 끈다.

### 6.3 HypoChoicePanel 필드 연결
`HypoChoice`를 선택하고:

| 필드 | 끌어다 놓을 것 |
| --- | --- |
| Root | `Root` |
| Title Text | `TitleText` |
| Recheck Text | `RecheckText` |
| Button Container | `Buttons` |
| Button Template | `ButtonTemplate` |

## 6.5 결과 화면

주행이 끝나면(탈락) 제목, 요약 한 줄, `다시하기` 버튼을 화면 가운데 흰 박스에 보여 준다. 선택 패널과 같이, 컴포넌트가 붙은 오브젝트는 항상 켜 두고 그 아래 `Root`만 껐다 켠다.

### 6.5.1 오브젝트 만들기
1. `Canvas` 위에서 오른쪽 클릭 → `Create Empty`. 이름 `ResultScreen`. `Add Component` → `ResultScreenView`.
   - Hierarchy에서 `ResultScreen`이 `HypoChoice`보다 **아래**에 있어야 한다(아래에 있을수록 화면 앞에 그려진다). 위에 있으면 끌어서 `HypoChoice` 아래로 옮긴다.
2. `ResultScreen` 위에서 오른쪽 클릭 → `UI > Panel`. 이름 `Root`. 화면 전체를 덮는 그대로 둔다.
   - `Root`의 `Image` 컴포넌트에서 `Color` 칸을 눌러 R `0`, G `0`, B `0`, A `150`으로 바꾼다. 뒤의 게임 화면이 어둡게 보인다. 더 어둡게 하려면 A를 올린다(255면 완전히 가려진다).
3. `Root` 위에서 오른쪽 클릭 → `UI > Panel`. 이름 `Box`. 이것이 결과를 담는 흰 박스다.
   - `Rect Transform` 왼쪽 위 과녁 모양 네모(Anchor Presets)를 누르고, 4×4 격자의 한가운데(`middle` / `center`) 칸을 누른다(Alt·Shift는 누르지 않는다). 또는 `Anchors`를 펼쳐 `Min`, `Max`의 X, Y 네 칸을 모두 `0.5`로 적는다.
   - 칸 이름이 `Left`, `Top`, `Right`, `Bottom`에서 `Pos X`, `Pos Y`, `Width`, `Height`로 바뀌었는지 **꼭 확인한다**. 안 바뀐 채 숫자를 넣으면 박스가 화면 구석에 작게 생기고 `다시하기`가 잘린다.
   - Pos X `0`, Pos Y `0`, Width `880`, Height `500`
   - `Image`의 `Color`: R `255`, G `255`, B `255`, A `255`(불투명). 뒤의 혈당 숫자가 비쳐 보이지 않는다.
4. `Box` 아래에 다음을 만든다(`Box` 위에서 오른쪽 클릭). 위치는 박스 가운데 기준이다.

| 이름 | 만드는 메뉴 | Pos X, Pos Y | Width × Height | 그 밖의 설정 |
| --- | --- | --- | --- | --- |
| `TitleText` | `UI > Legacy > Text` | 0, 290 | 800 × 90 | Text 비움, Font Size 52, 가운데 정렬 |
| `SummaryText` | `UI > Legacy > Text` | 0, 105 | 800 × 220 | Text 비움, Font Size 34, 가운데 정렬. 점수 줄(`점수`, `최고 점수`, 새 기록이면 `새 최고 기록!`)과 저혈당·고혈당 줄이 함께 들어간다. 줄이 잘리면 Height를 키우고 글자가 `TitleText`나 `RetryButton`에 겹치지 않는지 본다 |
| `RetryButton` | `UI > Legacy > Button` | 0, -110 | 520 × 130 | 자식 글자: Text `다시하기`, Font Size 44 |

### 6.5.2 ResultScreenView 필드 연결
`ResultScreen`을 선택하고:

| 필드 | 끌어다 놓을 것 |
| --- | --- |
| Root | `ResultScreen` 아래의 `Root` |
| Title Text | `ResultScreen > Root > Box` 아래의 `TitleText` |
| Summary Text | `SummaryText` |
| Retry Button | `ResultScreen > Root > Box` 아래의 `RetryButton` |
| Title Button | `ResultScreen > Root > Box` 아래의 `TitleButton` (6.5.4절에서 만든다) |

`HypoChoice`에도 `Root`, `TitleText`가 있으므로 같은 이름을 끌어다 놓을 때 `ResultScreen` 아래의 것인지 확인한다. `Root` 칸에는 `Box`가 아니라 `Root`를 넣는다(어두운 배경과 박스가 함께 껐다 켜진다).

### 6.5.3 이미 만든 결과 화면 고치기
저혈당 칸(`Events`, `EventTemplate`)이 있는 옛 결과 화면을 만들었으면 이렇게 고친다. 남은 필드 연결은 그대로 두면 된다.
1. Hierarchy에서 `ResultScreen > Root > Box > Events`를 선택하고 Delete 키로 지운다(자식 `EventTemplate`도 함께 지워진다).
2. `Box`, `TitleText`, `SummaryText`, `RetryButton`의 위치·크기·글자 크기를 6.5.1절 3, 4번 값으로 고친다. 고혈당 줄이 안 보이면 `SummaryText`가 옛 값(Pos Y `25`, Height `110`)이라 세 번째 줄이 잘린 것이다.
3. Cmd+S로 저장한다.

### 6.5.4 `그만하기` 버튼 더하기
결과 화면에서 타이틀(유형 고르기, 설정)로 돌아가는 버튼이다.
1. `Box` 위에서 오른쪽 클릭 → `UI > Legacy > Button`. 이름 `TitleButton`.
2. Pos X `0`, Pos Y `-270`, Width `520`, Height `130`(`다시하기`, 일시정지 메뉴 버튼과 같은 크기). 자식 글자: Text `그만하기`, Font Size 44. 버튼 이름은 아이 눈높이에 맞춰 "타이틀" 대신 `그만하기`라고 쓴다(일시정지 메뉴도 같다). 누르면 첫 화면(타이틀)으로 간다.
3. `Box`는 화면 가운데(Pos 0, 0)에 Width `880`, Height `790`으로 둔다. 박스 안의 제목·요약·두 버튼이 위아래 여백 60씩 남기고 가운데에 모인다.
4. `ResultScreen`을 선택하고 `Result Screen View`의 `Title Button` 칸에 `TitleButton`을 끌어다 놓는다.
5. 기대 결과: 탈락해 결과 화면이 뜨면 `다시하기` 아래에 `그만하기`가 보이고, 누르면 타이틀 화면으로 간다(9.10절).
6. `ResultScreen.prefab`에는 이 버튼이 들어 있다(이미 만든 프리팹이면 다시 만들지 않는다).

## 6.6 화면 흐름 (타이틀, 유형 선택, 설정)

실행하면 처음에 유형 선택 화면(저장된 유형이 없을 때) 또는 타이틀 화면이 뜨고, `시작`을 눌러야 주행이 시작된다. 세 화면은 모두 `Canvas` 아래에 만든다.

공통 규칙:
- 화면마다 `Root`라는 **자식** 오브젝트를 둔다. 화면 스크립트(`TitleScreenView` 등)는 빈 오브젝트에 붙이고, 보이고 숨기는 것은 그 아래 `Root`만 한다.
- `Root` 칸에 **스크립트가 붙은 오브젝트 자신**을 넣으면 안 된다. 자신을 끄면 스크립트도 같이 멈춰서 화면이 다시는 나타나지 않는다. 반드시 자식 `Root`를 넣는다.
- 스크립트가 붙은 오브젝트(`TitleScreen` 등)는 항상 켜 둔다(Inspector 이름 왼쪽 체크박스가 켜진 상태).
- 세 화면은 `Hud`, `HypoChoice`보다 **아래**에 둔다(아래에 있을수록 앞에 그려진다). `ResultScreen`보다는 위에 둬도 된다.
- 버튼 글자는 씬의 Text로 적는다(코드가 바꾸지 않는다). 아래 표의 글자를 그대로 쓴다.
- `UI > Legacy > Button`, `UI > Legacy > Text`로 만든다. 위치와 크기는 예시이며 마음대로 바꿔도 된다.

### 6.6.1 TitleScreen
1. `Canvas` 위에서 오른쪽 클릭 → `Create Empty`. 이름 `TitleScreen`. `Add Component` → `TitleScreenView`. Rect Transform 왼쪽 위 네모(Anchor Presets)를 누르고 Alt(Mac은 Option)를 누른 채 오른쪽 아래 `stretch`·`stretch`를 고른다(화면 전체 크기). 이 단계를 빼면 `Root`가 가운데 작은 칸만 덮어 뒤의 게임 화면이 보인다.
2. `TitleScreen` 위에서 오른쪽 클릭 → `UI > Panel`. 이름 `Root`. 크기는 화면 전체를 덮는 기본값 그대로 둔다. `Image`의 `Color` A를 `255`로 올려 뒤 화면을 가린다.
3. `Root` 위에서 오른쪽 클릭하고, 아래 표의 오브젝트 4개(`TitleLogo`, `TypeText`, `StartButton`, `SettingsButton`)를 만든다.

| 이름 | 만드는 메뉴 | Pos X, Pos Y | Width × Height | 그 밖의 설정 |
| --- | --- | --- | --- | --- |
| `TitleLogo` | `UI > Legacy > Text` | 0, 420 | 900 × 260 | Text `슈가대시`, Font Size 120, 가운데 정렬, `Raycast Target` 끔. 게임 타이틀 그림이 들어갈 자리(코드가 쓰지 않는다) |
| `TypeText` | `UI > Legacy > Text` | 0, 150 | 400 × 100 | Text 비움(코드가 지금 유형 `1형`/`2형`을 넣는다), Font Size 56, 가운데 정렬. 타이틀 아래, 시작 버튼 위 |
| `StartButton` | `UI > Legacy > Button` | 0, 0 | 440 × 120 | 자식 글자: Text `시작`, Font Size 44 |
| `SettingsButton` | `UI > Legacy > Button` | -40, -40 | 140 × 140 | Anchor Presets 오른쪽 위(`top`·`right`, Alt·Shift 없이)에 Pivot X·Y `1`. 자식 글자: Text `설정`, Font Size 40(톱니바퀴 그림이 생기면 버튼 `Image`의 `Source Image`로 바꾸고 글자는 지운다) |

4. `TitleScreen`을 선택하고 `Title Screen View`의 칸을 연결한다.

| 필드 | 끌어다 놓을 것 |
| --- | --- |
| Root | `TitleScreen` 아래의 `Root` |
| Type Text | `TypeText` |
| Start Button | `StartButton` |
| Settings Button | `SettingsButton` |

### 6.6.2 TypeSelect
1. `Canvas` 위에서 오른쪽 클릭 → `Create Empty`. 이름 `TypeSelect`. `Add Component` → `TypeSelectView`. Anchor Presets를 6.6.1절 1번처럼 `stretch`·`stretch`로 바꾼다.
2. `TypeSelect` 아래에 `UI > Panel`을 `Root`로 만들고(6.6.1절 2번과 같게), `Root` 아래에 만든다.

| 이름 | 만드는 메뉴 | Pos X, Pos Y | Width × Height | 그 밖의 설정 |
| --- | --- | --- | --- | --- |
| `TitleText` | `UI > Legacy > Text` | 0, 300 | 900 × 100 | Text 비움(코드가 `어떤 당뇨가 있나요?`를 넣는다), Font Size 52, 가운데 정렬 |
| `GuideText` | `UI > Legacy > Text` | 0, 190 | 900 × 80 | Text 비움(코드가 `보호자와 함께 골라 주세요`를 넣는다), Font Size 34, 가운데 정렬 |
| `Type1Button` | `UI > Legacy > Button` | 0, 20 | 440 × 140 | 자식 글자: Text `1형`, Font Size 48 |
| `Type2Button` | `UI > Legacy > Button` | 0, -150 | 440 × 140 | 자식 글자: Text `2형`, Font Size 48 |

3. `TypeSelect`를 선택하고 `Type Select View`의 칸을 연결한다: `Root`(`TypeSelect` 아래의 `Root`), `Title Text`, `Guide Text`, `Type 1 Button`, `Type 2 Button`.

### 6.6.3 Settings
1. `Canvas` 위에서 오른쪽 클릭 → `Create Empty`. 이름 `Settings`. `Add Component` → `SettingsView`. Anchor Presets를 6.6.1절 1번처럼 `stretch`·`stretch`로 바꾼다.
2. `Settings` 아래에 `UI > Panel`을 `Root`로 만들고(6.6.1절 2번과 같게, `Color` A `255`), `Root` 아래에 만든다.

| 이름 | 만드는 메뉴 | Pos X, Pos Y | Width × Height | 그 밖의 설정 |
| --- | --- | --- | --- | --- |
| `TitleText` | `UI > Legacy > Text` | 0, 380 | 900 × 100 | Text 비움(코드가 `설정`을 넣는다), Font Size 52, 가운데 정렬 |
| `Type1Button` | `UI > Legacy > Button` | -230, 100 | 420 × 120 | 자식 글자: Text `1형`, Font Size 44. `Type2Button`과 한 줄 |
| `Type2Button` | `UI > Legacy > Button` | 230, 100 | 420 × 120 | 자식 글자: Text `2형`, Font Size 44 |
| `IntroButton` | `UI > Legacy > Button` | 0, -60 | 880 × 120 | 자식 글자: Text `인트로 다시보기`, Font Size 40. 누르면 인트로 컷툰이 뜨고, 마지막 장에서 닫으면 타이틀 화면이 보인다 |
| `TutorialButton` | `UI > Legacy > Button` | 0, -220 | 880 × 120 | 자식 글자: Font Size 40. Text는 비워 둬도 된다(코드가 `튜토리얼 다시하기`를 넣는다) |
| `BackButton` | `UI > Legacy > Button` | 0, -380 | 880 × 120 | 자식 글자: Text `돌아가기`, Font Size 44 |

3. `Settings`를 선택하고 `Settings View`의 칸을 연결한다: `Root`(`Settings` 아래의 `Root`), `Title Text`, `Type 1 Button`, `Type 2 Button`, `Intro Button`, `Tutorial Button`, `Back Button`, `Type 1 Current Badge`(`Type1Button` 아래 `CurrentBadge`), `Type 2 Current Badge`.
   - `Type1Button`, `Type2Button` 안에 각각 `CurrentBadge`(`UI > Legacy > Text`)를 만든다: Anchor Presets 왼쪽 위(`top`·`left`, Alt·Shift 없이)에 Pivot X `0`, Y `0`(버튼 바깥, 왼쪽 위 모서리 바로 위), Pos 0, 6, 크기 120 × 44, Text `지금`, Font Size 30, 왼쪽 아래 정렬, `Raycast Target` 끔. 처음에는 꺼 둔다(지금 유형 쪽만 코드가 켠다).
   - 버튼 줄은 모두 전체 너비 880, 높이 120이다(1형·2형 줄은 420 두 개와 간격 40). 줄 사이 세로 간격도 40이다(줄 중심 Pos Y 20, -140, -300).
   - 이미 만든 설정 화면이면 위 표대로 위치를 맞추고 `TutorialButton`을 더한다. `Tutorial Button` 칸이 비어 있으면 Console에 노란 경고 `SettingsView: tutorialButton이 비어 있다`가 뜬다.
4. 같은 이름(`Root`, `TitleText`, `Type1Button`)이 여러 화면에 있으므로 끌어다 놓을 때 맞는 화면 아래의 것인지 확인한다.

## 6.7 2형 신호 글자 (NoticeSignal)

2형에서 고혈당·저혈당 신호(notice)가 나올 때 글자를 보여 준다. 글자만 있는 단순한 오브젝트다.
1. `Canvas` 위에서 오른쪽 클릭 → `UI > Legacy > Text`. 이름 `NoticeSignal`. Pos X `0`, Pos Y `600`, Width `800`, Height `100`, Text 비움, Font Size 44, 가운데 정렬.
2. `Add Component` → `NoticeSignalView`. `Signal Text` 칸에 `NoticeSignal` 자신(같은 오브젝트의 Text)을 끌어다 놓는다.
   - 이 화면은 `Root`가 없다. 신호가 없으면 코드가 글자를 비우므로 켜 둔 채로 둔다.
3. 기대 결과: 2형 주행 중 고혈당 신호가 나오면 `목말라요`, 저혈당 쪽 신호가 나오면 `몸이 떨려요`가 보인다(9.10절). 글자 크기 72, 높음 신호는 깜빡인다. 근거는 [notice-evidence.md](notice-evidence.md).

## 6.8 캐릭터 상태 (CharacterStateView)

2형에서 캐릭터 상태(보통, 쉬는 중, 지침)를 받아 보여 주는 빈 틀이다. 지금은 화면에 보이는 것이 없다.
1. Hierarchy의 `Player`를 선택하고 `Add Component` → `CharacterStateView`. 칸은 건드리지 않는다.
   - `Sandbox Mode`는 연습용 씬에서 주행과 상관없이 상태를 바꿔 볼 때만 쓴다. 이 씬에서는 꺼 둔다.
2. 8절 3번 표의 `Character State` 칸에 `Player`를 끌어다 놓는다.

## 6.9 2구간 맵 바닥 (SceneLook)

2구간에서 장면(운동장, 놀이터, 나들이, 집)이 바뀔 때 바닥 색을 바꾸는 빈 틀이다. 트랙 바닥(회색)은 실행하면 코드가 만들므로, 트랙 양옆으로 넓게 깔리는 바닥을 따로 하나 만든다.
1. Hierarchy **빈 곳**에서 오른쪽 클릭 → `Create Empty`. 이름 `SceneLook`. Transform `⋮` → `Reset`. `Add Component` → `SceneLook`.
2. `SceneLook` 위에서 오른쪽 클릭 → `3D Object > Plane`. 이름 `SceneGround`. Position `0, -0.12, 40`, Rotation `0, 0, 0`, Scale `10, 1, 12`(가로 100m, 세로 120m).
   - 트랙 바닥(두께 0.1, 맨 아래 -0.1)보다 조금 낮게 두어 겹쳐 깜빡이지 않게 한다.
3. `SceneLook`을 선택하고 `Scene Look`의 `Ground` 칸에 `SceneGround`를 끌어다 놓는다.
4. 기대 결과: 1구간에서는 회색이다. 2구간에 들어가면 장면마다 색이 바뀐다(9.12절).

## 6.10 수면 전환 (SleepTransition)

하루가 넘어갈 때 화면을 어둡게 했다가 밝히는 빈 틀이다.
1. `Canvas` 위에서 오른쪽 클릭 → `UI > Image`. 이름 `SleepTransition`.
2. Rect Transform 왼쪽 위 네모(Anchor Presets)를 누르고 Alt(Mac은 Option)를 누른 채 오른쪽 아래 `stretch`·`stretch`를 고른다. Left, Top, Right, Bottom이 모두 `0`이 되어 화면 전체를 덮는다.
3. `Image`의 Color를 검은색, 알파(A) `0`으로 한다. `Raycast Target` 체크를 끈다(꺼야 아래 버튼이 눌린다).
4. Hierarchy에서 `SleepTransition`을 `Canvas` 자식 중 **맨 아래**로 끌어 둔다(다른 UI 위에 그려진다).
5. `Add Component` → `SleepTransitionView`. `Fade` 칸에 `SleepTransition` 자신(같은 오브젝트의 Image)을 끌어다 놓는다. 시간 칸(`Hold Sec` 등)은 기본값 그대로 둔다.

## 6.11 튜토리얼 (TutorialPrompt)

튜토리얼 판에서 설명 창(문구, `화살표를 눌러요`, `건너뛰기`)과 실패 문구 `다시 해봐요`를 보여 주는 빈 틀이다. 규칙은 [tutorial.md](tutorial.md)에 있다. 다른 화면과 같이, 스크립트가 붙은 `TutorialPrompt`는 항상 켜 두고 그 아래 `Root`만 껐다 켠다.

설명 창은 **▶ 버튼으로만** 넘긴다(지금 프리팹은 `Box` 안 `NextButton`·`BackButton`). 화면 전체를 덮는 `Root`의 `Button`은 아래 터치를 막기만 하고 눌러도 넘어가지 않는다. 바탕은 살짝 어둡게 하고, 박스는 불투명한 흰색, 글자는 검정으로 한다(그래픽은 나중에 입힌다).

> **이미 예전 안내대로 `TutorialPrompt`를 만든 경우**(`AcknowledgeButton`이 있는 경우): 처음부터 다시 만들지 말고 6.11.4절만 따라 고친다.

**꼭 지킬 것: `RetryText`는 `Root`의 자식으로 만들지 않는다.** `Root`는 설명 창이 없을 때 꺼져 있는데, `다시 해봐요`는 설명 창이 없을 때 나온다. `RetryText`를 `Root` 안에 두면 부모가 꺼져 있어 `다시 해봐요`가 영영 보이지 않는다. `RetryText`는 `TutorialPrompt`의 자식(`Root`와 나란히)으로 만든다.

### 6.11.1 오브젝트 만들기
1. Hierarchy에서 `Canvas` 위에서 오른쪽 클릭 → `Create Empty`. 이름 `TutorialPrompt`. `Add Component` → `TutorialPromptView`.
2. `TutorialPrompt`의 `Rect Transform` 왼쪽 위 네모(Anchor Presets)를 누르고 Alt(Mac은 Option)를 누른 채 오른쪽 아래 `stretch`·`stretch`를 고른다. Left, Top, Right, Bottom이 모두 `0`이 되어 화면 전체 크기가 된다.
3. Hierarchy에서 `TutorialPrompt`를 끌어 `SleepTransition` **바로 위**에 둔다. `Hud`, `HypoChoice`, `ResultScreen`, `TitleScreen`, `TypeSelect`, `Settings`, `NoticeSignal`보다 아래여야 그것들 앞에 그려진다. `SleepTransition`은 계속 맨 아래다.
4. `TutorialPrompt` 위에서 오른쪽 클릭 → `UI > Panel`. 이름 `Root`. 화면 전체를 덮는 크기 그대로 둔다.
   - `Image`의 `Color`: R `0`, G `0`, B `0`, A `60`. 뒤의 게임 화면이 살짝 어둡게 보인다.
   - `Image`의 `Raycast Target`은 **켜 둔다**(기본값). 이것이 화면 터치를 받고, 아래 선택 패널·`측정기` 버튼 터치를 막는다.
   - Inspector 맨 아래 `Add Component` → 검색 칸에 `Button` → `Button`을 고른다. `Button`의 `Transition`을 `None`으로 바꾼다(누를 때 화면 색이 바뀌지 않게). 나머지는 그대로 둔다.
5. `Root` 위에서 오른쪽 클릭 → `UI > Panel`. 이름 `Box`.
   - Anchor Presets에서 한가운데(`middle` / `center`) 칸을 누른다(Alt·Shift 없이). 칸 이름이 `Pos X`, `Pos Y`, `Width`, `Height`로 바뀌었는지 확인한다(6.5.1절 3번과 같다).
   - Pos X `0`, Pos Y `0`, Width `900`, Height `700`. `Image`의 `Color`: R `255`, G `255`, B `255`, A `255`(불투명). 게임 화면이 비쳐 글자가 안 읽히는 일이 없다.
6. `Box` 위에서 오른쪽 클릭하고 아래 표의 오브젝트를 만든다. 위치는 박스 가운데 기준이다.

| 이름 | 만드는 메뉴 | Pos X, Pos Y | Width × Height | 그 밖의 설정 |
| --- | --- | --- | --- | --- |
| `MessageText` | `UI > Legacy > Text` | 0, 150 | 800 × 300 | Text 비움(코드가 안내 문구를 넣는다), Font Size 44, 가운데 정렬, Color 검정(R·G·B `0`, A `255`), 그림자 없음 |
| `HintText` | `UI > Legacy > Text` | 0, -180 | 800 × 60 | Text 비움(코드가 `화살표를 눌러요`를 넣는다), Font Size 32, 가운데 정렬, Color 검정(R·G·B `0`, A `255`), 그림자 없음, `Raycast Target` 체크 끔 |

7. `MessageText`, `HintText`에는 `Shadow`·`Outline`을 붙이지 않는다(흰 박스 위 검정 글자라 필요 없다). 예전에 붙였다면 컴포넌트 오른쪽 위 점 세 개 → `Remove Component`로 지운다.
8. 이번에는 `Root`가 아니라 **`TutorialPrompt`** 위에서 오른쪽 클릭 → `UI > Legacy > Text`. 이름 `RetryText`.
   - Hierarchy에서 `RetryText`가 `Root`와 같은 들여쓰기(둘 다 `TutorialPrompt` 바로 아래)인지 확인한다. `Root` 아래로 들어갔으면 끌어서 `TutorialPrompt` 위에 놓는다.
   - Pos X `0`, Pos Y `300`, Width `900`, Height `160`. Text 비움(코드가 `다시 해봐요`를 넣는다), Font Size 72, 가운데 정렬, Color 흰색(R·G·B·A `255`).
   - `Raycast Target` 체크를 끈다.
9. 그림 자리(`Image` 칸)는 그림을 넣을 때 쓴다. 지금은 만들지 않고 비워 둔다.

`SkipButton`은 `Box`나 `Root` 안이 아니라 `TutorialPrompt` 바로 아래, 맨 마지막 자식으로 만든다(`UI > Legacy > Button`). Anchor Presets 왼쪽 아래(`bottom`·`left`, Alt·Shift 없이)에 Pivot X·Y `0`, Pos 24, 24, 크기 200 × 80, 자식 글자 Font Size 32(Text는 코드가 `건너뛰기`를 넣는다). 처음에는 꺼 둔다. 건너뛸 수 있는 튜토리얼 안내 구간이면 설명 창이 없어도 코드가 켠다. 측정기 버튼(아래 가운데)과 일시정지 버튼(오른쪽 위)과 겹치지 않는다. `건너뛰기`를 누르면 건너뛰기만 되고 화면 터치로는 세지 않는다. 박스나 글자 위를 눌러도 `Root`의 버튼이 받아 넘어간다.

### 6.11.2 TutorialPromptView 필드 연결
`TutorialPrompt`를 선택하고 `Tutorial Prompt View`의 칸을 연결한다.

| 필드 | 끌어다 놓을 것 |
| --- | --- |
| Root | `TutorialPrompt` 아래의 `Root` (`TutorialPrompt` 자신이 아니다) |
| Message Text | `TutorialPrompt > Root > Box` 아래의 `MessageText` |
| Retry Text | `TutorialPrompt` 아래의 `RetryText` |
| Image | 비워 둔다 |
| Tap Area | `TutorialPrompt` 아래의 `Root` (4번에서 `Button`을 붙인 오브젝트. Root 칸과 같은 오브젝트다) |
| Hint Text | `TutorialPrompt > Root > Box` 아래의 `HintText` |
| Tap Delay Sec | 기본값 `0.5` 그대로. 설명 창이 뜬 뒤 이 시간(초) 동안의 터치는 무시한다(달리다 민 손가락이 설명 창을 바로 넘기지 않게) |
| Skip Button | `SkipButton` |

다른 화면에도 `Root`, `Box`가 있으므로 `TutorialPrompt` 아래의 것인지 확인한다.

### 6.11.3 Bootstrapper 연결
1. Hierarchy에서 `Bootstrapper`를 선택한다.
2. `Game Bootstrapper`의 `Tutorial Prompt` 칸(빈 틀 화면 묶음, `Sleep Transition` 아래)에 Hierarchy의 `TutorialPrompt`를 끌어다 놓는다.
3. 그 아래 `튜토리얼` 묶음의 값이 `Tutorial Stop Distance` `12`, `Tutorial Glucose Move Sec` `3`, `Tutorial Retry Text Sec` `1.5`인지 본다. 다르면 이 값으로 고친다.
   - `Tutorial Stop Distance`는 `Track`의 `Spawn Ahead Distance`(기본 `60`)보다 작아야 한다. 같거나 크면 Play 때 Console에 빨간 오류 `tutorialStopDistance(...)는 트랙의 spawnAheadDistance(...)보다 작아야 한다.`가 뜨고 게임이 시작하지 않는다.
4. Cmd+S로 저장한다.
5. 기대 결과: Play하면 설명 창과 `다시 해봐요`는 보이지 않는다(튜토리얼 판의 멈춘 때에만 보인다). Console에 `tutorialPrompt가 비어 있다`, `TutorialPromptView: tapArea가 비어 있다` 경고가 없다.

### 6.11.4 이미 예전 안내대로 만든 경우
예전 안내(`알겠어요` 버튼)대로 `TutorialPrompt`를 만들었으면 아래만 고친다. Play를 멈춘 상태에서 한다.

1. Hierarchy에서 `TutorialPrompt > Root`를 선택한다.
   - `Image`의 `Color` A를 `170` → `60`으로 바꾼다.
   - `Add Component` → 검색 칸에 `Button` → `Button`. `Transition`을 `None`으로 바꾼다.
2. `TutorialPrompt > Root > Box`를 선택하고 `Image`의 `Color`를 흰색 A `255`(불투명)로 둔다(R·G·B `255`). 예전에 `25`로 낮췄다면 `255`로 올린다.
3. `TutorialPrompt > Root > Box > MessageText`를 선택한다. `Color`를 검정(R·G·B `0`, A `255`)으로 바꾸고, 붙어 있는 `Shadow`·`Outline`은 지운다(6.11.1절 7번).
4. Hierarchy에서 `TutorialPrompt > Root > Box > AcknowledgeButton`을 오른쪽 클릭 → `Delete`로 지운다.
5. `Box` 위에서 오른쪽 클릭 → `UI > Legacy > Text`로 `HintText`를 만든다(6.11.1절 6번 표의 `HintText` 줄, 글자 검정, 그림자 없음).
6. `TutorialPrompt`를 선택하고 `Tutorial Prompt View`를 본다. 예전의 `Acknowledge Button` 칸은 없어졌고 `Tap Area`, `Hint Text`, `Tap Delay Sec` 칸이 새로 생겼다. 예전 연결은 옮겨 오지 않으므로 다시 연결한다.
   - `Tap Area` ← `TutorialPrompt` 아래의 `Root`
   - `Hint Text` ← `HintText`
   - `Tap Delay Sec`은 `0.5` 그대로
   - `Root`, `Message Text`, `Retry Text`, `Skip Button` 칸은 그대로 연결돼 있는지만 본다.
7. 6.12절대로 `TutorialLaneHighlight`를 만들고 `Bootstrapper`의 `Lane Highlight` 칸을 연결한다.
8. Cmd+S로 저장한다.
9. 기대 결과: 튜토리얼 판 첫 설명 창에서 게임 화면이 살짝 어둡게 비쳐 보이고, 흰 글자 문구와 그 아래 `화살표를 눌러요`가 보인다. `알겠어요` 버튼은 없다. 창 아래 오른쪽 ▶ 버튼을 누르면 `3`, `2`, `1`이 시작한다(화면 다른 곳을 눌러서는 넘어가지 않는다).

## 6.12 튜토리얼 레인 강조 (TutorialLaneHighlight)

튜토리얼 트랙 안내에서 아이가 지나가야 할 레인에 노란 반투명 띠를 까는 빈 틀이다. 캐릭터 앞에서 안내 대상까지 레인마다 띠 하나를 코드가 만든다. 연출만이고 충돌·판정에 영향이 없다.

1. Hierarchy **빈 곳**에서 오른쪽 클릭 → `Create Empty`(Canvas 밖, 최상위). 이름 `TutorialLaneHighlight`.
2. Inspector의 `Transform` 칸 오른쪽 끝 `⋮` → `Reset`. Position `0, 0, 0`, Rotation `0, 0, 0`, Scale `1, 1, 1`이 되면 된다.
   - 띠는 이 오브젝트 기준 위치(로컬 좌표)로 놓이므로 원점에 두고 돌리지 않는다. `Player`나 `Track`의 자식으로 넣지 않는다.
3. `Add Component` → `TutorialLaneHighlightView`.
4. 값은 기본값 그대로 둔다.
   - `Sandbox Show` 체크 끔. `Strip Prefab` 비움(비어 있으면 노란 반투명 납작한 상자를 코드가 만든다). `Strip Color` 노란색 반투명 그대로.
   - `Strip Color`는 띠를 처음 만들 때 한 번 칠한다. Play 중에 바꾸면 이미 만든 띠에는 반영되지 않으니 멈춘 상태에서 바꾼다.
5. Hierarchy에서 `Bootstrapper`를 선택하고 `Game Bootstrapper`의 `Lane Highlight` 칸(빈 틀 화면 묶음, `Tutorial Prompt` 아래)에 `TutorialLaneHighlight`를 끌어다 놓는다.
6. Cmd+S로 저장한다.
7. 기대 결과: 일반 판에서는 띠가 보이지 않는다. 튜토리얼 판의 왼쪽 안내에서 설명 창이 뜨면 비어 있는 레인에 캐릭터 앞부터 벽까지 노란 띠가 보이고, 벽을 지나가면 사라진다(9.13절). Console에 `laneHighlight가 비어 있다` 경고가 없다.

샌드박스(혼자 모양을 시험할 때): `Sandbox Show`를 켜면 시작할 때 `Sandbox Lanes`(−1 왼쪽, 0 가운데, 1 오른쪽), `Sandbox Lane Width`(기본 `1.5`. 실제 레인 폭은 `Player`의 `Lane Width`, 기본 `2.5`), `Sandbox To Z`(띠 길이, 기본 `12`) 값으로 띠를 보여 준다. 단 `Bootstrapper`의 `Lane Highlight`에 연결돼 있으면 첫 프레임에 `Bootstrapper`가 띠를 숨긴다. 샌드박스로 볼 때는 `Lane Highlight` 칸을 잠시 비우고(경고가 한 번 뜨는 것은 정상), 다 보면 다시 연결하고 `Sandbox Show`를 끈다.

## 6.13 혈당 재기 습관 말풍선 (HabitPrompt)

1형 2구간에서 운동장·집에 들어갈 때 측정기 버튼 위에 `운동 전에 혈당 재 볼까?`, `자기 전에 혈당 재 볼까?` 말풍선을 보여 주는 빈 틀이다([section2.md](section2.md) 7.1절). 세계는 멈추지 않는다. 스크립트가 붙은 `HabitPrompt`는 항상 켜 두고 그 아래 `Root`만 껐다 켠다. 다른 화면처럼 프리팹으로 만든다.

1. Hierarchy의 `Canvas` 위에서 오른쪽 클릭 → `Create Empty`. 이름 `HabitPrompt`. Rect Transform은 Pos X `0`, Pos Y `0`, Width `100`, Height `100` 그대로 둔다.
2. `HabitPrompt` 위에서 오른쪽 클릭 → `UI > Image`. 이름 `Root`. Pos X `0`, Pos Y `-640`, Width `800`, Height `130`. Image의 Color를 흰색으로 둔다(말풍선 자리). `Raycast Target` 체크를 끈다(꺼야 아래 측정기 버튼이 눌린다).
3. `Root` 위에서 오른쪽 클릭 → `UI > Legacy > Text`. 이름 `PromptText`. Rect Transform 왼쪽 위 네모(Anchor Presets)를 누르고 Alt(Mac은 Option)를 누른 채 오른쪽 아래 `stretch`·`stretch`를 고른다(말풍선을 꽉 채운다). Text 비움, Font Size 44, 가운데 정렬, Color 검정. `Raycast Target` 체크를 끈다.
4. `HabitPrompt`를 선택하고 `Add Component` → `HabitPromptView`. `Root` 칸에 `Root`, `Prompt Text` 칸에 `PromptText`를 끌어다 놓는다.
5. `Root`를 선택하고 Inspector 맨 위 이름 왼쪽 체크를 끈다(처음에는 숨겨 둔다. 실행하면 코드가 켜고 끈다).
6. 프리팹으로 만든다: Project 창에서 `Assets > _Project > Art > UI > Screens` 폴더를 연다. Hierarchy의 `HabitPrompt`를 그 폴더로 끌어다 놓는다. `HabitPrompt.prefab`이 생기고 Hierarchy의 `HabitPrompt` 글자가 파란색이 된다.
7. Hierarchy에서 `Bootstrapper`를 선택하고 `Game Bootstrapper`의 `Habit Prompt` 칸(빈 틀 화면 묶음, `Notice Signal` 아래)에 Hierarchy의 `HabitPrompt`를 끌어다 놓는다.
8. Cmd+S로 저장한다.
9. 기대 결과: 1구간과 2형 주행에서는 말풍선이 보이지 않는다. 1형 운동장·집에 들어가면 약 5초 동안 보인다(9.14절). 말풍선이 떠 있어도 측정기 버튼이 눌린다.

## 6.14 일시정지 메뉴 (PauseMenu)

주행 화면 오른쪽 위의 일시정지 버튼과 메뉴(`계속하기`, `그만하기`)다([pause-elimination.md](pause-elimination.md) 2절). 스크립트가 붙은 `PauseMenu`는 항상 켜 두고, 그 아래 `PauseButton`과 `MenuRoot`를 코드가 껐다 켠다. 메뉴는 다른 화면보다 앞에 그려져야 하므로 `Canvas`의 맨 아래 자식으로 둔다.

1. Hierarchy의 `Canvas` 위에서 오른쪽 클릭 → `Create Empty`. 이름 `PauseMenu`. Hierarchy에서 끌어서 `Canvas` 자식 중 맨 아래(`SleepTransition` 아래)로 옮긴다.
2. `PauseMenu`의 Rect Transform 왼쪽 위 네모(Anchor Presets)를 누르고 Alt(Mac은 Option)를 누른 채 오른쪽 아래 `stretch`·`stretch`를 고른다(화면 전체 크기).
3. `PauseMenu` 위에서 오른쪽 클릭 → `UI > Legacy > Button`. 이름 `PauseButton`. 배경 없이 글자 `II`만 화면 오른쪽 위 구석에 보이게 한다(혈당바 오른쪽 위, 겹치지 않음).
   - Rect Transform 왼쪽 위 네모(Anchor Presets)를 누르고 Shift를 누른 채 오른쪽 위(`top`·`right`)를 고른다(기준점도 오른쪽 위가 된다). Pos X `-8`, Pos Y `-8`, Width `80`, Height `80`.
   - `Image` 컴포넌트 오른쪽 `⋮` → `Remove Component`(배경을 없앤다).
   - 자식 글자: Text `II`, Font Size 60, Font Style `Bold`, `Raycast Target` 체크 켬(배경이 없으니 글자가 눌림을 받는다).
   - `PauseButton`의 `Button` 컴포넌트 `Target Graphic` 칸에 자식 글자(`Text (Legacy)`)를 끌어다 놓는다.
4. `PauseMenu` 위에서 오른쪽 클릭 → `UI > Panel`. 이름 `MenuRoot`. 화면 전체를 덮는 그대로 둔다. `Image`의 `Color`를 R `0`, G `0`, B `0`, A `150`으로 바꾼다. `Raycast Target`은 켜 둔다(켜져 있어야 메뉴 뒤의 측정기·선택 버튼이 눌리지 않는다).
5. `MenuRoot` 위에서 오른쪽 클릭 → `UI > Legacy > Button`을 두 번 해서 아래 두 버튼을 만든다.

| 이름 | Pos X, Pos Y | Width × Height | 자식 글자 |
| --- | --- | --- | --- |
| `PausedText` | 0, 280 | 900 × 140 | `UI > Legacy > Text`, Text `잠시 멈춤`(코드가 넣는다), Font Size 96, 흰색, 가운데 정렬, `Raycast Target` 끔. 메뉴의 `Paused Text` 칸에 연결 |
| `ContinueButton` | 0, 80 | 520 × 130 | Text `계속하기`, Font Size 44 |
| `TitleButton` | 0, -80 | 520 × 130 | Text `그만하기`, Font Size 44. `계속하기`와 화면 가운데를 기준으로 위아래 대칭. 결과 화면 버튼도 같은 크기·글자 |

6. `PauseMenu`를 선택하고 `Add Component` → `PauseMenuView`. `Pause Button` 칸에 `PauseButton`, `Menu Root` 칸에 `MenuRoot`, `Continue Button` 칸에 `ContinueButton`, `Title Button` 칸에 `PauseMenu > MenuRoot` 아래의 `TitleButton`을 끌어다 놓는다(`ResultScreen`에도 `TitleButton`이 있으니 위치를 확인한다).
7. `PauseButton`과 `MenuRoot`를 각각 선택하고 Inspector 맨 위 이름 왼쪽 체크를 끈다(처음에는 숨겨 둔다).
8. 프리팹으로 만든다: Project 창 `Assets > _Project > Art > UI > Screens` 폴더로 Hierarchy의 `PauseMenu`를 끌어다 놓는다.
9. `Bootstrapper`를 선택하고 `Game Bootstrapper`의 `Pause Menu` 칸에 Hierarchy의 `PauseMenu`를 끌어다 놓는다. `Pause Countdown Sec`(`3`), `Elimination Scene Sec`(`2.5`)는 기본값 그대로 둔다.
10. Cmd+S로 저장한다.
11. 기대 결과: 주행 중 오른쪽 위에 `II` 버튼이 보이고, 선택 패널이나 3-2-1이 떠 있으면 사라진다(9.15절). Console에 `pauseMenu가 비어 있다` 경고가 없다.

## 6.15 탈락 장면 말풍선 (EliminationSpeech)

탈락 장면에서 어른이 하는 말 한 줄을 보여 주는 빈 틀이다([pause-elimination.md](pause-elimination.md) 3.2절). `EliminationSpeech`는 항상 켜 두고 그 아래 `Root`만 껐다 켠다.

1. Hierarchy의 `Canvas` 위에서 오른쪽 클릭 → `Create Empty`. 이름 `EliminationSpeech`. Hierarchy에서 끌어서 `ResultScreen` 바로 위로 옮긴다. Rect Transform은 Pos X `0`, Pos Y `0`, Width `100`, Height `100` 그대로 둔다.
2. `EliminationSpeech` 위에서 오른쪽 클릭 → `UI > Image`. 이름 `Root`. Pos X `0`, Pos Y `300`, Width `820`, Height `150`. Image Color 흰색. `Raycast Target` 체크를 끈다.
3. `Root` 위에서 오른쪽 클릭 → `UI > Legacy > Text`. 이름 `SpeechText`. Anchor Presets에서 Alt(Option)를 누른 채 `stretch`·`stretch`. Text 비움, Font Size 46, 가운데 정렬, Color 검정. `Raycast Target` 체크를 끈다.
4. `EliminationSpeech`를 선택하고 `Add Component` → `EliminationSpeechView`. `Root` 칸에 `Root`, `Speech Text` 칸에 `SpeechText`를 끌어다 놓는다.
5. `Root`의 이름 왼쪽 체크를 끈다.
6. 프리팹으로 만든다: `Assets > _Project > Art > UI > Screens` 폴더로 Hierarchy의 `EliminationSpeech`를 끌어다 놓는다.
7. `Bootstrapper`의 `Elimination Speech` 칸에 Hierarchy의 `EliminationSpeech`를 끌어다 놓는다.
8. Cmd+S로 저장한다.

## 6.16 탈락 장면 어른 (GuardianArrival)

탈락 장면에서 어른 캐릭터가 달려와 주인공 옆에 서는 빈 틀이다([pause-elimination.md](pause-elimination.md) 3.2절). 모델이 없는 동안에는 주황색 캡슐을 코드가 만든다.

1. Hierarchy **빈 곳**에서 오른쪽 클릭 → `Create Empty`(Canvas 밖, 최상위). 이름 `GuardianArrival`.
2. Inspector의 `Transform` 칸 오른쪽 끝 `⋮` → `Reset`.
3. `Add Component` → `GuardianArrivalView`.
4. 값은 기본값 그대로 둔다. `Guardian Prefab` 비움, `Start Offset` `3, 0, 8`, `Stand Offset` `1.2, 0, 0`, `Arrive Sec` `1`. 주인공 위치는 코드가 `Player`에서 받아 오므로 연결할 칸이 없다.
5. `Bootstrapper`의 `Guardian Arrival` 칸에 `GuardianArrival`을 끌어다 놓는다.
6. Cmd+S로 저장한다.

## 6.17 화면 전환 덮개 (ScreenFade)

화면(유형 선택, 타이틀, 설정, 게임, 결과)이 바뀔 때 모든 화면 위의 흰 덮개를 띄웠다가 0.25초 동안 걷어 새 화면이 서서히 드러나게 한다. 탈락 장면으로 넘어갈 때는 걸지 않는다. 터치를 막지 않는다. 그림을 바꿔도 그대로 동작한다(덮개는 화면 안이 아니라 위에 따로 있다).

1. Project 창의 `Assets/_Project/Art/UI/Screens/ScreenFade`를 Hierarchy의 `Canvas` 위로 끌어다 놓는다. `ScreenFade`가 `Canvas` 자식 중 **맨 아래**(마지막)인지 확인한다. 나중에 화면 프리팹을 더 넣을 때도 `ScreenFade`보다 위에 넣는다. 아래에 있으면 그 화면은 덮개에 덮이지 않는다.
2. `Bootstrapper`의 `Screen Fade` 칸에 `ScreenFade`를 끌어다 놓는다. 비워 두면 전환 없이 바로 바뀐다.
3. 덮개 색은 `ScreenFade > Overlay`의 `Image` `Color`에서, 시간은 `ScreenFade`의 `Duration Sec`에서 바꾼다. 색의 A(투명도)는 코드가 바꾸므로 R·G·B만 고친다.

## 6.18 효과음 (SoundCues)

버튼 누름, 선택, 게이지 경고, 선택 패널 열림, 재개 카운트다운(3·2·1과 출발), 결과, 레벨 업, 트랙 음식 먹기에 소리를 낸다. 정답·오답은 소리로 나누지 않는다. 소리만 내고 판정·기록을 바꾸지 않는다.

1. Hierarchy 빈 곳에서 오른쪽 클릭 → `Create Empty`, 이름을 `SoundCues`로 한다(Canvas 밖 맨 위 단계).
2. Inspector `Add Component`로 `Sound Cue View`를 더한다. `Audio Source`가 같이 붙는다. `Audio Source`의 `Play On Awake`는 끈다.
3. `Sound Cue View` 칸:
   - `Cues`: `Assets/_Project/Art/Audio/SoundCues` 에셋
   - `Button Root`: `Canvas` (이 아래 버튼을 누르면 버튼 소리)
   - `Skip Buttons Under`: 크기 1, `HypoChoice` (선택 패널 버튼은 고른 뒤 선택 소리가 대신 난다)
   - `Level Up Delay Sec`: 결과 화면의 `Pop Delay Sec`과 같게(기본 0.3)
4. `Bootstrapper`의 `Sound Cues` 칸에 `SoundCues` 오브젝트를 끌어다 놓는다. 비워 두면 소리가 나지 않는다.
5. 소리 파일은 `SoundCues` 에셋의 칸에서 바꾼다. 칸을 비우면 그 소리만 나지 않는다. 소리 크기는 에셋의 `Volume`.

## 7. 러너 (캐릭터, 트랙, 입력)

캐릭터와 트랙의 모양(캡슐, 상자, 구)은 실행하면 코드가 만든다. 여기서는 빈 오브젝트 3개에 컴포넌트를 붙이고 카메라만 연결한다.

1. Hierarchy **빈 곳**에서 오른쪽 클릭 → `Create Empty`. 이름 `Player`. `Add Component` → `PlayerController`.
2. 같은 방법으로 `Track`(컴포넌트 `TrackSpawner`), `Input`(컴포넌트 `InputAdapter`)을 만든다.
3. 세 오브젝트 모두 위치를 원점으로 맞춘다. 하나씩 선택하고 Inspector의 `Transform` 칸 오른쪽 끝 `⋮`(점 세 개) → `Reset`. Position이 0, 0, 0이 되면 된다.
4. `Player`를 선택하고 `Player Controller`의 `Camera Rig` 칸에 Hierarchy의 `Main Camera`를 끌어다 놓는다. 카메라 위치는 실행하면 코드가 맞춘다.
5. `Main Camera`를 선택하고 `Add Component` → `SymptomEffectPresenter`. `Camera Target` 칸에 `Main Camera` 자신을 끌어다 놓는다(실제 혈당이 낮을수록 카메라만 흔들리고 UI는 흔들리지 않는다).
6. `Track`의 `TrackSpawner`에 `Patterns` 칸이 있다. Project 창의 `Assets > _Project > Art > World > TrackPatterns`를 끌어다 놓는다(장애물 패턴 묶음, [track-patterns.md](track-patterns.md)). 비워 두면 장애물을 하나씩 무작위로 놓는다.
   - `TrackSpawner`에 `Look` 칸(`TrackItemLook`)도 있다. `TrackItemLook`을 채운 뒤 연결한다. 그전에는 비워 둔다. 비어 있으면 코드가 만든 기본 도형(상자, 구)이 나온다.
7. 그 밖의 값(속도, 점프 높이, 흔들림 폭 등)은 기본값 그대로 둔다. 나중에 감각을 맞출 때 Inspector에서 바꾼다(Play 중에 바꾼 값은 멈추면 되돌아간다).

## 8. 조립 지점 (GameBootstrapper)

1. Hierarchy **빈 곳**에서 오른쪽 클릭 → `Create Empty`(Canvas 밖, 최상위). 이름 `Bootstrapper`.
2. `Add Component` → `GameBootstrapper`.
3. 필드 연결:

| 필드 | 넣을 것 |
| --- | --- |
| Build Config | Project 창에서 `Assets > _Project > Config` 폴더를 열고 `game-config` 파일(1형)을 끌어다 놓는다 |
| Build Config Type2 | 같은 폴더의 `game-config.type2` 파일(`Assets/_Project/Config/game-config.type2.json`)을 끌어다 놓는다. 에디터에서 `Use Dev Config In Editor`가 체크되어 있으면 개발용 파일(`Config/Dev/game-config.type2.dev.json`)을 대신 쓰지만, 빌드에는 이 칸의 파일이 실리므로 비워 두지 않는다 |
| Use Dev Config In Editor | 체크 |
| Hud | Hierarchy의 `Hud` |
| Choice Panel | Hierarchy의 `HypoChoice` |
| Result Screen | Hierarchy의 `ResultScreen` |
| Player | Hierarchy의 `Player` |
| Track | Hierarchy의 `Track` |
| Symptom Effect | Hierarchy의 `Main Camera` (Symptom Effect Presenter가 붙은 오브젝트) |
| Input | Hierarchy의 `Input` |
| Title Screen | Hierarchy의 `TitleScreen` (`TitleScreenView`가 붙은 오브젝트, 6.6.1절) |
| Type Select | Hierarchy의 `TypeSelect` (6.6.2절) |
| Settings | Hierarchy의 `Settings` (6.6.3절) |
| Character State | Hierarchy의 `Player` (`CharacterStateView`가 붙은 오브젝트, 6.8절) |
| Notice Signal | Hierarchy의 `NoticeSignal` (6.7절) |
| Habit Prompt | Hierarchy의 `HabitPrompt` (6.13절) |
| Scene Look | Hierarchy의 `SceneLook` (6.9절) |
| Sleep Transition | Hierarchy의 `SleepTransition` (6.10절) |
| Tutorial Prompt | Hierarchy의 `TutorialPrompt` (6.11절) |
| Lane Highlight | Hierarchy의 `TutorialLaneHighlight` (6.12절) |
| Pause Menu | Hierarchy의 `PauseMenu` (6.14절) |
| Elimination Speech | Hierarchy의 `EliminationSpeech` (6.15절) |
| Guardian Arrival | Hierarchy의 `GuardianArrival` (6.16절) |
| Screen Fade | `Canvas` 아래 `ScreenFade` (6.17절) |
| Pause Countdown Sec, Elimination Scene Sec | 기본값 `3`, `2.5` 그대로 둔다(6.14절) |
| Tutorial Stop Distance, Tutorial Glucose Move Sec, Tutorial Retry Text Sec | 기본값 `12`, `3`, `1.5` 그대로 둔다(6.11.3절) |

빈 틀 칸(`Title Screen`~`Guardian Arrival`)은 비워 두면 그 빈 틀은 연결되지 않고 건너뛴다(Console에 노란 경고가 뜰 수 있다). 단 `Title Screen`, `Type Select`가 비면 화면 흐름이 진행되지 않으므로 둘은 꼭 연결한다.

4. Cmd+S로 저장한다.

최종 Hierarchy 모양:

```
Game
├── Main Camera
├── Directional Light
├── Global Volume        (Basic (URP) 템플릿에 따라 없을 수 있음)
├── Canvas
│   ├── Hud
│   │   ├── GlucoseBar
│   │   ├── GlucoseText
│   │   ├── WarningText
│   │   ├── MeterText
│   │   ├── ScoreText
│   │   ├── StatusText
│   │   └── MeterButton
│   ├── HypoChoice
│   │   └── Root
│   │       ├── TitleText
│   │       ├── RecheckText
│   │       └── Buttons
│   │           └── ButtonTemplate
│   ├── EliminationSpeech
│   │   └── Root           (SpeechText)
│   ├── ResultScreen
│   │   └── Root
│   │       └── Box
│   │           ├── TitleText
│   │           ├── SummaryText
│   │           ├── RetryButton
│   │           └── TitleButton
│   ├── TitleScreen
│   │   └── Root           (TypeText, StartButton, SettingsButton)
│   ├── TypeSelect
│   │   └── Root           (TitleText, GuideText, Type1Button, Type2Button)
│   ├── Settings
│   │   └── Root           (TitleText, Type1Button, Type2Button, TutorialButton, BackButton)
│   ├── NoticeSignal
│   ├── TutorialPrompt
│   │   ├── Root       (Image + Button)
│   │   │   └── Box        (MessageText, HintText)
│   │   └── RetryText      (Root 밖, Root와 나란히)
│   ├── SleepTransition
│   └── PauseMenu        (맨 아래)
│       ├── PauseButton
│       └── MenuRoot       (ContinueButton, TitleButton)
├── EventSystem
├── Player               (PlayerController, CharacterStateView)
├── Track
├── Input
├── SceneLook
│   └── SceneGround
├── TutorialLaneHighlight
├── GuardianArrival
└── Bootstrapper
```

## 9. 실행해서 확인하기

▶(Play)를 누르면 실행되고, 다시 누르면 멈춘다. Console에 노란 경고 `개발용 임시 설정(실제 수치 아님)으로 실행한다`가 한 번 뜨는 것은 정상이다. 빨간 에러가 뜨면 그 문구를 그대로 전달한다.

유형 선택·타이틀 화면이 있는 씬이면 Play 뒤 먼저 유형 선택(또는 타이틀) 화면이 뜬다. 시나리오 A~G는 1형이므로 `1형`을 고르고 타이틀에서 `시작`을 눌러 시작한다(9.10절). 아래 표의 "Play"는 이 시작까지를 뜻한다.

유형을 처음 고르거나 바꾼 뒤 첫 `시작`은 **튜토리얼 판**이다(9.13절). 시나리오 A~J는 일반 판 기준이므로, 튜토리얼 판이 시작되면 안내를 끝까지 마치고 탈락한 뒤 결과 화면의 `다시하기`로 일반 판을 연다. 그 유형의 튜토리얼을 한 번 마친 뒤에는 왼쪽 아래 `건너뛰기`로 바로 일반 판을 열 수 있다. 튜토리얼 판에는 기록 파일(9.9절)과 최고 점수가 남지 않는다.

시나리오마다 Play를 새로 누르거나, 끝난 뒤 `다시하기`를 눌러 처음부터 시작한다. 숫자는 누르는 속도에 따라 조금씩 다르므로 "약"으로 적었다.

### 9.1 알아 둘 것 (개발 설정 기준)
- 화면의 혈당 숫자와 막대는 **3초 늦게** 따라오는 표시 혈당이다. `측정기`를 누르면 그 순간의 **실제** 혈당이 `측정: OO mg/dL`로 나오고 3초 뒤 사라진다(`Hud Presenter`의 `Meter Text Show Sec`).
- 달리는 동안 혈당은 초당 1.5씩, 선택 패널이 떠 있는 동안(세계 정지)에는 초당 0.5씩 내려간다.
- 실제 혈당이 70 아래로 내려가면(시작 후 약 33초) 저혈당이 발동한다. 화면에는 아무 표시가 없고, 이때 화면 숫자는 약 75다.
- 실제 혈당이 80 아래로 내려가면 화면(카메라)이 흔들리기 시작하고, 40에 가까워질수록 더 크게 흔들린다. 혈당 바 등 UI는 흔들리지 않는다.
- 1~4단계는 제한 시간이 8초, `도움이 필요해요!` 대기는 5초다. 급하강은 한 번에 20 떨어진다(개발 설정 값).
- 패널에서 버튼을 누를 때마다(또는 제한 시간이 지날 때마다) 결과 문구가 **1초** 나온 뒤 다음 화면으로 간다(6절). 이 1초는 다음 단계 제한 시간에 들어가지 않는다. 아래 시나리오의 "결과"는 이 1초 뒤의 화면이다.
- 대처를 마치면 결과 문구 1초 뒤 패널이 닫히고 화면 가운데에 `3`, `2`, `1`이 1초씩 나온 뒤 다시 달린다.
- 실제 혈당이 135 이상이 되면 고혈당이 발동한다(개발 설정만 낮춰 둔 값). 고혈당 알리기 제한 시간은 8초다.
- 주행은 끝이 없다. 탈락할 때까지 이어지고, 완주 화면은 없다. 장애물에 한 번 부딪히면 바로 탈락한다. 달릴수록 점점 빨라진다.
- 실제 혈당이 40 미만이거나 200 초과여도 바로 탈락하지 않는다. 제한 시간(1~4단계, 고혈당 알리기)을 넘긴 순간에만 탈락한다.
- 점수는 혈당이 안전 범위에 있는 시간(초당 1점)과 달린 거리(1미터당 0.1점)로 쌓이고, 선택지 점수도 더해진다. 화면 `점수 N`은 내림한 값이다.
- 선택지 버튼 순서는 패널이 열릴 때마다 바뀐다(`어른에게 알리기`는 항상 맨 아래). 아래 시나리오는 순서가 아니라 버튼 이름으로 적었다.
- 노란 공(트랙 간식)은 6~10초 간격으로 하나씩 나온다. 먹으면 혈당이 약 15 오른다. **시나리오 A~D는 저혈당이 와야 하므로 간식을 피해서 달린다**(간식과 다른 레인에 있으면 된다).

### 9.2 시나리오 A: 모두 맞게 대처하고 장애물에 부딪힐 때까지 달리기
| 순서 | 할 일 | 결과 |
| --- | --- | --- |
| 1 | Play | 숫자가 `120 mg/dL`에서 내려가기 시작하고 캐릭터가 달린다. 노란 공은 피한다 |
| 2 | 기다린다(약 30초) | 숫자가 80 아래가 되면서 `혈당 경고!`가 보인다 |
| 3 | 숫자가 **75 아래**가 되면 `측정기` | `측정: 약 68 mg/dL`. 패널이 열리고 제목 `무엇을 먹을까요?`, 버튼 빠른 당 하나(`주스` 또는 `탄산음료`), 느린 당 하나(`크래커` 또는 `사과`), `계속 달리기`, `먹을 게 없어요`(순서와 간식은 매번 다름), 맨 아래 `어른에게 알리기` |
| 4 | `주스` | 제목 `주스를 얼마나 먹을까요?`, 버튼 `조금`, `알맞게`, `많이`(순서는 매번 다름), 맨 아래 `어른에게 알리기` |
| 5 | `알맞게` | 제목 `이제 무엇을 할까요?`, 버튼 `다시 재기`, `다시 달리기`(순서는 매번 다름), 맨 아래 `어른에게 알리기` |
| 6 | `다시 재기` | `다시 잰 혈당: 약 120 mg/dL`. 버튼 `다시 달리기`, `어른에게 알리기`. 화면 숫자도 약 120으로 올라간다 |
| 7 | `어른에게 알리기` | 제목 `어른에게 알렸어요`가 1초 보이고 패널이 닫힌다. 화면 가운데에 `3`, `2`, `1`이 나온 뒤 다시 달린다. 숫자가 다시 내려간다 |
| 8 | 계속 달리며 장애물에 한 번 부딪힌다 | 부딪히는 즉시 어두워진 게임 화면 위에 흰 리포트 박스가 뜬다. 제목 `어른이 도와주러 왔어요`, 그 아래 `점수 N점`, `최고 점수 M점`(첫 판이면 `새 최고 기록!`), `혈당이 낮을 때 1번 모두 잘 해냈어요`, 아래에 `다시하기` 버튼 |
| 9 | `다시하기` | 결과 화면이 닫히고, 숫자가 120으로, `점수 0`으로 돌아가고 측정값 글자가 지워진 채 새로 시작한다 |

3번에서 측정값이 70 이상이고 패널이 안 열리면 너무 일찍 누른 것이다(불필요 측정으로 기록만 되고 불이익은 없다). 1초 뒤 다시 누른다.

### 9.3 시나리오 B: 아무것도 안 해서 탈락
| 순서 | 할 일 | 결과 |
| --- | --- | --- |
| 1 | Play 후 아무것도 누르지 않는다 | 약 30초에 `혈당 경고!` |
| 2 | 계속 기다린다 | 저혈당 발동 8초 뒤 패널에 `시간이 다 됐어요`가 1초 보이고, 이어서 제목 `도움이 필요해요!`, 버튼 `어른에게 알리기`, `다시 달리기` |
| 3 | 5초 더 기다린다 | 패널이 닫히고 결과 화면이 뜬다. 제목 `어른이 도와주러 왔어요`, 그 아래 `점수 N점`, `최고 점수 M점`, `혈당이 낮을 때 1번 모두 아쉬웠어요` / `다음에 더 잘해봐요!` |

### 9.4 시나리오 C: 놓쳤지만 어른에게 알려서 이어 가기
| 순서 | 할 일 | 결과 |
| --- | --- | --- |
| 1 | B의 2번까지 진행 | `도움이 필요해요!` |
| 2 | `어른에게 알리기` | 탈락하지 않고 `무엇을 먹을까요?` 패널로 넘어간다 |
| 3 | A의 4번부터 진행 | A와 같다. 단 결과 화면 요약은 `혈당이 낮을 때 1번 모두 아쉬웠어요` / `다음에 더 잘해봐요!`(놓친 단계가 있으므로) |

### 9.5 시나리오 D: 잘못 고른 경우
A의 3번까지 진행한 뒤 아래 중 하나를 해 본다. 오류가 나면 `도움이 필요해요!`가 뜨고, `어른에게 알리기`를 누르면 다음 단계로 넘어간다. 거기서 5초 동안 아무것도 안 누르면 B처럼 탈락한다.

| 할 일 | 결과 |
| --- | --- |
| `크래커`(느린 당) → `어른에게 알리기` → `알맞게` → `다시 재기` | 제목이 `크래커를 얼마나...`. 다시 잰 혈당이 주스보다 낮다(약 80~95). 느린 당은 늦게 오르기 때문이다 |
| `계속 달리기` 또는 `먹을 게 없어요` → `어른에게 알리기` | 어른이 대신 주스를 건넨다. 다음 제목이 `주스를 얼마나...` |
| `주스`(또는 `탄산음료`) → `조금` → `어른에게 알리기` → `다시 재기` | 다시 잰 혈당이 약 90. 덜 먹어서 나중에 저혈당이 다시 올 수 있다 |
| `주스`(또는 `탄산음료`) → `많이` → `어른에게 알리기` → `다시 재기` | 다시 잰 혈당이 약 150. 대처를 마치고 다시 달린 뒤 약 3초에 고혈당이 온다(시나리오 F) |
| 패널에서 바로 `어른에게 알리기` | 오류(선택 대신 알리기)로 기록되지만 `도움이 필요해요!` 없이 바로 다음 단계로 간다 |
| 5번 단계에서 `다시 달리기` | 재측정을 건너뛴 오류. `도움이 필요해요!` |

### 9.6 시나리오 E: 러너 조작
| 순서 | 할 일 | 결과 |
| --- | --- | --- |
| 1 | Play | 파란 캡슐(캐릭터)이 가운데 레인에 있고, 흰 줄무늬가 다가온다. 약 3초 뒤부터 장애물이 온다 |
| 2 | ←/→ 또는 A/D | 옆 레인으로 옮긴다. 양 끝 레인에서 더 바깥으로는 가지 않는다 |
| 3 | ↑ 또는 W | 점프한다. 빨간 낮은 상자는 점프로 넘는다 |
| 4 | ↓ 또는 S | 몸을 낮춘다. 공중에 뜬 주황 막대는 낮춰서 지나간다 |
| 5 | 보라색 높은 벽 | 점프·슬라이드로는 못 넘는다. 옆 레인으로 피한다 |
| 6 | 장애물에 일부러 부딪힌다 | 장애물에 부딪힌 직후 결과 화면이 뜬다(비틀거리는 모습은 잠깐만 보인다)(제목 `어른이 도와주러 왔어요`). 혈당 숫자에는 변화가 없다 |
| 7 | 마우스로 화면을 누른 채 끌었다 놓는다 | 끈 방향(좌/우/위/아래)으로 키보드와 같은 동작을 한다. 짧게 클릭만 하면 움직이지 않는다 |
| 8 | 노란 공과 같은 레인에서 지나간다 | 공이 사라지고 3~4초 뒤 혈당 숫자가 약 15 오른다 |
| 9 | 노란 공을 계속 먹는다 | 혈당이 크게 떨어지지 않는다. 고혈당(135 이상)이 오면 시나리오 F처럼 알린다. 끝나지 않고 점점 빨라지며, 장애물에 한 번 부딪히면 탈락한다. 저혈당이 한 번도 없었으면 결과 화면에 `이번에는 혈당이 낮아지지 않았어요`가 나온다 |
| 10 | 간식을 피하다가 저혈당 → `측정기` | 패널이 열리면 캐릭터와 트랙이 멈추고 방향키가 듣지 않는다 |
| 11 | 시나리오 A의 4~7번으로 대처를 마친다 | `3`, `2`, `1` 카운트다운 동안 트랙의 장애물이 모두 사라진다. 다시 달린 뒤 약 3초 동안 장애물이 없다 |
| 12 | 끝난 뒤 `다시하기` | 캐릭터가 가운데로 돌아가고 트랙이 처음부터 다시 나온다 |

### 9.7 시나리오 F: 고혈당 어른에게 알리기
| 순서 | 할 일 | 결과 |
| --- | --- | --- |
| 1 | A의 4번까지 진행한 뒤 `많이` → `어른에게 알리기` → `다시 재기` → `어른에게 알리기` | `3`, `2`, `1` 카운트다운 뒤 다시 달린다 |
| 2 | 기다린다(약 3초) | 캐릭터와 트랙이 멈추고 패널 제목 `혈당이 높아요. 어떻게 할까요?`, 버튼 `계속 달리기`, `어른에게 알리기`. `측정기`는 누를 수 없다 |
| 3 | `어른에게 알리기` | `어른에게 알렸어요`가 1초 보이고 `3`, `2`, `1` 카운트다운 뒤 다시 달린다 |
| 4 | 장애물에 한 번 부딪힌다 | 결과 화면 요약이 `혈당이 낮을 때 1번 모두 아쉬웠어요` / `혈당이 높을 때 1번 모두 바로 알렸어요` / `다음에 더 잘해봐요!`(저혈당에서 '많이'를 골라 오류가 있으므로) |

2번에서 다르게 해 본다.

| 할 일 | 결과 |
| --- | --- |
| `계속 달리기` | 오류. `도움이 필요해요!`가 뜬다. `어른에게 알리기`를 누르면 이어 가고, 결과 요약에 `혈당이 높을 때 1번 모두 아쉬웠어요`, 맨 아래 `다음에 더 잘해봐요!` |
| 8초 동안 아무것도 안 누른다 | 시간 초과 오류. 위와 같이 `도움이 필요해요!` |
| `도움이 필요해요!`에서 `다시 달리기` 또는 5초 기다리기 | 탈락. 결과 화면 제목 `어른이 도와주러 왔어요` |

### 9.8 시나리오 G: 장애물 한 번 부딪혀 탈락, 최고 점수
| 순서 | 할 일 | 결과 |
| --- | --- | --- |
| 1 | Play | 위쪽에 `점수 0`. 점수가 시간이 갈수록 오른다 |
| 2 | 장애물에 일부러 한 번 부딪힌다 | 바로 탈락한다 |
| 3 | 결과 화면이 뜬다 | 결과 화면 제목 `어른이 도와주러 왔어요`. 요약 맨 위에 `점수 N점`, `최고 점수 M점`, 첫 판이면 `새 최고 기록!` |
| 4 | `다시하기` 후 더 일찍 탈락한다 | 이번 점수가 이전보다 낮으면 `새 최고 기록!`이 없고 `최고 점수`는 그대로다 |

최고 점수 파일 `best-score.json`은 `~/Library/Application Support/ZeroSugar/SugarDash/` 폴더에 저장된다. 9.9절의 `logs/` 폴더가 아니라 그 바로 위 폴더이다. 이 파일을 지우면 다음 판이 다시 첫 판처럼 `새 최고 기록!`이 나온다. 혈당이 40 미만이거나 200 초과여도 제한 시간을 넘기기 전에는 탈락하지 않는다.

### 9.9 기록 확인
macOS 기준 Finder에서 Cmd+Shift+G를 누르고 `~/Library/Application Support/ZeroSugar/SugarDash/logs/`로 이동한다. 주행마다 `{runId}.jsonl` 파일이 하나씩 생긴다. 텍스트 편집기로 열면 한 줄에 기록 하나가 있고, 모든 줄의 `configVersion`이 `dev-not-real`이다.

### 9.10 시나리오 H: 유형 선택과 화면 흐름
저장된 유형 파일(`settings.json`)이 없는 첫 실행을 기준으로 한다. 파일은 `~/Library/Application Support/ZeroSugar/SugarDash/` 폴더에 생긴다. 이 파일을 지우면 다시 첫 실행이 된다.

| 순서 | 할 일 | 결과 |
| --- | --- | --- |
| 1 | Play | 유형 선택 화면: `어떤 당뇨가 있나요?`, `보호자와 함께 골라 주세요`, `1형`, `2형` 버튼. 주행은 아직 시작하지 않는다 |
| 2 | `1형` | 타이틀 화면: `슈가대시` 아래 `1형`, 그 아래 `시작`, 오른쪽 위 작은 `설정` 버튼(톱니바퀴 그림 자리) |
| 3 | `설정` | 설정 화면: `설정`, 버튼 `1형`(노란색, 왼쪽 위에 `지금`)·`2형` 한 줄, `인트로 다시보기`, `튜토리얼 다시하기`, `돌아가기` |
| 4 | `2형` | 설정 화면에 그대로 있고, 노란색과 `지금`이 `2형` 버튼으로 옮겨 간다 |
| 4-1 | `돌아가기` | 타이틀로 돌아가고 `슈가대시` 아래 글자가 `2형`이다 |
| 5 | Play를 멈추고 다시 Play | 유형 선택 없이 바로 타이틀 화면, `2형`(고른 유형이 저장되어 있다) |
| 6 | 타이틀에서 `설정` → `돌아가기` | 유형이 그대로인 채 타이틀로 돌아온다 |

### 9.11 시나리오 I: 2형 한 판
9.10절 4번 뒤 타이틀에서 `시작`을 누른다. 개발 설정(`game-config.type2.dev.json`, 실제 수치 아님) 기준이다.

| 순서 | 할 일 | 결과 |
| --- | --- | --- |
| 1 | `시작` | 캐릭터가 달린다. 혈당 숫자는 `120 mg/dL`에서 시작하고 바로 반영된다(1형의 3초 지연이 없다). `측정기` 버튼, `혈당 경고!`, 측정 글자는 없다. 약 3초 뒤부터 장애물이 온다 |
| 2 | 음식 줄을 본다 | 4~7초마다 음식이 2레인에 하나씩, 나머지 한 레인은 비어 나온다. 두 음식은 서로 다르다. 개발용 기본 도형이라 이름은 코드가 정한 모양으로만 보인다 |
| 3 | `juice`·`soda` 쪽 레인으로 계속 먹는다 | 먹은 순간부터 혈당이 서서히 오른다. 먹었다고 점수나 정답·오답 표시는 없다. `water`는 혈당이 오르지 않는다 |
| 4 | 혈당이 `180` 이상인 채 약 4초 이어진다 | 말풍선 글자 `목말라요`가 보이고 주행은 계속된다. 약 2초 뒤 캐릭터와 트랙이 멈춘다 |
| 5 | 패널 확인 | 제목 `몸이 신호를 보내요. 어떻게 할까요?`, 버튼 `계속 달리기`, `주스 마시기`(순서는 매번 다름), 맨 아래 `어른에게 알리기`. 제한 시간 8초 |
| 6 | `어른에게 알리기` | 정답. 결과 글자가 1초 보이고 `3`, `2`, `1` 카운트다운 뒤 다시 달린다 |
| 7 | 15~25초마다 나오는 쉬는 곳(개발용 도형)과 같은 레인으로 들어간다 | 캐릭터가 3초 동안 멈춘다(거리 점수가 쌓이지 않는다). 그동안 방향키는 듣지 않는다. 쉬는 중에도 혈당 숫자는 움직이되 달릴 때보다 덜 내려간다 |
| 8 | 음식을 피하며 오래 달린다 | 혈당이 `70` 아래로 내려가 약 4초 이어지면 `몸이 떨려요`가 보이고, 이어서 패널이 뜬다. 제목은 같고 버튼은 `계속 달리기`, `어른에게 알리기` |
| 9 | `어른에게 알리기` | 어른이 주스를 건네 혈당이 오른다. 카운트다운 뒤 다시 달린다 |
| 10 | 장애물에 한 번 부딪힌다 | 결과 화면이 뜬다. 제목 `어른이 도와주러 왔어요`. 요약은 2형 문구다. 예: `혈당이 높을 때 1번 모두 바로 알렸어요`, `혈당이 낮을 때 1번 모두 바로 알렸어요`(이벤트가 있었을 때만). 아래에 `다시하기`, `그만하기` |
| 11 | `그만하기` | 타이틀 화면. 설정에서 `1형`으로 바꾸고 `시작`하면 9.2절과 같은 1형 주행이 된다 |

2형에서 확인할 오답:

| 할 일 | 결과 |
| --- | --- |
| 5번에서 `주스 마시기` | 주스 1회분이 혈당에 반영되고 오류로 기록된다. `도움이 필요해요!`가 뜨고 `어른에게 알리기`를 누르면 이어 간다 |
| 5번에서 `계속 달리기` 또는 8초 기다리기 | 오류. 위와 같이 `도움이 필요해요!` |
| `도움이 필요해요!`에서 `다시 달리기` 또는 5초 기다리기 | 탈락. 결과 화면 |
| tell 제한 시간을 넘긴 순간 혈당이 `40` 미만이거나 `300` 초과 | 오류 처리 없이 바로 탈락 |

2형 화면에 1형 모습(화면 흔들림, 측정기)이 보이면 `Bootstrapper`의 `Build Config Type2` 연결과 고른 유형을 확인한다. 최고 점수는 1형 `best-score.json`, 2형 `best-score.type2.json`으로 따로 저장된다.

### 9.12 시나리오 J: 2구간 하루 흐름
1형·2형 각각 한 번씩 한다. 개발 설정(실제 수치 아님) 기준: 1구간 300m, 운동장·놀이터·나들이 200m씩, 집 140m. 장애물은 피하고 대처가 나오면 정답으로 넘긴다.

| 순서 | 할 일 | 결과 |
| --- | --- | --- |
| 1 | `시작` 뒤 달린다 | 1구간 동안 `SceneGround`는 회색이다 |
| 2 | 300m를 넘는다 | 바닥이 운동장 색(모래색)으로 바뀐다 |
| 3 | 200m마다 | 놀이터(초록) → 나들이(파랑) → 집(보라) 색으로 바뀐다 |
| 4 | 1형 나들이 | 간식이 3~4초 간격으로 자주 나온다(개발 설정의 덮어쓰기 값) |
| 5 | 집 | 집에 들어가는 순간 앞의 장애물·간식·음식·쉬는 곳이 사라지고, 집에서는 새로 나오지 않는다 |
| 6 | 집 끝(140m) | 화면이 바로 검어졌다가 약 1초 안에 밝아지고, 밝아질 때 바닥은 이미 운동장 색이다(바뀌는 순간이 보이지 않는다). 암전 중에도 캐릭터는 계속 달린다. 바로 앞에 장애물이 갑자기 생기지 않는다 |
| 7 | 계속 달린다 | 다음 날부터는 3구간이다(9.17절). 하루가 끝없이 되풀이된다. 속도는 하루가 넘어가도 처음으로 돌아가지 않는다 |
| 8 | 결과 화면 → `다시하기` | 바닥이 회색(1구간)으로 돌아가고 암전이 남아 있지 않다 |

기록 파일(9.9절)에 `SceneEntered` 줄이 장면마다 하나씩 생기고, `dayIndex`가 둘째 날부터 `1`, `2`로 오른다.

### 9.13 시나리오 K: 튜토리얼
1형·2형 각각 한 번씩 한다. 개발 설정(실제 수치 아님) 기준이다. 처음 실행으로 만들려면 Play를 멈춘 상태에서 Finder로 `~/Library/Application Support/ZeroSugar/SugarDash/`의 `settings.json`을 지운다(9.10절). 시작하기 전에 같은 폴더의 `logs/` 안 파일 수를 세어 둔다.

설명 창이 떠 있는 동안에는 캐릭터·트랙·혈당 숫자가 모두 멈춘다. 설명 창은 살짝 어두운 화면 위 불투명한 흰 박스에 검정 글자 문구와 그 아래 작은 글자 `화살표를 눌러요`로 보인다. **창 아래 오른쪽 ▶ 버튼을 누르면**(Game 창에서 클릭) 화면 가운데에 `3`, `2`, `1`이 나온 뒤 다시 달린다(패널에서 고르는 안내는 `3`, `2`, `1` 없이 바로 패널이 나온다). 설명 창이 뜨자마자(0.5초 안에) 누른 것은 무시되니, 안 넘어가면 잠깐 기다렸다 다시 누른다. 아래 표의 "▶ 버튼을 누른다"가 이것이다. 안내 구간에는 제한 시간이 없으니 천천히 해도 된다. 설명 창, `다시 해봐요`, `3`, `2`, `1`이 보이는 동안에는 밀거나 방향키를 눌러도 캐릭터가 움직이지 않는다. 장애물·아이템 설명 창이 뜰 때마다 혈당 숫자는 `120 mg/dL`로 돌아온다. 안내 구간 동안 달리기 속도는 빨라지지 않고, 16번 일반 주행부터 빨라진다.

안내 구간에서는 아직 배우지 않은 조작이 잠긴다.
- 왼쪽 안내에서는 ← 만, 오른쪽 안내에서는 → 만, 점프 안내에서는 ↑ 만, 슬라이드 안내에서는 ↓ 만 된다. 다른 방향을 밀거나 다른 방향키를 눌러도 캐릭터가 움직이지 않는다. 슬라이드 다음 안내부터는 네 방향 모두 된다.
- 대상(벽·상자·막대)이 다가오는 동안, 설명 창이 뜨기 전에는 어느 방향도 되지 않는다(왼쪽·오른쪽·점프·슬라이드 안내). 설명 창을 닫고 `3`, `2`, `1` 뒤부터 그 안내의 방향만 된다.
- 왼쪽·오른쪽 안내에서 실패하면 `다시 해봐요`가 보이는 동안 캐릭터가 그 안내의 시작 레인으로 바로 돌아간다(왼쪽 안내는 가운데, 오른쪽 안내는 왼쪽). 9.13.3절에서 확인한다.
- 1형 `측정기` 버튼은 측정기 안내(tutorial.md 안내 6번, 9.13.1절 8번 줄)가 시작되기 전까지 흐리게 보이고 눌러도 반응이 없다. 8번이 시작되면(혈당이 내려가기 시작할 때) 눌린다. 대처 패널의 선택지는 잠그지 않는다(틀린 답을 골라 `다시 해봐요`를 보는 것도 연습이다).
- 안내 구간이 끝나면(16번 일반 주행부터) 모두 풀린다.

트랙 안내(왼쪽, 오른쪽, 점프, 슬라이드, 간식·음식 줄·쉬는 곳)에서는 설명 창이 뜰 때부터 대상이 캐릭터를 지나갈 때까지 지나가야 할 레인에 **노란 반투명 띠**가 캐릭터 앞부터 대상까지 깔린다. 대상이 다가오는 동안과 `다시 해봐요` 동안에는 보이지 않는다. 띠가 전혀 안 보이면 6.12절을 확인한다.

#### 9.13.1 1형: 처음 선택부터 안내 전체

| 순서 | 할 일 | 결과 |
| --- | --- | --- |
| 1 | Play → 유형 선택에서 `1형` → 타이틀에서 `시작` | 캐릭터가 가운데 레인에서 달린다. 바닥 표시(흰 줄무늬)만 오고 무작위 장애물·간식은 나오지 않는다 |
| 2 | 기다린다 | 보라색 벽이 가운데·오른쪽 레인에 다가오다 멈추고, 설명 창에 `왼쪽으로 밀어서 피해요`와 `화살표를 눌러요`가 보인다. 왼쪽 레인에 노란 띠가 벽까지 깔린다. `측정기`는 흐리게 보인다. `건너뛰기`는 없다(처음이라서) |
| 3 | ▶ 버튼을 누른다 → `3`, `2`, `1` 뒤 → 또는 ↑ 를 먼저 눌러 본다 → ← | → ↑ ↓ 로는 캐릭터가 움직이지 않는다. ← 로 왼쪽 레인으로 벽을 피한다. 벽을 지나면 띠가 사라지고 다음 안내로 넘어간다 |
| 4 | 기다린다 | 벽이 왼쪽·오른쪽 레인에 다가오다 멈추고 `오른쪽으로 밀어서 피해요`. 가운데 레인에 노란 띠. ▶ 버튼을 누른다 → `3`, `2`, `1` 뒤 → 로 가운데로 피한다(← 는 안 된다) |
| 5 | 기다린다 | 세 레인 모두 빨간 낮은 상자. `위로 밀면 뛰어넘어요`. 캐릭터가 있는 가운데 레인에 노란 띠. ▶ 버튼을 누른다 → `3`, `2`, `1` 뒤 ↑ 로 넘는다(← → ↓ 는 안 된다) |
| 6 | 기다린다 | 세 레인 모두 주황 막대. `아래로 밀면 미끄러져요`. 캐릭터가 있는 레인에 노란 띠. ▶ 버튼을 누른다 → `3`, `2`, `1` 뒤 ↓ 로 지나간다(↓ 만 된다) |
| 7 | 기다린다 | 캐릭터와 다른 레인에 노란 공(간식). `간식이 있는 줄로 가면 먹어요. 먹으면 혈당이 올라요`. 간식 레인에 노란 띠. ▶ 버튼을 누른다 → `3`, `2`, `1` 뒤 그 레인으로 가서 먹는다. 이제 네 방향 모두 된다. `측정기`는 아직 흐리다 |
| 8 | 기다린다(약 3초) | 혈당이 빠르게 내려가고 화면(카메라)이 흔들리기 시작한다. 실제 혈당이 70 아래가 되면 멈추고 `화면이 흔들리면 몸이 보내는 신호예요. 측정기를 눌러요`. 8번이 시작되면(혈당이 내려가기 시작할 때) `측정기`가 흐리지 않다 |
| 9 | ▶ 버튼을 누른다 → `3`, `2`, `1` 뒤 `측정기` | 측정 글자가 나오고 선택 패널이 열리자마자 설명 창 `빠른 당을 골라요`가 그 위를 덮는다 |
| 10 | ▶ 버튼을 누른다 → `주스` | 패널에 `주스를 골랐어요`가 1초 보인 뒤 설명 창 `알맞은 양을 골라요` |
| 11 | ▶ 버튼을 누른다 → `알맞게` | 설명 창 `먹은 뒤에는 다시 재 봐요` |
| 12 | ▶ 버튼을 누른다 → `다시 재기` | 설명 창 `어른에게 알려요` |
| 13 | ▶ 버튼을 누른다 → `어른에게 알리기` | 패널이 닫히고 `3`, `2`, `1` 뒤 다시 달린다. 약 3초 동안 장애물이 없다 |
| 14 | 기다린다 | 혈당이 빠르게 오르고 실제 혈당이 135 이상이 되면 멈추고 `혈당이 높을 때도 어른에게 알려요` |
| 15 | ▶ 버튼을 누른다 → `어른에게 알리기` | `3`, `2`, `1` 뒤 다시 달리고, 유예가 끝나면 멈추고 마무리 설명 `이제 혼자 달려 봐요!`. 혈당 숫자는 `120 mg/dL`로 돌아와 있다 |
| 16 | ▶ 버튼을 누른다 | `3`, `2`, `1` 뒤 일반 주행. 이제 무작위 장애물·간식이 나오고 제한 시간·탈락이 있다. 노란 띠는 더 나오지 않고 조작 잠금도 없다 |
| 17 | 장애물에 한 번 부딪힌다 | 결과 화면 제목 `튜토리얼 끝!`만 보인다. 점수·최고 점수·저혈당 요약은 없다. 버튼 `다시하기`, `그만하기` |
| 18 | `다시하기` | 일반 판이 시작한다. 설명 창 없이 처음부터 무작위 장애물이 나온다(약 3초 뒤부터) |
| 19 | 장애물에 부딪혀 결과 화면을 본다 | 제목 `어른이 도와주러 왔어요`와 점수 줄이 보인다. `logs/` 안 파일이 시작 전보다 **하나만** 늘었다(튜토리얼 판은 파일이 없고 18번 일반 판만 생긴다) |

#### 9.13.2 설정에서 다시하기와 건너뛰기

| 순서 | 할 일 | 결과 |
| --- | --- | --- |
| 1 | 결과 화면 `그만하기` → `설정` | 설정 화면에 `튜토리얼 다시하기` 버튼이 보인다 |
| 2 | `튜토리얼 다시하기` | 타이틀을 거치지 않고 바로 1형 튜토리얼 판이 시작한다. 이번에는 화면 왼쪽 아래 구석에 `건너뛰기`가 보인다(한 번 마쳤으므로). 설명 창을 넘긴 뒤에도 계속 보인다 |
| 3 | `건너뛰기`(설명 창이 떠 있을 때도, 없을 때도 된다) | 설명 창이 닫히고 일반 판이 처음부터 새로 시작한다. 무작위 장애물이 나오고 설명 창은 더 나오지 않는다 |
| 4 | Play를 멈추고 다시 Play → `시작` | 튜토리얼 없이 일반 판이 시작한다(마친 유형이고 유형을 바꾸지 않았으므로) |

#### 9.13.3 안내 중 실패

| 할 일 | 결과 |
| --- | --- |
| 오른쪽 안내(9.13.1절 4번)에서 → 를 두 번 눌러 오른쪽 끝 벽에 부딪힌다 | 탈락하지 않는다. `다시 해봐요`가 보이는 동안 캐릭터가 왼쪽 레인으로 바로 돌아간다. 다시 같은 벽(왼쪽·오른쪽 막힘)이 다가오고, → 한 번으로 가운데로 피할 수 있다 |
| 점프 안내(9.13.1절 5번)에서 ↑를 누르지 않고 부딪힌다 | 탈락하지 않는다. 세계가 멈추고 화면 위쪽에 큰 글자 `다시 해봐요`가 약 1.5초 보인 뒤 사라진다. 다시 달리며 같은 빨간 상자 줄이 다가오고 같은 설명 창 `위로 밀면 뛰어넘어요`가 다시 뜬다 |
| 간식 안내(7번)에서 간식을 먹지 않고 지나간다 | 위와 같이 `다시 해봐요` 뒤 같은 간식 안내를 다시 한다 |
| 2단계(10번)에서 느린 당(`크래커` 또는 `사과`), `계속 달리기`, `먹을 게 없어요`, `어른에게 알리기` 중 하나 | 패널 제목에 `다시 해봐요`가 1초 보인 뒤 같은 설명 창 `빠른 당을 골라요`가 다시 뜬다. 혈당 숫자는 바뀌지 않고 `도움이 필요해요!`는 나오지 않는다 |
| 3단계(11번)에서 `조금` 또는 `많이` | 위와 같이 `다시 해봐요` 뒤 `알맞은 양을 골라요`가 다시 뜬다 |
| 고혈당 알리기(15번)에서 `계속 달리기` | 패널 위쪽 큰 글자 `다시 해봐요`가 약 1.5초 보인 뒤 같은 설명 창이 다시 뜬다. `도움이 필요해요!`는 없다 |

#### 9.13.4 2형

| 순서 | 할 일 | 결과 |
| --- | --- | --- |
| 1 | 결과 화면 `그만하기` → `설정` → `2형` → `돌아가기` → 타이틀 `시작` | 유형을 바꿨으므로 2형 튜토리얼 판이 시작한다. 2형은 처음이라 `건너뛰기`가 없다 |
| 2 | 9.13.1절 2~6번과 같이 한다 | 왼쪽, 오른쪽, 점프, 슬라이드 안내가 같은 순서로 나오고 노란 띠·조작 잠금도 같다. 2형은 `측정기`가 없다 |
| 3 | 기다린다 | 음식 두 개와 빈 레인 하나인 음식 줄이 멈추고 `달리면서 먹을 음식을 골라요. 먹으면 혈당이 올라요`. 음식이 있는 두 레인에 노란 띠. ▶ 버튼을 누른다 → `3`, `2`, `1` 뒤 음식 하나를 먹는다(무엇이든 된다) |
| 4 | 기다린다 | 캐릭터와 다른 레인에 쉬는 곳. `여기로 가면 잠깐 쉴 수 있어요`. 쉬는 곳 레인에 노란 띠. ▶ 버튼을 누른다 → `3`, `2`, `1` 뒤 그 레인으로 들어가 3초 앉아 쉰다 |
| 5 | 기다린다 | 혈당 숫자가 빠르게 올라 `180` 이상인 채 약 4초가 지나면 `목말라요`가 보이고 멈춘 뒤 `목이 마르고 화장실에 가고 싶은 신호가 보이면 어른에게 알려요` |
| 6 | ▶ 버튼을 누른다 | `3`, `2`, `1` 뒤 달리다가 약 2초 뒤 멈추고 패널 위에 설명 창 `어른에게 알리기를 골라요` |
| 7 | ▶ 버튼을 누른다 → `어른에게 알리기` | `3`, `2`, `1` 뒤 다시 달린다 |
| 8 | 기다린다 | 혈당 숫자가 빠르게 내려가 `70` 아래인 채 약 4초가 지나면 `몸이 떨려요`가 보이고 멈춘 뒤 `몸이 떨리는 신호가 보이면 어른에게 알려요`. 6~7번과 같이 `어른에게 알리기`까지 한다. 어른이 주스를 건넨다 |
| 9 | 기다린다 | 마무리 설명 `이제 혼자 달려 봐요!`, 혈당 숫자 `120 mg/dL`. 화면을 누른 뒤 일반 주행(무작위 음식 줄·쉬는 곳·장애물) |
| 10 | 장애물에 부딪힌다 → `다시하기` | 결과 화면 `튜토리얼 끝!`. `다시하기`는 2형 일반 판이고 결과 화면에 점수가 나온다 |

2형 실패도 확인한다.

| 할 일 | 결과 |
| --- | --- |
| 음식 줄 안내(3번)에서 빈 레인으로 지나간다 | `다시 해봐요` 뒤 같은 음식 줄 안내를 다시 한다 |
| tell(6번)에서 `계속 달리기` 또는 `주스 마시기` | 패널 위쪽 큰 글자 `다시 해봐요` 뒤 같은 설명 창이 다시 뜬다. 주스를 골라도 혈당 숫자가 오르지 않는다 |

### 9.14 시나리오 L: 2구간 장면 조건 (2-B)
개발 설정(실제 수치 아님) 기준이다. 9.12절처럼 1구간 300m를 지난 뒤 본다. 1형 한 판, 2형 한 판.

1형:

| 순서 | 할 일 | 결과 |
| --- | --- | --- |
| 1 | 운동장에 들어간다(바닥 모래색) | 측정기 버튼 위에 `운동 전에 혈당 재 볼까?` 말풍선이 뜬다. 캐릭터는 계속 달린다 |
| 2 | 말풍선이 떠 있는 동안 측정기를 누른다 | 말풍선이 사라지고 `측정: … mg/dL`이 보인다 |
| 3 | 운동장을 달린다 | 혈당바가 1구간보다 조금 빨리 내려간다(개발 설정 달리기 감소 1 → 1.3) |
| 4 | 집에 들어간다(바닥 보라) | `자기 전에 혈당 재 볼까?` 말풍선이 뜬다. 이번에는 누르지 않는다 |
| 5 | 약 5초 기다린다 | 말풍선이 사라진다. 아무 일도 일어나지 않는다(불이익 없음) |
| 6 | 놀이터·나들이 | 말풍선이 뜨지 않는다 |

2형:

| 순서 | 할 일 | 결과 |
| --- | --- | --- |
| 1 | 운동장·집 | 말풍선이 뜨지 않는다 |
| 2 | 놀이터 | 쉬는 곳이 1구간보다 자주 나온다(8~12초 간격) |
| 3 | 나들이 | 음식 줄이 더 자주 나오고(2.5~4초 간격), 음식은 물·주스·탄산음료·치킨·피자·햄버거만 나온다(사과 없음) |

기록 파일(9.9절, 1형 판)에 `HabitCheck` 줄이 두 개 있다. 운동장 것은 `"outcome":"checked"`와 `reactionSec`, 집 것은 `"outcome":"missed"`다. 2번의 `MeterPressed` 줄에는 `"moment":"preExercise"`와 `"unnecessary":false`가 있다.

### 9.15 시나리오 M: 일시정지 메뉴와 탈락 장면
1형 한 판으로 본다.

| 순서 | 할 일 | 결과 |
| --- | --- | --- |
| 1 | Play, 타이틀에서 `시작하기` | 화면 오른쪽 위 구석에 배경 없는 `II`가 보인다. 혈당바·점수와 겹치지 않는다 |
| 2 | `II`를 누른다 | 화면이 어두워지고 `계속하기`, `그만하기`가 뜬다. 캐릭터·혈당바·점수가 멈춘다. `II` 버튼이 사라진다 |
| 3 | `계속하기` | 3-2-1이 지난 뒤 다시 달린다. 3-2-1 동안 스와이프해도 캐릭터가 움직이지 않는다 |
| 4 | 저혈당 신호가 와서 측정기를 눌러 2단계 패널이 뜬다 | `II` 버튼이 사라진다. 패널을 마치고 3-2-1이 끝나면 다시 보인다 |
| 5 | `II` → `그만하기` | 결과 화면 없이 타이틀로 간다 |
| 6 | 다시 `시작하기`, 장애물에 일부러 부딪힌다 | 세계가 멈추고 주황색 캡슐(어른)이 옆 레인 앞쪽에서 달려와 옆에 선다. `괜찮아? 어른이 왔어` 말풍선이 뜬다. 약 2.5초 뒤 결과 화면이 뜬다 |
| 7 | `다시하기`, 9.3절처럼 아무것도 하지 않고 탈락까지 기다린다 | 화면이 흔들리던 세기보다 약하게 계속 흔들리는 채로 어른이 오고 `힘들 땐 어른에게 알려 줘`가 뜬다. 흔들림은 결과 화면에서 멈춘다 |

앱에서 나갔다 돌아오면 메뉴가 떠 있는 것(바로 다시 달리지 않음)은 실기기에서 확인한다(roadmap 5.6절).

### 9.16 시나리오 N: 장애물 패턴
1형 한 판으로 본다. 처음 들어 있는 패턴은 쉬운 패턴(장애물 하나)뿐이라 예전과 비슷하게 보인다.

| 순서 | 할 일 | 결과 |
| --- | --- | --- |
| 1 | Play 전에 Console을 비우고(`Clear`) Play, `시작하기` | Console에 `패턴 묶음` 빨간 오류가 없다. 장애물이 한 줄에 하나씩 나온다 |
| 2 | 멈추고, Project 창에서 `TrackPatterns`를 선택해 `Patterns` 맨 아래 `+`. `+`는 맨 아래 패턴을 복사하므로 새 7번째 항목을 펼쳐 `Id`를 `wall`로, `Rows`의 `Element 0`의 `Left`·`Center`·`Right`를 모두 `Low`로, `Easy` 체크, `Weight` 3으로 고친다 | `Id`를 고치기 전에는 `id가 다른 패턴과 겹친다` 노란 경고가 뜨고, 다 고치면 경고가 없다 |
| 3 | Play, `시작하기` | 세 레인 모두 낮은 장애물인 줄이 자주 나온다. 점프로 넘는다 |
| 4 | 2번의 `wall` 줄에서 `Left`·`Center`·`Right`를 모두 `Block`으로 바꾼다 | Console에 `wall: 1번째 줄은 세 레인이 모두 레인 막이라…` 노란 경고가 뜬다 |
| 5 | Play | Console에 빨간 `패턴 묶음 … 쓰지 않는다` 오류가 뜨고 장애물이 하나씩 나온다 |
| 6 | 멈추고 `wall` 패턴을 `-`로 지운 뒤 Cmd+S | 경고가 없다. `TrackPatterns.asset`이 바뀌었으면 커밋하지 않고 되돌린다(확인용 변경이다) |
| 7 | 저혈당이 올 때까지 달린다 | 1단계(측정기 누르기) 동안 새로 나오는 장애물은 쉬운 패턴뿐이다(지금은 모두 쉬운 패턴이라 차이가 없다) |


### 9.17 시나리오 O: 3구간(복합 상황)
2구간 하루(운동장 → 놀이터 → 나들이 → 집, 740m)를 다 달리면 3구간이다([section3.md](section3.md)). 맵 색은 2구간과 같다. 개발 설정 기준이다.

| 순서 | 할 일 | 결과 |
| --- | --- | --- |
| 1 | 1형으로 1구간(300m)과 2구간 하루를 지나 집 끝까지 달린다 | 암전 뒤 다시 운동장 색. 여기서부터 3구간이다. 운동장에 들어갈 때 혈당 재기 말풍선이 다시 뜬다 |
| 2 | 3구간 운동장 | 혈당이 2구간 운동장처럼 빨리 내려가고, 급하강이 더 자주 온다 |
| 3 | 3구간 놀이터 | 트랙 간식이 드물게(10~14초) 나오고, 크래커·사과만 나온다 |
| 4 | 3구간 나들이 | 트랙 간식이 자주(3~4초) 나온다 |
| 4-1 | 3구간 운동장에서 저혈당이 오고 측정기를 누른다 | 절반쯤은 2단계 제목이 `가방에 빠른 당이 없어요. 어떻게 할까요?`이고 버튼은 느린 당 하나, `계속 달리기`, `어른에게 알리기`다. `어른에게 알리기`를 누르면 맞은 것으로 넘어가 3단계(양 고르기)가 뜨고, 다시 달리기 전 3-2-1 동안 `다음엔 빠른 당을 챙겨요`가 보인다 |
| 5 | 2형으로 다시 같은 거리까지 달린다 | 3구간 운동장에 음식 줄이 자주, 놀이터에 쉬는 곳과 음식 줄이 둘 다 자주, 나들이에 물·치킨·피자·햄버거 음식 줄이 자주 나온다 |
| 6 | 기록 파일(9.9절)을 연다 | `SectionEntered`가 `signal` → `condition` → `complex` 순서로 있고, 3구간 장면의 `SceneEntered`는 `dayIndex`가 1부터다 |

## 10. 자주 생기는 문제

| 증상 | 확인할 것 |
| --- | --- |
| Console에 `NullReferenceException`이 뜬다 | 5.3, 6.3, 7, 8절의 필드 중 비어 있는(`None`) 칸이 있다 |
| 버튼을 눌러도 반응이 없다 | `EventSystem`에 `Input System UI Input Module`이 붙어 있는지(3단계 2번) |
| 선택 패널이 전혀 안 나온다 | `HypoChoice` 오브젝트가 켜져 있는지(Inspector 이름 왼쪽 체크박스). 끄고 켜는 것은 `Root`만 한다 |
| 주행이 끝나도 결과 화면이 안 나온다 | `ResultScreen` 오브젝트가 켜져 있는지, `Bootstrapper`의 `Result Screen` 칸이 연결됐는지(6.5.2, 8절) |
| 결과 화면이 한쪽으로 치우치거나 `다시하기`가 잘린다 | `Box`의 Anchor가 가운데로 바뀌지 않았다(6.5.1절 3번). 칸 이름이 `Pos X`, `Width`인지 확인한다 |
| Console에 `Can't Generate Mesh, No Font Asset has been assigned.` 노란 경고 | Unity 에디터 자체 화면의 경고다. 게임과 관계없으니 무시한다 |
| 캐릭터나 트랙이 안 보인다 | `Player`, `Track`의 Position이 0, 0, 0인지(7절 3번), `Bootstrapper`의 `Player`, `Track` 칸이 연결됐는지 |
| 방향키를 눌러도 안 움직인다 | `Bootstrapper`의 `Input` 칸이 연결됐는지. Game 창을 한 번 클릭해 키 입력을 받게 한다 |
| 한글이 네모로 보인다 | Legacy Text가 아니라 TextMeshPro로 만든 것이다. Legacy로 다시 만든다 |
| 화면 가운데에 작은 `Button`이나 `New Text`가 보인다 | 실수로 하나 더 만든 오브젝트다. Hierarchy에서 `Canvas` 바로 아래의 `Button (Legacy)`, `Text (Legacy)`를 선택하고 Delete 키로 지운다 |
| 바꾼 값이 사라졌다 | Play 중에 바꿨다. 멈춘 상태에서 다시 바꾸고 Cmd+S |
| Console에 `설정을 불러오지 못했다`가 뜬다 | `Use Dev Config In Editor`가 체크되어 있는지 |
| 실행하면 아무 화면도 안 나오고 주행도 안 된다 | `Bootstrapper`의 `Title Screen`, `Type Select` 칸이 연결됐는지(8절) |
| 타이틀·유형 선택·설정 화면이 한 번 사라진 뒤 다시 안 나온다 | 화면 스크립트의 `Root` 칸에 스크립트가 붙은 오브젝트 자신을 넣었다. 자식 `Root`를 넣는다(6.6절) |
| 결과 화면에 `그만하기` 버튼이 없거나 눌러도 반응이 없다 | `ResultScreen`의 `Title Button` 칸이 비어 있다(6.5.4절). 비어 있어도 오류는 없지만 타이틀로 갈 길이 없다 |
| 2형을 골랐는데 `설정을 불러오지 못했다`가 뜬다 | `Bootstrapper`의 `Build Config Type2`와 `Use Dev Config In Editor` 칸. 오류 문구에 어느 유형인지 적혀 있다 |
| 튜토리얼 판에서 세계가 멈췄는데 설명 창이 안 보인다 | `Bootstrapper`의 `Tutorial Prompt` 칸, `TutorialPrompt` 오브젝트가 켜져 있는지, `Tutorial Prompt View`의 `Root` 칸에 `TutorialPrompt` 자신이 아니라 자식 `Root`가 들어 있는지(6.11절) |
| 실패했는데 `다시 해봐요`가 안 보이고 잠깐 멈췄다가 같은 안내가 다시 나온다 | `RetryText`가 `Root` 안에 들어가 있다. `TutorialPrompt` 바로 아래로 옮긴다(6.11.1절 7번) |
| 설명 창이 다른 화면(선택 패널 등) 뒤에 가려진다 | Hierarchy에서 `TutorialPrompt`가 `SleepTransition` 바로 위, 다른 화면보다 아래에 있는지(6.11.1절 3번) |
| 설명 창이 떠 있는데 뒤의 패널 버튼이 눌린다 | `TutorialPrompt > Root`의 `Image`에서 `Raycast Target`이 켜져 있는지 |
| 설명 창에서 ▶ 버튼을 눌러도 안 넘어간다 (화면 다른 곳은 원래 안 넘어간다) | `Tutorial Prompt View`의 `Next Button` 칸에 `Box > NextButton`이 들어 있는지. 설명 창이 뜬 뒤 0.5초 안의 터치는 무시하므로 잠깐 기다렸다 누른다 |
| 설명 창 글자가 안 보이거나 흐리다 | `Box` Image가 흰색 A `255`(불투명)인지, `MessageText`, `HintText`의 Color가 검정 A `255`인지(6.11.1절) |
| 튜토리얼에서 노란 띠가 안 보인다 | `Bootstrapper`의 `Lane Highlight` 칸이 연결됐는지(6.12절). Console에 `laneHighlight가 비어 있다` 경고가 뜬다 |
| 노란 띠가 레인에서 벗어나 엉뚱한 곳에 보인다 | `TutorialLaneHighlight`의 Position이 0, 0, 0이고 Rotation이 0, 0, 0인지, 다른 오브젝트의 자식이 아닌지(6.12절 2번) |
| 튜토리얼 안내 중 방향키·쓸기가 안 먹는다 | 정상일 수 있다. 안내 중에는 지금 배우는 방향만 된다(9.13절 첫머리). 일반 판에서도 안 되면 위의 `방향키를 눌러도 안 움직인다` 줄을 본다 |
| 튜토리얼에서 `측정기`가 흐리고 눌러도 반응이 없다 | 정상이다. 1형 측정기 안내(tutorial.md 안내 6번, 9.13.1절 8번 줄) 전까지 잠겨 있다 |
| Play하면 `tutorialStopDistance(...)는 트랙의 spawnAheadDistance(...)보다 작아야 한다.`가 뜨고 아무것도 안 된다 | `Bootstrapper`의 `Tutorial Stop Distance`를 `12`로 둔다(6.11.3절) |
| 일반 판을 해 보려는데 자꾸 튜토리얼이 나온다 | 유형을 고르거나 바꾼 뒤 첫 판은 튜토리얼이다. 안내를 끝까지 마치면 다음부터 나오지 않는다(9절 첫머리) |
