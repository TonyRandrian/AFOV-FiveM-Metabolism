using System.Collections.Generic;
using System.Linq;

using Afov.Metabolism.Core.Characters;
using Afov.Metabolism.Core.Common;

namespace Afov.Metabolism.Core.Simulation;

public sealed class SimulationPipeline
{
    private readonly ISimulationSystem[] _systems;

    public IReadOnlyList<ISimulationSystem> Systems => _systems;


    public SimulationPipeline(IEnumerable<ISimulationSystem> systems)
    {
        Guard.NotNull(systems, nameof(systems));

        _systems = [.. systems
            .Select(system => Guard.NotNull(system, nameof(systems)))
            .OrderBy(system => system.Phase)];
    }

    public void Run(CharacterState state, TickContext context)
    {
        Guard.NotNull(state, nameof(state));

        state.Effects.Reset();

        for (int i = 0; i < _systems.Length; i++)
        {
            if (state.IsDead)
                return;

            _systems[i].Update(state, context);
        }
    }
}
