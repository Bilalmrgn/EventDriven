using System.Reflection;

namespace YourProjectName.Services.ProductService.Domain;
public static class DomainAssemblyReference
{
    public static Assembly Assembly => typeof(DomainAssemblyReference).Assembly;
}
