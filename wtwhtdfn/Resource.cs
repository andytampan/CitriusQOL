using MonoMod.Utils;
using Quintessential;
using System;
using System.Collections.Generic;
using System.Linq;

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

        // QOL glyph
        public static PartType GlyphOfDebugger;
        public static PartType GlyphOfSurrender;
        public static PartType PocketDisposal;

        //flipped vanilla glyph
        public static PartType Proliferation;
        public static PartType VanBerlo;
        public static PartType Ravari;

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


        public static void mirrorOrigin(Part part, bool mirrorVert, HexIndex pivotHex) => new DynamicData(part).Set("hexPos", mirrorHex(part.GetHexPos(), mirrorVert, pivotHex)); //Kudo to Isaac, this is a clever way to access private field, and it's more convenient than hooking
        public static void shiftOrigin(Part part, HexIndex shift) => new DynamicData(part).Set("hexPos", part.GetHexPos() + shift);
        public static void mirrorRotation(Part part, bool mirrorVert) => new DynamicData(part).Set("rotation", (part.GetRotation() + (mirrorVert ? HexRotation.R0 : HexRotation.R180)).Negative());
        public static void shiftRotation(Part part, HexRotation rot) => new DynamicData(part).Set("rotation", part.GetRotation() + rot);
        public static void changePartType(Part part, PartType type) => new DynamicData(part).Set("type", type);

        public static void mirrorInstructions(Part part)
        {
            patch_EditableProgram tapeDyn = (patch_EditableProgram)(object)part.program;
            var sortedDict = tapeDyn.instructions;
            var newDict = new SortedDictionary<int, InstructionType>();

            var mirrorInstr = new Dictionary<InstructionType, InstructionType>();
            mirrorInstr.Add(InstructionTypes.rotateLeft, InstructionTypes.rotateRight);
            mirrorInstr.Add(InstructionTypes.rotateRight, InstructionTypes.rotateLeft);
            mirrorInstr.Add(InstructionTypes.pivotLeft, InstructionTypes.pivotRight);
            mirrorInstr.Add(InstructionTypes.pivotRight, InstructionTypes.pivotLeft);

            foreach (var kvp in sortedDict)
            {
                var instruction = kvp.Value;
                if (mirrorInstr.ContainsKey(instruction))
                {
                    instruction = mirrorInstr[instruction];
                }
                newDict.Add(kvp.Key, instruction);
            }
            tapeDyn.instructions = newDict;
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

        public static bool mirrorTrack(SolutionEditorScreen ses, Part part, bool mirrorVert, HexIndex pivot)
        {
            patch_Part patchedPart = part as patch_Part;
            var track = patchedPart.trackHexes;
            for (int i = 0; i < track.Count; i++)
            {
                track[i] = mirrorHex(track[i], mirrorVert, track[0]);
            }
            var referenceHex = track[0];
            for (int i = 0; i < track.Count; i++)
            {
                track[i] = track[i] - referenceHex;
            }
            patchedPart.hexPos = mirrorHex(patchedPart.hexPos + referenceHex, mirrorVert, pivot);
            return true;
        }


 

        public static bool mirrorCustomGlyph(SolutionEditorScreen ses, Part part, bool mirrorVert, HexIndex pivot)
        {

            if (wtwhtdfn.MQSettings.Instance.enableFlippedGlyph && mirrorTypes.ContainsKey(part.GetType()))
            {
                changePartType(part, mirrorTypes[part.GetType()].Item1);

            }
            mirrorTypes[part.GetType()].Item2(ses, part, mirrorVert, pivot);
            return true;
        }

        public static bool mirrorWheel(SolutionEditorScreen ses, Part part, bool mirrorVert, HexIndex pivot)
        {
            mirrorInstructions(part);
            mirrorSingleton(ses, part, mirrorVert, pivot);
            shiftRotation(part, new HexRotation(-part.GetRotation().Clamped06().GetNumberOfTurns() * 2));

            return true;
        }

        internal static Dictionary<PartType, Func<SolutionEditorScreen, Part, bool, HexIndex, bool>> mirrorRules;

        internal static Dictionary<PartType, Tuple<PartType, Func<SolutionEditorScreen, Part, bool, HexIndex, bool>>> mirrorTypes;



        public static void addMirrorGlyph(PartType part1, PartType part2, Func<SolutionEditorScreen, Part, bool, HexIndex, bool> action)
        {
            mirrorTypes.Add(part1, new(part2, action));
            mirrorTypes.Add(part2, new(part1, action));
            addRule(part1, mirrorCustomGlyph);
            addRule(part2, mirrorCustomGlyph);
        }
        public static void AddRule()
        {
            mirrorRules = new();
            mirrorTypes = new();
            //add vanilla mirror rules

            //mechanisms
            addRule(PartTypes.singleArm, mirrorVanillaArm);
            addRule(PartTypes.biArm, mirrorVanillaArm);
            addRule(PartTypes.triArm, mirrorVanillaArm);
            addRule(PartTypes.hexArm, mirrorVanillaArm);
            addRule(PartTypes.pistonArm, mirrorVanillaArm);
            addRule(PartTypes.track, mirrorTrack);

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

            //drm glyph
            addRule(PartTypes.rejectionGlyph, mirrorSimplePart);
            addRule(PartTypes.divisionGlyph, mirrorSimplePart);

            //chiral glyph with dedicated glyph for it
            addMirrorGlyph(PartTypes.proliferationGlyph, Proliferation, mirrorVerticalPart0_5);
            addMirrorGlyph(PartTypes.berlosWheel, VanBerlo, mirrorWheel);
            addMirrorGlyph(PartTypes.ravarisWheel, Ravari, mirrorWheel);

            // variable shape is a hassle
            addRule(PartTypes.conduit, mirrorConduit);
            addRule(PartTypes.input, mirrorSimplePart);
            addRule(PartTypes.normalOutput, mirrorSimplePart);
            addRule(PartTypes.repeatingOutput, mirrorSimplePart);

            //parts that may or may not be mirror-able
            // addRule(PartTypes.conduit, mirrorConduit);
            //addRule(PartTypes.IOInput(), mirrorStandardIO);
            //addRule(PartTypes.IOOutputStandard(), mirrorStandardIO);
            //addRule(PartTypes.IOOutputInfinite(), mirrorInfiniteOutput);
        }
        public static bool mirrorConduit(SolutionEditorScreen ses, Part part, bool mirrorVert, HexIndex pivot)
        {
            //vanilla conduits have an edge between every pair of adjacent hexes
            //so we need only check the hex footprint
            //(at least, until conduits with special edge sets become prolific

            HexIndex origin = part.GetHexPos();
            HexRotation rot = part.GetRotation();
            var startFootprint = part.GetConduitHexes();
            List<HexIndex> targetFootprint = new();
            foreach (var hex in startFootprint)
            {
                targetFootprint.Add(mirrorHex(hex, mirrorVert, pivot));
            }

            var transforms = getFootprintTransformations(startFootprint, origin, targetFootprint);
            bool canMirror = transforms.Count > 0;
            if (canMirror)
            {
                shiftRotation(part, transforms.First().Key);
                shiftOrigin(part, transforms.First().Value);
            }
            return canMirror;
        }

        public static Dictionary<HexRotation, HexIndex> getFootprintTransformations(List<HexIndex> startList, HexIndex pivot, List<HexIndex> targetList)
        {
            var ret = new Dictionary<HexRotation, HexIndex>();
            // if the footprints have different sizes, then no translation is possible, so return early
            if (startList.Count != targetList.Count) return ret;
            // if the footprint is null, then all translations work, so return early
            var count = targetList.Count;
            if (count == 0)
            {
                for (int i = 0; i < 6; i++)
                {
                    ret.Add(new HexRotation(i), new HexIndex(0, 0));
                }
                return ret;
            }

            //otherwise, let the real work begin
            var targetSum = new HexIndex(0, 0);
            foreach (var hex in targetList)
            {
                targetSum += hex;
            }

            for (int i = 0; i < 6; i++)
            {
                var rotation = new HexRotation(i);
                List<HexIndex> rotList = new();
                foreach (var hex in startList)
                {
                    rotList.Add(hex.RotatedAround(pivot, rotation));
                }

                // the question at hand: can we translate rotList into targetList?
                // if rotList can be translated into targetList,
                // it'd be by some unique vector V
                // but then we have [rotSum + count*V = targetSum]
                // and we can solve for V
                //     note: if rotList can NOT be translated into targetList,
                // this equation might work for some V anyway,
                // so we need to verify V once we find it
                var rotSum = new HexIndex(0, 0);
                foreach (var hex in rotList)
                {
                    rotSum += hex;
                }

                var sum = targetSum - rotSum;
                if (sum.Q % count != 0 || sum.R % count != 0) continue;
                //else, we MIGHT have valid transformation!
                //check the translation to see if it works
                var translation = new HexIndex(sum.Q / count, sum.R / count);

                if (rotList.Any(x => !targetList.Contains(x + translation)))
                {
                    //the translation doesn't work
                    continue;
                }
                else
                {
                    //the translation is valid!
                    ret.Add(rotation, translation);
                }
            }
            return ret;
        }
    }
}
