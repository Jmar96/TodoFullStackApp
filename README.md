# TodoFullStackApp
(Dotnet Refresher) Create simple Todo Restful API project built in .NET Web API + Entity Framework + PostgreSQL for backend and React + Vite for Frontend



#### Migrate to Database
Create the actual database and table in PostgreSQL! Make sure you are inside the backend folder in your terminal and run:
dotnet ef migrations add InitialCreate
dotnet ef database update



#### Update Entity Framework Core
To update your Entity Framework Core tools globally in the terminal, run:
dotnet tool update --global dotnet-ef

If installed locally in your specific project folder (rather than globally), omit the --global flag:
dotnet tool update dotnet-ef
