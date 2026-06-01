// REGISTRY DOCS — delete this block when done ─────────────────────────────────
// The XML doc comment (///) directly above the method is extracted at publish
// time and shown in the Axiom registry as this node's description.

using Axiom;
using imports.axiom_official.csharp_noop;
using Gen;
using System.Collections.Generic;

namespace Nodes;

public static class ImporterNode
{
    /// <summary>
    /// TODO: replace with your description — this XML summary is extracted at
    /// publish time and shown in the Axiom registry as this node's documentation.
    ///
    /// <para><c>ax</c> is the AxiomContext (ADR-001): every platform capability is
    /// reached through it — <c>ax.Log()</c>, <c>ax.Secrets()</c>, <c>ax.Agent()</c>,
    /// <c>ax.Reflection()</c>, <c>ax.Mutation()</c>. Node code never talks to the
    /// platform directly.</para>
    /// </summary>
    /// <param name="ax">The AxiomContext: logging, secrets, agent memory, reflection, mutation.</param>
    /// <param name="input">The decoded NoopInput for this invocation.</param>
    public static ImporterResult Importer(IAxiomContext ax, NoopInput input)
    {
        ax.Log().Info("Importer handling", new Dictionary<string, string> { ["text"] = input.ExampleString });
        // Consume the IMPORTED NoopInput (from axiom-official/csharp-noop) and
        // emit a LOCAL ImporterResult — proving a message type defined in another
        // package marshals correctly across the wire (L3.14).
        return new ImporterResult
        {
            Summary = "imported:" + input.ExampleString,
            SeenInt = input.ExampleInt,
        };
    }
}
