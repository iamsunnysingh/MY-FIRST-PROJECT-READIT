# READIT - Microservices Book Management Platform

READIT is a cloud-native microservices application built on Google Cloud Platform for managing books, inventory, shopping cart, and order processing. The application demonstrates modern microservices architecture with multiple independent services working together.

## 🏗️ Architecture Overview

The application consists of four main microservices:

```
┌─────────────┐    ┌─────────────┐    ┌─────────────┐
│   CATALOG   │    │  INVENTORY  │    │    CART     │
│   Service   │    │   Service   │    │   Service   │
└─────────────┘    └─────────────┘    └─────────────┘
       │                   │                   │
       └───────────────────┼───────────────────┘
                           │
                    ┌─────────────┐
                    │    ORDER    │
                    │  FUNCTION   │
                    └─────────────┘
                           │
                    ┌─────────────┐
                    │ Cloud Pub/Sub│
                    │      +      │
                    │Cloud Storage│
                    └─────────────┘
```

## 📚 Services

### 1. Catalog Service (`/catalog/`)
- **Purpose**: Browse and discover books, place orders
- **Technology**: ASP.NET Core 6.0/8.0 Web Application
- **Database**: Entity Framework Core with migrations
- **Features**:
  - Book listing and search
  - Order placement interface
  - Responsive web UI

### 2. Inventory Service (`/inventory/`)
- **Purpose**: Manage book inventory and stock levels
- **Technology**: ASP.NET Core 6.0 Web Application
- **Database**: Google Cloud SQL
- **Features**:
  - Inventory management
  - Stock level tracking
  - Book metadata management

### 3. Cart Service (`/cart/`)
- **Purpose**: Shopping cart functionality
- **Technology**: ASP.NET Core 6.0 Web Application
- **Features**:
  - Add/remove books from cart
  - Cart persistence
  - Order preparation

### 4. Order Function (`/order-function/`)
- **Purpose**: Process orders and handle order events
- **Technology**: .NET 8.0 Cloud Function
- **Integration**: 
  - Google Cloud Pub/Sub for event messaging
  - Google Cloud Storage for order persistence
- **Features**:
  - Order processing
  - JSON order format storage
  - Event-driven architecture

## 🚀 Google Cloud Platform Services Used

- **Google Cloud SQL**: Database for inventory management
- **Google Cloud Functions**: Serverless order processing
- **Google Cloud Pub/Sub**: Event messaging between services
- **Google Cloud Storage**: Order data persistence
- **Google Cloud Run** (recommended): Container hosting for web services

## 🛠️ Prerequisites

- [.NET 6.0/8.0 SDK](https://dotnet.microsoft.com/download)
- [Google Cloud SDK](https://cloud.google.com/sdk/docs/install)
- [Docker](https://docs.docker.com/get-docker/) (optional, for containerization)
- Google Cloud Project with billing enabled

## 📦 Setup and Installation

### 1. Clone the Repository
```bash
git clone <repository-url>
cd ReadIt
```

### 2. Google Cloud Setup
```bash
# Authenticate with Google Cloud
gcloud auth login

# Set your project ID
gcloud config set project YOUR_PROJECT_ID

# Enable required APIs
gcloud services enable sqladmin.googleapis.com
gcloud services enable pubsub.googleapis.com
gcloud services enable storage-api.googleapis.com
gcloud services enable cloudfunctions.googleapis.com
```

### 3. Database Setup
```bash
# Navigate to catalog service and run migrations
cd catalog
dotnet ef database update
cd ..
```

### 4. Build and Run Services

#### Catalog Service
```bash
cd catalog
dotnet restore
dotnet run
# Access at: https://localhost:5001
cd ..
```

#### Inventory Service
```bash
cd inventory
dotnet restore
dotnet run
# Access at: https://localhost:5002
cd ..
```

#### Cart Service
```bash
cd cart
dotnet restore
dotnet run
# Access at: https://localhost:5003
cd ..
```

#### Order Function
```bash
cd order-function
dotnet restore
dotnet build
# Deploy to Google Cloud Functions (see deployment section)
cd ..
```

## 🚀 Deployment

### Deploy to Google Cloud Run (Web Services)
```bash
# Build and deploy catalog service
cd catalog
gcloud run deploy catalog-service \
  --source . \
  --platform managed \
  --region us-central1 \
  --allow-unauthenticated

# Repeat for inventory and cart services
```

### Deploy Order Function
```bash
cd order-function
gcloud functions deploy order-processor \
  --runtime dotnet6 \
  --trigger-topic order-events \
  --region us-central1
```

## 🔧 Configuration

Each service requires environment-specific configuration:

### appsettings.json Example
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=your-cloud-sql-instance;Database=readit;..."
  },
  "GoogleCloud": {
    "ProjectId": "your-project-id",
    "PubSubTopic": "order-events",
    "StorageBucket": "readit-orders"
  }
}
```

## 🎯 Usage

1. **Browse Books**: Access the Catalog service to view available books
2. **Check Inventory**: Use the Inventory service to manage stock levels
3. **Add to Cart**: Select books and add them to your cart
4. **Place Order**: Submit orders which trigger the Order Function
5. **Order Processing**: Orders are processed asynchronously and stored in Cloud Storage

## 🏃‍♂️ Development

### Running Locally
Each service can be run independently for development:

```bash
# Run all services in separate terminals
dotnet run --project catalog
dotnet run --project inventory  
dotnet run --project cart
```

### Database Migrations
```bash
cd catalog
dotnet ef migrations add MigrationName
dotnet ef database update
```

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add some amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

## 📝 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🆘 Support

For support and questions:
- Create an issue in the repository
- Check the individual service documentation
- Review Google Cloud Platform documentation for specific services

## 🏷️ Tags

`microservices` `dotnet` `asp.net-core` `google-cloud` `cloud-functions` `pub-sub` `cloud-sql` `cloud-storage` `books` `e-commerce` 
