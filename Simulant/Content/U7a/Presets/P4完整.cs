using Simulant.Core;
using Simulant.Core.Environment;
using Simulant.Simulation;
using System;
using System.Collections.Generic;

namespace Simulant.Content.U7a.Presets
{
    [PhaseSelectionOrder(4.05)]
    internal sealed class P4完整 : SimPresetBase
    {
        private readonly SimOption<ExerciseRole> _playerRole = U7aExerciseOptions.Player();

        public override int TerritoryId => 1238;
        public override string Name => "P4 完整";
        public override string Author => "阿洛 / Akitokunnn";
        public override DateTime LastUpdated => new DateTime(2026, 12, 14);
        public override PhaseData Phase => U7a.P4Opening;
        public override int Level => 100;
        public override Type SimLogicType => typeof(SoloEncounterLogic);
        public override WaymarkLayout Waymarks => U7a.Waymarks;
        public override string Description => "从赋形开始，连续练习光与暗的龙诗和时间结晶，直到无尽顿悟结束。";
        public override List<SimOptionBase> Options { get; }

        public P4完整()
        {
            Options = new List<SimOptionBase> { _playerRole, U7aExerciseOptions.FastOpeningOption() };
            Options.AddRange(SoloStrategyOptions.EditorOptions(SoloStage.P4, SoloStage.Crystallize));
        }

        internal override object CaptureOptions(PluginHost host)
            => new SoloOptions(_playerRole.GetValue(), SoloStage.P4, 0, false,
                SoloStrategyOptions.Capture(Options), host.Configuration.GenerateActLogs);
    }
}
