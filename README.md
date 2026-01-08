## First git clone to the project 
### https://github.com/Habify25/api.git

## Then its important to create a brantch when working on a branch and then merge to the main branch 
## Create a branch
### git checkout -b <new-branch-name>

## Pusht the new branch 
### git push -u origin <new-branch-name>

## Packages to install (Habify, PostgreSQL, Identity + JWT)
### Required NuGet packages
#### Infrastructure / Data (EF Core + PostgreSQL)
    Microsoft.EntityFrameworkCore
    Microsoft.EntityFrameworkCore.Design
    Microsoft.EntityFrameworkCore.Tools
    Npgsql.EntityFrameworkCore.PostgreSQL
#### JWT Authentication
    Microsoft.AspNetCore.Authentication.JwtBearer
    System.IdentityModel.Tokens.Jwt
#### Swagger 
    Swashbuckle.AspNetCore

#### Test swagger
localhost.../swagger/route

## How to run

```bash
cd src/Habify.Api
dotnet build
dotnet run

