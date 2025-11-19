# Ứng Dụng Quản Lý Task Cá Nhân

## 📁 Cấu trúc Project

```
task-manager/
├── TaskApi/                    # Backend Web API
│   ├── Controllers/
│   │   └── TasksController.cs
│   ├── DTOs/
│   │   ├── TaskCreateDto.cs
│   │   ├── TaskUpdateDto.cs
│   │   └── TaskResponseDto.cs
│   ├── Models/
│   │   └── TaskItem.cs
│   ├── Data/
│   │   └── AppDbContext.cs
│   ├── Services/
│   │   ├── ITaskService.cs
│   │   └── TaskService.cs
│   ├── Repositories/
│   │   ├── ITaskRepository.cs
│   │   └── TaskRepository.cs
│   ├── Mappings/
│   │   └── MappingProfile.cs
│   ├── Program.cs
│   └── appsettings.json
│
└── task-client/                # Frontend React App
    ├── src/
    │   ├── components/
    │   │   ├── TaskForm.jsx
    │   │   ├── TaskList.jsx
    │   │   └── TaskItem.jsx
    │   ├── services/
    │   │   └── taskService.js
    │   ├── App.jsx
    │   ├── App.css
    │   └── main.jsx
    ├── package.json
    └── vite.config.js
```

## 🔧 Yêu cầu hệ thống

- **.NET 8 SDK** - [Download tại đây](https://dotnet.microsoft.com/download/dotnet/8.0)
- **Node.js 18+** và **npm** - [Download tại đây](https://nodejs.org/)
- **MySQL 8.0** - [Download tại đây](https://dev.mysql.com/downloads/) hoặc Docker
- **Git** (optional)

## 📦 Hướng dẫn cài đặt

### 1️⃣ Cài đặt Database (MySQL)

#### Option 1: Sử dụng Docker (Khuyến nghị)

```bash
# Pull và chạy MySQL container
docker run --name mysql-taskdb \
  -e MYSQL_ROOT_PASSWORD=root123 \
  -e MYSQL_DATABASE=TaskDB \
  -p 3306:3306 \
  -d mysql:8.0

# Kiểm tra container đang chạy
docker ps
```
### 2️⃣ Chạy Backend (Web API)

```bash
# Di chuyển vào thư mục backend
cd TaskApi

# Restore dependencies
dotnet restore

# Cập nhật connection string trong appsettings.json (nếu cần)
# Xem phần "Cấu hình Backend" bên dưới

# Chạy migration để tạo bảng trong database
dotnet ef migrations add InitialCreate
dotnet ef database update

# Chạy API
dotnet run
```

**API sẽ chạy tại:**
- HTTP: `http://localhost:5000`
- HTTPS: `https://localhost:5001`
- Swagger UI: `http://localhost:5000/swagger`

### 3️⃣ Chạy Frontend (React)

Mở terminal mới:

```bash
# Di chuyển vào thư mục frontend
cd task-client

# Cài đặt dependencies
npm install

# Chạy development server
npm run dev
```

**Frontend sẽ chạy tại:** `http://localhost:5173`

## ⚙️ Cấu hình

### Backend Configuration

**File: `TaskApi/appsettings.json`**

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=3306;Database=TaskDB;User=root;Password=root123;"
  }
}
```

**Các tham số cần chỉnh:**

| Tham số | Mô tả | Giá trị mặc định |
|---------|-------|------------------|
| `Server` | Địa chỉ MySQL server | `localhost` |
| `Port` | Port MySQL | `3306` |
| `Database` | Tên database | `TaskDB` |
| `User` | Username MySQL | `root` |
| `Password` | Password MySQL | `root123` |

### Frontend Configuration

**File: `task-client/src/services/taskService.js`**

```javascript
const API_URL = 'http://localhost:5000/api/tasks';
```

**Nếu backend chạy ở port khác**, thay đổi URL tương ứng.

### Environment Variables (Optional)

Tạo file `.env` trong thư mục `task-client/`:

```env
VITE_API_URL=http://localhost:5000/api/tasks
```

Sau đó cập nhật `taskService.js`:

```javascript
const API_URL = import.meta.env.VITE_API_URL || 'http://localhost:5000/api/tasks';
```

## 🌐 API Endpoints

| Method | Endpoint | Mô tả | Request Body |
|--------|----------|-------|--------------|
| GET | `/api/tasks` | Lấy tất cả tasks | - |
| GET | `/api/tasks?status=Đang làm` | Lọc theo trạng thái | - |
| GET | `/api/tasks/{id}` | Lấy task theo ID | - |
| POST | `/api/tasks` | Tạo task mới | `TaskCreateDto` |
| PUT | `/api/tasks/{id}` | Cập nhật task | `TaskUpdateDto` |
| DELETE | `/api/tasks/{id}` | Xóa task | - |

### Request/Response Examples

**POST `/api/tasks` - Tạo task mới**

Request Body:
```json
{
  "name": "Học ASP.NET Core",
  "dueDate": "2024-12-31",
  "status": "Đang làm"
}
```

Response (201 Created):
```json
{
  "id": 1,
  "name": "Học ASP.NET Core",
  "dueDate": "2024-12-31T00:00:00",
  "status": "Đang làm",
  "createdAt": "2024-11-19T10:30:00",
  "isOverdue": false,
  "daysRemaining": 42
}
```

**PUT `/api/tasks/1` - Cập nhật task**

Request Body:
```json
{
  "name": "Học ASP.NET Core - Updated",
  "dueDate": "2024-12-31",
  "status": "Hoàn thành"
}
```

Response (200 OK):
```json
{
  "id": 1,
  "name": "Học ASP.NET Core - Updated",
  "dueDate": "2024-12-31T00:00:00",
  "status": "Hoàn thành",
  "createdAt": "2024-11-19T10:30:00",
  "isOverdue": false,
  "daysRemaining": 42
}
```

## ✨ Chức năng

- ✅ Thêm task mới (tên + ngày hết hạn + trạng thái)
- ✅ Hiển thị danh sách tasks
- ✅ Chỉnh sửa thông tin task
- ✅ Đổi trạng thái task (Đang làm ↔ Hoàn thành)
- ✅ Xóa task
- ✅ Lọc tasks theo trạng thái
- ✅ Validation dữ liệu đầu vào
- ✅ Responsive design (mobile-friendly)
- ✅ Lưu trữ persistent vào MySQL database

