using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;
using Kingmaker.UnitLogic.ActivatableAbilities;
using Kingmaker.UnitLogic.Buffs;

namespace DragonFixes.Patches
{
    [HarmonyPatch]
    internal class BardSongActivationBuffRemovalFix
    {
        static readonly System.Reflection.MethodInfo Helper =
            AccessTools.Method(typeof(BardSongActivationBuffRemovalFix), nameof(BuffAppliedByCurrentActor));

        private static bool BuffAppliedByCurrentActor(Buff buff, ActivatableAbility activatable)
        {
            return buff.Context.MaybeCaster == activatable.Owner.Unit;
        }

        [HarmonyPatch(typeof(ActivatableAbility), nameof(ActivatableAbility.ReapplyBuff)), HarmonyTranspiler]
        private static IEnumerable<CodeInstruction> OnlyRemoveOwnBardSongBuff(IEnumerable<CodeInstruction> instructions)
        {
            bool passedIsInst = false;
            foreach (var inst in instructions)
            {
                yield return inst;
                if (inst.opcode == OpCodes.Isinst && Equals(inst.operand, typeof(BlueprintActivatableAbility)))
                    passedIsInst = true;
                if (inst.opcode == OpCodes.Bne_Un_S && passedIsInst)
                {
                    yield return new CodeInstruction(OpCodes.Ldloc_3);
                    yield return new CodeInstruction(OpCodes.Ldarg_0);
                    yield return new CodeInstruction(OpCodes.Call, Helper);
                    yield return new CodeInstruction(OpCodes.Brfalse, inst.operand);
                    passedIsInst = false;
                }
            }
        }
    }
}
