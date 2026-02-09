# Local Deployment Process

Follow these steps to deploy the application locally:

## 1. Get deployment artifacts
- **Run the pipeline** to:
  - Build the React App.
  - Publish the Api.

## 2. Retrieve Build Artifacts
- Download the following artifacts from the pipeline:
  - `publish-dotnet-project`
  - `build-react-project`

## 3. Start the API
- Navigate to the **published Api folder** in PowerShell.
- Set the required environment variables:
   - `EmailSenderOptions__Password`
      ```sh
      set EmailSenderOptions__Password="value"
   - `ConnectionStrings__DefaultConnection`
      ```sh
      set ConnectionStrings__DefaultConnection="value"
    - `NutritionixApiOptions__AppId`
      ```sh
      set NutritionixApiOptions__AppId="value"
    - `NutritionixApiOptions__AppKey`
      ```sh
      set NutritionixApiOptions__AppKey="value"
- Run the API:
   ```sh
   dotnet NutritionalRecipeBook.Api.dll

## 4. Serve the React App
- Navigate to the **built React App folder** in PowerShell.
- Run the following command to start the React App:
   ```sh
   serve -s build

# NutritionalRecipeBook in Azure

## Hosting project

### 1. Create Server with SQL Database
- Set **Allow Azure services and resources to access this server** to **Yes** in **Firewall settings** of the server.
- Add client IP.

### 2. Create Web App for NutritionalRecipeBookApi
- Add `EmailSenderOptions--Password` environment variable in **Configuration**.
- Add `NutritionixApiOptions--AppId` environment variable in **Configuration**.
- Add `NutritionixApiOptions--AppKey` environment variable in **Configuration**.
- Add connection string to the SQL Database in **Configuration**.

### 3. Create Web App for NutritionalRecipeBookUI

## Deploying to Azure

Follow these steps to deploy the application to Azure:

### 1. Get deployment artifacts
- **Run the pipeline** to:
  - Build the React app.
  - Publish the API.

### 2. Retrieve Build Artifacts
- Download the following artifacts from the pipeline:
  - `publish-dotnet-project`
  - `build-react-project`

### 3. Deploy Api to Web App
- Upload published Api using **Advanced Tools**.

### 4. Deploy React App to Web App
- Upload built React App folder using **Advanced Tools**.