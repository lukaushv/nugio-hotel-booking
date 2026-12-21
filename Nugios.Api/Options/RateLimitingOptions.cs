using Nugios.Application.Attributes;
using System.ComponentModel.DataAnnotations;

namespace Nugios.Api.Options
{
    public class RateLimitingOptions
    {
        public const string PolicyName = "ip";

        [Range(1,int.MaxValue)]
        public int PermitLimit { get; set; }
        [Range(1,int.MaxValue)]
        public int WindowSeconds { get; set; }
    }
}
