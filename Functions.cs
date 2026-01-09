// Copyright (c) 2026 EchKode
// SPDX-License-Identifier: BSD-3-Clause

using Content.Code.Utility;
using PhantomBrigade;
using PhantomBrigade.Functions;

namespace EchKode.PBMods.ReinjectAcePilot.Functions
{
    [TypeHintedPrefix("dev.echkode.pbmods.functions")]
    public sealed class ForceScenarioUpdate : IOverworldTargetedFunction
    {
        public void Run(OverworldEntity entityOverworld)
        {
            if (!entityOverworld.hasCombatDescriptionLink)
            {
                return;
            }
            var cd = entityOverworld.combatDescriptionLink.s;
            if (cd == null)
            {
                return;
            }
            cd.ignoreNextReset = false;
            ScenarioSetupUtility.UpdateCombatDescription(entityOverworld, preserveExistingDescription: true);
        }
    }
}
