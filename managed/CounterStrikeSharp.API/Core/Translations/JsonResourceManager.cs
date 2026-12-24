using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Json;

namespace CounterStrikeSharp.API.Core.Translations
{
    public class JsonResourceManager
    {
        private static readonly JsonDocumentOptions _jsonDocumentOptions = new()
        {
            CommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true,
        };

        private ConcurrentDictionary<string, ConcurrentDictionary<string, string>> _resourcesCache = new();

        public JsonResourceManager(string resourcesPath)
        {
            ResourcesPath = resourcesPath;
        }

        public string ResourcesPath { get; }

        public virtual ConcurrentDictionary<string, string>? GetResourceSet(string cultureName)
        {
            TryLoadResourceSet(cultureName);
            _resourcesCache.TryGetValue(cultureName, out ConcurrentDictionary<string, string>? resources);

           return resources;
        }
        
        public virtual ConcurrentDictionary<string, string>? GetResourceSet(CultureInfo culture, bool tryParents)
        {
            TryLoadResourceSet(culture);

            if (tryParents)
            {
                var allResources = new ConcurrentDictionary<string, string>();
                do
                {
                    TryLoadResourceSet(culture);
                    if (_resourcesCache.TryGetValue(culture.Name, out ConcurrentDictionary<string, string>? resources))
                    {
                        foreach (var entry in resources)
                        {
                            allResources.TryAdd(entry.Key, entry.Value);
                        }
                    }

                    culture = culture.Parent;
                } while (culture != CultureInfo.InvariantCulture);

                return allResources;
            }
            else
            {
                _resourcesCache.TryGetValue(culture.Name, out ConcurrentDictionary<string, string>? resources);

                return resources;
            }
        }
        
        public string? GetFallbackString(string name)
        {
            GetResourceSet("en");
            
            if (_resourcesCache.ContainsKey("en"))
            {
                if (_resourcesCache["en"].TryGetValue(name, out string? value))
                {
                    return value;
                }
            }
            
            return null;
        }

        public virtual string? GetString(string name)
        {
            var culture = CultureInfo.CurrentUICulture;
            GetResourceSet(culture, tryParents: true);

            if (_resourcesCache.Count == 0)
            {
                return null;
            }

            do
            {
                if (_resourcesCache.ContainsKey(culture.Name))
                {
                    if (_resourcesCache[culture.Name].TryGetValue(name, out string? value))
                    {
                        return value;
                    }
                }

                culture = culture.Parent;
            } while (culture != culture.Parent);

            return null;
        }

        public virtual string? GetString(string name, CultureInfo culture)
        {
            // Walks the culture and its parents, nearest first: the same answer as looking the
            // name up in GetResourceSet(culture, tryParents: true), which builds a merged copy
            // of every string of every culture in the chain. That copy was made for each
            // lookup, so one localized chat line cost as much as the whole language file.
            do
            {
                TryLoadResourceSet(culture);
                if (_resourcesCache.TryGetValue(culture.Name, out ConcurrentDictionary<string, string>? resources) &&
                    resources.TryGetValue(name, out string? value))
                {
                    return value;
                }

                culture = culture.Parent;
            } while (culture != CultureInfo.InvariantCulture);

            return null;
        }
        
        private void TryLoadResourceSet(string cultureName)
        {
            if (!_resourcesCache.ContainsKey(cultureName))
            {
                var file = Path.Combine(ResourcesPath, $"{cultureName}.json");

                var resources = LoadJsonResources(file);
                
                _resourcesCache.TryAdd(cultureName,
                    new ConcurrentDictionary<string, string>(resources.ToDictionary(r => r.Key, r => r.Value)));
            }
        }

        private void TryLoadResourceSet(CultureInfo culture)
        {
            TryLoadResourceSet(culture.Name);
        }

        private static IDictionary<string, string> LoadJsonResources(string filePath)
        {
            var resources = new Dictionary<string, string>();
            if (File.Exists(filePath))
            {
                using var reader = new StreamReader(filePath, Encoding.UTF8);

                using var document = JsonDocument.Parse(reader.BaseStream, _jsonDocumentOptions);

                resources = document.RootElement.EnumerateObject().ToDictionary(e => e.Name, e => e.Value.ToString());
            }

            return resources;
        }
    }
}
