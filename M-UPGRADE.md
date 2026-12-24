# M-UPGRADE: dot-7 (ASP.NET MVC to ASP.NET Core MVC on .NET 10)

## Job
- Application: dot-7
- Component: dot-7
- Stack: ASP.NET MVC
- Build tool: MSBuild
- Current version: ASP.NET MVC 5.2.3 on .NET Framework 4.5.2
- Target version: ASP.NET Core MVC on .NET 10.0

## Analysis summary
- totalIssues: 84
- criticalIssues: 11
- highIssues: 37
- mediumIssues: 27
- lowIssues: 9
- estimatedEffort: 30-50 hours
- migrationComplexity: Medium
- deprecatedApisFound: 40
- breakingChanges: 60
- compatibilityScore: 25
- projectInfo: projectType: dotnet,mvc, currentFramework: ASP.NET MVC 5.2.3 on .NET Framework 4.5.2, targetFramework: ASP.NET Core MVC on .NET 10, packagesAnalyzed: 26, controllersFound: 4, viewsFound: 21

## Analysis issues
### issue-1 - Legacy non-SDK web application project on .NET Framework 4.5.2
- severity: critical
- category: mvc-migration
- filePath: ContosoUniversity/ContosoUniversity.csproj
- lineNumber: 18
- description: The project targets v4.5.2 with ProjectTypeGuids of a web application project and OutputType Library, which dotnet build for net10.0 cannot build.
- remediation: Rewrite ContosoUniversity.csproj as an SDK-style Microsoft.NET.Sdk.Web project with <TargetFramework>net10.0</TargetFramework> and PackageReference items (EntityFramework 6.5.x, System.Data.SqlClient, the PagedList and Application Insights replacements) and remove ProjectTypeGuids, the HintPath Reference items, the explicit Compile/Content/EmbeddedResource lists, the WebApplication.targets imports and the MvcBuildViews and AspNetCompiler targets and keep the single project listed in ContosoUniversity.sln and add a Program.cs that takes over Global.asax and App_Start.

### issue-2 - Build-only compiler package imports in the project file
- severity: high
- category: package-compatibility
- filePath: ContosoUniversity/ContosoUniversity.csproj
- lineNumber: 2
- description: The project imports Microsoft.Net.Compilers and Microsoft.CodeDom.Providers.DotNetCompilerPlatform .props files from ..\packages, which do not exist for an SDK-style net10.0 build and replace the C# compiler with a 2016 one.
- remediation: Delete both Import lines (lines 2 and 3) and the two Reference/HintPath items for these packages when rewriting the project file.

### issue-3 - EnsureNuGetPackageBuildImports target checks packages folder
- severity: medium
- category: package-compatibility
- filePath: ContosoUniversity/ContosoUniversity.csproj
- lineNumber: 326
- description: The EnsureNuGetPackageBuildImports target raises an error when ..\packages\... props files are missing, which they always are with PackageReference restore.
- remediation: Remove the EnsureNuGetPackageBuildImports target and the MvcBuildViews target when converting to the SDK-style project.

### issue-4 - AssemblyInfo attributes duplicate the SDK generated ones
- severity: medium
- category: mvc-migration
- filePath: ContosoUniversity/Properties/AssemblyInfo.cs
- lineNumber: 8
- description: An SDK-style project generates assembly attributes itself, so the AssemblyTitle, AssemblyVersion and similar attributes in AssemblyInfo.cs fail the build with CS0579 duplicate attribute.
- remediation: Delete Properties/AssemblyInfo.cs and move the version and product values into the project file properties (or set GenerateAssemblyInfo to false).

### issue-5 - Global.asax application file
- severity: high
- category: mvc-migration
- filePath: ContosoUniversity/Global.asax
- lineNumber: 5
- description: Global.asax with <%@ Application %> is not used by ASP.NET Core and the MvcApplication class it points to cannot compile.
- remediation: Delete Global.asax and Global.asax.cs and create Program.cs with WebApplication.CreateBuilder, AddControllersWithViews, the DbContext and EF configuration registration, UseExceptionHandler, UseStaticFiles, UseRouting and MapControllerRoute.

### issue-6 - MvcApplication derives from System.Web.HttpApplication
- severity: critical
- category: system-web
- filePath: ContosoUniversity/Global.asax.cs
- lineNumber: 9
- description: Global.asax.cs uses System.Web.HttpApplication, AreaRegistration, GlobalFilters, RouteTable and BundleTable, none of which exist on .NET 10.
- remediation: Remove the class and move Application_Start work to Program.cs: AddControllersWithViews with the global filters, MapControllerRoute for the default route {controller=Home}/{action=Index}/{id?}, no AreaRegistration (the project has no Areas), the bundles replaced by static files and the EF interceptors registered in a DbConfiguration.

### issue-7 - RouteConfig uses System.Web.Routing and MapRoute
- severity: high
- category: mvc-migration
- filePath: ContosoUniversity/App_Start/RouteConfig.cs
- lineNumber: 14
- description: RouteCollection, IgnoreRoute, MapRoute and UrlParameter.Optional do not exist in ASP.NET Core.
- remediation: Delete RouteConfig.cs and in Program.cs call app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}") and drop the .axd IgnoreRoute so every URL stays the same.

### issue-8 - FilterConfig registers System.Web.Mvc HandleErrorAttribute
- severity: high
- category: mvc-migration
- filePath: ContosoUniversity/App_Start/FilterConfig.cs
- lineNumber: 10
- description: GlobalFilterCollection and HandleErrorAttribute do not exist in ASP.NET Core.
- remediation: Delete FilterConfig.cs and add app.UseExceptionHandler("/Home/Error") (with an Error action returning the existing Views/Shared/Error.cshtml) in Program.cs for non-development environments.

### issue-9 - BundleConfig uses System.Web.Optimization
- severity: high
- category: system-web
- filePath: ContosoUniversity/App_Start/BundleConfig.cs
- lineNumber: 10
- description: ScriptBundle, StyleBundle and BundleCollection do not exist on .NET 10 and the bundle URLs are not served.
- remediation: Delete BundleConfig.cs and serve the same files from wwwroot with UseStaticFiles: jquery-1.10.2.js, jquery.validate*.js, modernizr-2.6.2.js, bootstrap.js and respond.js, and bootstrap.css and Site.css, referenced by script and link tags in _Layout.cshtml (or LigerShark.WebOptimizer.Core for bundling).

### issue-10 - Application Insights HTTP module in system.web httpModules
- severity: medium
- category: system-web
- filePath: ContosoUniversity/Web.config
- lineNumber: 21
- description: The httpModules entry registers ApplicationInsightsHttpModule, an HTTP module that ASP.NET Core does not load.
- remediation: Delete the entry and register telemetry with builder.Services.AddApplicationInsightsTelemetry() from Microsoft.ApplicationInsights.AspNetCore with the instrumentation key in appsettings.json, or drop telemetry.

### issue-11 - Application Insights module in system.webServer modules
- severity: medium
- category: system-web
- filePath: ContosoUniversity/Web.config
- lineNumber: 57
- description: The system.webServer modules entry loads the managed ApplicationInsightsHttpModule, which is not part of the ASP.NET Core pipeline.
- remediation: Remove the modules section; the published web.config for IIS is generated by the SDK and Application Insights goes through AddApplicationInsightsTelemetry.

### issue-12 - entityFramework config section with LocalDB default connection factory
- severity: high
- category: data-access
- filePath: ContosoUniversity/Web.config
- lineNumber: 72
- description: ASP.NET Core and EF6 on modern .NET do not read the <entityFramework> section of Web.config, so the LocalDbConnectionFactory (mssqllocaldb) is lost, the default factory falls back to SQL Express and the context points at a different database; the application has no connectionStrings entry.
- remediation: Remove the configSections entityFramework section (line 9) and the <entityFramework> element and put the same settings in code in the existing DAL/SchoolConfiguration DbConfiguration class (SetDefaultConnectionFactory(new LocalDbConnectionFactory("mssqllocaldb")) and the SqlClient provider services) or add a ConnectionStrings:SchoolContext entry in appsettings.json that the SchoolContext constructor passes to base(), keeping the name ContosoUniversity.DAL.SchoolContext so the same database and __MigrationHistory are used. No database change is needed.

### issue-13 - system.codedom compilers section
- severity: low
- category: configuration
- filePath: ContosoUniversity/Web.config
- lineNumber: 62
- description: The system.codedom section configures the Roslyn CodeDom provider for runtime view compilation, which ASP.NET Core does not use.
- remediation: Delete the system.codedom section together with the Web.config file when appsettings.json is created.

### issue-14 - Views/Web.config Razor host and namespaces
- severity: high
- category: mvc-migration
- filePath: ContosoUniversity/Views/Web.config
- lineNumber: 11
- description: The system.web.webPages.razor section sets System.Web.Mvc.WebViewPage as page base and imports System.Web.Mvc, System.Web.Optimization and System.Web.Routing, which ASP.NET Core does not read and which do not exist.
- remediation: Delete Views/Web.config and add Views/_ViewImports.cshtml with @using ContosoUniversity, @using ContosoUniversity.Models and @addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers.

### issue-15 - BlockViewHandler HttpNotFoundHandler in Views/Web.config
- severity: low
- category: configuration
- filePath: ContosoUniversity/Views/Web.config
- lineNumber: 29
- description: The handler that blocks direct requests to view files is an IIS managed handler that does not apply on ASP.NET Core, where view files are never served directly.
- remediation: Remove it; only files under wwwroot are served, so keep Views outside wwwroot.

### issue-16 - ApplicationInsights.config is not read by ASP.NET Core
- severity: medium
- category: configuration
- filePath: ContosoUniversity/ApplicationInsights.config
- lineNumber: 0
- description: The XML telemetry initializers and modules reference System.Web based Microsoft.AI.* types that are not loaded on ASP.NET Core.
- remediation: Delete the file and configure Application Insights with AddApplicationInsightsTelemetry and appsettings.json (ApplicationInsights:ConnectionString) and remove the CopyToOutputDirectory item from the project.

### issue-17 - Microsoft.AspNet.Mvc 5.2.3 has no .NET 10 build
- severity: critical
- category: package-compatibility
- filePath: ContosoUniversity/packages.config
- lineNumber: 15
- description: The Microsoft.AspNet.Mvc package (System.Web.Mvc) is .NET Framework only and fails to restore for net10.0.
- remediation: Remove the package and rely on the Microsoft.NET.Sdk.Web shared framework (Microsoft.AspNetCore.Mvc) and delete packages.config.

### issue-18 - Microsoft.AspNet.Razor 3.2.3 has no .NET 10 build
- severity: critical
- category: package-compatibility
- filePath: ContosoUniversity/packages.config
- lineNumber: 16
- description: Microsoft.AspNet.Razor is a System.Web.Razor package for .NET Framework only.
- remediation: Remove the package; Razor is built into the Microsoft.NET.Sdk.Web SDK.

### issue-19 - Microsoft.AspNet.WebPages 3.2.3 has no .NET 10 build
- severity: critical
- category: package-compatibility
- filePath: ContosoUniversity/packages.config
- lineNumber: 18
- description: Microsoft.AspNet.WebPages (System.Web.WebPages, System.Web.Helpers) is .NET Framework only.
- remediation: Remove the package; the project uses no WebHelpers.

### issue-20 - Microsoft.AspNet.Web.Optimization 1.1.3 has no .NET 10 build
- severity: critical
- category: package-compatibility
- filePath: ContosoUniversity/packages.config
- lineNumber: 17
- description: System.Web.Optimization depends on System.Web and does not restore for net10.0.
- remediation: Remove the package and serve the scripts and styles as static files from wwwroot (or add LigerShark.WebOptimizer.Core).

### issue-21 - Microsoft.Web.Infrastructure has no .NET 10 build
- severity: critical
- category: package-compatibility
- filePath: ContosoUniversity/packages.config
- lineNumber: 22
- description: Microsoft.Web.Infrastructure supports System.Web dynamic module registration and is .NET Framework only.
- remediation: Remove the package.

### issue-22 - Antlr 3.4.1.9004 has no .NET 10 build
- severity: high
- category: package-compatibility
- filePath: ContosoUniversity/packages.config
- lineNumber: 3
- description: Antlr3.Runtime (a WebGrease dependency) has only a .NET Framework build and does not restore for net10.0.
- remediation: Remove the package together with WebGrease.

### issue-23 - WebGrease 1.5.2 has no .NET 10 build
- severity: high
- category: package-compatibility
- filePath: ContosoUniversity/packages.config
- lineNumber: 28
- description: WebGrease is a .NET Framework minifier used by System.Web.Optimization and does not restore for net10.0.
- remediation: Remove the package.

### issue-24 - Microsoft.CodeDom.Providers.DotNetCompilerPlatform is for the old runtime compiler
- severity: medium
- category: package-compatibility
- filePath: ContosoUniversity/packages.config
- lineNumber: 19
- description: The package provides the runtime compiler for ASP.NET Framework views and has no use or .NET 10 build.
- remediation: Remove the package.

### issue-25 - Microsoft.Net.Compilers 1.3.2 replaces the compiler
- severity: medium
- category: package-compatibility
- filePath: ContosoUniversity/packages.config
- lineNumber: 21
- description: This development dependency overrides the C# compiler with C# 6 and would break building C# of the .NET 10 SDK.
- remediation: Remove the package.

### issue-26 - EntityFramework 6.1.3 must move to 6.5.x
- severity: high
- category: data-access
- filePath: ContosoUniversity/packages.config
- lineNumber: 5
- description: EntityFramework 6.1.3 has only net40/net45 builds and does not restore for net10.0; EF 6.5.x runs on modern .NET.
- remediation: Add <PackageReference Include="EntityFramework" Version="6.5.1" /> (keep EF6, do not port to EF Core) and add System.Data.SqlClient for the SqlException/SqlError use in DAL and remove the EntityFramework and EntityFramework.SqlServer HintPath references; keep DbContext, models and Migrations code as they are. No database change.

### issue-27 - Microsoft.ApplicationInsights.Agent.Intercept 2.0.6 is .NET Framework only
- severity: high
- category: package-compatibility
- filePath: ContosoUniversity/packages.config
- lineNumber: 9
- description: The Agent.Intercept package has only net45 assemblies and does not restore for net10.0.
- remediation: Remove the package and add Microsoft.ApplicationInsights.AspNetCore if telemetry is kept.

### issue-28 - Microsoft.ApplicationInsights.DependencyCollector 2.2.0 is .NET Framework only
- severity: high
- category: package-compatibility
- filePath: ContosoUniversity/packages.config
- lineNumber: 10
- description: DependencyCollector 2.2.0 has only net45 assemblies and is replaced by the AspNetCore package.
- remediation: Remove the package and add Microsoft.ApplicationInsights.AspNetCore, which includes dependency collection.

### issue-29 - Microsoft.ApplicationInsights.PerfCounterCollector 2.2.0 is .NET Framework only
- severity: high
- category: package-compatibility
- filePath: ContosoUniversity/packages.config
- lineNumber: 11
- description: The performance counter collector 2.2.0 has only net45 assemblies.
- remediation: Remove the package; Microsoft.ApplicationInsights.AspNetCore brings its own counter collection.

### issue-30 - Microsoft.ApplicationInsights.Web 2.2.0 depends on System.Web
- severity: high
- category: system-web
- filePath: ContosoUniversity/packages.config
- lineNumber: 12
- description: The Web package (HTTP module, Microsoft.AI.Web) requires System.Web and has no .NET 10 build.
- remediation: Remove the package and add Microsoft.ApplicationInsights.AspNetCore with builder.Services.AddApplicationInsightsTelemetry().

### issue-31 - Microsoft.ApplicationInsights.WindowsServer 2.2.0 is .NET Framework only
- severity: high
- category: package-compatibility
- filePath: ContosoUniversity/packages.config
- lineNumber: 13
- description: The WindowsServer package has only net45 assemblies.
- remediation: Remove the package (included by the AspNetCore package where supported).

### issue-32 - Microsoft.ApplicationInsights.WindowsServer.TelemetryChannel 2.2.0 is .NET Framework only
- severity: high
- category: package-compatibility
- filePath: ContosoUniversity/packages.config
- lineNumber: 14
- description: The server telemetry channel 2.2.0 has only net45 assemblies.
- remediation: Remove the package (included by the AspNetCore package).

### issue-33 - PagedList 1.17.0.0 has no .NET 10 build
- severity: high
- category: package-compatibility
- filePath: ContosoUniversity/packages.config
- lineNumber: 25
- description: PagedList 1.17.0.0 is a net40 package; restoring it for net10.0 gives NU1701 and it is not supported.
- remediation: Replace the package with X.PagedList (the maintained netstandard fork of PagedList with the same IPagedList and ToPagedList API) and change the using PagedList; lines and the @model PagedList.IPagedList in views to the new namespace.

### issue-34 - PagedList.Mvc 4.5.0.0 depends on System.Web.Mvc
- severity: high
- category: package-compatibility
- filePath: ContosoUniversity/packages.config
- lineNumber: 26
- description: PagedList.Mvc (Html.PagedListPager) is built against System.Web.Mvc and cannot load on ASP.NET Core.
- remediation: Replace with X.PagedList.Mvc.Core and update Views/Students/Index.cshtml to the new pager helper and copy Content/PagedList.css to wwwroot.

### issue-35 - bootstrap 3.0.0 NuGet package delivers content files
- severity: low
- category: package-compatibility
- filePath: ContosoUniversity/packages.config
- lineNumber: 4
- description: The bootstrap NuGet package delivers CSS, JS and fonts into the project folders; files are only served from wwwroot on ASP.NET Core.
- remediation: Remove the package and move Content/bootstrap.css, bootstrap.min.css, Scripts/bootstrap.js, bootstrap.min.js and fonts/glyphicons-halflings-regular.* to wwwroot at the same version, keeping the relative ../fonts path so the glyphicons keep loading.

### issue-36 - jQuery 1.10.2 NuGet package delivers content files
- severity: low
- category: package-compatibility
- filePath: ContosoUniversity/packages.config
- lineNumber: 6
- description: The jQuery files in Scripts are not served unless moved to wwwroot.
- remediation: Remove the package and move Scripts/jquery-1.10.2.js and jquery-1.10.2.min.js (and .min.map) to wwwroot/Scripts at the same version.

### issue-37 - jQuery.Validation 1.11.1 NuGet package delivers content files
- severity: low
- category: package-compatibility
- filePath: ContosoUniversity/packages.config
- lineNumber: 7
- description: The validate scripts are not served unless moved to wwwroot.
- remediation: Remove the package and move Scripts/jquery.validate.js and jquery.validate.min.js to wwwroot/Scripts at the same version.

### issue-38 - Microsoft.jQuery.Unobtrusive.Validation 3.2.3 NuGet package delivers content files
- severity: low
- category: package-compatibility
- filePath: ContosoUniversity/packages.config
- lineNumber: 20
- description: The unobtrusive validation scripts are not served unless moved to wwwroot.
- remediation: Remove the package and move Scripts/jquery.validate.unobtrusive.js and its .min.js to wwwroot/Scripts at the same version.

### issue-39 - Modernizr 2.6.2 NuGet package delivers content files
- severity: low
- category: package-compatibility
- filePath: ContosoUniversity/packages.config
- lineNumber: 23
- description: modernizr-2.6.2.js is not served unless moved to wwwroot.
- remediation: Remove the package and move Scripts/modernizr-2.6.2.js to wwwroot/Scripts.

### issue-40 - Respond 1.2.0 NuGet package delivers content files
- severity: low
- category: package-compatibility
- filePath: ContosoUniversity/packages.config
- lineNumber: 27
- description: respond.js is not served unless moved to wwwroot.
- remediation: Remove the package and move Scripts/respond.js and respond.min.js to wwwroot/Scripts.

### issue-41 - CourseController uses System.Web.Mvc
- severity: critical
- category: system-web
- filePath: ContosoUniversity/Controllers/CourseController.cs
- lineNumber: 8
- description: Controller, ActionResult, SelectList, HttpStatusCodeResult and the Bind attribute come from System.Web.Mvc, which does not exist on .NET 10.
- remediation: Replace using System.Web.Mvc with using Microsoft.AspNetCore.Mvc and using Microsoft.AspNetCore.Mvc.Rendering and change ActionResult return types to IActionResult and keep the action names, routes and the SchoolContext field (or inject SchoolContext through the constructor and register it with AddScoped) and keep the Dispose override.

### issue-42 - HomeController uses System.Web.Mvc
- severity: critical
- category: system-web
- filePath: ContosoUniversity/Controllers/HomeController.cs
- lineNumber: 7
- description: Controller and ActionResult come from System.Web.Mvc, which does not exist on .NET 10.
- remediation: Replace using System.Web.Mvc with using Microsoft.AspNetCore.Mvc and change ActionResult return types to IActionResult and keep the About LINQ group-by query on EF6.

### issue-43 - InstructorController uses System.Web.Mvc
- severity: critical
- category: system-web
- filePath: ContosoUniversity/Controllers/InstructorController.cs
- lineNumber: 8
- description: Controller, ActionResult, SelectList, HttpStatusCodeResult and the Bind attribute come from System.Web.Mvc, which does not exist on .NET 10.
- remediation: Replace using System.Web.Mvc with using Microsoft.AspNetCore.Mvc and using Microsoft.AspNetCore.Mvc.Rendering and change ActionResult return types to IActionResult and keep the EF6 Include/Select and explicit Load calls unchanged.

### issue-44 - StudentsController uses System.Web.Mvc
- severity: critical
- category: system-web
- filePath: ContosoUniversity/Controllers/StudentsController.cs
- lineNumber: 8
- description: Controller, ActionResult, HttpStatusCodeResult, TryUpdateModel and the Bind attribute come from System.Web.Mvc, which does not exist on .NET 10.
- remediation: Replace using System.Web.Mvc with using Microsoft.AspNetCore.Mvc and change ActionResult return types to IActionResult and keep the query, sort and search logic and the Dispose override.

### issue-45 - HttpStatusCodeResult does not exist (CourseController Details)
- severity: medium
- category: mvc-migration
- filePath: ContosoUniversity/Controllers/CourseController.cs
- lineNumber: 30
- description: System.Web.Mvc.HttpStatusCodeResult is not in ASP.NET Core.
- remediation: Replace with return BadRequest(); and remove using System.Net if unused.

### issue-46 - HttpStatusCodeResult does not exist (CourseController Edit GET)
- severity: medium
- category: mvc-migration
- filePath: ContosoUniversity/Controllers/CourseController.cs
- lineNumber: 70
- description: System.Web.Mvc.HttpStatusCodeResult is not in ASP.NET Core.
- remediation: Replace with return BadRequest();.

### issue-47 - HttpStatusCodeResult does not exist (CourseController Delete)
- severity: medium
- category: mvc-migration
- filePath: ContosoUniversity/Controllers/CourseController.cs
- lineNumber: 103
- description: System.Web.Mvc.HttpStatusCodeResult is not in ASP.NET Core.
- remediation: Replace with return BadRequest();.

### issue-48 - HttpStatusCodeResult does not exist (InstructorController Details)
- severity: medium
- category: mvc-migration
- filePath: ContosoUniversity/Controllers/InstructorController.cs
- lineNumber: 60
- description: System.Web.Mvc.HttpStatusCodeResult is not in ASP.NET Core.
- remediation: Replace with return BadRequest();.

### issue-49 - HttpStatusCodeResult does not exist (InstructorController Edit GET)
- severity: medium
- category: mvc-migration
- filePath: ContosoUniversity/Controllers/InstructorController.cs
- lineNumber: 100
- description: System.Web.Mvc.HttpStatusCodeResult is not in ASP.NET Core.
- remediation: Replace with return BadRequest();.

### issue-50 - HttpStatusCodeResult does not exist (InstructorController Delete)
- severity: medium
- category: mvc-migration
- filePath: ContosoUniversity/Controllers/InstructorController.cs
- lineNumber: 133
- description: System.Web.Mvc.HttpStatusCodeResult is not in ASP.NET Core.
- remediation: Replace with return BadRequest();.

### issue-51 - HttpStatusCodeResult does not exist (StudentsController Details)
- severity: medium
- category: mvc-migration
- filePath: ContosoUniversity/Controllers/StudentsController.cs
- lineNumber: 73
- description: System.Web.Mvc.HttpStatusCodeResult is not in ASP.NET Core.
- remediation: Replace with return BadRequest();.

### issue-52 - HttpStatusCodeResult does not exist (StudentsController Edit GET)
- severity: medium
- category: mvc-migration
- filePath: ContosoUniversity/Controllers/StudentsController.cs
- lineNumber: 120
- description: System.Web.Mvc.HttpStatusCodeResult is not in ASP.NET Core.
- remediation: Replace with return BadRequest();.

### issue-53 - HttpStatusCodeResult does not exist (StudentsController EditPost)
- severity: medium
- category: mvc-migration
- filePath: ContosoUniversity/Controllers/StudentsController.cs
- lineNumber: 139
- description: System.Web.Mvc.HttpStatusCodeResult is not in ASP.NET Core.
- remediation: Replace with return BadRequest();.

### issue-54 - HttpStatusCodeResult does not exist (StudentsController Delete)
- severity: medium
- category: mvc-migration
- filePath: ContosoUniversity/Controllers/StudentsController.cs
- lineNumber: 165
- description: System.Web.Mvc.HttpStatusCodeResult is not in ASP.NET Core.
- remediation: Replace with return BadRequest();.

### issue-55 - HttpNotFound() does not exist (CourseController Details)
- severity: medium
- category: mvc-migration
- filePath: ContosoUniversity/Controllers/CourseController.cs
- lineNumber: 35
- description: Controller.HttpNotFound() is a System.Web.Mvc method; ASP.NET Core calls it NotFound().
- remediation: Replace with return NotFound();.

### issue-56 - HttpNotFound() does not exist (CourseController Edit GET)
- severity: medium
- category: mvc-migration
- filePath: ContosoUniversity/Controllers/CourseController.cs
- lineNumber: 75
- description: Controller.HttpNotFound() is a System.Web.Mvc method; ASP.NET Core calls it NotFound().
- remediation: Replace with return NotFound();.

### issue-57 - HttpNotFound() does not exist (CourseController Delete)
- severity: medium
- category: mvc-migration
- filePath: ContosoUniversity/Controllers/CourseController.cs
- lineNumber: 108
- description: Controller.HttpNotFound() is a System.Web.Mvc method; ASP.NET Core calls it NotFound().
- remediation: Replace with return NotFound();.

### issue-58 - HttpNotFound() does not exist (InstructorController Details)
- severity: medium
- category: mvc-migration
- filePath: ContosoUniversity/Controllers/InstructorController.cs
- lineNumber: 65
- description: Controller.HttpNotFound() is a System.Web.Mvc method; ASP.NET Core calls it NotFound().
- remediation: Replace with return NotFound();.

### issue-59 - HttpNotFound() does not exist (InstructorController Edit GET)
- severity: medium
- category: mvc-migration
- filePath: ContosoUniversity/Controllers/InstructorController.cs
- lineNumber: 105
- description: Controller.HttpNotFound() is a System.Web.Mvc method; ASP.NET Core calls it NotFound().
- remediation: Replace with return NotFound();.

### issue-60 - HttpNotFound() does not exist (InstructorController Delete)
- severity: medium
- category: mvc-migration
- filePath: ContosoUniversity/Controllers/InstructorController.cs
- lineNumber: 138
- description: Controller.HttpNotFound() is a System.Web.Mvc method; ASP.NET Core calls it NotFound().
- remediation: Replace with return NotFound();.

### issue-61 - HttpNotFound() does not exist (StudentsController Details)
- severity: medium
- category: mvc-migration
- filePath: ContosoUniversity/Controllers/StudentsController.cs
- lineNumber: 78
- description: Controller.HttpNotFound() is a System.Web.Mvc method; ASP.NET Core calls it NotFound().
- remediation: Replace with return NotFound();.

### issue-62 - HttpNotFound() does not exist (StudentsController Edit GET)
- severity: medium
- category: mvc-migration
- filePath: ContosoUniversity/Controllers/StudentsController.cs
- lineNumber: 125
- description: Controller.HttpNotFound() is a System.Web.Mvc method; ASP.NET Core calls it NotFound().
- remediation: Replace with return NotFound();.

### issue-63 - HttpNotFound() does not exist (StudentsController Delete)
- severity: medium
- category: mvc-migration
- filePath: ContosoUniversity/Controllers/StudentsController.cs
- lineNumber: 174
- description: Controller.HttpNotFound() is a System.Web.Mvc method; ASP.NET Core calls it NotFound().
- remediation: Replace with return NotFound();.

### issue-64 - [Bind(Include = ...)] named property does not exist (CourseController Create)
- severity: high
- category: mvc-migration
- filePath: ContosoUniversity/Controllers/CourseController.cs
- lineNumber: 52
- description: The ASP.NET Core BindAttribute takes the property list as its constructor argument and has no Include property, so the named argument fails to compile.
- remediation: Change to [Bind("CourseID,Title,Credits,DepartmentID")] and keep the same field list so overposting protection stays.

### issue-65 - [Bind(Include = ...)] named property does not exist (CourseController Edit)
- severity: high
- category: mvc-migration
- filePath: ContosoUniversity/Controllers/CourseController.cs
- lineNumber: 86
- description: The ASP.NET Core BindAttribute has no Include property, so the named argument fails to compile.
- remediation: Change to [Bind("CourseID,Title,Credits,DepartmentID")].

### issue-66 - [Bind(Include = ...)] named property does not exist (InstructorController Create)
- severity: high
- category: mvc-migration
- filePath: ContosoUniversity/Controllers/InstructorController.cs
- lineNumber: 82
- description: The ASP.NET Core BindAttribute has no Include property, so the named argument fails to compile.
- remediation: Change to [Bind("ID,LastName,FirstMidName,HireDate")].

### issue-67 - [Bind(Include = ...)] named property does not exist (InstructorController Edit)
- severity: high
- category: mvc-migration
- filePath: ContosoUniversity/Controllers/InstructorController.cs
- lineNumber: 116
- description: The ASP.NET Core BindAttribute has no Include property, so the named argument fails to compile.
- remediation: Change to [Bind("ID,LastName,FirstMidName,HireDate")].

### issue-68 - [Bind(Include = ...)] named property does not exist (StudentsController Create)
- severity: high
- category: mvc-migration
- filePath: ContosoUniversity/Controllers/StudentsController.cs
- lineNumber: 94
- description: The ASP.NET Core BindAttribute has no Include property, so the named argument fails to compile.
- remediation: Change to [Bind("LastName,FirstMidName,EnrollmentDate")].

### issue-69 - TryUpdateModel(model, prefix, string[]) does not exist
- severity: high
- category: mvc-migration
- filePath: ContosoUniversity/Controllers/StudentsController.cs
- lineNumber: 142
- description: Controller.TryUpdateModel is a System.Web.Mvc method; ASP.NET Core has the asynchronous TryUpdateModelAsync with a different include signature.
- remediation: Make EditPost async Task<IActionResult> and call await TryUpdateModelAsync(studentToUpdate, "", s => s.LastName, s => s.FirstMidName, s => s.EnrollmentDate) so only those fields are bound as before.

### issue-70 - ToPagedList from the PagedList package
- severity: high
- category: package-compatibility
- filePath: ContosoUniversity/Controllers/StudentsController.cs
- lineNumber: 65
- description: ToPagedList is provided by the net40 PagedList package, which has no .NET 10 build.
- remediation: Add using X.PagedList (and X.PagedList.Extensions) in place of using PagedList (line 11) and keep the call; ToPagedList runs on the EF6 IQueryable ordered query as before.

### issue-71 - EF interceptors registered in Application_Start
- severity: medium
- category: data-access
- filePath: ContosoUniversity/Global.asax.cs
- lineNumber: 16
- description: DbInterception.Add runs in the removed Application_Start, so on the target the logging and transient error interceptors are never registered.
- remediation: Register both interceptors (SchoolInterceptorTransientErrors and SchoolInterceptorLogging, line 17) in the SchoolConfiguration DbConfiguration constructor with AddInterceptor, or call DbInterception.Add in Program.cs before the first context use.

### issue-72 - Reflection on private SqlError and SqlException constructors
- severity: low
- category: data-access
- filePath: ContosoUniversity/DAL/SchoolInterceptorTransientErrors.cs
- lineNumber: 44
- description: The dummy-error generator selects non-public SqlError and SqlException constructors by parameter count with Single(), which differ in the System.Data.SqlClient package for .NET and throw InvalidOperationException when the %Throw% search is used.
- remediation: Update the constructor lookup (lines 44 and 51) to the signatures in the System.Data.SqlClient package for .NET or remove this test-only interceptor and its registration.

### issue-73 - @Scripts.Render modernizr in _Layout
- severity: high
- category: system-web
- filePath: ContosoUniversity/Views/Shared/_Layout.cshtml
- lineNumber: 8
- description: Scripts.Render comes from System.Web.Optimization and the view fails to compile on ASP.NET Core.
- remediation: Replace with <script src="~/Scripts/modernizr-2.6.2.js"></script> served from wwwroot.

### issue-74 - @Styles.Render in _Layout
- severity: high
- category: system-web
- filePath: ContosoUniversity/Views/Shared/_Layout.cshtml
- lineNumber: 7
- description: Styles.Render comes from System.Web.Optimization and the layout fails to compile.
- remediation: Replace with <link href="~/Content/bootstrap.css" rel="stylesheet" /> and <link href="~/Content/Site.css" rel="stylesheet" /> from wwwroot.

### issue-75 - @Scripts.Render jquery in _Layout
- severity: high
- category: system-web
- filePath: ContosoUniversity/Views/Shared/_Layout.cshtml
- lineNumber: 41
- description: Scripts.Render comes from System.Web.Optimization and the view fails to compile.
- remediation: Replace with <script src="~/Scripts/jquery-1.10.2.js"></script>.

### issue-76 - @Scripts.Render bootstrap in _Layout
- severity: high
- category: system-web
- filePath: ContosoUniversity/Views/Shared/_Layout.cshtml
- lineNumber: 42
- description: Scripts.Render comes from System.Web.Optimization and the view fails to compile.
- remediation: Replace with script tags for ~/Scripts/bootstrap.js and ~/Scripts/respond.js.

### issue-77 - @Scripts.Render jqueryval in Course/Create
- severity: high
- category: system-web
- filePath: ContosoUniversity/Views/Course/Create.cshtml
- lineNumber: 63
- description: Scripts.Render comes from System.Web.Optimization and the view fails to compile.
- remediation: Replace with script tags for ~/Scripts/jquery.validate.js and ~/Scripts/jquery.validate.unobtrusive.js (or a shared _ValidationScriptsPartial).

### issue-78 - @Scripts.Render jqueryval in Course/Edit
- severity: high
- category: system-web
- filePath: ContosoUniversity/Views/Course/Edit.cshtml
- lineNumber: 57
- description: Scripts.Render comes from System.Web.Optimization and the view fails to compile.
- remediation: Replace with script tags for ~/Scripts/jquery.validate.js and ~/Scripts/jquery.validate.unobtrusive.js.

### issue-79 - @Scripts.Render jqueryval in Instructor/Create
- severity: high
- category: system-web
- filePath: ContosoUniversity/Views/Instructor/Create.cshtml
- lineNumber: 55
- description: Scripts.Render comes from System.Web.Optimization and the view fails to compile.
- remediation: Replace with script tags for ~/Scripts/jquery.validate.js and ~/Scripts/jquery.validate.unobtrusive.js.

### issue-80 - @Scripts.Render jqueryval in Instructor/Edit
- severity: high
- category: system-web
- filePath: ContosoUniversity/Views/Instructor/Edit.cshtml
- lineNumber: 57
- description: Scripts.Render comes from System.Web.Optimization and the view fails to compile.
- remediation: Replace with script tags for ~/Scripts/jquery.validate.js and ~/Scripts/jquery.validate.unobtrusive.js.

### issue-81 - @Scripts.Render jqueryval in Students/Create
- severity: high
- category: system-web
- filePath: ContosoUniversity/Views/Students/Create.cshtml
- lineNumber: 55
- description: Scripts.Render comes from System.Web.Optimization and the view fails to compile.
- remediation: Replace with script tags for ~/Scripts/jquery.validate.js and ~/Scripts/jquery.validate.unobtrusive.js.

### issue-82 - @Scripts.Render jqueryval in Students/Edit
- severity: high
- category: system-web
- filePath: ContosoUniversity/Views/Students/Edit.cshtml
- lineNumber: 57
- description: Scripts.Render comes from System.Web.Optimization and the view fails to compile.
- remediation: Replace with script tags for ~/Scripts/jquery.validate.js and ~/Scripts/jquery.validate.unobtrusive.js.

### issue-83 - @using PagedList.Mvc and PagedList.IPagedList model in Students/Index
- severity: high
- category: package-compatibility
- filePath: ContosoUniversity/Views/Students/Index.cshtml
- lineNumber: 2
- description: The view imports PagedList.Mvc and uses PagedList.IPagedList, from packages that do not exist on .NET 10.
- remediation: Change @model PagedList.IPagedList<...> (line 1) to X.PagedList.IPagedList<...> and replace @using PagedList.Mvc with @using X.PagedList.Mvc.Core and keep the link to PagedList.css in wwwroot/Content.

### issue-84 - Html.PagedListPager helper in Students/Index
- severity: high
- category: package-compatibility
- filePath: ContosoUniversity/Views/Students/Index.cshtml
- lineNumber: 61
- description: Html.PagedListPager is an extension for System.Web.Mvc HtmlHelper from PagedList.Mvc, which is not available on ASP.NET Core.
- remediation: Use the X.PagedList.Mvc.Core PagedListPager helper (or the pager tag helper) with the same Url.Action link builder so page, sortOrder and currentFilter query values stay the same.

## Dependencies
- Incompatible: none listed in the analysis report.
- Upgradeable:
  - Newtonsoft.Json / Newtonsoft.Json 6.0.4
  - Microsoft.ApplicationInsights / Microsoft.ApplicationInsights 2.2.0
- Build-tool analysis: the legacy MSBuild web application project (ProjectTypeGuids, HintPath references, WebApplication.targets, MvcBuildViews) was replaced by an SDK-style Microsoft.NET.Sdk.Web project built with dotnet build. Newtonsoft.Json is not used by the code and is not referenced; Application Insights now comes from Microsoft.ApplicationInsights.AspNetCore 2.23.0.

## Transformation summary
- updatesCompleted: 14
- updatesFailed: 2
- filesModified: 81
- successRate: 88
- description: Rewrote the single ContosoUniversity project as an SDK-style Microsoft.NET.Sdk.Web net10.0 project (EF 6.5.1 kept, System.Data.SqlClient, X.PagedList.Mvc.Core, Application Insights for ASP.NET Core), replaced Global.asax/App_Start/Web.config with Program.cs, appsettings.json, _ViewImports.cshtml and wwwroot, ported the four controllers and the views, and deleted the legacy files. The project builds with 0 errors (6 SqlClient obsolescence warnings) and targets net10.0; there is no test project, so 0 tests ran. The app started from a throwaway copy with no database: pages that do not read data answered 200, pages that read data answered 500 because LocalDB is not supported on this platform (the database environment is missing).

## Changes made
### Convert the legacy web project file to an SDK-style net10.0 project with PackageReference items
- filePath: ContosoUniversity/ContosoUniversity.csproj (Line 1)
- severity: Critical
- category: mvc-migration
- impact: The project now restores and builds with dotnet build on .NET 10. All System.Web, Razor 3, WebPages, Web.Optimization, WebGrease, Antlr, Application Insights Web/Windows Server, CodeDom and Net.Compilers packages and HintPath references, the compiler .props imports, the MvcBuildViews and EnsureNuGetPackageBuildImports targets and Properties/AssemblyInfo.cs are gone; EntityFramework moves from 6.1.3 to 6.5.1 (EF6 kept, no database change) and System.Data.SqlClient 4.9.0 supplies SqlException/SqlError. Migration .resx files get DependentUpon so EF6 still finds its model snapshots.
- issueIds: issue-1, issue-2, issue-3, issue-4, issue-17, issue-18, issue-19, issue-20, issue-21, issue-22, issue-23, issue-24, issue-25, issue-26
- originalCode: `<TargetFrameworkVersion>v4.5.2</TargetFrameworkVersion> ... <Reference Include="EntityFramework"><HintPath>..\packages\EntityFramework.6.1.3\lib\net45\EntityFramework.dll</HintPath></Reference> ... <package id="Microsoft.AspNet.Mvc" version="5.2.3" />`
- fixedCode: `<Project Sdk="Microsoft.NET.Sdk.Web"> <TargetFramework>net10.0</TargetFramework> <PackageReference Include="EntityFramework" Version="6.5.1" /> <PackageReference Include="System.Data.SqlClient" Version="4.9.0" /> <EmbeddedResource Update="Migrations\*.resx" DependentUpon="%(Filename).cs" />`

### Replace Global.asax, RouteConfig and FilterConfig with Program.cs
- filePath: ContosoUniversity/Program.cs (Line 1)
- severity: Critical
- category: system-web
- impact: Application startup, the default route {controller=Home}/{action=Index}/{id?} (same URLs), static files, and the error page (UseExceptionHandler("/Home/Error") outside Development, replacing HandleErrorAttribute) now live in the ASP.NET Core pipeline. SchoolContext is registered as a scoped service and App_Data is set as the EF6 |DataDirectory| as ASP.NET did. Global.asax, Global.asax.cs and App_Start/RouteConfig.cs and FilterConfig.cs were deleted.
- issueIds: issue-5, issue-6, issue-7, issue-8
- originalCode: `public class MvcApplication : System.Web.HttpApplication { protected void Application_Start() { AreaRegistration.RegisterAllAreas(); FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters); RouteConfig.RegisterRoutes(RouteTable.Routes); BundleConfig.RegisterBundles(BundleTable.Bundles); ... } }`
- fixedCode: `builder.Services.AddControllersWithViews(); ... app.UseExceptionHandler("/Home/Error"); app.UseStaticFiles(); app.UseRouting(); app.MapControllerRoute(name: "Default", pattern: "{controller=Home}/{action=Index}/{id?}");`

### Add the Home/Error action for the exception handler
- filePath: ContosoUniversity/Controllers/HomeController.cs (Line 40)
- severity: High
- category: mvc-migration
- impact: The existing Views/Shared/Error.cshtml is rendered for unhandled errors again, as HandleError did.
- issueIds: issue-8
- originalCode: `protected override void Dispose(bool disposing) { db.Dispose(); base.Dispose(disposing); }`
- fixedCode: `[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)] public IActionResult Error() { return View(); }`

### Replace bundles with static files under wwwroot and plain script/link tags
- filePath: ContosoUniversity/Views/Shared/_Layout.cshtml (Line 7)
- severity: High
- category: system-web
- impact: Content/, Scripts/, fonts/ and favicon.ico were moved to wwwroot with the same names and casing, so every URL (including ../fonts for glyphicons) is unchanged; the layout references the same files the five bundles contained (bootstrap.css, Site.css, modernizr-2.6.2.js, jquery-1.10.2.js, bootstrap.js, respond.js). BundleConfig.cs was deleted. The start check served /Content/bootstrap.css, /Scripts/jquery-1.10.2.js and /fonts/glyphicons-halflings-regular.woff with 200.
- issueIds: issue-9, issue-35, issue-36, issue-37, issue-38, issue-39, issue-40, issue-73, issue-74, issue-75, issue-76
- originalCode: `@Styles.Render("~/Content/css") @Scripts.Render("~/bundles/modernizr") ... @Scripts.Render("~/bundles/jquery") @Scripts.Render("~/bundles/bootstrap")`
- fixedCode: `<link href="~/Content/bootstrap.css" rel="stylesheet" /> <link href="~/Content/Site.css" rel="stylesheet" /> <script src="~/Scripts/modernizr-2.6.2.js"></script> ... <script src="~/Scripts/jquery-1.10.2.js"></script> <script src="~/Scripts/bootstrap.js"></script> <script src="~/Scripts/respond.js"><`

### Replace Scripts.Render("~/bundles/jqueryval") with script tags in the six form views
- filePath: ContosoUniversity/Views/Course/Create.cshtml (Line 63)
- severity: High
- category: system-web
- impact: Course, Instructor and Students Create/Edit views compile again and keep client-side validation (same Edit/Create files: Course/Edit, Instructor/Create, Instructor/Edit, Students/Create, Students/Edit).
- issueIds: issue-77, issue-78, issue-79, issue-80, issue-81, issue-82
- originalCode: `@Scripts.Render("~/bundles/jqueryval")`
- fixedCode: `<script src="~/Scripts/jquery.validate.js"></script>
    <script src="~/Scripts/jquery.validate.unobtrusive.js"></script>`

### Replace the Application Insights HTTP module, config file and Web packages with the ASP.NET Core SDK
- filePath: ContosoUniversity/Program.cs (Line 18)
- severity: Medium
- category: system-web
- impact: Telemetry is registered through AddApplicationInsightsTelemetry() (Microsoft.ApplicationInsights.AspNetCore 2.23.0) with ApplicationInsights:ConnectionString in appsettings.json; the old config carried no instrumentation key, so none is set. ApplicationInsights.config and the httpModules/modules entries were removed with Web.config.
- issueIds: issue-10, issue-11, issue-16, issue-27, issue-28, issue-29, issue-30, issue-31, issue-32
- originalCode: `<add name="ApplicationInsightsWebTracking" type="Microsoft.ApplicationInsights.Web.ApplicationInsightsHttpModule, Microsoft.AI.Web" />`
- fixedCode: `builder.Services.AddApplicationInsightsTelemetry();`

### Move the EF6 configuration and interceptors from Web.config/Global.asax into SchoolConfiguration
- filePath: ContosoUniversity/DAL/SchoolConfiguration.cs (Line 11)
- severity: High
- category: data-access
- impact: The LocalDB default connection factory, the SqlClient provider and the SqlAzureExecutionStrategy are set in code, and both interceptors are registered with AddInterceptor, so the same database (ContosoUniversity.DAL.SchoolContext) and __MigrationHistory are used. An optional ConnectionStrings:SchoolContext in appsettings.json (empty by default) is passed to SchoolContext(string) when set. Web.config and its system.codedom section were deleted.
- issueIds: issue-12, issue-13, issue-71
- originalCode: `SetExecutionStrategy("System.Data.SqlClient", () => new SqlAzureExecutionStrategy());  // + <defaultConnectionFactory ... LocalDbConnectionFactory> in Web.config, DbInterception.Add(...) in Global.asax.cs`
- fixedCode: `SetDefaultConnectionFactory(new LocalDbConnectionFactory("mssqllocaldb")); SetProviderServices("System.Data.SqlClient", SqlProviderServices.Instance); SetExecutionStrategy(...); AddInterceptor(new SchoolInterceptorTransientErrors()); AddInterceptor(new SchoolInterceptorLogging());`

### Replace Views/Web.config with _ViewImports.cshtml
- filePath: ContosoUniversity/Views/_ViewImports.cshtml (Line 1)
- severity: High
- category: mvc-migration
- impact: Views get the ContosoUniversity and ContosoUniversity.Models namespaces and the MVC tag helpers; the BlockViewHandler is not needed because views are never served directly. Views/Web.config was deleted.
- issueIds: issue-14, issue-15
- originalCode: `<pages pageBaseType="System.Web.Mvc.WebViewPage"> <add namespace="System.Web.Mvc" /> ...`
- fixedCode: `@using ContosoUniversity
@using ContosoUniversity.Models
@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers`

### Port the four controllers from System.Web.Mvc to Microsoft.AspNetCore.Mvc
- filePath: ContosoUniversity/Controllers/CourseController.cs (Line 6)
- severity: Critical
- category: system-web
- impact: Course, Home, Instructor and Students controllers use Microsoft.AspNetCore.Mvc, return IActionResult, use BadRequest()/NotFound() in place of HttpStatusCodeResult/HttpNotFound, and use the positional [Bind("...")] with the same field lists (overposting protection kept). Action names, routes, query EF6 code and the Instructor explicit Load calls are unchanged. SchoolContext is now injected through the constructor (scoped, disposed by the container) in place of new SchoolContext() and the Dispose overrides.
- issueIds: issue-41, issue-42, issue-43, issue-44, issue-45, issue-46, issue-47, issue-48, issue-49, issue-50, issue-51, issue-52, issue-53, issue-54, issue-55, issue-56, issue-57, issue-58, issue-59, issue-60, issue-61, issue-62, issue-63, issue-64, issue-65, issue-66, issue-67, issue-68
- originalCode: `using System.Web.Mvc; ... private SchoolContext db = new SchoolContext(); public ActionResult Create([Bind(Include = "CourseID,Title,Credits,DepartmentID")] Course course) ... return new HttpStatusCodeResult(HttpStatusCode.BadRequest); ... return HttpNotFound();`
- fixedCode: `using Microsoft.AspNetCore.Mvc; ... public CourseController(SchoolContext context) { db = context; } public IActionResult Create([Bind("CourseID,Title,Credits,DepartmentID")] Course course) ... return BadRequest(); ... return NotFound();`

### Replace TryUpdateModel with TryUpdateModelAsync in StudentsController.EditPost
- filePath: ContosoUniversity/Controllers/StudentsController.cs (Line 148)
- severity: High
- category: mvc-migration
- impact: Only LastName, FirstMidName and EnrollmentDate are bound on edit, as before; the action is now async Task<IActionResult>.
- issueIds: issue-69
- originalCode: `if (TryUpdateModel(studentToUpdate, "", new string[] { "LastName", "FirstMidName", "EnrollmentDate" }))`
- fixedCode: `if (await TryUpdateModelAsync(studentToUpdate, "", s => s.LastName, s => s.FirstMidName, s => s.EnrollmentDate))`

### Replace PagedList and PagedList.Mvc with X.PagedList and X.PagedList.Mvc.Core
- filePath: ContosoUniversity/Views/Students/Index.cshtml (Line 1)
- severity: High
- category: package-compatibility
- impact: Paging keeps the same IPagedList model, ToPagedList call, page size and the same pager link builder (page, sortOrder, currentFilter); PagedList.css moved to wwwroot/Content.
- issueIds: issue-33, issue-34, issue-70, issue-83, issue-84
- originalCode: `@model PagedList.IPagedList<ContosoUniversity.Models.Student> @using PagedList.Mvc; ... using PagedList;`
- fixedCode: `@model X.PagedList.IPagedList<ContosoUniversity.Models.Student> @using X.PagedList.Mvc.Core; ... using X.PagedList; using X.PagedList.Extensions;`

### Update the reflection lookup of the SqlError constructor for System.Data.SqlClient on .NET
- filePath: ContosoUniversity/DAL/SchoolInterceptorTransientErrors.cs (Line 44)
- severity: Low
- category: data-access
- impact: The internal SqlError constructor in System.Data.SqlClient 4.9.0 has 8 (and 9) parameters; the lookup with Single() over 7 would have thrown InvalidOperationException for the %Throw% test search. Signatures were read with a reflection probe of the package.
- issueIds: issue-72
- originalCode: `...Where(c => c.GetParameters().Count() == 7).Single(); sqlErrorCtor.Invoke(new object[] { sqlErrorNumber, (byte)0, (byte)0, "", "", "", 1 });`
- fixedCode: `...Where(c => c.GetParameters().Count() == 8).Single(); sqlErrorCtor.Invoke(new object[] { sqlErrorNumber, (byte)0, (byte)0, "", "", "", 1, null });`

### Keep MVC 5 date text inputs with a Date editor template
- filePath: ContosoUniversity/Views/Shared/EditorTemplates/Date.cshtml (Line 3)
- severity: Medium
- category: mvc-migration
- impact: ASP.NET Core renders DataType.Date as type="date", which rejects the dd-MM-yyyy DisplayFormat the models use; the template renders a text box with the formatted value and the form-control htmlAttributes, as MVC 5 did (start check: Students/Create shows type="text" form-control for EnrollmentDate).
- issueIds: none
- originalCode: `@Html.EditorFor(model => model.EnrollmentDate, new { htmlAttributes = new { @class = "form-control" } })  // MVC 5 text input`
- fixedCode: `@model DateTime?
@Html.TextBox("", ViewData.TemplateInfo.FormattedModelValue, ViewData["htmlAttributes"])`

### Add appsettings.json and remove the remaining System.Web usings
- filePath: ContosoUniversity/appsettings.json (Line 1)
- severity: Low
- category: configuration
- impact: appsettings.json replaces Web.config appSettings (the webpages:* and validation flags have no Core equivalent; client validation is on by default) and holds the optional ConnectionStrings:SchoolContext and the Application Insights connection string, both empty. Unused using System.Web lines in SchoolInitializer.cs and InstructorIndexData.cs were removed.
- issueIds: none
- originalCode: `<add key="ClientValidationEnabled" value="true" /> ... using System.Web;`
- fixedCode: `{ "ConnectionStrings": { "SchoolContext": "" }, "ApplicationInsights": { "ConnectionString": "" } }`

## Changes not made
### Started with no database: pages that read data answered 500 because LocalDB is not supported on this platform
- filePath: ContosoUniversity/Program.cs
- severity: Medium
- category: runtime-start
- failureReason: No test project exists, so 0 tests ran, 0 passed, 0 failed. The application was started from a throwaway copy with no database (appsettings.json holds no connection string; the code default is LocalDB) and the last log ends "start check: running". Answers: GET / 200 with the layout (title, menu, stylesheet links), /Home/Contact 200, /Students/Create 200, /Instructor/Create 200, /Home/Error 200, and static /Content/bootstrap.css, /Scripts/jquery-1.10.2.js and the glyphicons font 200. /Home/About, /Students, /Course, /Course/Create and /Instructor answered 500 with "System.PlatformNotSupportedException: LocalDB is not supported on this platform." thrown when EF6 first touched the database; this is the missing database environment, not a code fault. Signing in does not exist in the application. Page content that reads data, EF6 database creation, saving, deleting and paging were not shown and are not run here. The target's own runtime was used (the SDK on this machine is 10.0.403).
- suggestedApproach: Run the application where SQL Server LocalDB (Windows) or a SQL Server named in ConnectionStrings:SchoolContext is available and open /Students, /Course, /Instructor and /Home/About.
- issueIds: none

### Not needed: analysis recommendation to add an xUnit test project
- filePath: ContosoUniversity.sln
- severity: Low
- category: testing
- failureReason: Not needed: the analysis report's testing recommendation is not an issue that stops the application on .NET 10, the repository has no test project, and a controller test needs the application's own SQL Server database (the EF6 context has no in-memory provider). No tests were added; 0 tests ran.
- suggestedApproach: Add an xUnit project that tests the controllers against a SQL Server test database when one is available.
- issueIds: none

## Files changed
- Rewritten: ContosoUniversity/ContosoUniversity.csproj
- Added: ContosoUniversity/Program.cs, ContosoUniversity/appsettings.json, ContosoUniversity/Views/_ViewImports.cshtml, ContosoUniversity/Views/Shared/EditorTemplates/Date.cshtml, M-UPGRADE.md
- Modified: Controllers/CourseController.cs, HomeController.cs, InstructorController.cs, StudentsController.cs; DAL/SchoolConfiguration.cs, SchoolContext.cs, SchoolInterceptorTransientErrors.cs, SchoolInitializer.cs; ViewModels/InstructorIndexData.cs; Views/Shared/_Layout.cshtml, Views/Students/Index.cshtml, and the Create/Edit views of Course, Instructor and Students (all under ContosoUniversity/)
- Moved to ContosoUniversity/wwwroot: Content/ (4 files), Scripts/ (14 files), fonts/ (4 files), favicon.ico
- Deleted: Global.asax, Global.asax.cs, App_Start/BundleConfig.cs, FilterConfig.cs, RouteConfig.cs, Web.config, Web.Debug.config, Web.Release.config, packages.config, ApplicationInsights.config, Views/Web.config, Properties/AssemblyInfo.cs (all under ContosoUniversity/)

## Build, tests and target
- dotnet build ContosoUniversity/ContosoUniversity.csproj compiled with 0 errors and 6 CS0618 warnings (System.Data.SqlClient types in the test-only interceptor). Nothing was left out of the compile.
- Tests: the repository has no test project; 0 tests ran.
- Start check: run from a throwaway copy with no database; / and the pages that need no data answered 200 with the layout, the data pages answered 500 with "LocalDB is not supported on this platform" (environment, not code). Database access, saving, deleting and paging were not run here.
- Target check: check_target reported that the one project is not older than .NET 10.0 (net10.0).
- ContosoUniversity.sln still lists the single project ContosoUniversity/ContosoUniversity.csproj.

## After the upgrade
- System.Web.Mvc was replaced by Microsoft.AspNetCore.Mvc: HttpStatusCodeResult became BadRequest(), HttpNotFound() became NotFound(), [Bind(Include=...)] became [Bind("...")] and TryUpdateModel became TryUpdateModelAsync. System.Web.Optimization bundles became plain script/link tags over files in wwwroot, and the Application Insights HTTP module became AddApplicationInsightsTelemetry().
- Entity Framework 6 stays on 6.5.1 and System.Data.SqlClient is used. The default LocalDB connection (database ContosoUniversity.DAL.SchoolContext, files in App_Data) is kept in SchoolConfiguration, and LocalDB runs only on Windows; to use another SQL Server set ConnectionStrings:SchoolContext in appsettings.json (add Encrypt/TrustServerCertificate options that server needs). No database or migration change was made.
- The old layout links to /Department, but there is no Department controller; ASP.NET Core renders that ActionLink without an href (the old link led to a 404). Add the controller or remove the menu item.
- Exceptions outside Development go to /Home/Error; in Development the developer exception page is used (the old HandleError filter behaved like this for local requests).
- Set the Application Insights connection string in ApplicationInsights:ConnectionString if telemetry is wanted; the old configuration had no instrumentation key.
- Package versions (EntityFramework 6.5.1, System.Data.SqlClient 4.9.0, X.PagedList.Mvc.Core 10.5.9, Microsoft.ApplicationInsights.AspNetCore 2.23.0) were checked against the nuget.org flat container and restored by the build. Add-Migration for EF6 still needs the .NET Framework tooling.
