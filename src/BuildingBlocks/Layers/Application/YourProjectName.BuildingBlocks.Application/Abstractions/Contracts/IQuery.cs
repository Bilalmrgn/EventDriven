using CSharpEssentials;
using MediatR;

namespace YourProjectName.BuildingBlocks.Application.Abstractions.Contracts;

public interface IQuery : IRequest<Result>;
public interface IQuery<TResponse> : IRequest<Result<TResponse>>;
