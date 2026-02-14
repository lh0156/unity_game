# Pop Rush 정책 기반 TC (v1.0)

기준 문서:
- `PRODUCT_POLICY_KO.md`
- `PRODUCT_MANUAL_KO.md`

## A. 자동 TC (CI/배치)

| TC ID | 정책 항목 | 검증 내용 | 방법 | 합격 기준 |
|---|---|---|---|---|
| TC-A-001 | UI Safe Area | 플레이어 상/하단 가림 방지 | `PopRushQaCli.Run` | clamp top <= 0.90, bottom >= 0.10 |
| TC-A-002 | 오버레이 안정성 | EndOverlay 텍스트/버튼 겹침 금지 | `PopRushQaCli.Run` | EndTitle/Body/Meta/Buttons 간 최소 2px 여유 |
| TC-A-003 | 접근 가능한 전투 시작값 | 초반 과도 난이도 금지 | `PopRushQaCli.Run` | moveSpeed >= 5.1, attackCooldown <= 0.52, projectileDamage >= 19 |
| TC-A-004 | 패턴 다양성 | 전투 패턴 단조성 방지 | `PopRushQaCli.Run` | 패턴 샘플 120회(고정 시드)에서 고유 패턴 >= 6 |
| TC-A-005 | 엘리트 압박 상한 | 불합리 급등 방지 | `PopRushQaCli.Run` | pressure=1 샘플 12,000회(고정 시드)에서 elite ratio <= 0.08 |
| TC-A-006 | 선택권(Autonomy) | 전투 스타일 선택 UI 존재/순환 | `PopRushQaCli.Run` | `CombatStyleButton` 존재, 3개 스타일 순환 |
| TC-A-007 | 가격 투명성 | 확정형 가격 규칙 | `PopRushQaCli.Run` | 각 메타 업그레이드 비용이 레벨별 단조 증가 + 레벨당 최소 +50 |
| TC-A-008 | 유해 문구 금지 | FOMO/도박성 문구 방지 | `PopRushQaCli.Run` + 소스 스캔 | 금지 키워드 미포함 |

## B. 수동 TC (릴리즈 게이트)

| TC ID | 정책 항목 | 시나리오 | 합격 기준 |
|---|---|---|---|
| TC-M-001 | 코어루프 진입 속도 | 실행 후 첫 조작/반응까지 시간 측정 | 3초 이내 첫 상호작용 |
| TC-M-002 | 초반 좌절도 | 신규 감각으로 3런 플레이 | 첫 90초 내 즉사 과다 체감 없음 |
| TC-M-003 | 중반 몰입도 | 6~12분 구간 플레이 | 패턴 반복 피로가 즉시 누적되지 않음 |
| TC-M-004 | 런 종료 UX | EndOverlay/메타샵/재시작 | 2탭 이내 재시작, 클릭 누락/겹침 없음 |
| TC-M-005 | 장시간 피로도 | 20분 연속 플레이 | 시인성 저하/피로 급등 지점 기록 및 개선 가능 |

## 실행 명령

```bash
/Users/developseop/Desktop/life/unity-pop-rush-prototype/qa/run_policy_qa.sh
```

## 판정 규칙
- 자동 TC(A)는 전부 PASS여야 릴리즈 가능.
- 자동 TC(A)는 `3회 연속` PASS여야 릴리즈 가능(보수 게이트).
- 수동 TC(M)는 FAIL 항목에 대해 이슈 생성 후 수정/재검증.
