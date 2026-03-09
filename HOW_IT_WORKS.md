# Screen Capture Internal Flow

이 문서는 이 프로그램이 `영역 선택 -> 전역 F7 감지 -> 화면 캡처 -> PNG 저장`까지 어떻게 동작하는지 설명한다.

대상 코드:

- `Program.cs`
- `MainForm.cs`
- `GlobalKeyboardHook.cs`
- `RegionSelectionOverlay.cs`
- `ScreenCaptureService.cs`
- `SettingsStore.cs`

## 한 줄 요약

이 프로그램은 윈도우 전체에 대해 `WH_KEYBOARD_LL` 저수준 키보드 훅을 설치하고, 사용자가 한 번 지정한 절대 화면 좌표를 저장한 뒤, 어느 프로그램이 활성화되어 있든 `F7` 키가 눌리면 그 좌표 영역을 `CopyFromScreen`으로 읽어서 PNG로 저장한다.

## 큰 구조

```mermaid
flowchart TD
    A[Program.cs<br/>앱 시작] --> B[MainForm 생성]
    B --> C[GlobalKeyboardHook 설치]
    B --> D[설정 로드<br/>SettingsStore]
    B --> E[모니터 목록 표시]

    F[영역 선택 버튼] --> G[RegionSelectionOverlay 표시]
    G --> H[드래그로 사각형 선택]
    H --> I[절대 좌표 저장]

    J[사용자가 다른 프로그램 사용 중 F7 입력] --> K[Windows 저수준 키보드 훅 콜백]
    K --> L[F7 키인지 검사]
    L --> M[MainForm.CaptureSelectedArea]
    M --> N[ScreenCaptureService.Capture]
    N --> O[Bitmap.Save PNG]
    O --> P[선택한 폴더에 저장]
```

## 1. 프로그램 시작 시

시작점은 `Program.cs`다.

1. `Application.SetHighDpiMode(HighDpiMode.PerMonitorV2)`로 모니터별 DPI 좌표를 맞춘다.
2. `Application.Run(new MainForm())`으로 메인 폼을 띄운다.
3. `MainForm` 생성자에서:
   - `SettingsStore.Load()`로 저장 폴더, 캡처 좌표, 모니터 정보를 읽는다.
   - `new GlobalKeyboardHook()`으로 전역 키보드 훅을 설치한다.
   - 저장된 모니터/영역을 UI에 반영한다.

## 2. 영역 선택은 어떻게 저장되는가

`영역 선택` 버튼을 누르면 `MainForm.selectRegionButton_Click(...)`가 실행된다.

동작 순서:

1. 현재 선택된 모니터를 구한다.
2. 메인 창을 최소화한다.
3. 해당 모니터 위에 `RegionSelectionOverlay`를 전체화면, 최상위 창으로 띄운다.
4. 사용자가 마우스로 드래그한 영역을 받는다.
5. 오버레이 내부 좌표를 모니터 절대 좌표로 변환한다.
6. 그 좌표를 `CaptureAreaSettings`로 저장한다.
7. 설정 파일에 기록한다.

저장되는 값의 핵심은 이 네 개다.

- `X`
- `Y`
- `Width`
- `Height`

즉 나중에 캡처할 때는 "어떤 창이냐"가 아니라 "화면 전체에서 어느 좌표냐"만 본다.

## 3. 왜 다른 프로그램을 클릭하고 있어도 F7 키가 먹는가

핵심은 `GlobalKeyboardHook.cs`의 `SetWindowsHookEx(WH_KEYBOARD_LL, ...)` 호출이다.

이 호출은 윈도우의 저수준 키보드 훅 체인에 우리 프로그램의 콜백을 등록한다.

중요한 점:

- 이 방식은 메인 폼이 포커스를 가지고 있지 않아도 키 입력을 볼 수 있다.
- 그래서 크롬, 메모장, 이미지 뷰어, 다른 앱을 보고 있어도 `F7` 입력을 감지할 수 있다.
- 프로그램은 `F7` 단독 입력만 처리하고, `Ctrl`, `Alt`, `Win`이 눌린 경우는 무시한다.

## 4. "user dll이 들어가서 동작하나?"에 대한 정확한 답

짧게 말하면:

- `user32.dll`은 사용한다.
- 하지만 이 프로그램이 별도의 사용자 정의 DLL을 다른 프로세스에 주입하는 구조는 아니다.

왜냐하면 이 프로그램은 `WH_KEYBOARD_LL`을 쓰기 때문이다.

### 일반 훅과 저수준 훅의 차이

```mermaid
flowchart LR
    A[일반 Hook<br/>예: WH_KEYBOARD] --> B[대상 프로세스마다 Hook DLL 주입이 필요한 경우가 많음]
    C[저수준 Hook<br/>WH_KEYBOARD_LL] --> D[콜백이 훅을 설치한 프로세스 쪽에서 호출됨]
```

즉 이 프로그램은:

- `user32.dll`의 `SetWindowsHookEx`
- `user32.dll`의 `CallNextHookEx`
- `user32.dll`의 `UnhookWindowsHookEx`
- `user32.dll`의 `GetAsyncKeyState`
- `kernel32.dll`의 `GetModuleHandle`

를 호출하지만,

- "내가 만든 별도 네이티브 DLL을 모든 앱에 꽂아 넣는" 방식은 아니다.

이 점이 C# WinForms 앱에서 구현이 가능한 이유다.

## 4-1. kernel32.dll은 여기서 정확히 뭘 하나

이 프로젝트에서 `kernel32.dll`은 직접적으로는 `GetModuleHandle(...)` 호출에만 사용된다.

관련 코드는 `GlobalKeyboardHook.cs`에 있다.

개념 순서:

1. 현재 프로세스의 메인 모듈 이름을 구한다.
2. `kernel32.dll!GetModuleHandle(moduleName)`를 호출한다.
3. 윈도우가 현재 프로세스에 이미 로드한 그 모듈의 핸들(`HMODULE`)을 돌려준다.
4. 이 핸들을 `user32.dll!SetWindowsHookEx(...)`에 넘긴다.

즉 `kernel32.dll`의 역할은:

- "이 훅 콜백이 어느 모듈에 속해 있는가"를 나타내는 모듈 핸들을 주는 것

이지,

- 키보드 이벤트를 직접 보내는 것
- 키 눌림 신호를 직접 감지하는 것
- 훅 콜백을 직접 실행하는 것

은 아니다.

## 4-2. 그럼 OS로부터 F7 신호는 handle을 통해 들어오나

아니다. 아주 중요하게, 키 신호는 `module handle`을 통해 들어오지 않는다.

`module handle`은 등록 정보에 가깝다.

실제 흐름은 다음과 같다.

1. 우리 프로그램이 `SetWindowsHookEx(WH_KEYBOARD_LL, callback, hMod, 0)`를 호출한다.
2. 이때 핵심은:
   - `callback`: 우리가 등록한 함수 포인터
   - `hMod`: 그 함수가 속한 모듈 정보
3. 이후 사용자가 `F7`을 누르면 윈도우 입력 시스템이 키 이벤트를 만든다.
4. `user32.dll`이 관리하는 저수준 키보드 훅 체인이 그 이벤트를 받는다.
5. 그 체인 안에서 `user32.dll`이 우리가 등록한 `callback`을 호출한다.
6. 그때 전달되는 값이 `HookCallback(int code, IntPtr wParam, IntPtr lParam)`의 인자들이다.

즉, 키 신호가 들어오는 실제 진입점은 이것이다.

```text
Windows input stack
  -> user32 low-level keyboard hook chain
  -> our callback function pointer
```

핸들은 "누구의 콜백인지 식별하는 정보"에 가깝고, 실제 이벤트 전달 통로는 `user32.dll`이 관리하는 훅 호출 메커니즘이다.

## 4-3. 코드 기준으로 보면 어디서 받는가

실제로 F7 눌림을 받는 곳은 `GlobalKeyboardHook.HookCallback(...)`다.

이 함수는 아래 인자를 받는다.

- `code`: 훅 처리 가능 여부
- `wParam`: 키 다운/키 업 같은 메시지 종류
- `lParam`: 눌린 키의 상세 정보가 담긴 메모리 주소

이 프로젝트에서는:

1. `wParam`으로 `WM_KEYDOWN`, `WM_SYSKEYDOWN`, `WM_KEYUP`, `WM_SYSKEYUP`를 구분한다.
2. `Marshal.ReadInt32(lParam)`로 가상 키 코드를 읽는다.
3. 그 값이 `Keys.F7`인지 확인한다.
4. 맞으면 `HotkeyPressed` 이벤트를 올린다.

즉 "OS가 F7 눌림을 우리 앱에 알려주는 지점"은

- `GetModuleHandle(...)`가 아니라
- `SetWindowsHookEx(...)`로 등록해 둔 콜백 함수 `HookCallback(...)`

이다.

## 4-4. 왜 message loop도 중요하나

이 프로그램은 WinForms 앱이고 `Application.Run(new MainForm())`으로 메시지 루프를 돌린다.

저수준 훅 콜백 자체는 `user32.dll` 경로로 들어오지만, 앱이 정상적인 GUI 프로세스로 살아 있고 메시지 루프를 돌고 있어야 훅과 UI 갱신이 안정적으로 동작한다.

그래서 실제 동작은 다음처럼 보는 편이 맞다.

```mermaid
flowchart TD
    A[Application.Run<br/>메시지 루프 실행] --> B[GlobalKeyboardHook 생성]
    B --> C[kernel32.GetModuleHandle<br/>모듈 핸들 획득]
    C --> D[user32.SetWindowsHookEx<br/>저수준 키보드 훅 등록]
    E[사용자 F7 입력] --> F[Windows input stack]
    F --> G[user32 hook chain]
    G --> H[HookCallback 호출]
    H --> I[Keys.F7 검사]
    I --> J[HotkeyPressed event]
    J --> K[MainForm.BeginInvoke]
    K --> L[CaptureSelectedArea]
```

## 4-5. 프로그램 시작 후 callback은 언제 등록되나

callback 등록은 프로그램 시작 직후, `MainForm`을 만드는 과정에서 바로 일어난다.

순서는 다음과 같다.

1. `Program.Main()`에서 `Application.Run(new MainForm())` 실행
2. `MainForm` 생성자 진입
3. `new GlobalKeyboardHook()` 실행
4. `GlobalKeyboardHook` 생성자에서 `_hookProc = HookCallback`
5. 이어서 `_hookHandle = SetHook(_hookProc)` 실행
6. `SetHook(...)` 안에서 `SetWindowsHookEx(WH_KEYBOARD_LL, callback, hMod, 0)` 호출
7. 이 시점에 윈도우 훅 시스템에 callback 등록 완료
8. 그 다음 `MainForm` 생성자에서 `HotkeyPressed += KeyboardHook_HotkeyPressed`로 앱 내부 이벤트 수신자 연결

즉 두 가지 등록이 연속으로 일어난다.

- OS 레벨 callback 등록: `SetWindowsHookEx(...)`
- 앱 내부 이벤트 연결: `HotkeyPressed += ...`

## 4-6. 윈도우에서 HotkeyPressed까지 신호는 어떻게 들어오나

`HotkeyPressed`는 윈도우가 직접 보내는 신호가 아니다.

윈도우가 실제로 보내는 것은 "저수준 키보드 훅 callback 호출"이고, 우리 프로그램이 그 callback 안에서 `HotkeyPressed`라는 C# 이벤트를 다시 발생시키는 구조다.

실제 흐름은 이렇다.

1. 사용자가 `F7` 키를 누른다.
2. 키보드 입력이 윈도우 입력 스택으로 들어간다.
3. `user32.dll`이 저수준 키보드 훅 체인을 확인한다.
4. 우리 프로그램이 등록한 `HookCallback(int code, IntPtr wParam, IntPtr lParam)`을 호출한다.
5. 우리 코드가 `wParam`으로 `WM_KEYDOWN` 계열인지 확인한다.
6. 우리 코드가 `lParam`에서 가상 키 코드를 읽는다.
7. 그 값이 `Keys.F7`이면 `HotkeyPressed?.Invoke(this, EventArgs.Empty)` 실행
8. 이때 `MainForm.KeyboardHook_HotkeyPressed(...)`가 호출된다.
9. 여기서 `BeginInvoke(CaptureSelectedArea)`로 실제 캡처를 UI 스레드에 예약한다.

정리하면:

```text
Windows가 직접 주는 신호
  -> HookCallback(code, wParam, lParam)

우리 코드가 만들어서 올리는 신호
  -> HotkeyPressed
```

즉 `HotkeyPressed`는 "OS 신호 그 자체"가 아니라,
"OS callback을 받은 뒤 우리 앱이 내부에서 다시 만든 managed event"다.

## 4-7. 신호 전달 경로 다이어그램

```mermaid
sequenceDiagram
    participant P as Program/MainForm
    participant U32 as user32.dll
    participant H as HookCallback
    participant E as HotkeyPressed event
    participant M as MainForm handler
    participant UI as WinForms UI loop

    P->>U32: SetWindowsHookEx(WH_KEYBOARD_LL, HookCallback, hMod, 0)
    Note over U32: callback 등록
    U32->>H: F7 입력 시 HookCallback(code,wParam,lParam)
    H->>H: WM_KEYDOWN + Keys.F7 검사
    H->>E: HotkeyPressed?.Invoke(...)
    E->>M: KeyboardHook_HotkeyPressed(...)
    M->>UI: BeginInvoke(CaptureSelectedArea)
    UI->>M: CaptureSelectedArea 실행
    H-->>U32: CallNextHookEx(...)
```

## 4-8. HookCallback은 OS 코드인가, 우리 코드인가

이 부분이 가장 헷갈리기 쉬운데, 정확한 답은 다음과 같다.

- `HookCallback`은 윈도우 OS 내부 함수가 아니다.
- `HookCallback`은 우리 C# 프로그램 안에 정의된 함수다.
- 하지만 이 함수를 "언제 호출할지"는 윈도우가 결정한다.

즉 표현을 정확히 하면:

1. 우리가 `HookCallback`을 윈도우 훅 시스템에 등록한다.
2. 사용자가 `F7`을 누르면 윈도우가 키 이벤트를 감지한다.
3. `user32.dll`이 우리 callback을 호출한다.
4. 그 순간부터 실행되는 함수 본문은 우리 프로세스 안의 코드다.

그래서 아래 두 문장은 미묘하게 다르다.

- 부정확한 표현: "HookCallback은 윈도우에서 실행된다."
- 더 정확한 표현: "윈도우가 우리 프로세스의 HookCallback을 호출한다."

즉:

- 호출 시작 주체: 윈도우
- 실행되는 함수 본문: 우리 C# 코드
- 실행 위치: 우리 프로세스

이 프로젝트는 `WH_KEYBOARD_LL` 저수준 훅을 사용하므로, callback이 다른 애플리케이션 프로세스 안으로 주입되어 실행되는 구조가 아니다.

개념적으로 보면 다음과 같다.

```text
Windows/user32
  -> "키 입력이 들어왔으니 등록된 callback을 호출"
  -> HookCallback(...) 진입

우리 프로세스 내부
  -> HookCallback 본문 실행
  -> F7 검사
  -> HotkeyPressed 발생
  -> BeginInvoke로 캡처 예약
```

비유하면:

- 윈도우는 초인종을 누르는 쪽
- `HookCallback`은 우리 집 안의 응답 함수
- 초인종을 누르는 타이밍은 바깥에서 결정되지만,
- 실제로 반응하는 코드는 우리 집 안에서 실행된다.

## 5. F7 키를 누르면 OS에서 무슨 일이 일어나는가

아래는 개념도다. 실제 구현 세부는 윈도우 버전에 따라 내부적으로 달라질 수 있지만, 큰 흐름은 이렇다.

```mermaid
sequenceDiagram
    participant U as User
    participant K as Keyboard Device
    participant W as Windows Input Stack
    participant U32 as user32 low-level hook chain
    participant H as GlobalKeyboardHook
    participant F as MainForm
    participant C as ScreenCaptureService
    participant G as GDI/System.Drawing
    participant FS as File System

    U->>K: press F7
    K->>W: scan code / virtual key
    W->>U32: keyboard event reaches Win32 input path
    U32->>H: HookCallback(code, wParam, lParam)
    H->>H: keyCode == Keys.F7 인지 검사
    H->>H: Ctrl/Alt/Win 눌림 여부 검사
    H-->>U32: CallNextHookEx(...)
    H->>F: HotkeyPressed event 발생
    F->>F: BeginInvoke(CaptureSelectedArea)
    F->>C: Capture(savedRectangle)
    C->>G: Graphics.CopyFromScreen(...)
    G-->>C: Bitmap
    C-->>F: Bitmap 반환
    F->>FS: bitmap.Save(path, PNG)
    FS-->>F: 저장 완료
```

## 6. 키 이벤트는 코드에서 어떻게 처리되는가

`GlobalKeyboardHook` 내부 흐름:

1. `SetWindowsHookEx(WhKeyboardLl, callback, moduleHandle, 0)`
2. 사용자가 키를 누르면 `HookCallback(...)` 호출
3. `Marshal.ReadInt32(lParam)`로 가상 키 코드 읽음
4. `Keys.F7`인지 확인
5. 중복 저장 방지를 위해 `_captureKeyDown`으로 한 번만 처리
6. `Ctrl`, `Alt`, `Win`이 눌린 상태면 무시
7. 조건이 맞으면 `HotkeyPressed` 이벤트 발생
8. 마지막에 `CallNextHookEx(...)`로 다음 훅/대상에게 이벤트 전달

즉 이 프로그램은 `F7`을 "가로채서 없애는" 구조가 아니다.  
현재 구현은 감지만 하고, 원래 키 입력도 그대로 흘려보낸다.

## 7. 캡처는 어떻게 되는가

`MainForm.CaptureSelectedArea()`가 실제 저장 작업을 한다.

순서:

1. 저장된 사각형 좌표를 읽는다.
2. `ScreenCaptureService.Capture(bounds)` 호출
3. `Bitmap`을 만든다.
4. `Graphics.FromImage(bitmap)`으로 그림 컨텍스트를 만든다.
5. `graphics.CopyFromScreen(bounds.Location, Point.Empty, bounds.Size)`로 화면 픽셀을 복사한다.
6. 파일명을 `capture_yyyyMMdd_HHmmss_fff.png` 형식으로 만든다.
7. `bitmap.Save(outputPath, ImageFormat.Png)`로 저장한다.

## 8. CopyFromScreen은 내부적으로 뭘 쓰나

애플리케이션 코드에서 직접 `BitBlt`를 호출하지는 않지만, `System.Drawing`의 `Graphics.CopyFromScreen(...)`은 윈도우의 GDI 화면 복사 경로를 사용해 비슷한 역할을 수행한다.

개념적으로는 다음과 같다.

```text
Desktop / Monitor Surface
  -> GDI copy operation
  -> process memory bitmap
  -> PNG encoder
  -> file on disk
```

즉 "화면에 현재 보이는 픽셀"을 복사해서 파일로 만드는 구조다.

## 9. 설정은 어디에 저장되는가

`SettingsStore.cs`는 JSON 파일로 설정을 저장한다.

경로:

```text
%LOCALAPPDATA%\ScreenCapture\settings.json
```

여기에는 대략 아래 정보가 저장된다.

- 저장 폴더 경로
- 선택한 모니터 이름
- 캡처 영역 절대 좌표
- 전역 F7 캡처 활성화 여부

## 10. DLL / API 매핑 표

| 레이어 | 실제 호출 | 역할 |
| --- | --- | --- |
| .NET WinForms | `Application.Run` | 메시지 루프와 UI 실행 |
| `GlobalKeyboardHook.cs` | `user32.dll!SetWindowsHookEx` | 저수준 키보드 훅 설치 |
| `GlobalKeyboardHook.cs` | `user32.dll!CallNextHookEx` | 다음 훅/입력 처리로 전달 |
| `GlobalKeyboardHook.cs` | `user32.dll!UnhookWindowsHookEx` | 종료 시 훅 제거 |
| `GlobalKeyboardHook.cs` | `user32.dll!GetAsyncKeyState` | 수정 키 상태 검사 |
| `GlobalKeyboardHook.cs` | `kernel32.dll!GetModuleHandle` | 현재 모듈 핸들 획득 |
| `ScreenCaptureService.cs` | `Graphics.CopyFromScreen` | 화면 픽셀 복사 |
| `Bitmap.Save` | GDI+ PNG 인코더 | 디스크에 PNG 저장 |

## 11. 왜 좌표 기반이라 다른 창이어도 캡처가 되는가

이 프로그램은 대상 프로그램의 내부 컨트롤이나 윈도우 핸들을 직접 다루지 않는다.

대신:

- 사용자가 고른 모니터
- 그 위에서 선택한 절대 좌표
- 현재 화면에 실제로 보이는 픽셀

만 사용한다.

그래서 다른 프로그램이 활성화되어 있어도 상관없다.

즉 논리는 다음과 같다.

```text
"현재 포커스가 어디인가?"  -> 중요하지 않음
"저장해 둔 화면 좌표가 어디인가?" -> 중요함
"그 좌표에 지금 보이는 픽셀이 무엇인가?" -> 저장 대상
```

## 12. 한계와 주의점

이 구조는 단순하고 빠르지만 몇 가지 한계가 있다.

1. `F7`을 누를 때마다 캡처가 발생하므로, 다른 프로그램의 기능키와 충돌할 수 있다.
2. 관리자 권한 앱, DRM 보호 콘텐츠, 일부 게임, exclusive fullscreen 환경에서는 캡처가 제한될 수 있다.
3. 모니터 DPI 배율이 다르면 좌표 문제가 생길 수 있어 `PerMonitorV2` DPI 설정이 중요하다.
4. 현재 방식은 "창 내용"이 아니라 "실제로 화면에 보이는 결과"를 저장한다.

## 13. 핵심 포인트만 다시 정리

```text
사용자 드래그 -> 절대 좌표 저장
사용자 F7 입력 -> user32 저수준 키보드 훅 콜백
이벤트 발생 -> MainForm 캡처 실행
CopyFromScreen -> Bitmap.Save(PNG)
```

이 프로그램의 본질은 다음 한 문장으로 정리된다.

> 윈도우 전역 키 입력을 `user32.dll` 훅으로 감지하고, 저장해 둔 화면 좌표를 `System.Drawing`으로 읽어서 파일로 저장하는 좌표 기반 스크린 캡처 도구다.
