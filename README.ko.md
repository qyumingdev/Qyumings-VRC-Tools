# Qyuming's VRC Tools

[English](README.md) | [한국어](README.ko.md) | [日本語](README.ja.md)

Unity와 VRChat 아바타 작업 흐름을 위한 Qyuming의 툴 모음입니다.

리스트 페이지는 여기에서 열 수 있습니다: [Qyuming's VRC Tools](https://qyumingdev.github.io/Qyumings-VRC-Tools/).

## VCC 설치

리스트 페이지를 열고 **Add to VCC**를 누르세요:

```text
https://qyumingdev.github.io/Qyumings-VRC-Tools/
```

또는 **VRChat Creator Companion > Settings > Packages > Add Repository**에 아래 리스트 URL을 추가하세요:

```text
https://qyumingdev.github.io/Qyumings-VRC-Tools/index.json
```

그 다음 VCC에서 프로젝트를 열고 **Manage Project**를 선택한 뒤, 패키지 목록에서 **Apply BlendShape Mix as Basis**를 추가하세요.

## 패키지

### Apply BlendShape Mix as Basis

현재 `SkinnedMeshRenderer`의 BlendShape 조합을 새 메시의 기준 형태로 베이크하는 Unity 에디터 툴입니다.

## 사용법

1. **Tools > Apply BlendShape Mix as Basis**를 엽니다.
2. `SkinnedMeshRenderer`가 있는 대상 GameObject를 지정합니다.
3. 기준 형태로 굽고 싶은 표정 또는 상태가 되도록 대상 BlendShape weight를 설정합니다.
4. **Apply**를 누릅니다.

이 툴은 원본 메시 옆에 새 메시 에셋을 만들고, 대상 렌더러의 BlendShape weight를 `0`으로 초기화합니다.

델타 임계값이나 노이즈 제거 임계값을 조정해야 하는 경우 접기/펼치기 섹션 안의 고급 설정을 사용할 수 있습니다.

## 라이선스

MIT License입니다. [LICENSE](LICENSE)를 확인하세요.
