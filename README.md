# Dijkstra Simulation (Unity)

Unity 환경에서 **다익스트라(Dijkstra) 최단 경로 탐색 알고리즘**의 단계별 동작 과정을 시각적으로 보여주는 시뮬레이션 프로젝트입니다.

---

## 주요 기능

- **다익스트라 알고리즘 단계별 시각화**
  - 시작 정점과 도착 정점을 기준으로 최단 거리 갱신, 방문 여부(`Visited`), 이전 정점(`Predecessor`) 추적 과정을 코루틴으로 순차 진행
  - 탐색 완료 후 최종 최단 경로 출력 및 재실행 지원
- **그래프·간선(`LineRenderer`) 시각화**
  - 정점 간 연결을 `LineRenderer`로 생성하고 탐색/완화 과정에 맞춰 간선 색상 변경
  - 간선 위치에 맞춰 가중치 숫자 라벨 표시
- **노드 및 UI 상태 동기화**
  - 각 노드의 `Distance`(`INF` 또는 최단 거리 값) 및 `Visited` 상태 텍스트 갱신
  - 정점 목록 및 탐색 상태 UI 업데이트

---

## 프로젝트 구조

```text
Assets/
├── Scripts/          # Graph, Dijkstra, GraphUIController, UIController 등 핵심 스크립트
├── Scenes/           # SimulationScene 등 메인 실행 씬
├── Materials/        # LineRenderer 및 UI용 머티리얼
└── Prefabs/          # 노드 및 UI 프리팹
```
<img width="1276" height="746" alt="image" src="https://github.com/user-attachments/assets/732e7e6c-01cc-47dd-ab38-e79833b51440" />
