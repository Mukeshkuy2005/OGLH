OGLH/
│
├── .vs/
│
├── src/
│   │
│   ├── Application/
│   │   ├── bin/
│   │   │   └── Debug/net8.0/
│   │   ├── DTOs/
│   │   │   ├── AuthResultDto.cs
│   │   │   ├── UserDto.cs
│   │   │   ├── UserLoginDto.cs
│   │   │   ├── UserRegisterDto.cs
│   │   │   └── UserResponseDto.cs
│   │   ├── Features/
│   │   │   └── Auth/
│   │   │       ├── Commands/
│   │   │       │   ├── LoginUserCommand.cs
│   │   │       │   └── RegisterUserCommand.cs
│   │   │       ├── Handlers/
│   │   │       │   ├── LoginUserHandler.cs
│   │   │       │   └── RegisterUserHandler.cs
│   │   │       └── Validators/
│   │   │           ├── LoginUserValidator.cs
│   │   │           └── RegisterUserValidator.cs
│   │   ├── Interfaces/
│   │   │   ├── IJwtService.cs
│   │   │   ├── IUserRepository.cs
│   │   │   └── IUserService.cs
│   │   ├── Services/
│   │   │   ├── BCryptPasswordHasher.cs
│   │   │   ├── IJwtTokenService.cs
│   │   │   ├── IPasswordHasher.cs
│   │   │   ├── UserService.cs
|   |   |   |--JwtTokenService.cs
│   │   |── DependencyInjection.cs
│   │   └── OGLH.Application.csproj
│   │
│   ├── Domain/
│   │   ├── bin/
│   │   │   └── Debug/net8.0/
│   │   ├── Common/
│   │   ├── Entities/
│   │   │   ├── Assignment.cs
│   │   │   ├── AssignmentStatus.cs
│   │   │   ├── AuditLog.cs
│   │   │   ├── Badge.cs
│   │   │   ├── Class.cs
│   │   │   ├── ClassJoinCode.cs
│   │   │   ├── Enrollment.cs
│   │   │   ├── Leaderboard.cs
│   │   │   ├── Lesson.cs
│   │   │   ├── LessonBundle.cs
│   │   │   ├── OfflineEvent.cs
│   │   │   ├── Progress.cs
│   │   │   ├── Quiz.cs
│   │   │   ├── School.cs
│   │   │   └── User.cs
│   │   ├── Enums/
│   │   │   └── Role.cs
│   │   ├── Events/
│   │   ├── ValueObjects/
│   │   │   └── Email.cs
│   │   └── OGLH.Domain.csproj
│   │
│   ├── Infrastructure/
│   │   ├── bin/
│   │   ├── Configurations/
│   │   │   └── InfrastructureServiceRegistration.cs
│   │   ├── Data/
│   │   │   └── ApplicationDbContext.cs
│   │   ├── Persistence/
│   │   │   ├── Configurations/
│   │   │   │   ├── ClassConfiguration.cs
│   │   │   │   ├── QuizConfiguration.cs
│   │   │   │   └── UserConfiguration.cs
│   │   │   ├── Context/
│   │   │   │   └── 
│   │   │   ├── Repositories/
│   │   │   │   ├── IRepository.cs
│   │   │   │   ├── Repository.cs
│   │   │   │   └── UserRepository.cs
│   │   │   |── Seed/
|   |   |   |── AppDbContext.cs
│   │   ├── Services/
│   │   │   ├── JwtService.cs
│   │   |── DependencyInjection.cs
│   │   └── OGLH.Infrastructure.csproj
│   │
│   ├── Shared/
│   │   ├── bin/
│   │   ├── Common/
│   │   ├── Exceptions/
│   │   │   └── ApiException.cs
│   │   ├── Helpers/
│   │   │   └── PasswordHasher.cs
│   │   └── OGLH.Shared.csproj
│   │
│   ├── WebAPI/
│   │   ├── bin/
│   │   ├── Controllers/
│   │   │   └── AuthController.cs
│   │   ├── DTOs/
│   │   │   └── Auth/
│   │   │       ├── UserLoginRequest.cs
│   │   │       └── UserRegisterRequest.cs
│   │   ├── Extensions/
│   │   │   └── ServiceExtensions.cs
│   │   ├── Middleware/
│   │   │   └── ErrorHandlingMiddleware.cs
│   │   ├── Models/
│   │   ├── Validators/
│   │   │   ├── UserLoginRequestValidator.cs
│   │   │   └── UserRegisterRequestValidator.cs
│   │   ├── appsettings.Development.json
│   │   ├── appsettings.json
│   │   ├── OGLH.WebAPI.csproj
│   │   ├── OGLH.WebAPI.http
│   │   └── Program.cs
│   │
│   └── tests/
|        |--IntegrationTests
|        |--UnitTests
│
├── OGLH.sln
└── Readme.txt
