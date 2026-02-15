# Changelog

## [1.1.1] - 2026-02-15
### Fixed
- 모든 파일/폴더에 .meta 파일 추가 (Unity immutable folder 경고 해결)

## [1.1.0] - 2026-02-14
### Fixed
- SelectableGroup.OnSelectedSlot(): 이미 선택된 슬롯에 중복 Select() 호출 제거 (무한 재귀 위험 해소)
- SelectableGroup.Initialize(): 불필요한 Clear() 호출 제거

### Changed
- MovableUI: 사용되지 않는 빈 Save()/Load() 메서드 제거

## [1.0.0] - 2026-02-14
### Added
- UIPanel: Base panel with Show/Hide/Toggle and Animator animation support
- MovableUI: Draggable panel with screen boundary clamping
- SelectableSlot<T>: Generic selectable slot with visual state management (sprite, text color, objects)
- SelectableGroup<T>: Group manager for SelectableSlot with single-selection enforcement
