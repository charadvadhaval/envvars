using System.Collections.Generic;

namespace EnvironmentVariables.Framework
{
    public interface IEnvVarsService
    {
        Dictionary<string, string> GetEnvironmentVariables();
    }
}