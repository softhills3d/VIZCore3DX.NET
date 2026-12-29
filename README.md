# VIZCore3DX.NET

VIZCore3DX.NET 라이브러리를 활용한 Windows Forms 예제 프로젝트 모음입니다.

## 요구 사항
- .NET Framework 4.8
- VIZCore3DX.NET 라이브러리 — **기준 버전 1.5.26.928** (각 예제 표의 `API version` 열이 그 예제를 마지막으로 빌드·확인한 라이브러리 버전입니다. 그보다 낮은 버전에서는 일부 API 가 없어 빌드되지 않을 수 있으니, 예제 버전 이상의 라이브러리를 사용하세요.)

## 샘플 모델
- `SampleModels\Gearbox.vizx` — 2단 기어 감속기. 축·기어·키에 속성(Type·Teeth·Mate 등)이 들어 있어 **Mechanism.Drive**·**Scenario.GearboxMaintenance** 예제가 사용합니다. 예제를 빌드하면 exe 옆에 복사되고 [모델 열기]가 바로 엽니다.
| **VIZCore3DX.NET.Mechanism.Monitoring** | 설비 값을 받아 맞물린 부품의 자세를 화면에 반영하는 관제 예제 (시각·조인트별 값 표를 타이머로 `SetValues` 에 넣고, 사용자 끌기는 꺼 둠 — 실제 데이터가 오면 표 대신 받은 값을 넣음) | 1.7.26.1125 |
- 그 밖의 예제는 [모델 열기]로 가지고 계신 모델을 열어 사용합니다.

## WinForms 예제 프로젝트
### 기본 / 뷰어
| 프로젝트 | 설명 | API version |
|---|---|---|
| **VIZCore3DX.NET.App** | VIZCore3DX.NET의 기본 뷰어 동작을 확인하는 예제 | 1.5.26.928 |
| **VIZCore3DX.NET.Demo** | VIZCore3DX.NET의 다양한 기능을 데모 형태로 시연하는 예제 | 1.5.26.928 |
| **VIZCore3DX.NET.DemoLauncher** | 예제 목록을 카테고리별로 보여주고 실행하는 런처 | DLL 미사용 |
| **VIZCore3DX.NET.ToolbarHide** | VIZCore3DX.NET 뷰어의 툴바 항목을 표시하거나 숨기는 예제 | 1.5.26.928 |
| **VIZCore3DX.NET.Frame** | Tribon / AM Frame 파일을 열거나 Frame을 생성·가져오기·내보내기하고, 축별 프레임 라인 목록과 XY / YZ / ZX 평면 표시, 프레임 라인 색상을 설정하는 예제 | 1.5.26.928 |
| **VIZCore3DX.NET.Recording** | 3D 뷰 화면을 녹화하여 동영상으로 저장하는 예제 (FFMpeg 필요) | 1.1.25.609 |
| **VIZCore3DX.NET.RenderScale** | 3D 뷰의 렌더 스케일을 조정하여 렌더링 품질과 성능을 비교하는 예제 | 1.5.26.928 |
| **VIZCore3DX.NET.RibbonEx** | DevExpress Ribbon 메뉴로 VIZCore3DX.NET 기능을 구성하는 예제 (DevExpress 26.1.5 필요) | 1.5.26.928 |
| **VIZCore3DX.NET.RibbonCustomization** | 리본 탭·그룹·기능을 사용자 정의 탭으로 재구성하고, 순서 변경, 빠른 실행 도구 모음 및 사용자 정의 버튼 추가를 관리하는 예제 | 1.5.26.928 |
| **VIZCore3DX.NET.CustomUI** | 툴바에 사용자 버튼(텍스트·아이콘·토글)을 추가하고, 모델 트리·속성 패널에 사용자 UserControl 탭을 부착·정렬·숨기고, 패널을 왼쪽·오른쪽에 배치하는 예제 (리본 재구성은 RibbonCustomization 참고) | 1.6.26.1118 |
| **VIZCore3DX.NET.Settings** | SettingManager 로 뷰어 설정을 읽고, 화면에서 편집해 적용하고, 파일로 저장·불러오는 예제 | 1.6.26.1118 |

### 모델 구조 / 속성
| 프로젝트 | 설명 | API version |
|---|---|---|
| **VIZCore3DX.NET.Structure** | 모델을 로드하지 않은 상태에서 파일 구조와 선택한 노드의 속성 정보를 조회하는 예제 | 1.5.26.928 |
| **VIZCore3DX.NET.CustomModelTree** | 모델의 노드 구조를 사용자 정의 트리 형태로 조회하고 관리하는 예제 | 1.5.26.928 |
| **VIZCore3DX.NET.NodeDetail** | 선택한 노드의 색상, 투명도, 이동, 회전, UDA 및 형상 정보를 조회하는 예제 | 1.5.26.928 |
| **VIZCore3DX.NET.NodeVisibleChanged** | 모델 노드의 가시성 변경을 감지하고 관련 이벤트를 처리하는 예제 | 1.5.26.928 |
| **VIZCore3DX.NET.GeometryProperty** | 모델의 Surface Area, Volume, Center of Volume 및 Geometry 등 기하학 속성과 메시 집계, 동일 형상 통계, 지표 순위, 축 방향 분포를 조회하고, 기본 특성 로드 결과를 노드별로 확인하는 예제 | 1.5.26.928 |
| **VIZCore3DX.NET.MeshCount** | 모델의 노드별 메시 개수와 형상 정보를 조회하는 예제 | 1.5.26.928 |
| **VIZCore3DX.NET.UDA** | 선택 객체의 사용자 정의 속성 조회, 전체 속성 트리·값 분포 조회 및 속성 내보내기(CSV / JSON / XML) 예제 | 1.5.26.928 |
| **VIZCore3DX.NET.ImportAttribute** | 외부 속성 파일을 불러와 각 모델 노드에 속성 정보를 연결하는 예제 | 1.5.26.928 |
| **VIZCore3DX.NET.SplitObjects** | 모델 객체를 조건에 따라 분리하고 개별 객체로 관리하는 예제 | 1.5.26.928 |
| **VIZCore3DX.NET.FileQuery** | 파일을 열지 않고 정보·바운딩 박스를 조회하고 지정한 공간 영역에 겹치는 파일과 노드를 검색하는 예제 | 1.6.26.1118 |
| **VIZCore3DX.NET.BulkNodes** | 대량 노드를 (EntityID, Index) 항목 목록으로 조회·색상·이동·표시 적용하며 노드 목록 방식과 시간을 비교하는 예제 | 1.6.26.1118 |

### PMI
| 프로젝트 | 설명 | API version |
|---|---|---|
| **VIZCore3DX.NET.PMI** | PMI 항목, 요소, Category, Type, PMI View 및 노드별 PMI를 조회하고 표시 상태를 관리하는 예제 | 1.5.26.928 |

### 카메라 / 뷰
| 프로젝트 | 설명 | API version |
|---|---|---|
| **VIZCore3DX.NET.Camera.CCTV** | CCTV 카메라 위치를 설정하고 자동으로 회전시키는 예제 (이름으로 찾은 CCTV 노드 등록·CCTV 뒤쪽 부재 숨김으로 물러나서 설치 위치 확인) | 1.7.26.1228 |
| **VIZCore3DX.NET.Camera.CCTV.V2** | Camera.CCTV 의 CCTV 위치 등록·회전·화각·방향 표시를 옵저버로 구현하고, 이름·속성으로 찾은 CCTV 노드 일괄 등록과 벽에 가려져도 보이는 위치 표식을 더한 예제 (시점 종료 시 화면 자동 복원·시점 중 3인칭 미니뷰·JSON 저장/불러오기) | 1.7.26.1214 |
| **VIZCore3DX.NET.CameraControl** | 카메라 위치, 시점, 확대 및 축소를 제어하고 FOV·투영 방식을 포함해 카메라를 백업 / 복원하는 예제 | 1.5.26.928 |
| **VIZCore3DX.NET.CameraDataSaver** | 3D 모델의 카메라 데이터를 저장하고 로드하여 동일한 뷰를 재현하는 예제 | 1.5.26.928 |
| **VIZCore3DX.NET.MiniView** | 선택하거나 지정한 객체를 SDK 기본 미니뷰 대화상자 또는 사용자 정의 대화상자에서 조회하는 예제 | 1.5.26.928 |
| **VIZCore3DX.NET.ChildView** | View에서 선택한 파트를 별도의 팝업 창(Child View)에 표시하고, 화면 분할(Sub View) 구성과 초기화 모드를 설정하는 예제 | 1.5.26.928 |
| **VIZCore3DX.NET.UserView** | 사용자가 지정한 카메라 뷰를 저장하고 다시 불러오는 예제 | 1.5.26.928 |
| **VIZCore3DX.NET.FocusModes** | 선택한 노드를 X-Ray · 플라스틱 · 반투명 모드로 전환해 강조하고, 강조 색·대상 형식·X-Ray 투명도·엣지 표시를 설정하는 예제 (한 번에 한 모드만 켜짐) | 1.5.26.928 |
| **VIZCore3DX.NET.Environment** | 하늘·지면 프리셋, 바닥 격자·수면·접지 그림자, 사용자 지면 텍스처·하늘 파노라마 이미지로 환경 렌더링을 설정하는 예제 (속성 패널의 환경 탭과 같은 값) | 1.5.26.928 |
| **VIZCore3DX.NET.PreSelect** | 마우스 오버 시 노드를 미리 강조하는 사전 선택의 외곽선 색·지연 시간·이름 표시를 설정하고, 강조·해제·그룹 변경 이벤트와 잠금·선택 전환을 다루는 예제 | 1.5.26.928 |

### 검색 / 선택
| 프로젝트 | 설명 | API version |
|---|---|---|
| **VIZCore3DX.NET.Search** | 키워드·정규식으로 노드를 검색하고 검색 조건을 Search Set으로 저장·실행하는 예제 | 1.5.26.928 |
| **VIZCore3DX.NET.SearchSpace** | 지정한 공간 범위에 포함된 모델 객체를 검색하고 조회하는 예제 | 1.5.26.928 |
| **VIZCore3DX.NET.SelectByBox_IncludeAssembly** | 박스 선택으로 Part를 선택하고 상위 Assembly까지 포함하여 선택하는 예제 | 1.5.26.928 |
| **VIZCore3DX.NET.SelectParentAssembly** | 3D 형상을 선택하여 해당 객체의 상위 Assembly 노드를 조회하고 선택하는 예제 | 1.5.26.928 |
| **VIZCore3DX.NET.BoxSpaceObjects** | 3D 공간을 특정 구역으로 구분하고 구역에 포함된 객체를 조회하는 예제 | 1.5.26.928 |
| **VIZCore3DX.NET.SelectionBox** | Selection Box를 생성, 삭제, 이동, 크기 변경, 분할, 병합, 그룹화, 집중 모드 및 JSON 저장·복원하고 내부 객체를 조회하는 예제 | 1.5.26.928 |
| **VIZCore3DX.NET.LockedSelect** | 잠긴 객체의 선택 가능 여부와 표시 상태를 확인하고, 뷰 / 모델 트리 변경과 목록을 동기화하여 관리하는 예제 | 1.5.26.928 |
| **VIZCore3DX.NET.NodeLock** | 노드 잠금 기능을 켜고 모델 Node의 잠금 상태를 설정, 해제하고 잠금 여부를 확인하는 예제 (끄면 모든 잠금 해제) | 1.5.26.928 |
| **VIZCore3DX.NET.SearchSet** | 이름 검색(빠른 검색·정규식)과 조건을 저장한 검색 세트를 실행, 저장, 내보내기하는 예제 | 1.5.26.928 |
| **VIZCore3DX.NET.PickAndScreen** | 화면 지점 아래의 개체 조회(순환 선택), 광선 충돌 조회, 화면 영역으로 노드를 조회하는 예제 | 1.5.26.928 |

### 공간 / 생성
| 프로젝트 | 설명 | API version |
|---|---|---|
| **VIZCore3DX.NET.Zone** | 다면체 공간(Zone)을 모델 분할·선택 노드·선택 상자로 생성하고, 합집합·차집합, 색·표시, 겹침 검사, 공간 안 개체 선택·단독 표시, JSON 저장·불러오기를 하는 예제 (뷰 클릭 선택 동기·경계면 끌기 포함) | 1.5.26.928 |

### 그룹 / 색상
| 프로젝트 | 설명 | API version |
|---|---|---|
| **VIZCore3DX.NET.Group** | 선택한 객체를 그룹으로 생성하고 조회 및 관리하는 예제 | 1.5.26.928 |
| **VIZCore3DX.NET.Painting** | 선택한 모델 노드의 색상을 변경하고 적용 결과를 확인하는 예제 | 1.5.26.928 |

### 효과 / 메시지
| 프로젝트 | 설명 | API version |
|---|---|---|
| **VIZCore3DX.NET.Effect** | 모델에 Effect를 생성하고 조회, 표시, 숨김 및 삭제 등 효과 상태를 관리하는 예제 | 1.5.26.928 |
| **VIZCore3DX.NET.MessageDashboard** | 3D 뷰에 Message Dashboard를 생성하고 표시, 숨김, 삭제 및 속성을 관리하는 예제 | 1.5.26.928 |

### 노트 / 리뷰
| 프로젝트 | 설명 | API version |
|---|---|---|
| **VIZCore3DX.NET.Note** | 2D, 3D 및 표면 노트를 생성하고 관리하는 예제 | 1.5.26.928 |
| **VIZCore3DX.NET.Note.V2** | 3D 공간에 다양한 유형의 노트를 추가하고 대상점 이동, CSV·JSON 저장 등 상태를 관리하는 예제 | 1.5.26.928 |
| **VIZCore3DX.NET.NoteTransform** | 노트의 위치, 회전 및 크기 변환을 수행하고 결과를 확인하는 예제 | 1.5.26.928 |
| **VIZCore3DX.NET.MeetingNotes** | 3D 모델에 회의용 노트와 주석을 추가하고 관리하는 예제 | 1.5.26.928 |
| **VIZCore3DX.NET.DecalAnnotation** | 모델 표면에 Text / Image / Arrow Decal을 추가하고 위치, 방향, 화살표 스타일과 Decal별 표시 여부를 조정하는 예제 | 1.5.26.928 |
| **VIZCore3DX.NET.Snapshot** | 스냅샷을 생성, 복원하고 JSON 파일로 내보내기/가져오기하는 예제 | 1.5.26.928 |
| **VIZCore3DX.NET.Sketch** | 2D 스케치(선, 도형, 텍스트 등)를 생성하고 스타일 설정, 삭제 및 카메라 고정 상태를 관리하는 예제 | 1.5.26.928 |
| **VIZCore3DX.NET.MarkupCategory** | 노트·측정·데칼·스냅샷·형상을 카테고리로 묶어 한꺼번에 보이기·숨기기·삭제하는 예제 | 1.6.26.1118 |

### 측정 / 단면
| 프로젝트 | 설명 | API version |
|---|---|---|
| **VIZCore3DX.NET.MeasureFrame** | 프레임 좌표계를 불러와 입력 위치에서 가장 가까운 프레임 라인까지의 X / Y / Z 거리 측정을 자동으로 생성하고, 측정 목록을 내보내는 예제 | 1.5.26.928 |
| **VIZCore3DX.NET.SectionAutoClip** | 선택한 객체의 경계 영역을 기준으로 단면을 자동 생성하는 예제 | 1.5.26.928 |
| **VIZCore3DX.NET.SectionBoxControl** | 섹션 박스를 추가, 표시, 숨기기, 크기 조정, 위치 이동하는 예제 | 1.5.26.928 |
| **VIZCore3DX.NET.SectionBoxSize** | 섹션 박스의 크기와 위치를 세밀하게 조정하고, 프레임 좌표(FR..)를 선택해 단면을 이동하는 예제 | 1.5.26.928 |
| **VIZCore3DX.NET.SectionMoveByOsnap** | Osnap으로 선택한 위치를 기준으로 단면의 위치를 이동하는 예제 | 1.5.26.928 |

### 간섭 검사 / 충돌
| 프로젝트 | 설명 | API version |
|---|---|---|
| **VIZCore3DX.NET.ClashTest** | 3D 모델의 간섭(Clash) 검사를 수행하고 결과(노드 ID 포함)를 확인하며 CSV / HTML 리포트로 내보내는 예제 (primitiveCrane.vizx를 열면 [시나리오 불러오기] 버튼이 활성화되어 바로 테스트 가능) | 1.5.26.928 |
| **VIZCore3DX.NET.ClashTest_MoveTest** | 3D 모델의 이동 간섭 검사(Clash Move Test)를 수행하고 결과를 확인하는 예제 (primitiveCrane.vizx를 열면 [시나리오] 버튼이 활성화되어 이동 간섭 시나리오 3종으로 바로 테스트 가능) | 1.5.26.928 |
| **VIZCore3DX.NET.ClashSweep** | 선택한 장비가 어느 방향으로 얼마나 빠질 수 있는지 검사하고 여러 장비를 일괄 판정하며 이동 간섭 검사로 넘기는 예제 | 1.6.26.1118 |

### 모델 비교 / 분석
| 프로젝트 | 설명 | API version |
|---|---|---|
| **VIZCore3DX.NET.ModelComparison** | 두 개의 3D 모델을 열어 구조, 위치, 형상 및 차이점을 비교하는 예제 | 1.5.26.928 |

### 시야 / 분석
| 프로젝트 | 설명 | API version |
|---|---|---|
| **VIZCore3DX.NET.SightAnalysis** | 지정한 위치와 시야 옵션으로 시야를 분석하고 보이는 개체·사각 개체·히트 지점을 확인하는 예제 (합집합·취소 포함) | 1.5.26.928 |
| **VIZCore3DX.NET.Observer** | 옵저버를 추가·목록 관리·카메라 이동하고 선택한 옵저버로 시야를 분석하며 JSON 으로 저장·불러오는 예제 | 1.5.26.928 |

### 애니메이션 / 시뮬레이션
| 프로젝트 | 설명 | API version |
|---|---|---|
| **VIZCore3DX.NET.Animation** | Animation API를 사용하여 크레인으로 탱크를 이동시키는 예제 (크레인 모델 파일 포함, PNG 프레임 시퀀스 / MP4 동영상 내보내기) | 1.5.26.928 |
| **VIZCore3DX.NET.Explode** | 모델의 어셈블리와 부품을 FLAT / HIERARCHICAL / 전체 계층 그룹으로 나누어 단계적으로 분해하여 표시하는 예제 | 1.5.26.928 |
| **VIZCore3DX.NET.GroupExplode** | 그룹 단위로 모델을 분해하고 Explode 상태를 제어하는 예제 | 1.5.26.928 |

### 변환 / 회전 / 이동
| 프로젝트 | 설명 | API version |
|---|---|---|
| **VIZCore3DX.NET.CustomAxisRotation** | Osnap 또는 직접 입력(X, Y, Z)으로 회전축을 지정하고, 시작~끝 각도만큼 모델을 회전시키는 예제 | 1.5.26.928 |
| **VIZCore3DX.NET.RotateModel** | 변환 행렬을 이용하여 모델의 위치와 회전을 변경하는 예제 | 1.5.26.928 |

### 메커니즘 / 구동
| 프로젝트 | 설명 | API version |
|---|---|---|
| **VIZCore3DX.NET.Mechanism.Drive** | 축(조인트)과 기어 연동을 정의하고, 값 지정·마우스로 잡아 돌리기·자동 구동으로 맞물린 부품을 함께 움직이는 예제 (모델 속성의 잇수·맞물림 상대로 연동 정의, 끌기 스냅, 축·현재 값 표시) | 1.7.26.1125 |

### 아바타 / 보행
| 프로젝트 | 설명 | API version |
|---|---|---|
| **VIZCore3DX.NET.AvatarPath** | 아바타가 선 자리를 경유점으로 모아 경로를 만들고, 그 경로를 따라 걷게 하는 예제 (화면 클릭으로 아바타 놓기·위치 다시 지정, 재생·일시정지·이어 걷기·처음으로, 카메라 따라가기, 경로 저장/열기, 벽·턱을 반영한 걷는 자리 미리 계산과 보정 경로로 바꾸기, 오를 수 있는 턱 높이·경사 설정) | 1.7.26.1228 |
| **VIZCore3DX.NET.AvatarPath2** | 타임라인에서 여러 아바타의 동작을 편집하고 재생하는 예제 (아바타마다 한 줄, 이동·대기 막대를 끌어 시각과 길이 조절, 막대마다 자세와 경유점 지정, 함께·차례로 이동, 간격을 두고 다른 아바타에 복사, 재생 위치 끌기, 벽·턱을 반영한 경로와 막힌 구간 통과, 경로 색, 타임라인 저장/열기) | 1.7.26.1228 |

### 형상 / 생성
| 프로젝트 | 설명 | API version |
|---|---|---|
| **VIZCore3DX.NET.ShapeControl** | Point, Line, Polyline, Circle, Mesh 등 다양한 Shape를 생성하고 카테고리, 표시, 선택, 이동 및 회전 상태와 히트맵 형상을 관리하는 예제 | 1.5.26.928 |
| **VIZCore3DX.NET.CatenaryShape** | 두 지점과 조건을 기준으로 Catenary 형상을 생성하고 확인하는 예제 | 1.5.26.928 |
| **VIZCore3DX.NET.Primitive** | Box, Cone, Cylinder, Hemisphere, Spheroid, Mesh, Torus 등 Primitive 형상과 메시 파일(STL / OBJ / PLY)을 추가하고 Osnap으로 생성 위치를 지정하는 예제 | 1.5.26.928 |
| **VIZCore3DX.NET.MultiPrimitive** | 여러 Primitive를 한 번에 생성하고 기준 위치, 개수 및 Interval을 설정하여 배치하는 예제 | 1.5.26.928 |

### 투영 / 2D
| 프로젝트 | 설명 | API version |
|---|---|---|
| **VIZCore3DX.NET.Projection2D** | 3D 모델의 외곽 형상을 2D로 투영하고 결과를 확인하는 예제 | 1.1.25.609 |

### 이미지 / 썸네일
| 프로젝트 | 설명 | API version |
|---|---|---|
| **VIZCore3DX.NET.Capture3D** | 3D 모델과 미니뷰를 함께 이미지로 캡처하는 예제 | 1.5.26.928 |
| **VIZCore3DX.NET.CaptureImage** | 3D 뷰 화면을 현재 / 8방향 자동 / 렌더 버퍼(오버레이 포함 선택)로 캡처하고 선택 삭제·저장하는 예제 (모델을 닫으면 목록 초기화) | 1.5.26.928 |
| **VIZCore3DX.NET.GenerateThumbnail** | 여러 모델 파일의 썸네일을 생성하고 목록에서 확인하는 예제 | 1.5.26.928 |

### 내보내기 / 변환
| 프로젝트 | 설명 | API version |
|---|---|---|
| **VIZCore3DX.NET.ExportNode** | 전체 모델 또는 선택 노드를 VIZX로 내보내고(노드별 개별 파일 저장 포함), 옵션을 지정해 OBJ로 내보내는 예제 (OBJ는 Model.EnableBody 필요) | 1.5.26.928 |
| **VIZCore3DX.NET.ExportOptions** | 전체·보이는·렌더링된·선택된 개체, 선택상자·단면상자 안의 개체를 VIZX / VIZ / STL / OBJ 로 내보내는 옵션 조합 예제 (STL·OBJ 는 Model.EnableBody 필요) | 1.5.26.928 |
| **VIZCore3DX.NET.ExportSTL** | 모델을 STL(ASCII / Binary) 파일로 내보내는 예제 (Model.EnableBody 필요) | 1.5.26.928 |
| **VIZCore3DX.NET.ExportNodeStatus** | 노드 표시 상태와 리뷰 객체(노트, 측정, 단면, 스냅샷, 데칼)를 파일로 내보내고 가져와 비교·적용하는 예제 | 1.5.26.928 |
| **VIZCore3DX.NET.VIZXtoVIZ** | 조회 중인 모델을 범위(전체·보이는 개체·화면에 그려진 개체·선택 개체)별로 VIZ 파일로 내보내고, VIZX 파일을 열지 않고 VIZ 파일로 변환하는 예제 | 1.5.26.928 |

### 프레임
| 프로젝트 | 설명 | API version |
|---|---|---|
| **VIZCore3DX.NET.FrameEditor** | Frame을 생성(모델 BoundBox 기준 균등 간격 라인)·가져오기·내보내기하고, 공간·여백·평면 색상, 축 옵션(문자·선 색상), 축별 프레임 라인(자동 등분·추가·삭제)을 편집하는 예제 | 1.5.26.928 |
| **VIZCore3DX.NET.FramePrefix** | 프레임 좌표를 기준으로 객체에 접두어 정보를 설정하는 예제 | 1.5.26.928 |

### 그리드 / 좌표
| 프로젝트 | 설명 | API version |
|---|---|---|
| **VIZCore3DX.NET.GridThreeD** | 모델을 그리드 단위로 분할하고 내보내기, 상세 보기 및 분해 표시를 수행하는 예제 | 1.5.26.928 |
| **VIZCore3DX.NET.GridThreeD.V2** | 특정 노드를 축 기준으로 회전하고 그리드 기반 공간을 분석하는 예제 | 1.5.26.928 |
| **VIZCore3DX.NET.MarineAxis** | 조선 좌표계(Marine Axis)의 표시 여부와 방향을 설정하고 확인하는 예제 | 1.5.26.928 |

### 객체 스냅
| 프로젝트 | 설명 | API version |
|---|---|---|
| **VIZCore3DX.NET.Osnap** | 모델의 면, 점, 선 및 원 형상을 스냅 방식으로 선택하고 위치와 형상 정보를 확인하는 예제 | 1.5.26.928 |
| **VIZCore3DX.NET.Osnap2DPoint** | 상단 고정 뷰에서 Osnap으로 선택한 점의 XY 좌표를 노트로 표시하는 예제 | 1.5.26.928 |

### 입력 / 조작
| 프로젝트 | 설명 | API version |
|---|---|---|
| **VIZCore3DX.NET.Input** | InputManager를 사용하여 조작 프리셋, 감도, 이동 속도, 입력 판정 및 사용자 설정을 비교하고 적용하는 예제 | 1.5.26.928 |

### 외부 연계 / 명령
| 프로젝트 | 설명 | API version |
|---|---|---|
| **VIZCore3DX.NET.Command.Console** | 명령 목록과 인자 형식을 조회하고 이름 + 인자 JSON 으로 명령을 실행하며 상태 요약을 확인하는 예제 | 1.6.26.1118 |
| **VIZCore3DX.NET.Command.Mcp** | AI 클라이언트가 MCP 로 보내는 요청을 명령으로 실행하는 예제 (로컬 HTTP 서버, 조회 명령만 공개 선택) | 1.6.26.1118 |
| **VIZCore3DX.NET.Command.WebSocket** | 웹 페이지가 WebSocket 으로 보내는 요청을 명령으로 실행하는 예제 (시험용 웹 페이지 포함) | 1.6.26.1118 |
| **VIZCore3DX.NET.Command.Chat** | AI(LLM)와 대화하며 AI 가 고른 명령을 실행하고 결과를 돌려주는 예제 (Claude / OpenAI 호환 공급자 교체) | 1.6.26.1118 |

### 시나리오
| 프로젝트 | 설명 | API version |
|---|---|---|
| **VIZCore3DX.NET.Scenario.LiveDrawing** | 3D 모델에서 만든 2D 도면을 3D 뷰와 같은 좌표의 지도로 쓰는 시나리오 예제 (단면·카메라 표식·닫힌 영역 면적·2D/3D 치수·도면 점으로 카메라 이동·DXF/SVG·리본 사용자 탭 조작부) | 1.7.26.1125 |
| **VIZCore3DX.NET.Scenario.WorkPermit** | 작업 허가(PTW)를 공간(Zone)으로 올려 인접·하부·연결 관계로 판정하는 시나리오 예제 (실제 판으로 닫은 다면체 구역·아래 방향 접촉·통로 분석·화기 반경·구역 안 인원·낙하물 통제·120명 대피·리본 사용자 탭 조작부) | 1.7.26.1125 |
| **VIZCore3DX.NET.Scenario.GearboxMaintenance** | 감속기 정비 순서를 인출 방향·탑재 경로·치수 검증까지 한 화면에서 따라가는 시나리오 예제 (기어열 회전·볼트 풀기 애니메이션·방향 스윕·전체 분해·이동 간섭 검사·단면·축간 거리와 최단거리 측정·리본 사용자 탭 조작부) | 1.7.26.1125 |
| **VIZCore3DX.NET.Scenario.ConstructionReview** | 철골 10층 건물의 시공 순서와 공종 간 간섭을 검토하는 시나리오 예제 (속성 기반 4D 시공 순서·공종별 색·층 단면·아바타 1인칭 보행·공정 현황·전체 간섭 검사와 교차선·상자 단면·Rev B 모델 비교와 재검사·리본 사용자 탭 조작부) | 1.7.26.1125 |
| **VIZCore3DX.NET.Scenario.Monitoring** | 기관실을 CCTV·레이더·가스 감지기로 감시하다가 누수와 출입 금지 구역 침입을 감지하고, 그 센서 화면을 확대한 뒤 작업자가 조치하는 시나리오 예제 (분할 화면 4개에 센서별 옵저버 시점·분할 화면 이펙트 표시·Zone 출입 감지·작업자 출동·리본 사용자 탭 조작부) | 1.7.26.1125 |
| **VIZCore3DX.NET.Scenario.Safety** | 작업 현장의 비상 대피·화기 작업 허가·낙하물과 추락을 Zone 출입 감지로 관제하는 시나리오 예제 (폭염 이상 징후·가스 누출 대피와 집결지 인원 집계·화기 작업 구역 무허가 출입과 퇴거·불티 화재 진화·낙하물·추락 구호·리본 사용자 탭 조작부) | 1.7.26.1125 |

#### 시나리오 예제 읽는 법
시나리오 예제는 시연용이라 코드 대부분이 장면 재생·카메라 연출입니다. SDK 사용은 아래 메서드부터 보면 되고, 각 `FrmMain.cs` 맨 위 주석에 같은 목록이 있습니다.

| 예제 | 먼저 볼 메서드 | 다른 모델에서 |
|---|---|---|
| LiveDrawing | `SceneSection`, `CutModel`, `Runner_Tick`, `SceneBlockDrawing`, `AddClosedArea`, `AddMeasure`, `SceneExport` | 그대로 동작 (블록 이름만 입력) |
| WorkPermit | `AddZone`, `DownwardGap`, `AnalyzePassageAsync`, `ZonesWithinHotWorkRadius`, `PlaceKeelWorkers`, `SceneDropZone` | 샘플 모델 전용 (구역 좌표 교체) |
| GearboxMaintenance | `AddUnscrewGroups`, `SceneSweep`, `CreateMountTest`, `CutAtShaftHeight`, `SceneVerify` | 이름·속성 교체 (`ScenarioScript.cs`) |
| ConstructionReview | `FindStages`, `BuildSequence`, `SceneClash`, `FocusPenetration`, `SceneRevB` | 이름·속성 교체 (같은 속성 필요) |
| Monitoring | `PlaceSensors`, `FirstSeeing`, `ShowSplit`, `CreateNoGo`, `Zone_OnZoneContentChanged` | 샘플 모델 전용 (센서 좌표·바닥 격자 교체) |
| Safety | `SceneDesignate`, `Zone_OnZoneContentChanged`, `RefreshHud`, `SceneGasLeak`, `Standable` | 샘플 모델 전용 (좌표·바닥 격자·노드 번호 교체) |
