using MonoMod.Utils;
using Quintessential;
using System;
using System.Collections.Generic;

namespace wtwhtdfn
{
    public static class Resource
    {

        public static bool HexSide(HexIndex a, HexIndex b)
        {
            int x = a.Q - b.Q;
            int y = a.R - b.R;
            return Math.Abs(x) <= 1 && Math.Abs(y) <= 1 && x != y;
        }

        public static Texture speed_button = AssetLoaderHelper.LoadTexture("textures/wtwhtdfn/speed_button");

        public static void RenderCenter(Texture texture, Vector2 position)
        {
            TextureRenderer.Render(texture, position - texture.GetHalfSize());
        }

        public static PartType GlyphOfDebugger;
        public static PartType GlyphOfSurrender;
        public static PartType PocketDisposal;


        public static Texture markerSquare;
        internal static Texture markerDebugger;
        internal static Texture markerSurrender;
        internal static Texture markerDisposal;

        internal static void DebuggerRender(Part part, Vector2 position, SolutionEditorBase editor, PartRenderer partRenderer)
        {
            Texture marker_base = Assets.textures.parts.marker_base;
            Vector2 vector14 = (marker_base.size.ToVector2() / 2).Rounded() + new Vector2(0f, 1f);
            partRenderer.RenderBase(marker_base, vector14);
            partRenderer.RenderRotating(Assets.textures.parts.marker_lighting, new HexIndex(0, 0), Vector2.Zero);
            partRenderer.RenderBase(markerDebugger, vector14);

        }
        internal static void SurrenderRender(Part part, Vector2 position, SolutionEditorBase editor, PartRenderer partRenderer)
        {
            Texture marker_base = Assets.textures.parts.marker_base;
            Vector2 vector14 = (marker_base.size.ToVector2() / 2).Rounded() + new Vector2(0f, 1f);
            partRenderer.RenderBase(marker_base, vector14);
            partRenderer.RenderRotating(Assets.textures.parts.marker_lighting, new HexIndex(0, 0), Vector2.Zero);
            partRenderer.RenderBase(markerSurrender, vector14);
        }

        internal static void PocketDisposalRender(Part part, Vector2 position, SolutionEditorBase editor, PartRenderer partRenderer)
        {
            Texture marker_base = Assets.textures.parts.marker_base;
            Vector2 vector14 = (marker_base.size.ToVector2() / 2).Rounded() + new Vector2(0f, 1f);
            partRenderer.RenderBase(marker_base, vector14);
            partRenderer.RenderRotating(Assets.textures.parts.marker_lighting, new HexIndex(0, 0), Vector2.Zero);
            partRenderer.RenderBase(markerDisposal, vector14);
        }



        internal static void FastForwardTo(Sim sim, CycleEvent.CycleEventExecutionType executionType)
        {
            if (!patch_SolutionEditorScreen_Pause.CycleTargetActive) return;
            if (sim.GetCycle() == patch_SolutionEditorScreen_Pause.CycleTarget - 1)
            {
                patch_SolutionEditorScreen_Pause.Pause = true;
            }
        }

        internal static void PocketDisposalCode(Sim sim, CycleEvent.CycleEventExecutionType executionType)
        {
            foreach (Part part in sim.simulationDict.Keys)
            {
                if (part.GetType() == PocketDisposal)
                {
                    int count = sim.molecules.Count;
                    for (int i = 0; i < count; i++)
                    {
                        var reference = sim.FindAtomRelative(part, new HexIndex(0, 0));
                        if (reference.HasValue())
                        {
                            if (reference.HasValue() && !reference.GetValue().isHeldByArm)
                            {
                                sim.molecules.Remove(reference.GetValue().molecule);
                                patch_SolutionEditorScreen_Pause.Pause = true;
                            }

                        }
                    }

                }
            }
        }

        internal static void GlyphOfDebuggingCode(Sim sim, CycleEvent.CycleEventExecutionType executionType)
        {
            foreach (Part part in sim.simulationDict.Keys)
            {
                if (part.GetType() == GlyphOfDebugger)
                {
                    var reference = sim.FindAtomRelative(part, new HexIndex(0, 0));

                    patch_Sim patchedSim = (patch_Sim)sim;

                    if (reference.HasValue() & !patchedSim.PauseGlyphActivated)
                    {
                        patch_SolutionEditorScreen_Pause.Pause = true;
                        patchedSim.PauseGlyphActivated = true;

                    }

                }
            }
        }

        public static HexIndex mirrorHex(HexIndex inputHex, bool mirrorVert, HexIndex pivotHex)  // made by Isaac.wass for FTSIGCTU, most of the code will be ported here to be usable in Community Edition 
        {
            int q, r, s, t, x, y;
            q = inputHex.Q;
            r = inputHex.R;
            s = pivotHex.Q;
            t = pivotHex.R;

            int j = q - s;
            int k = r - t;
            if (mirrorVert)
            {
                x = q + k;
                y = t - k;
            }
            else // mirror horizontally
            {
                x = s - j - k;
                y = r;
            }
            return new HexIndex(x, y);
        }
        public static void addRule(PartType partType, Func<SolutionEditorScreen, Part, bool, HexIndex, bool> rule)
        {
            if (mirrorRules.Keys.Contains(partType))
            {
                wtwhtdfn.Instance.Log.Critical($"FTSIGCTU.MirrorTool.addRule: partType {partType.name} already has a mirror rule, ignoring.");
            }
            else
            {
                mirrorRules.Add(partType, rule);
            }
        }


        public static void mirrorOrigin(Part part, bool mirrorVert, HexIndex pivotHex) => new DynamicData(part).Set("hexPos", mirrorHex(part.GetHexPos(), mirrorVert, pivotHex));
        public static void shiftOrigin(Part part, HexIndex shift) => new DynamicData(part).Set("hexPos", part.GetHexPos() + shift);
        public static void mirrorRotation(Part part, bool mirrorVert) => new DynamicData(part).Set("rotation", (part.GetRotation() + (mirrorVert ? HexRotation.R0 : HexRotation.R180)).Negative());
        public static void shiftRotation(Part part, HexRotation rot) => new DynamicData(part).Set("rotation", part.GetRotation() + rot);

        public static void mirrorInstructions(Part part)
        {
            var tapeDyn = new DynamicData(part.program);
            var sortedDict = tapeDyn.Get<SortedDictionary<int, InstructionType>>("instructions");
            var newDict = new SortedDictionary<int, InstructionType>();

            InstructionType RCW = InstructionTypes.rotateLeft;
            InstructionType RCCW = InstructionTypes.rotateRight;
            InstructionType PCW = InstructionTypes.pivotLeft;
            InstructionType PCCW = InstructionTypes.pivotRight;
            var mirrorInstr = new Dictionary<InstructionType, InstructionType>
        {
            {RCW,   RCCW},
            {RCCW,  RCW},
            {PCW,   PCCW},
            {PCCW,  PCW},
        };
            foreach (var kvp in sortedDict)
            {
                var instruction = kvp.Value;
                if (mirrorInstr.ContainsKey(instruction))
                {
                    instruction = mirrorInstr[instruction];
                }
                newDict.Add(kvp.Key, instruction);
            }
            tapeDyn.Set("field_2415", newDict);
        }

        public static Func<SolutionEditorScreen, Part, bool, HexIndex, bool> mirrorVerticalPart(float x) => (ses, part, mirrorVert, pivot) =>
            {
                mirrorSimplePart(ses, part, mirrorVert, pivot);
                var shift = new HexIndex((int)(2 * x), 0).Rotated(part.GetRotation());
                

                shiftOrigin(part, shift);
                shiftRotation(part, HexRotation.R180);
                return true;
            };
        public static bool mirrorVerticalPart0_5(SolutionEditorScreen ses, Part part, bool mirrorVert, HexIndex pivot) => mirrorVerticalPart(0.5f)(ses, part, mirrorVert, pivot);
        public static bool mirrorVerticalPart0_0(SolutionEditorScreen ses, Part part, bool mirrorVert, HexIndex pivot) // optimized
        {
            mirrorSimplePart(ses, part, mirrorVert, pivot);
            shiftRotation(part, HexRotation.R180);
            return true;
        }
        public static bool mirrorSimplePart(SolutionEditorScreen ses, Part part, bool mirrorVert, HexIndex pivot)
        {
            mirrorOrigin(part, mirrorVert, pivot);
            mirrorRotation(part, mirrorVert);
            return true;
        }
        public static bool mirrorSingleton(SolutionEditorScreen ses, Part part, bool mirrorVert, HexIndex pivot)
        {
            mirrorOrigin(part, mirrorVert, pivot);
            return true;
        }

        public static bool mirrorVanillaArm(SolutionEditorScreen ses, Part part, bool mirrorVert, HexIndex pivot)
        {
            mirrorSimplePart(ses, part, mirrorVert, pivot);
            mirrorInstructions(part);
            return true;
        }

        internal static Dictionary<PartType, Func<SolutionEditorScreen, Part, bool, HexIndex, bool>> mirrorRules;

        public static void AddRule()
        {
            mirrorRules = new();
            //add vanilla mirror rules

            //mechanisms
            addRule(PartTypes.singleArm, mirrorVanillaArm);
            addRule(PartTypes.biArm, mirrorVanillaArm);
            addRule(PartTypes.triArm, mirrorVanillaArm);
            addRule(PartTypes.hexArm, mirrorVanillaArm);
            addRule(PartTypes.pistonArm, mirrorVanillaArm);
            // addRule(PartTypes.berlosWheel, mirrorVanBerlo);
            // addRule(PartTypes.track, mirrorTrack);

            //simple glyphs
            addRule(PartTypes.equilibriumGlyph, mirrorSingleton);
            addRule(PartTypes.calcificationGlyph, mirrorSingleton);
            addRule(PartTypes.disposalGlyph, mirrorSingleton);

            addRule(PartTypes.bonder, mirrorSimplePart);
            addRule(PartTypes.unbonder, mirrorSimplePart);
            addRule(PartTypes.multibonder, mirrorSimplePart);
            addRule(PartTypes.duplicationGlyph, mirrorSimplePart);
            addRule(PartTypes.projectionGlyph, mirrorSimplePart);

            //advanced glyphs
            addRule(PartTypes.triplexBonder, mirrorVerticalPart0_5);
            addRule(PartTypes.purificationGlyph, mirrorVerticalPart0_5);
            addRule(PartTypes.animismusGlyph, mirrorVerticalPart0_5);
            addRule(PartTypes.unificationGlyph, mirrorSimplePart);
            addRule(PartTypes.dispersionGlyph, mirrorVerticalPart0_0);

            //parts that may or may not be mirror-able
            //addRule(PartTypes.IOConduit(), mirrorConduit);
            //addRule(PartTypes.IOInput(), mirrorStandardIO);
            //addRule(PartTypes.IOOutputStandard(), mirrorStandardIO);
            //addRule(PartTypes.IOOutputInfinite(), mirrorInfiniteOutput);
        }

    }
}
