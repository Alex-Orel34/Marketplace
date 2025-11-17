# PetProjectMarketplace

Микросервисная архитектура для маркетплейса.

## Структура проекта

```
PetProjectMarketplace/
├── src/                          # Исходный код
│   ├── Services/                 # Все микросервисы
│   │   ├── AuthService/
│   │   ├── ProductService/
│   │   ├── CartService/
│   │   ├── OrderService/
│   │   ├── PaymentService/
│   │   ├── NotificationService/
│   │   ├── AdminService/
│   │   └── ApiGateway/
│   └── Shared/                   # Общие библиотеки
│       ├── SharedModels/
│       └── SharedContracts/
│
├── tests/                        # Все тесты
│   ├── AuthService.Tests/
│   ├── ProductService.Tests/
│   ├── CartService.Tests/
│   ├── OrderService.Tests/
│   ├── PaymentService.Tests/
│   └── NotificationService.Tests/
│
├── docs/                         # Документация
├── scripts/                      # Скрипты
└── PetProjectMarketplace.sln
```

## Сервисы

- **AuthService** - Аутентификация и авторизация
- **ProductService** - Управление продуктами
- **CartService** - Управление корзиной
- **OrderService** - Управление заказами
- **PaymentService** - Обработка платежей
- **NotificationService** - Уведомления
- **AdminService** - Административные функции
- **ApiGateway** - API Gateway для маршрутизации запросов

