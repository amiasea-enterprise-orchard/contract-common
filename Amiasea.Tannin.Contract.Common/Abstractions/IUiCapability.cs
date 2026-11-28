using System.Reflection;

namespace Amiasea.Tannin.Contract.Common.Abstractions;

public interface IUiCapability
{
    string DisplayName { get; }
    string BaseRoute { get; }          // e.g., "/core"
    string IconCss { get; }            // e.g., "bi bi-gear-fill"
    int Order { get; }                 // Controls menu sorting
    Assembly ComponentAssembly { get; } // So the Host router discovers @page routes automatically
}