using Grasshopper.Kernel;

namespace MCP4Rhino.Gha;

/// <summary>Grasshopper library identity so Yak packages include a loadable .gha.</summary>
public sealed class MCP4RhinoGrasshopperInfo : GH_AssemblyInfo
{
    // Keep this GUID stable across releases. Distinct from the Rhino plugin GUID.
    public override Guid Id => new("983921b4-53d3-4633-a24b-dae67451ad31");
    public override string Name => "MCP4Rhino";
    public override string Description =>
        "MCP4Rhino Grasshopper library. Parametric tools are provided by the MCP4Rhino Rhino plugin.";
    public override string AuthorName => "Agent Toolkit";
    public override string AuthorContact => "https://github.com/isque03/mcp4rhino";
    public override string Version => GetType().Assembly.GetName().Version?.ToString() ?? "";
}
