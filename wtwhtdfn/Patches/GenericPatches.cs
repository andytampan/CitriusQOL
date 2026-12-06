using MonoMod;
using System;
using System.Collections.Generic;


public class patch_Solution
{

    [MonoModPatch("Solution")]
    public extern bool orig_IsAllowedPlacement(Part part, HexIndex otherInputOutputIndex, HexIndex offset, HexRotation rotationOffset, out string errorMessage);


    public bool IsAllowedPlacement(Part part, HexIndex otherInputOutputIndex, HexIndex offset, HexRotation rotationOffset, out string errorMessage)
    {

        bool yea = orig_IsAllowedPlacement(part, otherInputOutputIndex, offset, rotationOffset, out errorMessage);
        if (errorMessage == Translations.Translate("There is already another part here.") && wtwhtdfn.wtwhtdfn.MQSettings.Instance.enableOverlap) return true;
        return yea;
    }
}
[MonoModPatch("SolutionEditorBase")]

public class patch_SolutionEditorBase_Proliferation
{

    [MonoModPublic]
    [MonoModIgnore]

    public extern static void RenderLights(LightDirTextures lightTextures, Vector2 pos, Vector2 centerOffset, float rotation);

    [MonoModPublic]
    [MonoModIgnore]

    public extern static Vector2 GetPos(IntermediatePartState intermState, HexIndex hexPos);

}

[MonoModPatch("SolutionEditorBase")]
public class patch_SolutionEditorBase_Output
{
    [MonoModIgnore]

    public extern void orig_RenderSolution(Vector2 boardOffset, Bounds2 backgroundBounds, Bounds2 visibleBounds, bool renderProgrammablePartIndices, Maybe<List<Molecule>> ghostMolecules, bool recordedSolutionVialTextures);
    public void RenderSolution(Vector2 boardOffset, Bounds2 backgroundBounds, Bounds2 visibleBounds, bool renderProgrammablePartIndices, Maybe<List<Molecule>> ghostMolecules, bool recordedSolutionVialTextures)
    {
        orig_RenderSolution(boardOffset, backgroundBounds, visibleBounds, renderProgrammablePartIndices, ghostMolecules, recordedSolutionVialTextures);
        SolutionEditorBase seb = (SolutionEditorBase)(object)this;
        SolutionEditorBase.class_423 class_ = new SolutionEditorBase.class_423();
        if (seb.GetSolution().GetPuzzle().isTutorial) return;
        foreach (Part part8 in seb.GetSolution().parts)
        {
            if (part8.GetType().IsOutput())
            {
                if (this.GetType() != typeof(SimpleSolutionEditor) && wtwhtdfn.wtwhtdfn.MQSettings.Instance.enableOutputCount)
                {
                    Texture texture = Assets.textures.UI.output_counter;
                    PartSimState simState = seb.GetSimulation().GetSimState(part8);
                    HexIndex hex = new HexIndex(0, 0);
                    Vector2 vector6 = HexGrid.standardGrid.ToPixelCoords(part8.GlobalPosFromLocal(hex)) + boardOffset + new Vector2(-27f, -53f);
                    string text2 = string.Format("{0}/{1}", Math.Min(simState.outputDone, part8.GetOutputCount()), part8.GetOutputCount());
                    TextureRenderer.Render(texture, vector6);
                    TextureRenderer.RenderText(text2, vector6 + new Vector2(28f, 7f), Assets.fonts.crimson_13, UIConsts.lightTextColor, TextAlignment.Center, 1f, 0.6f, float.MaxValue, float.MaxValue, 0, default(Color), null, int.MaxValue, false, true);
                }

            }
        }

    }
}


public class patch_PartTypeForToolbar
{
    [MonoModIgnore]
    public extern static PartTypeForToolbar orig_Make(PartType type, int indexOfType, bool isAvailable, bool hasPerms);


    public static PartTypeForToolbar Make(PartType type, int indexOfType, bool isAvailable, bool hasPerms)
    {

        return orig_Make(type, indexOfType, isAvailable || wtwhtdfn.wtwhtdfn.MQSettings.Instance.disableUnique, hasPerms);

    }

    [MonoModIgnore]
    public extern static PartTypeForToolbar orig_Make(PartType type, bool isAvailable, bool hasPerms);


    public static PartTypeForToolbar Make(PartType type, bool isAvailable, bool hasPerms)
    {

        return orig_Make(type, isAvailable || wtwhtdfn.wtwhtdfn.MQSettings.Instance.disableUniqueGlyph, hasPerms);

    }

}

public class patch_EditableProgram
{
    [MonoModPublic]
    public SortedDictionary<int, InstructionType> instructions;
}


