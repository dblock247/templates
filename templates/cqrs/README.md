### Editor Config
The projects default coding style can be configured in the `.editorconfig` file in the projects root directory.
> See: [EditorConfig.org](https://editorconfig.org/)

### Central Package Management
The project uses `Directory.Packages.props` in the root directory to govern packages for the whole project.
> See: [Introducting Central Package Management](https://devblogs.microsoft.com/dotnet/introducing-central-package-management/)

The process can be done manully by creating the new file and populating it with the packages from accross the project and
making the necessary updates in the csproj file. Or you can use a dotnet tool found **[here](https://github.com/Webreaper/CentralisedPackageConverter)**

### Build Customization
The projects uses both `Directory.Build.props` and `Directory.Build.targets` to customize the builds by folder.
> See: [Customize the build by folder](https://learn.microsoft.com/en-us/visualstudio/msbuild/customize-by-directory?view=visualstudio)


### AspNetCore Pipeline
> See: [Filters in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/mvc/controllers/filters?view=aspnetcore-10.0)

### AspNetCore Middleware
> See: [ASP.NET Core Middleware](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/middleware/?view=aspnetcore-10.0)
