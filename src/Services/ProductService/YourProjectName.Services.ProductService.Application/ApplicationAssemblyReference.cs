using System.Reflection;

namespace YourProjectName.Services.ProductService.Application;
public static class ApplicationAssemblyReference
{
    public static Assembly Assembly => typeof(ApplicationAssemblyReference).Assembly;
}
