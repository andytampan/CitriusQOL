using Mono.Cecil;
using Mono.Cecil.Cil;
using MonoMod;
using MonoMod.Cil;
using MonoMod.InlineRT;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


[MonoMod.MonoModPatch("Sim")]

public class patch_Sim : Sim

{
    [MonoModPublic]
    public static readonly float collSizeEmergingAtom;

    [MonoModPublic]
    public extern bool orig_AllOutputsComplete();

    public bool PauseGlyphActivated = false;
    public static bool OutputsPlaced;
    public static bool SurrenderPlaced;
    public bool AllOutputsComplete()
    {
        return orig_AllOutputsComplete() && OutputsPlaced && !SurrenderPlaced;
    }

    public static void WinnableCheck(SolutionEditorBase solutionEditor)
    {
        Solution solution = solutionEditor.GetSolution();
        int outputCount = 0;
        SurrenderPlaced = false;
        foreach (Part part in solution.parts)
        {
            if (part.GetType() == PartTypes.normalOutput || part.GetType() == PartTypes.repeatingOutput) outputCount++;
            if (part.GetType() == wtwhtdfn.Resource.GlyphOfSurrender) SurrenderPlaced = true;
        };

        OutputsPlaced = outputCount >= solution.GetPuzzle().outputs.Length;
    }
    [MonoModPublic]
    public static extern Maybe<Sim> orig_ConstructSimulation(SolutionEditorBase solutionEditor);
    public static Maybe<Sim> ConstructSimulation(SolutionEditorBase solutionEditor)
    {
        var a = orig_ConstructSimulation(solutionEditor);
        WinnableCheck(solutionEditor);
        return a;
    }

}
