# SuperAnn AI — Smart Superannuation Management for Australian Employers 🚀

SuperAnn AI is an enterprise-grade platform designed to streamline and automate superannuation management for Australian businesses. Built with a modern tech stack and agentic AI workflows, it ensures compliance, provides financial forecasting, and simplifies complex superannuation workflows.

## architecture 🏗️

The project follows **Clean Architecture** with **Vertical Slices** to maintain high maintainability and scalability.

- **Backend**: .NET 10 with Entity Framework Core, implementing global query filters for multi-tenant data isolation.
- **Frontend**: React with Vite, Tailwind CSS, and custom UI components for a premium, fintech-inspired dashboard experience.
- **AI Engine**: Integrated agentic AI for compliance monitoring, anomaly detection, and advanced financial analytics.
- **Database**: PostgreSQL / SQL Server (configured via `docker-compose`).

## key features ✨

- **Multi-Tenant Isolation**: Robust data security and isolation for enterprise clients.
- **AI Agentic Workflows**: Automated compliance checks and predictive financial forecasting.
- **Real-Time Dashboard**: Comprehensive view of superannuation contributions, employee management, and compliance status.
- **Enterprise-Ready**: Designed for reliability, security, and scalability.

## getting started 🛠️

### prerequisites

- .NET 10 SDK
- Node.js (v18+)
- Docker (optional, for database & backend services)

### locally running

1. **Backend**:
   ```bash
   cd backend
   dotnet run
   ```

2. **Frontend**:
   ```bash
   cd frontend
   npm install
   npm run dev
   ```

### docker deployment

```bash
docker-compose up -d
```

## project structure 📂

- `ai/`: Definitions and scripts for agentic AI workflows.
- `backend/`: Core .NET 8 services and API.
- `frontend/`: React dashboard application.
- `docs/`: Documentation and architecture diagrams.

## license 📄

Private Enterprise License. All rights reserved.
