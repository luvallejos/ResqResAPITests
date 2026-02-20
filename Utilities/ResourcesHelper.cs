using Newtonsoft.Json;
using System.Reflection;

namespace ResqResAPITests.Utilities
{
    public static class ResourcesHelper
    {
        #region Methods
        public static T GetEmbeddedResourceFromCommon<T>(string namespacePath, string resourceName)
        {
            string path = namespacePath == "Resources" ? namespacePath : $"Resources.{namespacePath}";

            string? testData = GetEmbeddedResource($"{path}.{resourceName}", Assembly.GetExecutingAssembly());

            if (testData == null)
                throw new FileNotFoundException($"The embedded resource <{resourceName}> with namespacePath <{path}>, does not exist in the assembly.");

            return JsonConvert.DeserializeObject<T>(testData)!;
        }

        private static string? GetEmbeddedResource(string resourceName, Assembly assembly)
        {
            resourceName = FormatResourceName(assembly, resourceName);

            using (var resourceStream = assembly.GetManifestResourceStream(resourceName))
            {
                if (resourceStream == null)
                    return null;

                using (var reader = new StreamReader(resourceStream))
                {
                    return reader.ReadToEnd();
                }
            }
        }

        private static string FormatResourceName(Assembly assembly, string resourceName)
        {
            return assembly.GetName().Name + "." + resourceName.Replace(" ", "_").Replace("\\", ".").Replace("/", ".");
        }

        #endregion
    }
}
