using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Dashboard.Queries
{
    public record GetDashboardSummaryQuery() : IRequest<DashboardSummaryDto>;
}
