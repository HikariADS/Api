# Product Management API

A simple RESTful API built with ASP.NET Core for managing products.

## Technologies Used

- ASP.NET Core 9.0
- AutoMapper 12.0.1
- Swagger/OpenAPI
- Exception Middleware

## Features

- CRUD operations for products
- Swagger UI documentation at `/CRUD`
- Custom exception handling
- DTO mapping with AutoMapper
- Custom Swagger UI theming

## Project Structure

```
Api/
├── Application/
│   ├── DTOs/
│   │   └── ProductDto.cs
│   └── Services/
│       ├── IProductService.cs
│       └── ProductService.cs
├── Controllers/
│   └── ProductController.cs
├── Middleware/
│   └── ExceptionMiddleware.cs
├── Models/
│   └── Product.cs
├── wwwroot/
│   └── swagger/
│       └── swagger-ui/
│           ├── custom.css
│           └── custom.js
└── Program.cs
```

## Getting Started

1. Clone the repository
2. Install dependencies:
```bash
dotnet restore
```

3. Run the application:
```bash
dotnet run
```

4. Access Swagger UI:
- Navigate to `http://localhost:5170/CRUD`
- Or `https://localhost:7086/CRUD` for HTTPS

## API Endpoints

- GET `/api/products` - Get all products
- GET `/api/products/{id}` - Get product by ID
- POST `/api/products` - Create new product
- PUT `/api/products/{id}` - Update existing product
- DELETE `/api/products/{id}` - Delete product

## Configuration

The application uses standard ASP.NET Core configuration with additional settings for:
- Custom Swagger UI theming
- Exception handling middleware
- AutoMapper profiles

## Development

Built with Visual Studio Code. To customize:
1. Modify Swagger UI: Edit files in `wwwroot/swagger/swagger-ui/`
2. Add new endpoints: Create controllers in `Controllers/`
3. Update data model: Modify `Models/` and update DTOs accordingly

## Contact

Hoàng Thiện Quang
- Email: Hikariou2134@gmail.com
- Facebook: [Profile](https://www.facebook.com/Hikari.Nakamura.2134.0276/)
