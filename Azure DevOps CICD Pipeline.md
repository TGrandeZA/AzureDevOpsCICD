# Azure DevOps CI/CD Pipeline

**Author:** Takudzwa Mucheki  
**Date:** 8 September 2026  

---
## Table of Contents

1. [Executive Summary](#executive-summary)
2. [High-Level CICD Pipeline Flow](#high-level-cicd-pipeline-flow)
3. [Technology Stack](#technology-stack)
4. [Project Setup & Execution](#project-setup--execution)
5. [Azure Resource Configuration](#azure-resource-configuration)
6. [Application Code](#application-code)
7. [Containerization Strategy](#containerization-strategy)
8. [Azure DevOps Pipeline](#azure-devops-pipeline)
9. [Authentication & Security](#authentication--security)
10. [Troubleshooting & Problem-Solving](#troubleshooting--problem-solving)
11. [Key Learnings](#key-learnings)
12. [Deployment Walkthrough](#deployment-walkthrough)

---

## Executive Summary

This project demonstrates a **production-grade CI/CD pipeline** built entirely from scratch using Microsoft Azure services and Azure DevOps. The pipeline automates the complete software delivery lifecycle: code commit → containerization → image registry → deployment.

### Project Overview & Key Engineering Capabilities

- **Full-stack cloud engineering:** Design and implementation of enterprise CI/CD patterns
- **Infrastructure Configuration:** Cloud resource authentication
- **DevOps best practices:** Automated deployments, container orchestration, managed identity security
- **Problem-solving:** Debugged real cloud authentication issues and documented solutions
- **Documentation:** Explanation of complex systems clearly to technical and non-technical audiences
## Repository Structure

```
cicd-devops-app/

├── .dockerignore

├── .git/

├── .gitignore

├── appsettings.Development.json

├── appsettings.json

├── azure-pipelines.yml

├── CICD Pipeline Demo.md

├── Dockerfile

├── Program.cs

├── cicd-devops-app.csproj

├── Properties/

│   └── launchSettings.json

├── bin/

│   └── Debug/

│       └── net8.0/

├── obj/

│   └── Debug/

│       └── net8.0/
```

---
## High-Level CI/CD Pipeline Flow

<img width="1312" height="1199" alt="image" src="https://github.com/user-attachments/assets/b02ac5a4-8669-43cb-8565-5bce14307fb2" />


### Component Interaction

The pipeline orchestrates **5 major Azure components**:

1. **Azure Repos (Git)** — Source code repository with automatic webhook triggers
2. **Azure Pipelines** — Orchestration engine that runs build & deploy stages
3. **Azure Container Registry** — Private Docker image warehouse
4. **Azure App Service** — Managed web hosting with container support
5. **Managed Identity + RBAC** — Secure authentication 

---

## Technology Stack

### Languages & Frameworks

| Component | Technology | Version | Purpose |
|-----------|-----------|---------|---------|
| Application | C# / ASP.NET Core | 8.0 | Web API with health check endpoint |
| Build System | .NET CLI | 8.0 | Compiles C# to IL/DLL |
| Containerization | Docker | Latest | Packages app into portable image |
| Pipeline Config | YAML | N/A | Declarative pipeline definition |
| IaC Commands | Azure CLI | Latest | Provisioning Azure resources |

### Azure Services

| Service | SKU | Cost | Role |
|---------|-----|------|------|
| Container Registry | Basic | ~$5/month | Image storage & versioning |
| App Service Plan | F1 (Free) | $0 | Compute infrastructure |
| App Service | Web App | $0 | Container runtime & public endpoint |
| Azure DevOps | Free | $0 | Pipeline orchestration (1 parallel job) |
| Monitor/Logs | Built-in | $0 | Log streaming |

### Development Tools

- **Docker Desktop** — Local containerization testing
- **VS Code** — Code editing with Git integration
- **Azure CLI** — Infrastructure provisioning
- **Git** — Version control

---

## Project Setup & Execution

### Prerequisites Checklist

Before starting, I confirmed the following were installed and configured:

```bash
# Verify all tools present
docker --version        # Docker Desktop running
az --version           # Azure CLI authenticated
git --version          # Git configured with user.name/email
dotnet --version       # .NET SDK 8.0+
```

### Initial Setup Process

#### Step 1: Azure Subscription & Authentication

```bash
# Authenticate Azure CLI to my subscription
az login

# Confirm active subscription
az account show --output table

# Result showed:
# SubscriptionId: a509e22c-xxxx-xxxx-xxxx-xxxxxxxxxxxx
# Name: taku-devops-lab
# State: Enabled
```

**Key Decision:** Used Pay-As-You-Go subscription (no $200 trial credit available) → required careful resource selection to minimize costs.

#### Step 2: Create Resource Group

**Resource Name:** `rg-cicd-demo

**What this does:** A resource group is Azure's "organizational folder"—all resources must live inside one. Deleting the group deletes everything inside it (critical for cleanup and cost control).

**Location selection:** Chose South Africa North since that's my geographic region (reduces latency for testing).

<img width="1884" height="880" alt="image" src="https://github.com/user-attachments/assets/3762b6cd-3e15-48a9-b0f0-446f5b7c7568" />


---

## Azure Resource Configuration

This section details **every Azure resource** created, their configuration, and why each setting was chosen.

### 1. Azure Container Registry (ACR)

**Resource Name:** `acrciCDdemotm`
#### Configuration Details

| Parameter | Value | Reason |
|-----------|-------|--------|
| **Name** | acrciCDdemotm | Globally unique (ACR names must be unique across entire Azure) |
| **SKU** | Basic | Cheapest option (~$0.17/day); sufficient for learning |
| **Admin User** | Enabled | Allows both automated and manual image pushes |
| **Region** | South Africa North | Consistent with resource group |
<img width="1862" height="865" alt="image" src="https://github.com/user-attachments/assets/9e3d6036-a449-41c2-9d96-68837ca734b2" />

#### ACR Configuration

```
ACR: acrciCDdemotm
├── Login Server: acrciCDdemotm.azurecr.io
├── Admin Credentials:
│   ├── Username: acrciCDdemotm
│   └── Password: [32-char auto-generated]
│
└── Repository: cicd-devops-app
    ├── Tag: 1 (Build #1 from first pipeline run)
    ├── Tag: 124 (Build #124, latest)
    └── Tag: latest (Alias to most recent tag)
```

#### Tags Explanation

Each image push creates a **tag**—a label for that specific version:

- **Build ID tags (1, 2, 124...):** Unique per pipeline run, enables exact rollback
  ```
  acrciCDdemotm.azurecr.io/cicd-devops-app:124
  ```

- **Latest tag:** Always points to most recent image (convenience)
  ```
  acrciCDdemotm.azurecr.io/cicd-devops-app:latest
  ```

**Why multiple tags?** Allows both historical tracking (Build #124 contains exactly this code) and convenience (latest = newest without remembering the number).

<img width="1902" height="903" alt="image" src="https://github.com/user-attachments/assets/19953e50-154f-4733-b64c-4c7ad4b028f2" />


<img width="1909" height="863" alt="image" src="https://github.com/user-attachments/assets/b3399936-fc03-4778-8cf3-717b30c9f763" />



#### Manual Image Push Test

Before automating with pipelines, I validated ACR authentication worked:

```bash
# Login to ACR
az acr login --name acrciCDdemotm

# Tag local Docker image for ACR
docker tag cicd-devops-app acrciCDdemotm.azurecr.io/cicd-devops-app:v1

# Push to ACR
docker push acrciCDdemotm.azurecr.io/cicd-devops-app:v1

# Verify in registry
az acr repository show-tags --name acrciCDdemotm --repository cicd-devops-app
# Output: ["v1"]
```

**Why this step matters:** Confirmed ACR credentials and authentication worked *before* adding pipeline complexity. If this failed, I'd know the issue was ACR/auth, not the pipeline.

---

### 2. Azure App Service Plan & Web App

**Resource Names:** 
- Web App: `app-cicd-demo-tm`
- Plan: `plan-cicd-demo`
<img width="1901" height="895" alt="image" src="https://github.com/user-attachments/assets/c8cc9db3-68a8-43a8-a3ad-2dac709f16fc" />

<img width="1894" height="897" alt="image" src="https://github.com/user-attachments/assets/ba799a8f-131d-467a-97e3-91194af73c37" />


- Status: Running
- URL: app-cicd-demo-tm.azurewebsites.net
- Resource Group: rg-cicd-demo
- App Service Plan: plan-cicd-demo]
#### Configuration Details

| Setting              | Value              | Purpose                                              |
| -------------------- | ------------------ | ---------------------------------------------------- |
| **SKU**              | F1 (Free)          | $0/month; shared infrastructure; sufficient for demo |
| **OS**               | Linux              | Standard for Docker containers                       |
| **Container Source** | ACR                | Pulls images from private registry                   |
| **Initial Image**    | cicd-devops-app:v1 | First image to deploy                                |
#### App Service Deployment Slots

Within the App Service, there's a "Deployment Slots" feature (visible in Portal under Deployment → Deployment slots). For this project, only the **Production slot** is used (where live traffic goes).

**Note for future:** Deployment slots enable blue-green deployments (test new version in staging slot, then swap to production for zero-downtime updates).

**Plan vs Web App distinction:**

- **Plan:** The underlying compute infrastructure 
- **Web App:** The actual application running on that infrastructure (like a specific apartment in the building)

One plan can host multiple web apps to save costs.

---

### 3. Managed Identity Configuration

**Managed Identity ID:** System-assigned to `app-cicd-demo-tm`

#### Enable Managed Identity

```bash
az webapp identity assign --name app-cicd-demo-tm --resource-group rg-cicd-demo
```

**Output:**
```json
{
  "principalId": "xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx",
  "tenantId": "xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx",
  "type": "SystemAssigned"
}
```

#### What Managed Identity Does

Managed identity is Azure's answer to "how do services authenticate to each other without hardcoding passwords?"

**Traditional approach (problematic):**
```
App Service stores ACR username/password → Risk of credential leak/rotation nightmare
```

**Managed Identity approach (secure):**
```
App Service has system-assigned identity → Azure automatically manages credentials → No passwords to leak
```

When App Service needs to pull an image from ACR:

1. App Service requests an Azure token for its managed identity
2. Azure issues a token (only valid for this specific identity)
3. App Service exchanges token with ACR
4. ACR validates token and checks permissions
5. ACR grants image access

<img width="1904" height="1009" alt="image" src="https://github.com/user-attachments/assets/3d188cc6-e3e9-42d8-b8fa-fc18d655c40a" />


---

### 4. Role-Based Access Control (RBAC)

#### Grant AcrPull Permission to Web App

```bash
# Get the App Service's managed identity principal ID
APP_PRINCIPAL_ID=$(az webapp identity show \
  --name app-cicd-demo-tm \
  --resource-group rg-cicd-demo \
  --query principalId -o tsv)

# Get the ACR's resource ID
ACR_RESOURCE_ID=$(az acr show \
  --name acrciCDdemotm \
  --resource-group rg-cicd-demo \
  --query id -o tsv)

# Assign AcrPull role
az role assignment create \
  --assignee $APP_PRINCIPAL_ID \
  --scope $ACR_RESOURCE_ID \
  --role AcrPull
```

**What this does:** Grants the App Service's managed identity exactly one permission: **pull images from this ACR**. Nothing more, nothing less.

**RBAC principle:** Least privilege—services get only the permissions they need.

<img width="1622" height="86" alt="image" src="https://github.com/user-attachments/assets/1ef1d970-8c51-412c-b842-2f2b8833c496" />


#### Verify Role Assignment

```bash
az role assignment list --assignee $APP_PRINCIPAL_ID --scope $ACR_RESOURCE_ID
```

Returns a JSON object with role "AcrPull" assigned.

---

## Application Code

The application is a minimal ASP.NET Core web service designed to demonstrate the CI/CD pipeline, not to showcase complex business logic.

### Program.cs

```csharp
var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline
app.UseRouting();

// Root endpoint - returns a simple message
app.MapGet("/", () => "Hello from CI/CD Pipeline! Version 1.0");

// Health check endpoint - used by App Service and Kubernetes probes
app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

// Listen on port specified by environment variable or default to 8080
app.Run("http://+:8080");
```

### Code Design Decisions

| Feature                  | Design                     | Reason                                                         |
| ------------------------ | -------------------------- | -------------------------------------------------------------- |
| **Minimal dependencies** | No database, caching, auth | Focus on pipeline, not app logic                               |
| **/health endpoint**     | Simple JSON response       | Required for container health checks; proves app is responsive |
| **Port 8080**            | Hardcoded in code          | Matches Dockerfile EXPOSE; prevents misconfiguration           |
| **Logging**              | Default (stdout/stderr)    | App Service captures logs automatically                        |

### Testing Locally

```bash
# Run app locally
dotnet run

# In another terminal, test endpoints
curl http://localhost:8080
# Output: Hello from CI/CD Pipeline! Version 1.0

curl http://localhost:8080/health
# Output: {"status":"healthy"}
```


---

## Containerization Methodology

Containerization is critical to this project. The Docker strategy demonstrates industry best practices.

### Dockerfile: Multi-Stage Build

```dockerfile
# STAGE 1: BUILD
# Purpose: Compile C# code into .NET intermediate language (IL)
# This stage is large (~1GB) because it includes the SDK

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /app

# Copy project file ONLY (not source code yet)
COPY *.csproj ./

# Restore NuGet packages
# This layer is cached separately, so code changes don't re-download all packages
RUN dotnet restore

# Now copy ALL source code
COPY . .

# Compile into Release mode (optimized)
RUN dotnet publish -c Release -o out
# Output: /app/out/ contains compiled .dll files


# STAGE 2: RUNTIME
# Purpose: Create minimal image with only what's needed to run the app
# This stage is small (~150MB) because it has only runtime, not SDK

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime

WORKDIR /app

# Copy ONLY the compiled output from stage 1
# The source code and SDK stay in stage 1 and are discarded
COPY --from=build /app/out .

EXPOSE 8080

ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "cicd-devops-app.dll"]
```

### Why Multi-Stage Build?

**Problem without multi-stage:**
```
Build image size: 2GB (includes SDK + source code + compiled output)
→ Slow to push to registry
→ Slow to pull from registry
→ Slow to start in App Service
```

**Solution with multi-stage:**
```
Stage 1 (discarded): 2GB (SDK + source code + compiled output)
Stage 2 (kept): 150MB (only runtime + compiled output)
→ Final image 93% smaller
→ Faster everything
```

**Build layer caching optimization:**

The Dockerfile orders commands strategically:

```dockerfile
COPY *.csproj ./           # Layer 1: Small, rarely changes
RUN dotnet restore        # Layer 2: Large, cached unless .csproj changes
COPY . .                  # Layer 3: Changes frequently
RUN dotnet publish        # Layer 4: Only re-runs if Layer 3 changed
```

**Example:** If I fix a typo in Program.cs:
- Layers 1-2 use cache (no re-download of NuGet packages) ✅
- Layer 3 rebuilds (source code changed)
- Layer 4 recompiles

Without this ordering, every code change would re-download packages.


### .dockerignore File

```
bin/
obj/
.git/
.gitignore
.vs/
*.user
*.dll
*.exe
*.pdb
appsettings.Development.json
.DS_Store
node_modules/
```

**Purpose:** When Docker builds, it copies the "build context" (all files in the directory). Excluding unnecessary files speeds up the build and prevents large files from being added to the image.

### Local Container Testing

```bash
# Build image locally
docker build -t cicd-devops-app .

# Run container locally
docker run -p 8080:8080 cicd-devops-app

# Test in another terminal
curl http://localhost:8080
# Output: Hello from CI/CD Pipeline! Version 1.0

# Stop container
docker stop $(docker ps -q)
```

---

## Azure DevOps Pipeline

The pipeline is the **orchestrator** that automates the entire build-and-deploy process.

### Azure DevOps Organization & Project Setup

#### Organization Creation

1. Went to https://dev.azure.com
2. Signed in with Microsoft account (same as Azure subscription)
3. Created organization: **GrandeOps**
4. Created project: **taku-devops** (Private visibility)

<img width="1911" height="916" alt="image" src="https://github.com/user-attachments/assets/fc62e6b7-d2a9-49f5-bd78-ff6123db5b3b" />


#### Repository Setup

Created an Azure Repos Git repository inside the taku-devops project and pushed code:

```bash
# Clone the empty repository
git clone https://dev.azure.com/GrandeOps/taku-devops/_git/cicd-devops-app
cd cicd-devops-app

# Add all local files
git add .

# Commit
git commit -m "Initial commit: C# app with Dockerfile and pipeline"

# Push to main branch
git push -u origin main
```

<img width="1916" height="898" alt="image" src="https://github.com/user-attachments/assets/98480ba6-058a-4595-a0ca-e464fc11bd14" />


### Service Connections

Service connections are **authentication credentials** that allow Azure DevOps to act on your behalf in Azure and ACR.

#### Service Connection 1: Azure Container Registry

**Purpose:** Allows pipeline to push images to ACR

**Creation Steps:**

1. Project Settings (bottom left) → Service connections → New service connection
2. Type: Docker Registry
3. Registry type: Azure Container Registry
4. Azure subscription: taku-devops-lab
5. Azure container registry: acrciCDdemotm
6. Service connection name: `acrServiceConnection`
7. Save

<img width="1909" height="910" alt="image" src="https://github.com/user-attachments/assets/b9ca49a0-53de-4fba-b8e9-ddd8e68d25dc" />


**What this connection does:**
When the pipeline runs the Docker@2 task, it uses this connection to authenticate to ACR and push the image.

#### Service Connection 2: Azure Resource Manager

**Purpose:** Allows pipeline to deploy to App Service

**Creation Steps:**

1. Project Settings → Service connections → New service connection
2. Type: Azure Resource Manager
3. Authentication: Service principal (automatic)
4. Scope level: Subscription
5. Subscription: taku-devops-lab
6. Resource group: rg-cicd-demo (limits access to just this resource group)
7. Service connection name: `azureServiceConnection`
8. Save

<img width="1892" height="886" alt="image" src="https://github.com/user-attachments/assets/e033eeaa-a7b9-4c85-a73d-69d41f55386b" />


**What this connection does:**
When the pipeline runs the AzureWebAppContainer@1 task, it uses this connection to authenticate to Azure and update the App Service.

### Pipeline YAML Configuration

**File:** `azure-pipelines.yml` (root of repository)

```yaml
trigger:

  branches:

    include:

      - main

pool:

  vmImage: 'ubuntu-latest'

  

variables:

  acrName: 'acrciCDdemotm'

  imageName: 'cicd-devops-app'

  acrServiceConnection: 'acrServiceConnection'

  azureServiceConnection: 'azureServiceConnection'

  appServiceName: 'app-cicd-demo-tm'

  

stages:

- stage: Build

  displayName: 'Build and Push Docker Image'

  jobs:

  - job: BuildAndPush

    steps:

    - task: Docker@2

      displayName: 'Build and push image to ACR'

      inputs:

        containerRegistry: '$(acrServiceConnection)'

        repository: '$(imageName)'

        command: 'buildAndPush'

        Dockerfile: '**/Dockerfile'

        tags: |

          $(Build.BuildId)

          latest

  

- stage: Deploy

  displayName: 'Deploy to App Service'

  dependsOn: Build

  jobs:

  - job: Deploy

    steps:

    - task: AzureWebAppContainer@1

      displayName: 'Deploy to Azure Web App'

      inputs:

        azureSubscription: '$(azureServiceConnection)'

        appName: '$(appServiceName)'

        containers: '$(acrName).azurecr.io/$(imageName):latest'

        appSettings: '-WEBSITES_PORT 8080'
```

### Pipeline Variables Explained

Each variable is a placeholder that gets substituted when the pipeline runs:

| Variable                 | Value                  | Used In                    |
| ------------------------ | ---------------------- | -------------------------- |
| `acrName`                | acrciCDdemotm          | Docker registry URL        |
| `imageName`              | cicd-devops-app        | Docker repository name     |
| `latest`                 | latest                 | Image tag (unique per run) |
| `acrServiceConnection`   | acrServiceConnection   | ACR authentication         |
| `azureServiceConnection` | azureServiceConnection | Azure authentication       |
| `appSettings`            | -WEBSITES_PORT 8080    | Web app config             |

### Pipeline Execution Flow

When I run `git push origin main`:

```
1. Git webhook triggers Azure DevOps
   ↓
2. Pipeline starts with Build stage
   ↓
3. Agent clones repository
   ↓
4. Docker@2 task:
   - Builds image using Dockerfile
   - Tags with Build.BuildId (e.g., 124)
   - Authenticates to ACR using acrServiceConnection
   - Pushes image to ACR
   ↓
5. Build stage completes successfully
   ↓
6. Deploy stage starts (dependsOn: Build)
   ↓
7. AzureWebAppContainer@1 task:
   - Authenticates to Azure using azureServiceConnection
   - Pulls image from ACR
   - Updates App Service to run new image
   - App Service stops old container
   - App Service starts new container
   ↓
8. Container pulls image and starts
   ↓
9. Public URL (https://app-cicd-demo-tm.azurewebsites.net)
   now serves the new version
   ↓
10. Total time: ~3.5 minutes
```
<img width="1912" height="904" alt="image" src="https://github.com/user-attachments/assets/ec8fd5cf-2bbb-476b-87c4-ce7ecbff0f30" />

---

## Authentication & Security

This section explains the complete authentication flow and security decisions.

### Authentication Configurations

```
Azure DevOps Pipeline
├── Task 1: Docker@2
│   └── Uses: acrServiceConnection
│       ├── Type: Docker Registry
│       ├── Target: acrciCDdemotm.azurecr.io
│       └── Auth: Service Principal credentials
│           (stored securely in Azure DevOps)
│
└── Task 2: AzureWebAppContainer@1
    └── Uses: azureServiceConnection
        ├── Type: Azure Resource Manager
        ├── Target: Azure subscription
        └── Auth: Service Principal credentials
            (stored securely in Azure DevOps)

App Service (at runtime)
├── Managed Identity: app-cicd-demo-tm
│   (assigned when app starts)
├── Tries to pull image from ACR
└── Azure validates identity + permissions
    └── ACR grants image access
```

### Service Principal vs Managed Identity

The pipeline uses **Service Principals** (via service connections).
The App Service uses **Managed Identity** (system-assigned).

| Approach | Used By | Credentials | Rotation | Risk |
|----------|---------|-------------|----------|------|
| Service Principal | Pipeline | Generated password | Manual | Requires secret rotation |
| Managed Identity | App Service | None (Azure manages) | Automatic | Zero exposed secrets |

**Decision rationale:** 
- Pipeline needs to authenticate from an external system (Azure DevOps) → Service Principals (only way Azure DevOps can auth)
- App Service needs to authenticate to ACR → Managed Identity (simpler, more secure)

### Security Principles Applied

#### Principle 1: Least Privilege

Each identity has **only** the permissions it needs:
- Pipeline service principal: Can push to ACR (Docker task), can deploy to App Service (deploy task)
- App Service managed identity: Can ONLY pull images from ACR (AcrPull role)

#### Principle 2: No Hardcoded Credentials

- Service connection credentials: Stored in Azure DevOps secret vault
- App Service auth: Uses managed identity (no credentials at all)
- ACR access: No username/password in pipeline code

#### Principle 3: Role-Based Access Control (RBAC)

Instead of "allow all on ACR," the RBAC assignment says:
```
"app-cicd-demo-tm" managed identity → AcrPull role → acrciCDdemotm ACR
```

This is precise, auditable, and revocable.

---

## Troubleshooting & Problem-Solving

This section documents real issues encountered and how they were resolved.

### Issue #1: ACR Authentication Failure - Managed Identity Token Exchange

**Error Message:**
```
Failed to pull image: acrciCDdemotm.azurecr.io/cicd-devops-app:1. 
Image pull failed with forbidden or unauthorized. 
Check registry credentials.

ACRTokenRetrievalFailure
Status Code: Unauthorized
```

#### Initial Configuration

- ✅ Managed identity assigned to App Service
- ✅ AcrPull role granted on ACR for the Web App


#### Diagnosis

Managed identity uses a multi-step authentication flow:

```
1. App Service requests Azure token for its managed identity
   ↓
2. Azure issues identity token
   ↓
3. App Service exchanges token with ACR (THIS STEP FAILED)
   ↓
4. ACR validates and returns registry token
   ↓
5. App Service pulls image
```

**The error occurred at step 3** — the token exchange between App Service and ACR was failing, even though the configuration was correct on paper.

#### Root Causes Investigated

1. **Managed identity not fully propagated** — Role assignment takes 5-10 minutes to propagate
2. **App Service caching stale identity info** — Sometimes platform caches credentials
3. **Token expiration** — F1 tier quotas might affect token management
4. **Platform issue** — Rare race condition in Azure's identity token exchange

#### Solution Applied

**Switched to admin credentials** (temporary workaround):

```bash
# Get ACR admin credentials
az acr credential show --name acrciCDdemotm --resource-group rg-cicd-demo

# In App Service Deployment Center:
# Manually configured with admin username/password
```

**Immediate result:** Image pulled successfully, container started.

```
Image acrciCDdemotm.azurecr.io/cicd-devops-app:4 is pulled from registry
Container is running
Site startup probe succeeded
```

#### Why Switching to Admin Credentials Worked

Admin credentials use a simpler authentication path:

```
ACR username/password → ACR validates → Registry token → Image pull
```

No token exchange, no managed identity complexity, direct username/password validation.

#### Resolution & Learning

- **Short term:** Used admin credentials (works, less secure)
- **Long term:** Managed identity is the correct approach; issue was platform-side propagation as-well as F1 tier limitation for the App Service.
- **Lesson:** In cloud infrastructure, configuration "looks right" but implementation takes time; always test simpler methods first when troubleshooting

### Issue #2: F1 Quota Exceeded

**Error Message:**
```
Error 403 - This web app is stopped.
The web app you have attempted to reach is currently stopped and does not accept any requests.
```

**When checking status:**
```bash
az webapp show --name app-cicd-demo-tm --resource-group rg-cicd-demo --query state -o tsv
# Output: QuotaExceeded
```

#### Cause

The F1 (Free) tier has severe quota limits:
- Limited CPU/memory allocation
- Limited restart count per day
- Resource sharing with other F1 apps

After multiple troubleshooting attempts (restarting, reconfiguring), the quota was exhausted.

#### Solution

**Option 1 (Used):** Wait for daily quota reset (midnight UTC)
- F1 quotas reset daily
- Waited until next day
- Quota available again

**Option 2 (Alternative):** Upgrade to B1 tier
```bash
az appservice plan update --name plan-cicd-demo --sku B1 --resource-group rg-cicd-demo
# Cost: ~$10/month
```

#### Learning

- F1 is excellent for learning, but extremely resource-constrained
- For production use, B1 (Basic) tier is minimum viable
- Quota exhaustion is specific to F1; B1+ has no such limits

---

## Key Learnings

### Technical Insights

1. **Multi-stage Docker builds are essential** — Reduced image size from 2GB to 150MB; this is standard practice

2. **Managed identity is the standard for cloud auth** — No passwords to leak, automatic rotation, built-in to Azure; worth the complexity

3. **Service connections encrypt secrets** — Azure DevOps stores service connection credentials in a vault; pipelines don't expose them in logs

4. **Tagging strategy matters** — Using Build.BuildId ensures each deployment is traceable; could rollback to Build #123 specifically if needed 

5. **RBAC is a security cornerstone** — Granting "pull only" rather than "admin" means a compromised App Service can't delete ACR images

### DevOps Principles

1. **Automation reduces human error** — Manual deployments are error-prone; this pipeline is consistent every time

2. **Configuration should be code** — The pipeline is defined in `azure-pipelines.yml` (checked into Git), not in Portal UI; allows review and history

3. **Fail fast** — Test locally (Docker) before pushing to cloud; caught issues early

4. **Monitor and Log** — Implementing robust monitoring and logging ensures issues can be detected, diagnosed, and remediated efficiently.

### Problem-Solving Approach

When faced with the managed-identity auth error:
1. Confirmed configuration looked correct (Portal was right)
2. Tested simpler alternative (admin credentials)
3. Diagnosed that the alternative worked (ruled out image/code issues)
4. Concluded it was an infrastructure issue, not application issue
5. Documented findings for future reference

This methodical approach is more valuable than "it worked" without understanding why.

---

## Deployment Walkthrough

This section walks through a complete deployment from code change to live update.

### Step 1: Make a Code Change

In `Program.cs` & `azure-pipelines.yml`, I changed the following:

<img width="1911" height="797" alt="image" src="https://github.com/user-attachments/assets/8d3a203e-f83e-478f-bd50-c24b7f2bda93" />


### Step 2: Commit and Push

```bash
git add .
git commit -m "Update message to verify end-to-end deployment"
git push origin main
```


### Step 3: Pipeline Triggers (Automatic)

Azure DevOps webhook detects the push and immediately triggers the pipeline.

<img width="1914" height="739" alt="image" src="https://github.com/user-attachments/assets/ad005716-3bbe-4740-accb-a1333d15a7c2" />


### Step 4: Build Stage Executes

Build agent starts:
1. Clones repository
2. Reads Dockerfile
3. Builds Docker image (2 stages)
4. Tags with Build ID (125)
5. Pushes to ACR

<img width="1915" height="804" alt="image" src="https://github.com/user-attachments/assets/529ce91b-6cb1-44ba-944e-ad41e2110e9f" />


### Step 5: Deploy Stage Executes

Once build succeeds, deploy stage starts:
1. Authenticates to Azure
2. Pulls image from ACR
3. Updates App Service configuration
4. Container restarts

<img width="1913" height="900" alt="image" src="https://github.com/user-attachments/assets/ad50f45d-adfc-4041-bea2-ab1e753ef223" />


### Step 6: Check Email Notification 

<img width="1918" height="825" alt="image" src="https://github.com/user-attachments/assets/5a128020-3591-472f-9cc5-baeba02c9b6c" />

<img width="1897" height="897" alt="image" src="https://github.com/user-attachments/assets/91360051-80c3-41b5-b035-eb872813fdb0" />


### Step 7: Verify Live Update

<img width="1820" height="817" alt="image" src="https://github.com/user-attachments/assets/ecfaafb2-bf13-489f-8541-f0f5b37f6c02" />


### Step 8: Check ACR Repo to see the new image tag

Check pipeline history to confirm which build is running:

<img width="1917" height="792" alt="image" src="https://github.com/user-attachments/assets/8eff1947-2e83-46ed-85aa-c371ea0641da" />


---

## Conclusion

This project demonstrates **end-to-end DevOps in Azure**, from infrastructure provisioning through automated deployment. The pipeline is simple (2 stages, 2 tasks) but encompasses core CI/CD principles:

- **Automation:** Every code push triggers the pipeline
- **Security:** Managed identity + RBAC, no hardcoded secrets
- **Traceability:** Unique build ID tags, full audit trail
- **Reliability:** Consistent deployments, health checks
- **Cost efficiency:** ~$5/month infrastructure

The troubleshooting section shows real problem-solving and domain knowledge—configuration doesn't always work perfectly, and methodical diagnosis is a key DevOps skill.

This project is a solid foundation for understanding modern deployment pipelines and could be extended to include:
- Automated testing stage (unit tests before build)
- Staging slot with blue-green deployment (Identical to Production)
- Azure Monitor alerting
- Kubernetes (AKS) deployment instead of App Service
- Infrastructure-as-Code (Terraform) for resource provisioning

---
