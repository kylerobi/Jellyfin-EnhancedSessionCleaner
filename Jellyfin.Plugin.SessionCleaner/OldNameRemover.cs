using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediaBrowser.Common.Plugins;
using MediaBrowser.Model.Plugins;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Jellyfin.Plugin.EnhancedSessionCleaner;

/// <summary>
/// Deletes versions from when this plugin was called Enhanced Session Cleaner (up to 2.1.4). Jellyfin only clears out
/// old versions with the same name, and otherwise loads the old one again beside this one after a later restart.
/// </summary>
public sealed class OldNameRemover : IHostedService
{
    private const string OldName = "Enhanced Session Cleaner";

    private readonly IPluginManager _plugins;
    private readonly ILogger<OldNameRemover> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="OldNameRemover"/> class.
    /// </summary>
    /// <param name="plugins">Instance of the <see cref="IPluginManager"/> interface.</param>
    /// <param name="logger">Instance of the <see cref="ILogger{OldNameRemover}"/> interface.</param>
    public OldNameRemover(IPluginManager plugins, ILogger<OldNameRemover> logger)
    {
        _plugins = plugins;
        _logger = logger;
    }

    /// <inheritdoc />
    public Task StartAsync(CancellationToken cancellationToken)
    {
        var id = SessionCleanerPlugin.Instance?.Id;
        var ownFolder = Path.GetDirectoryName(typeof(OldNameRemover).Assembly.Location);
        foreach (var old in _plugins.Plugins.Where(p => p.Id == id && p.Name == OldName && !string.IsNullOrEmpty(p.Path) && p.Path != ownFolder).ToList())
        {
            try
            {
                // Removing an active version makes Jellyfin turn off the other one, which is this one. So then only its files go.
                if (old.Manifest.Status == PluginStatus.Active)
                {
                    Directory.Delete(old.Path, true);
                }
                else
                {
                    _plugins.RemovePlugin(old);
                }

                _logger.LogInformation("Removed {Name} {Version}, the old name of this plugin", old.Name, old.Version);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Couldn't remove {Name} {Version}. It's tried again at the next start", old.Name, old.Version);
            }
        }

        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
