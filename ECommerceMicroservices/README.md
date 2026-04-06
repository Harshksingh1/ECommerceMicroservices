# E-Commerce Microservices (.NET 10)

## Service Ports
| Service | Port | Swagger |
|---|---|---|
| API Gateway (YARP) | 5000 | - |
| User Service | 5001 | http://localhost:5001/swagger |
| Product Service | 5002 | http://localhost:5002/swagger |
| Cart Service | 5003 | http://localhost:5003/swagger |
| Order Service | 5004 | http://localhost:5004/swagger |
| Payment Service | 5005 | http://localhost:5005/swagger |
| Notification Service | 5006 | - |

## Databases (auto-created on first run)
- `ECommerceUserDb` - Users, Roles, Identity
- `ECommerceProductDb` - Products, Categories
- `ECommerceCartDb` - Cart, CartItems
- `ECommerceOrderDb` - Orders, OrderItems
- `ECommercePaymentDb` - Payments

## Running the Services
Open separate terminals and run each:
```bash
dotnet run --project src/Services/UserService/UserService.API
dotnet run --project src/Services/ProductService/ProductService.API
dotnet run --project src/Services/CartService/CartService.API
dotnet run --project src/Services/OrderService/OrderService.API
dotnet run --project src/Services/PaymentService/PaymentService.API
dotnet run --project src/Services/NotificationService/NotificationService.API
dotnet run --project src/ApiGateway
```

## Prerequisites
- SQL Server (DESKTOP-642AB5Q\SQLEXPRESS01)
- RabbitMQ (optional - for Saga/notifications, install via Docker: `docker run -d -p 5672:5672 -p 15672:15672 rabbitmq:management`)
- Twilio account (optional - for SMS/WhatsApp OTP)

## Default Roles
- `Admin` - Full access
- `StoreManager` - Products & Orders
- `Customer` - Browse, Cart, Orders

## Key Features
- JWT + Refresh Token auth
- MFA via Email OTP
- Role-based access control
- Google OAuth (configure ClientId/Secret in appsettings)
- PDF Invoice generation (QuestPDF)
- RabbitMQ Saga pattern for order flow
- WhatsApp + SMS notifications via Twilio
- Stripe payment integration
- YARP API Gateway
