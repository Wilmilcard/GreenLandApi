using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Polly;
using Polly.CircuitBreaker;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GreenLandApi.Infrastructure.Resilience
{
    public static class DatabaseCircuitBreaker
    {
        public static ResiliencePipeline Create()
        {
            return new ResiliencePipelineBuilder()
                .AddCircuitBreaker(new CircuitBreakerStrategyOptions
                {
                    FailureRatio = 0.5,
                    MinimumThroughput = 5,
                    SamplingDuration = TimeSpan.FromSeconds(30),
                    BreakDuration = TimeSpan.FromSeconds(15),

                    ShouldHandle = new PredicateBuilder()
                        .Handle<SqlException>()
                        .Handle<TimeoutException>()
                        .Handle<DbUpdateException>(ex =>
                            ex.InnerException is SqlException)
                })
                .Build();
        }
    }
}
