using Quintessential;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace wtwhtdfn
{
    public static class Resource
    {

        public static bool debuggerGlyphActive;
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
            if (  sim.GetCycle() == patch_SolutionEditorScreen_Pause.CycleTarget - 1 )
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
                    if (reference.HasValue())
                    {
                        debuggerGlyphActive = false;
                        patch_SolutionEditorScreen_Pause.Pause = true;
                    }

                }
            }
        }
    }
}
