using Quintessential;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using static Sim;

namespace wtwhtdfn
{
    internal class FlippedGlyph
    {

        static Texture top = AssetLoaderHelper.LoadTexture("textures/wtwhtdfn/top");
        static Texture left = AssetLoaderHelper.LoadTexture("textures/wtwhtdfn/left");
        static Texture right = AssetLoaderHelper.LoadTexture("textures/wtwhtdfn/right");
        static Texture bottom = AssetLoaderHelper.LoadTexture("textures/wtwhtdfn/bottom");


        static LightDirTextures proliferation = new(left, right, bottom, top);

        internal static bool ProliferationCode(Sim sim, Part part, PartSimState partSimState, GlyphRecipe value, bool isCycleStart)
        {
            HexIndex hexIndex10 = new HexIndex(1, 1);
            HexIndex hexIndex9 = new HexIndex(1, -1);
            HexIndex hexIndex8 = new HexIndex(-1, 1);
            if (!partSimState.isProcessing)
            {
                AtomReference atomReference10;
                AtomReference atomReference11;

                
                
                if (isCycleStart && sim.GetAtomReference(part, hexIndex8, false, out atomReference10) && sim.GetAtomReference(part, hexIndex10, true, out atomReference11) && !sim.GetAtomReference(part, hexIndex9, false, out _) && atomReference10.atomType == AtomTypes.quicksilver && AtomTag.AtomTags["om:proliferatable"].HasAtom(atomReference11.atomType) && !atomReference10.inMultiAtomMolecule && !atomReference10.isHeldByArm)
                {
                    atomReference10.molecule.RemoveAtom(atomReference10.pos);
                    partSimState.isProcessing = true;
                    partSimState.processingAtoms = new AtomType[] { atomReference11.atomType, atomReference10.atomType };
                    Volume.PlaySound(Assets.sounds.glyph_animismus, 1f);
                    partSimState.wasActivated = true;
                    Vector2 vector7 = HexGrid.standardGrid.ToPixelCoords(part.GetHexPos());
                    sim.solutionEditor.glyphEffects.Add(new GlyphEffect(sim.solutionEditor, EffectTimescaleType.RealTime, vector7 + new Vector2(41f, 13.5f).Rotated(part.GetRotation().ToRadians()), Assets.textures.parts.proliferation_glyph_flash, 30f, Vector2.Zero, part.GetRotation().ToRadians(), 0f));
                    Vector2 vector8 = HexGrid.standardGrid.ToPixelCoords(part.GlobalPosFromLocal(hexIndex9), Vector2.Zero);
                    sim.additionalCollisions.Add(new Sim.Collider
                    {
                        type = Sim.ColliderType.Atom,
                        center = vector8,
                        radius = patch_Sim.collSizeEmergingAtom
                    });
                }
            }
            else if (!partSimState.wasActivated)
            {
                partSimState.wasActivated = true;
                AtomType atomType8 = partSimState.processingAtoms[0];
                Molecule molecule4 = new Molecule();
                molecule4.AddAtom(new Atom(atomType8), part.GlobalPosFromLocal(hexIndex9));
                sim.molecules.Add(molecule4);
            }
            return false;
        }
        internal static void ProliferationRender(Part part, Vector2 position, SolutionEditorBase editor, PartRenderer partRenderer)
        {
            IntermediatePartState intermState = editor.GetIntermState(part, position);
            PartSimState simState = editor.GetSimulation().GetSimState(part);

            HexIndex hexIndex18 = new HexIndex(-1, 1);
            HexIndex hexIndex19 = new HexIndex(1, -1);
            HexIndex hexIndex20 = new HexIndex(1, 1);
            HexIndex[] array5 = new HexIndex[] { hexIndex18, hexIndex19, hexIndex20 };
            Texture base2 = Assets.textures.parts.proliferation_glyph.@base;
            Vector2 vector24 = (base2.size.ToVector2() / 2).Rounded() + new Vector2(-41f, 0f);
            partRenderer.RenderBase(base2, vector24);



            patch_SolutionEditorBase_Proliferation.RenderLights(proliferation, intermState.pos, vector24, intermState.rotation);
            partRenderer.RenderRotating(Assets.textures.parts.proliferation_glyph.proliferation_bowl, hexIndex20, Vector2.Zero);
            partRenderer.RenderUpright(Assets.textures.parts.proliferation_glyph.proliferation_metals, hexIndex20, new Vector2(0f, 0f));
            Texture quicksilver_symbol = Assets.textures.parts.projection_glyph.quicksilver_symbol;
            Vector2 vector25 = new Vector2(0f, 1f) + patch_SolutionEditorBase_Proliferation.GetPos(intermState, hexIndex18) - (quicksilver_symbol.size.ToVector2() / 2).Floored();
            TextureRenderer.Render(quicksilver_symbol, vector25);
            if (simState.isProcessing)
            {
                Molecule molecule11 = Molecule.CreateMonoatomic(simState.processingAtoms[1]);
                Vector2 pos13 = patch_SolutionEditorBase_Proliferation.GetPos(intermState, hexIndex18);
                Editor.RenderMolecule(molecule11, pos13, new HexIndex(0, 0), 0f, 1f, 1f - editor.GetCycleTime(), 1f, false, null);
            }
            Texture[] iris_full2 = Assets.textures.parts.iris_full;
            int num33 = iris_full2.Length - 1;
            float num34 = 0f;
            bool flag5 = false;
            if (simState.isProcessing)
            {
                num33 = Utils.Clamp((int)(Utils.InterpolateLinear(1f, 0f, 2f * editor.GetCycleTime()) * (float)iris_full2.Length), 0, iris_full2.Length - 1);
                num34 = editor.GetCycleTime();
                flag5 = editor.GetCycleTime() > 0.5f;
                if (!flag5)
                {
                    Molecule molecule12 = Molecule.CreateMonoatomic(simState.processingAtoms[0]);
                    Vector2 pos14 = patch_SolutionEditorBase_Proliferation.GetPos(intermState, hexIndex19);
                    Editor.RenderMolecule(molecule12, pos14, new HexIndex(0, 0), 0f, 1f, num34, 1f, false, null);
                }
            }
            partRenderer.RenderUpright(iris_full2[num33], hexIndex19, Vector2.Zero);
            patch_SolutionEditorBase_Proliferation.RenderLights(Assets.textures.parts.proliferation_glyph.top_lighting, intermState.pos, vector24, intermState.rotation);
            if (flag5)
            {
                Molecule molecule13 = Molecule.CreateMonoatomic(simState.processingAtoms[0]);
                Vector2 pos15 = patch_SolutionEditorBase_Proliferation.GetPos(intermState, hexIndex19);
                Editor.RenderMolecule(molecule13, pos15, new HexIndex(0, 0), 0f, 1f, num34, 1f, false, null);
                return;
            }
        }

       

    }


}
