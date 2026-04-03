using YourProjectName.BuildingBlocks.Application.Abstractions.Contracts;

namespace YourProjectName.Services.CategoryService.Application.Categories.v1.Commands.Delete;
public sealed record CategoryDeleteCommand(Guid CategoryId) : ICommand;
