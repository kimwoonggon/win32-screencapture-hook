# Screen Capture

윈도우에서 원하는 모니터의 드래그 영역을 한 번 지정해 두고, 다른 프로그램을 클릭하고 있는 상태에서도 `F7` 키로 해당 좌표 영역을 바로 저장하는 WinForms 앱입니다.

## 실행

- 개발 실행: `dotnet run`
- 빌드 결과: `bin/Release/net10.0-windows/win-x64/publish/ScreenCapture.exe`

## 빌드 방법

- 요구 사항: Windows, .NET SDK 10 이상
- Debug 빌드: `dotnet build`
- Release 빌드: `dotnet build -c Release`
- 배포용 실행 파일 생성: `dotnet publish -c Release -r win-x64 --self-contained false`
- Publish 결과물: `bin/Release/net10.0-windows/win-x64/publish/`

WSL에서 실행 중이라면 `dotnet` 대신 아래처럼 윈도우 쪽 CLI를 호출해도 됩니다.

```bash
cmd.exe /c dotnet build -c Release
cmd.exe /c dotnet publish -c Release -r win-x64 --self-contained false
```

## 사용 방법

1. 앱을 실행합니다.
2. `캡처 모니터`에서 대상 모니터를 고릅니다. 듀얼 모니터 환경이면 두 번째 모니터를 선택하면 됩니다.
3. `저장 폴더`에서 이미지를 저장할 위치를 정합니다.
4. `영역 선택`을 눌러 해당 모니터에서 드래그로 캡처 영역을 지정합니다.
5. 이후에는 다른 프로그램을 활성화한 상태에서도 `F7` 키를 누르면, 처음 지정한 절대 좌표 영역이 PNG로 저장됩니다.

## 참고

- 캡처 영역은 창이 아니라 화면 좌표 기준으로 저장됩니다.
- 저장 폴더와 선택 영역은 `%LOCALAPPDATA%\\ScreenCapture\\settings.json`에 저장됩니다.
- `전역 F7 캡처 사용`을 끄면 `F7` 입력 시 캡처가 발생하지 않습니다.
