using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YourProjectName.BuildingBlocks.Contracts.Shared;
public sealed class StockRecoveredIntegrationEvent
{
    public Guid ProductId { get; set; }
}
