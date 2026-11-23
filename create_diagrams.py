import os
import subprocess

os.makedirs('diagrams', exist_ok=True)

pumls = {}

# 1. USE CASE DIAGRAM
pumls['use_case_diagram.puml'] = """@startuml
skinparam dpi 220
skinparam defaultFontName Arial
skinparam defaultFontSize 11
skinparam packageStyle rectangle
skinparam shadowing false
skinparam actorStyle awesome

skinparam usecase {
    BackgroundColor #F0F4F8
    BorderColor #2B4C7E
    ArrowColor #2B4C7E
}
skinparam actor {
    BackgroundColor #E2E8F0
    BorderColor #1E293B
}

left to right direction

actor "Depo Yöneticisi" as DM
actor "Sipariş Toplama Personeli" as OP
actor "Araştırmacı / Sistem Kullanıcısı" as RS
actor "Sistem Yöneticisi" as SA

rectangle "RouteOpt Rota Optimizasyon Sistemi" {
    package "Depo ve Konum Yönetimi" {
        usecase "UC-001: Depo Yerleşimi\\nOluşturma ve Düzenleme" as UC001
        usecase "UC-002: Ürün ve Toplama\\nNoktası Tanımlama" as UC002
    }

    package "Sipariş ve Rota Yönetimi" {
        usecase "UC-003: Sipariş Oluşturma\\nve Yönetme" as UC003
        usecase "UC-004: Referans Rota\\nHesaplama (Başlangıç Sırası)" as UC004
        usecase "UC-005: Nearest Neighbor\\nRota Hesaplama" as UC005
        usecase "UC-006: 2-opt ile\\nRota İyileştirme" as UC006
        usecase "UC-007: Rota Sonuçlarını\\nKarşılaştırma" as UC007
        usecase "UC-008: Güzergâh\\nGörselleştirme (2D Harita)" as UC008
        usecase "UC-009: Rota Çıktısı Alma\\nve Toplama Listesi" as UC009
    }

    package "Deneysel Değerlendirme ve Kıyaslama" {
        usecase "UC-010: Toplu Deney\\nSenaryosu Çalıştırma" as UC010
        usecase "UC-011: Deney Sonuçlarını\\nDışa Aktarma (CSV/Excel)" as UC011
    }

    package "Sistem Yönetimi ve Güvenlik" {
        usecase "UC-012: Kullanıcı ve\\nRol/Yetki Yönetimi" as UC012
        usecase "UC-013: Sistem Parametrelerini\\nYapılandırma" as UC013
    }
}

DM --> UC001
DM --> UC002
DM --> UC003
DM --> UC007
DM --> UC008

OP --> UC008
OP --> UC009

RS --> UC004
RS --> UC005
RS --> UC006
RS --> UC007
RS --> UC010
RS --> UC011

SA --> UC012
SA --> UC013

UC006 ..> UC005 : <<extend>>
UC007 ..> UC004 : <<include>>
UC007 ..> UC005 : <<include>>
UC007 ..> UC006 : <<include>>
UC008 ..> UC007 : <<extend>>
UC009 ..> UC008 : <<extend>>
UC011 ..> UC010 : <<extend>>

@enduml"""

# 2. CLASS DIAGRAM
pumls['class_diagram.puml'] = """@startuml
skinparam dpi 220
skinparam defaultFontName Arial
skinparam defaultFontSize 10
skinparam classFontSize 10
skinparam shadowing false
skinparam classAttributeIconSize 0

skinparam class {
    BackgroundColor #FFFFFF
    BorderColor #2B4C7E
    ArrowColor #2B4C7E
}

abstract class BaseEntity {
    +Guid Id
    +DateTime CreatedAt
    +string CreatedBy
    +DateTime? UpdatedAt
    +string? UpdatedBy
}

package "Gerçekleştirilmiş Varlıklar (Implemented)" #F8FAFC {
    class Warehouse {
        +string Code
        +string Name
        +int RowCount
        +int ColumnCount
        +double Width
        +double Length
        +bool IsActive
    }

    class WarehouseCell {
        +int Row
        +int Column
        +WarehouseCellType CellType
        +double XCoordinate
        +double YCoordinate
        +bool IsAccessible
        +int? AisleNumber
    }

    class WarehouseTemplate {
        +string Code
        +string Name
        +int RowCount
        +int ColumnCount
        +double AisleWidth
        +double CellWidth
        +double CellLength
        +bool IsActive
    }

    class PickingLocation {
        +string LocationCode
        +string? Aisle
        +string? Rack
        +string? Shelf
        +string? Position
        +LocationSide Side
        +bool IsActive
    }

    class Product {
        +string Sku
        +string Name
        +string? Barcode
        +double Weight
        +double Volume
        +bool IsActive
    }
}

package "Tasarlanan ve Planlanan Varlıklar (Designed / Planned)" #FFFBEB {
    class Order <<Tasarım>> {
        +string OrderNumber
        +OrderStatus Status
        +int Priority
        +DateTime OrderDate
        +DateTime? PickingStartedAt
        +DateTime? PickingCompletedAt
        +string? Notes
    }

    class OrderLine <<Tasarım>> {
        +int Quantity
        +int InitialSequence
        +bool IsPicked
        +DateTime? PickedAt
    }

    class OptimizationRun <<Tasarım>> {
        +int RunNumber
        +DateTime ExecutedAt
        +OptimizationStatus Status
        +string AlgorithmVersion
        +string InputSnapshotJson
        +string? ParametersJson
    }

    class OptimizationResult <<Tasarım>> {
        +RoutingAlgorithmType AlgorithmType
        +double TotalDistance
        +double ExecutionTimeMs
        +string VisitSequenceJson
        +string RoutePathJson
        +bool IsFeasible
        +bool IsBestResult
        +double? ImprovementOverInitialPercentage
    }

    class ExperimentScenario <<Tasarım>> {
        +string Name
        +string? Description
        +int OrderCount
        +int ItemsPerOrder
        +int? Seed
        +string ParametersJson
        +bool IsActive
    }

    class ExperimentRun <<Tasarım>> {
        +int RunNumber
        +DateTime ExecutedAt
        +ExperimentRunStatus Status
        +double ExecutionDurationMs
        +string AlgorithmVersion
        +string InputSnapshotJson
    }

    class ExperimentResult <<Tasarım>> {
        +RoutingAlgorithmType AlgorithmType
        +double TotalDistance
        +double ExecutionTimeMs
        +double? ImprovementPercentage
        +string VisitSequenceJson
        +string RoutePathJson
    }
}

BaseEntity <|-- Warehouse
BaseEntity <|-- WarehouseCell
BaseEntity <|-- WarehouseTemplate
BaseEntity <|-- PickingLocation
BaseEntity <|-- Product
BaseEntity <|-- Order
BaseEntity <|-- OrderLine
BaseEntity <|-- OptimizationRun
BaseEntity <|-- OptimizationResult
BaseEntity <|-- ExperimentScenario
BaseEntity <|-- ExperimentRun
BaseEntity <|-- ExperimentResult

WarehouseTemplate "0..1" o-- "0..*" Warehouse : şablonundan üretir >
Warehouse "1" *-- "1..*" WarehouseCell : ızgara hücreleri >
Warehouse "1" o-- "0..*" PickingLocation : barındırır >
WarehouseCell "1" o-- "0..*" PickingLocation : fiziksel konumu >
Warehouse "1" o-- "0..*" Product : stok kalemleri >
PickingLocation "1" o-- "0..*" Product : sabit toplama adresi (1:N) >

Warehouse "1" o-- "0..*" Order : siparişleri >
Order "1" *-- "1..*" OrderLine : kalemleri >
Product "1" o-- "0..*" OrderLine : ürünü >
PickingLocation "1" o-- "0..*" OrderLine : toplama durağı >

Order "0..1" o-- "0..*" OptimizationRun : optimizasyon çalıştırması >
Warehouse "1" o-- "0..*" OptimizationRun : gerçekleştiği depo >
OptimizationRun "1" *-- "1..*" OptimizationResult : algoritma çıktıları >

Warehouse "0..1" o-- "0..*" ExperimentScenario : deney sahası >
WarehouseTemplate "0..1" o-- "0..*" ExperimentScenario : baz şablon >
ExperimentScenario "1" *-- "0..*" ExperimentRun : iterasyonları >
ExperimentRun "1" *-- "1..*" ExperimentResult : performans ölçümleri >

@enduml"""

# 3. ERD IMPLEMENTED
pumls['erd_implemented.puml'] = """@startuml
skinparam dpi 220
skinparam defaultFontName Arial
skinparam defaultFontSize 10
skinparam shadowing false
skinparam classAttributeIconSize 0

entity "WarehouseTemplates" as WT {
    * Id : uniqueidentifier <<PK>>
    --
    * Code : nvarchar(50) <<UQ>>
    * Name : nvarchar(150)
    Description : nvarchar(500)
    * RowCount : int
    * ColumnCount : int
    * AisleWidth : float
    * CellWidth : float
    * CellLength : float
    LayoutConfigJson : nvarchar(max)
    * IsActive : bit
    * CreatedAt : datetime2
}

entity "Warehouses" as WH {
    * Id : uniqueidentifier <<PK>>
    --
    WarehouseTemplateId : uniqueidentifier <<FK>>
    * Code : nvarchar(50) <<UQ>>
    * Name : nvarchar(150)
    Description : nvarchar(500)
    * RowCount : int
    * ColumnCount : int
    * Width : float
    * Length : float
    * IsActive : bit
    * CreatedAt : datetime2
}

entity "WarehouseCells" as WC {
    * Id : uniqueidentifier <<PK>>
    --
    * WarehouseId : uniqueidentifier <<FK>>
    * Row : int
    * Column : int
    * CellType : int
    * XCoordinate : float
    * YCoordinate : float
    * IsAccessible : bit
    AisleNumber : int
    * CreatedAt : datetime2
}

entity "PickingLocations" as PL {
    * Id : uniqueidentifier <<PK>>
    --
    * WarehouseId : uniqueidentifier <<FK>>
    * WarehouseCellId : uniqueidentifier <<FK>>
    * LocationCode : nvarchar(50) <<UQ>>
    Aisle : nvarchar(20)
    Rack : nvarchar(20)
    Shelf : nvarchar(20)
    Position : nvarchar(20)
    * Side : int
    * IsActive : bit
    * CreatedAt : datetime2
}

entity "Products" as PR {
    * Id : uniqueidentifier <<PK>>
    --
    * WarehouseId : uniqueidentifier <<FK>>
    * PickingLocationId : uniqueidentifier <<FK>>
    * Sku : nvarchar(50) <<UQ>>
    * Name : nvarchar(150)
    Barcode : nvarchar(50)
    Description : nvarchar(500)
    Category : nvarchar(100)
    * Weight : float
    * Volume : float
    * IsActive : bit
    * CreatedAt : datetime2
}

entity "AspNetUsers" as USR {
    * Id : uniqueidentifier <<PK>>
    --
    * UserName : nvarchar(256)
    * Email : nvarchar(256)
    FirstName : nvarchar(100)
    LastName : nvarchar(100)
    * IsActive : bit
}

entity "AspNetRoles" as ROL {
    * Id : uniqueidentifier <<PK>>
    --
    * Name : nvarchar(256)
    Description : nvarchar(250)
}

entity "AspNetUserRoles" as UR {
    * UserId : uniqueidentifier <<PK,FK>>
    * RoleId : uniqueidentifier <<PK,FK>>
}

WT |o..o{ WH : "TemplateId [SetNull]"
WH ||--|{ WC : "WarehouseId [Cascade]"
WH ||--o{ PL : "WarehouseId [Restrict]"
WC ||--o{ PL : "WarehouseCellId [Restrict]"
WH ||--o{ PR : "WarehouseId [Restrict]"
PL ||--o{ PR : "PickingLocationId [Restrict]"
USR ||--o{ UR : ""
ROL ||--o{ UR : ""

@enduml"""

# 4. ERD TARGET
pumls['erd_target.puml'] = """@startuml
skinparam dpi 220
skinparam defaultFontName Arial
skinparam defaultFontSize 9
skinparam shadowing false

entity "WarehouseTemplates" as WT {
    * Id : uniqueidentifier <<PK>>
    --
    * Code : nvarchar(50)
    * Name : nvarchar(150)
    * RowCount / ColumnCount : int
}

entity "Warehouses" as WH {
    * Id : uniqueidentifier <<PK>>
    --
    TemplateId : uniqueidentifier <<FK>>
    * Code / Name : nvarchar
    * RowCount / ColumnCount : int
    * Width / Length : float
}

entity "WarehouseCells" as WC {
    * Id : uniqueidentifier <<PK>>
    --
    * WarehouseId : uniqueidentifier <<FK>>
    * Row / Column : int
    * CellType / IsAccessible
}

entity "PickingLocations" as PL {
    * Id : uniqueidentifier <<PK>>
    --
    * WarehouseId : uniqueidentifier <<FK>>
    * WarehouseCellId : uniqueidentifier <<FK>>
    * LocationCode : nvarchar(50)
    * Side : int
}

entity "Products" as PR {
    * Id : uniqueidentifier <<PK>>
    --
    * WarehouseId : uniqueidentifier <<FK>>
    * PickingLocationId : uniqueidentifier <<FK>>
    * Sku / Name / Weight / Volume
}

entity "Orders" as ORD {
    * Id : uniqueidentifier <<PK>>
    --
    * WarehouseId : uniqueidentifier <<FK>>
    * OrderNumber : nvarchar(50)
    * Status : int
    * Priority : int
    * OrderDate : datetime2
}

entity "OrderLines" as ORL {
    * Id : uniqueidentifier <<PK>>
    --
    * OrderId : uniqueidentifier <<FK>>
    * ProductId : uniqueidentifier <<FK>>
    * PickingLocationId : uniqueidentifier <<FK>>
    * Quantity / InitialSequence : int
    * IsPicked : bit
}

entity "OptimizationRuns" as ORUN {
    * Id : uniqueidentifier <<PK>>
    --
    OrderId : uniqueidentifier <<FK>>
    * WarehouseId : uniqueidentifier <<FK>>
    * RunNumber / ExecutedAt
    * AlgorithmVersion / InputSnapshotJson
}

entity "OptimizationResults" as ORES {
    * Id : uniqueidentifier <<PK>>
    --
    * OptimizationRunId : uniqueidentifier <<FK>>
    * AlgorithmType : int
    * TotalDistance : float
    * ExecutionTimeMs : float
    * ImprovementPercentage : float
    * VisitSequenceJson / RoutePathJson
}

entity "ExperimentScenarios" as ESC {
    * Id : uniqueidentifier <<PK>>
    --
    WarehouseId / TemplateId : <<FK>>
    * Name : nvarchar(150)
    * OrderCount / ItemsPerOrder : int
    Seed : int
    * ParametersJson : nvarchar(max)
}

entity "ExperimentRuns" as ERUN {
    * Id : uniqueidentifier <<PK>>
    --
    * ScenarioId : uniqueidentifier <<FK>>
    * RunNumber : int
    * Status / ExecutionDurationMs
    * InputSnapshotJson : nvarchar(max)
}

entity "ExperimentResults" as ERES {
    * Id : uniqueidentifier <<PK>>
    --
    * ExperimentRunId : uniqueidentifier <<FK>>
    * AlgorithmType : int
    * TotalDistance / ExecutionTimeMs
    * ImprovementPercentage : float
}

WT |o..o{ WH : "[SetNull]"
WH ||--|{ WC : "[Cascade]"
WH ||--o{ PL : "[Restrict]"
WC ||--o{ PL : "[Restrict]"
WH ||--o{ PR : "[Restrict]"
PL ||--o{ PR : "[Restrict]"
WH ||--o{ ORD : "[Restrict]"
ORD ||--|{ ORL : "[Cascade]"
PR ||--o{ ORL : "[Restrict]"
PL ||--o{ ORL : "[Restrict]"
WH ||--o{ ORUN : "[Restrict]"
ORD |o..o{ ORUN : "[Restrict]"
ORUN ||--|{ ORES : "[Cascade]"
WH |o..o{ ESC : "[Restrict]"
WT |o..o{ ESC : "[SetNull]"
ESC ||--|{ ERUN : "[Restrict]"
ERUN ||--|{ ERES : "[Cascade]"

@enduml"""

# 5. LAYERED ARCHITECTURE
pumls['layered_architecture.puml'] = """@startuml
skinparam dpi 220
skinparam defaultFontName Arial
skinparam defaultFontSize 11
skinparam packageStyle rectangle
skinparam shadowing false

skinparam package {
    BackgroundColor #F8FAFC
    BorderColor #2B4C7E
}

package "Sunum Katmanı\\nRouteOpt.WebUI" as UI #EFF6FF {
    component "ASP.NET Core 10 MVC Controllers\\n(Warehouses, Layouts, PickingLocations, Products, Roles)" as Ctrls
    component "Razor Views ve Otika Light UI\\n(2D Izgara Editörü, Dashboard, Listeler)" as Views
    component "Özel Yetkilendirme Altyapısı\\n([HasPermission], PermissionPolicyProvider, ClaimsPrincipal)" as AuthUI
}

package "Uygulama Katmanı\\nRouteOpt.Application" as App #F0FDF4 {
    component "Servis Sözleşmeleri (Interfaces)\\n(IWarehouseService, IWarehouseLayoutService, IPickingLocationService, IProductService)" as Interfaces
    component "Veri Transfer Nesneleri (DTOs) ve Sonuç Deseni\\n(WarehouseDto, WarehouseLayoutDto, ServiceResult)" as DTOs
    component "Yetkilendirme Sözleşmesi ve Katalog\\n(PermissionCatalog, IPermissionEvaluator, Permissions)" as PermCat
    component "İş Mantığı ve Doğrulama Kuralları\\n(WarehouseAccessibilityValidator, Tekil Depot Doğrulaması)" as Validators
}

package "Çekirdek Etki Alanı Katmanı\\nRouteOpt.Domain" as Dom #FEF3C7 {
    component "Temel Varlıklar (Domain Entities)\\n(Warehouse, WarehouseCell, WarehouseTemplate, Product, PickingLocation, BaseEntity)" as Entities
    component "Gelecek Rota ve Deney Varlıkları (Designed)\\n(Order, OrderLine, OptimizationRun, OptimizationResult, ExperimentScenario...)" as FutureEnt
    component "Sabitler ve Tipler (Domain Enums)\\n(WarehouseCellType, LocationSide, OrderStatus, RoutingAlgorithmType)" as Enums
}

package "Kalıcılık Katmanı\\nRouteOpt.Persistence" as Pers #FDF2F8 {
    component "Veri Tabanı Bağlamı (RouteOptDbContext)\\n(EF Core 10.0, Fluent API Configurations)" as DbCtx
    component "Servis Gerçekleştirmeleri (EF Core Services)\\n(WarehouseService, WarehouseLayoutService, ProductService, PickingLocationService)" as Services
    component "Identity Güvenlik ve Tohumlama\\n(AppUser, AppRole, IdentitySeedData, Migration Yönetimi)" as Ident
    database "Microsoft SQL Server 2022\\nDeveloper Edition" as DB
}

package "Altyapı Katmanı (Infrastructure)\\nRouteOpt.Infrastructure" as Infra #F5F3FF {
    component "Graf Tabanlı En Kısa Yol Motoru (Tasarım)\\n(Dijkstra En Kısa Yol Hesaplayıcısı, Mesafe Matrisi)" as GraphEng
    component "Sezgisel Rota Optimizasyon Motoru (Tasarım)\\n(Nearest Neighbor Sezgiseli, 2-opt İyileştirme Motoru)" as OptEng
    component "Akademik Dışa Aktarma ve Raporlama (Tasarım)\\n(CSV / Excel Benchmark Exporter, SVG Rota Çizici)" as Exporters
}

UI --> App : "Çağırır (DTO / Interface)"
UI --> Pers : "Dependency Injection ve Startup"
Pers ..|> Interfaces : "İmplemente Eder"
Pers --> Dom : "Haritalar (Entities / Enums)"
Pers --> DB : "SQL / T-SQL Sorgulama"
App --> Dom : "Referans Alır"
Infra ..|> Interfaces : "Algoritma Servislerini Bağlar"
Infra --> Dom : "Graf Modelini Kullanır"

@enduml"""

# 6. SEQUENCE DIAGRAM A
pumls['sequence_diagram_a.puml'] = """@startuml
skinparam dpi 220
skinparam defaultFontName Arial
skinparam defaultFontSize 10
skinparam shadowing false

actor "Depo Yöneticisi\\n(İstemci Tarayıcı)" as Client
participant "WarehouseLayoutsController\\n(WebUI)" as Ctrl
participant "WarehouseLayoutService\\n(Persistence)" as Svc
participant "RouteOptDbContext\\n(EF Core)" as Db
database "SQL Server DB" as SQL

Client -> Ctrl : AJAX POST /WarehouseLayouts/Design\\n(SaveWarehouseLayoutDto - JSON)
activate Ctrl

Ctrl -> Ctrl : ModelState ve AntiForgery Doğrulaması

Ctrl -> Svc : SaveLayoutAsync(dto, cancellationToken)
activate Svc

Svc -> Db : Database.BeginTransactionAsync()
activate Db
Db -> SQL : BEGIN TRANSACTION
deactivate Db

Svc -> Db : Warehouses.FindAsync(warehouseId)
activate Db
Db --> Svc : warehouse (RowCount, ColumnCount)
deactivate Db

Svc -> Svc : Sınır Kontrolü (0 <= Row < RowCount, 0 <= Col < ColumnCount)
Svc -> Svc : Tekil Depot Kontrolü (DepotCount == 1 - BR-011)

Svc -> Db : PickingLocations.Where(WarehouseId == id).ToListAsync()
activate Db
Db --> Svc : activePickingLocations (Hücre Koruması)
deactivate Db

Svc -> Svc : Lokasyon Tanımlı Hücrelerin StorageRack Dışına\\nDeğiştirilmediğini Doğrula (PL-05 Koruması)

Svc -> Db : WarehouseCells.Where(WarehouseId == id).ToListAsync()
activate Db
Db --> Svc : existingCells
deactivate Db

loop Gelen hücre verilerini işle
    alt Mevcut hücre güncelleniyor
        Svc -> Svc : CellType, XCoordinate, YCoordinate, IsAccessible güncelle
    else Yeni hücre ekleniyor
        Svc -> Db : WarehouseCells.Add(newCell)
    end
end

Svc -> Db : Yetim kalan hücreleri sil (Remove)

Svc -> Db : SaveChangesAsync(cancellationToken)
activate Db
Db -> SQL : INSERT / UPDATE / DELETE SQL İfadeleri
SQL --> Db : Etkilenen Kayıt Sayısı
deactivate Db

Svc -> Db : transaction.CommitAsync()
activate Db
Db -> SQL : COMMIT TRANSACTION
deactivate Db

Svc --> Ctrl : ServiceResult.Success()
deactivate Svc

Ctrl --> Client : HTTP 200 OK (JSON: { success: true, message: "Başarıyla kaydedildi." })
deactivate Ctrl

@enduml"""

# 7. SEQUENCE DIAGRAM B
pumls['sequence_diagram_b.puml'] = """@startuml
skinparam dpi 220
skinparam defaultFontName Arial
skinparam defaultFontSize 10
skinparam shadowing false

actor "Sipariş Toplayıcı /\\nAraştırmacı" as Client
participant "RouteOptimizationController\\n(WebUI)" as Ctrl
participant "RoutingOptimizationService\\n(Infrastructure - Tasarım)" as OptSvc
participant "WarehouseGraphBuilder\\n(Infrastructure - Tasarım)" as GraphBld
participant "DijkstraRoutingEngine\\n(Infrastructure - Tasarım)" as Dijkstra
participant "NearestNeighborEngine\\n(Infrastructure - Tasarım)" as NNEng
participant "TwoOptImprovementEngine\\n(Infrastructure - Tasarım)" as TwoOpt
participant "RouteOptDbContext\\n(Persistence)" as Db
database "SQL Server DB" as SQL

Client -> Ctrl : POST /RouteOptimization/Calculate (OrderId)
activate Ctrl

Ctrl -> OptSvc : OptimizeOrderRouteAsync(orderId)
activate OptSvc

OptSvc -> Db : Sipariş, Kalemler ve PickingLocation verilerini getir
activate Db
Db --> OptSvc : order, orderLines, pickingLocations
deactivate Db

OptSvc -> Db : İlgili Depo Izgara Hücrelerini getir (WarehouseCells)
activate Db
Db --> OptSvc : warehouseCells
deactivate Db

OptSvc -> GraphBld : BuildTraversableGraph(warehouseCells)
activate GraphBld
note right of GraphBld
  Yürünebilir hücrelerden (Walkway, Depot)
  G = (V, E) ağırlıklı grafı oluşturulur.
  Raf komşuluğu erişim noktalarına bağlanır.
end note
GraphBld --> OptSvc : warehouseGraph G=(V,E)
deactivate GraphBld

OptSvc -> Dijkstra : ComputeDistanceMatrix(graph, depotNode, pickingNodes)
activate Dijkstra
note right of Dijkstra
  Depot ve siparişteki tüm toplama noktaları
  arasındaki çiftler arası en kısa yollar ve
  mesafe matrisi hesaplanır.
end note
Dijkstra --> OptSvc : distanceMatrix, shortestPathsMap
deactivate Dijkstra

OptSvc -> OptSvc : Hesapla: Referans Rota (Initial Order Sequence - BR-015)

OptSvc -> NNEng : GenerateTour(distanceMatrix, depotNode, pickingNodes)
activate NNEng
NNEng --> OptSvc : nnTour, nnDistance, nnRuntimeMs
deactivate NNEng

OptSvc -> TwoOpt : OptimizeTour(nnTour, distanceMatrix)
activate TwoOpt
note right of TwoOpt
  Ters çevirme (edge exchange) adımlarıyla
  çapraz geçişler çözülür; NN rotasından daha
  uzun olmayan iyileştirilmiş tur bulunur.
end note
TwoOpt --> OptSvc : twoOptTour, twoOptDistance, twoOptRuntimeMs
deactivate TwoOpt

OptSvc -> OptSvc : İyileşme Oranını Hesapla: ((D_ref - D_algo) / D_ref) * 100

OptSvc -> OptSvc : Dijkstra yollarıyla koordinat tabanlı tam rota rotasını (RoutePathJson) birleştir

OptSvc -> Db : OptimizationRun ve OptimizationResult kayıtlarını ekle
activate Db
Db -> SQL : INSERT OptimizationRun ve Results
deactivate Db

OptSvc --> Ctrl : OptimizationSummaryViewModel
deactivate OptSvc

Ctrl --> Client : 2D Harita ve Karşılaştırma Sonuç Görünümü (HTML / SVG)
deactivate Ctrl

@enduml"""

# 8. ACTIVITY DIAGRAM
pumls['activity_diagram.puml'] = """@startuml
skinparam dpi 220
skinparam defaultFontName Arial
skinparam defaultFontSize 10
skinparam shadowing false

start

:Kullanıcı sipariş ve depo seçimini gerçekleştirir;
:Girdi parametreleri ve yetki denetimi doğrulanır;

if (Depo yerleşimi ve ızgara geçerli mi?) then (Hayır)
    #FFCDD2:Hata Bildir: Depo yerleşimi geçersiz\\n(Depot eksik veya hücre sınır hatası);
    stop
else (Evet)
    :Siparişe ait ürün kalemleri ve toplama noktaları sorgulanır;
endif

if (Tüm ürünlerin tanımlı ve geçerli toplama noktası var mı?) then (Hayır)
    #FFCDD2:Hata Bildir: Toplama noktası bulunmayan ürün mevcut (FR-003, BR-004);
    stop
else (Evet)
endif

:Depodaki yürünebilir hücrelerden (Walkway, Depot) graf G=(V,E) oluşturulur;
:Raf toplama noktalarının yürünebilir koridor komşuluğu kontrol edilir;

if (Tüm toplama noktaları Depot'tan koridorlar üzerinden erişilebilir mi?) then (Hayır)
    #FFCDD2:Hata Bildir: Erişilemeyen toplama noktası tespit edildi\\n(Koridor bağlantısı kopuk - PL-05 / BR-006);
    stop
else (Evet)
endif

:Dijkstra algoritması ile Depot ve toplama noktaları\\narasındaki en kısa yollar hesaplanır;
:Çiftler arası mesafe matrisi (Distance Matrix) oluşturulur;

fork
    :Sipariş geliş sırasına göre Referans Rota mesafesi hesaplanır (Baseline - BR-015);
fork again
    :Nearest Neighbor sezgiseli çalıştırılır:\\nDepot'tan başla, en yakın ziyaret edilmemiş noktaya git;
    :2-opt yerel arama algoritması çalıştırılır:\\nİki kenar değişimiyle rotayı iyileştir;
end fork

:Metrikler karşılaştırılır: Toplam Mesafe, Çalışma Süresi (ms), İyileşme Oranı (%);
:Dijkstra düğüm yolları ile hücre koordinat güzergâhı (RoutePathJson) oluşturulur;

:Optimizasyon çalıştırması (OptimizationRun) ve\\nalgoritma sonuçları (OptimizationResult) veritabanına kaydedilir;

:2D Depo Izgara Haritası üzerinde rota güzergâhı ve\\nadım adım toplama listesi görselleştirilir;

stop

@enduml"""

for fname, content in pumls.items():
    path = os.path.join('diagrams', fname)
    with open(path, 'w', encoding='utf-8') as f:
        f.write(content)
    print(f'Wrote {path}')

print('All PUML files written successfully!')
