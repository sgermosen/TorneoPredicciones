namespace CompeTournament.Backend.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Text.RegularExpressions;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.FileProviders;
    using Microsoft.Extensions.Hosting;

    public class ScriptModules
    {
        private const string Entry = "/js/app/main.js";
        private const string Routes = "/js/app/routes.js";

        private static readonly Regex StaticImport = new(@"^(?:import|export)\b[^;(]*?['""]([^'""]+\.js)['""]", RegexOptions.Multiline | RegexOptions.Compiled);
        private static readonly Regex Route = new(@"path: '([^']*)', load: \(\) => import\('([^']+)'\)", RegexOptions.Compiled);

        private readonly IFileProvider _files;
        private readonly bool _reload;
        private readonly Lazy<Dictionary<string, List<string>>> _pages;

        public ScriptModules(IWebHostEnvironment environment)
        {
            _files = environment.WebRootFileProvider;
            _reload = environment.IsDevelopment();
            _pages = new Lazy<Dictionary<string, List<string>>>(ReadPages);
        }

        public IReadOnlyList<string> For(string path)
        {
            var pages = _reload ? ReadPages() : _pages.Value;
            var page = pages.Keys.FirstOrDefault(pattern => Matches(pattern, path ?? string.Empty));
            return page == null ? Walk(Entry) : pages[page];
        }

        private Dictionary<string, List<string>> ReadPages() =>
            Route.Matches(Read(Routes)).ToDictionary(
                route => route.Groups[1].Value,
                route => Walk(Entry, Resolve(Routes, route.Groups[2].Value)));

        private List<string> Walk(params string[] entries)
        {
            var modules = new List<string>(entries);
            for (var i = 0; i < modules.Count; i++)
            {
                foreach (Match import in StaticImport.Matches(Read(modules[i])))
                {
                    var module = Resolve(modules[i], import.Groups[1].Value);
                    if (!modules.Contains(module))
                    {
                        modules.Add(module);
                    }
                }
            }

            return modules;
        }

        private string Read(string path)
        {
            var file = _files.GetFileInfo(path);
            if (!file.Exists)
            {
                return string.Empty;
            }

            using var reader = new StreamReader(file.CreateReadStream());
            return reader.ReadToEnd();
        }

        private static string Resolve(string from, string import) =>
            new Uri(new Uri($"http://localhost{from}"), import).AbsolutePath;

        private static bool Matches(string pattern, string path)
        {
            var expected = pattern.Split('/', StringSplitOptions.RemoveEmptyEntries);
            var actual = path.Split('/', StringSplitOptions.RemoveEmptyEntries);
            var required = expected.Count(part => !part.EndsWith('?'));

            return actual.Length >= required
                && actual.Length <= expected.Length
                && actual.Zip(expected).All(pair => pair.Second.StartsWith(':') || pair.First == pair.Second);
        }
    }
}
