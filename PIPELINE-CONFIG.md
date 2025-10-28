# Pipeline Configuration

## Azure DevOps CI/CD Pipeline

### Pipeline Features:
- **Automatic triggers** on push to main and develop branches
- **Build and test** .NET application
- **Run unit tests** with code coverage reporting
- **Run integration tests**
- **Deploy to Azure** App Service

### Pipeline Stages:
1. **Build and Test**
   - Restore NuGet packages
   - Build solution
   - Run unit tests
   - Run integration tests
   - Publish code coverage
   - Create deployment package

2. **Deploy to Development**
   - Deploy to Azure App Service
   - Automatic deployment on success

### Quality Gates:
- All tests must pass
- Code coverage reported
- Build must succeed before deployment

### Configuration File:
- Location: `azure-pipelines.yml`
- Version: .NET 6.0
- Build Configuration: Release