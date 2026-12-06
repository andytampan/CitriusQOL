using Mono.Cecil;
using Mono.Cecil.Cil;
using MonoMod;
using MonoMod.Cil;
using MonoMod.InlineRT;
using Quintessential;
using System;
using System.ComponentModel.Design;
using System.Linq;

[MonoModPatch("SolutionEditorScreen")]
public class patch_SolutionEditorScreen_Pause : SolutionEditorScreen
{
    public patch_SolutionEditorScreen_Pause(Solution solution, MusicTrack musicTrack, Sound fanfare) : base(solution, musicTrack, fanfare)
    {
    }

    [MonoModILInject("RenderFrame")]
    public static void RenderFrame(MethodDefinition method, CustomAttribute attribute)
    {
        ILCursor cursor = new(new ILContext(method));
        TypeDefinition sim = MonoModRule.Modder.FindType("SolutionEditorScreen").Resolve();
        FieldDefinition toPause = sim.Fields.First(f => f.Name.Equals("Pause"));

        if (cursor.TryGotoNext(MoveType.After, instr => instr.Match(OpCodes.Or))) {
            Instruction instruction = cursor.Next;

            //cursor.Emit(OpCodes.Brtrue, instruction);
            cursor.EmitLdsfld(toPause); //implement a logical or, maybe? I hate this
            cursor.EmitOr();
            cursor.Index++;
            cursor.EmitLdarg0();
            cursor.EmitLdcI4(0);
            cursor.EmitStfld(toPause);
            
        }
    }

    public static bool Pause = false;

    public static int CycleTarget = 0;
    public static bool CycleTargetActive = true;

    
}


[MonoModPatch("SolutionEditorScreen")]
public class patch_SolutionEditorScreen_TurboSpeed
{

    public static float cm_TurboSpeed = 0f;

    [MonoModILInject("GetSimulationSpeed")]

    public static void GetSimulationSpeed(MethodDefinition method, CustomAttribute attribute)
    {


        //want to make sure your code isn't secretly empty? do this
        /* MonoModRule.Modder.Log("patching hell");
        ILCursor cursorA = new(new ILContext(method));     
            MonoModRule.Modder.Log(cursorA.Context);
        */

        ILCursor cursor = new(new ILContext(method));


        TypeDefinition sim = MonoModRule.Modder.FindType("SolutionEditorScreen").Resolve();
        MethodDefinition multiplySpeed = sim.Methods.First(f => f.Name.Equals("MultiplySpeed"));
        FieldDefinition simStartSpeed = method.DeclaringType.Fields.First(f => f.Name.Equals("cm_TurboSpeed"));

        cursor.TryGotoNext(MoveType.After, instr => instr.MatchLdsfld(out _));
        cursor.TryGotoNext(MoveType.After, instr => instr.MatchLdsfld(out FieldReference simSpeed));
        cursor.EmitLdsfld(simStartSpeed);
        cursor.EmitCallvirt(multiplySpeed);



    }

    public static float MultiplySpeed(float simSpeed, float multiplier)
    {
        return (float)(simSpeed * Math.Pow(2, multiplier));
    }
}

[MonoModPatch("SolutionEditorProgramPanel")]
public class patch_SolutionEditorProgramPanel_Instruction
{
    [MonoModILInject("RenderFrame")]
    public static void RenderFrameIL(MethodDefinition method, CustomAttribute attribute)
    {

        ILCursor cursor = new(new ILContext(method));

        TypeDefinition sim = MonoModRule.Modder.FindType("SolutionEditorProgramPanel").Resolve();
        FieldDefinition showInstruction = sim.Fields.First(f => f.Name.Equals("ShowInstruction"));

        cursor.TryGotoNext(MoveType.Before, instr => instr.MatchLdstr("Instrs"));
        cursor.TryGotoPrev(MoveType.Before, instr => instr.Match(OpCodes.Brfalse));
        cursor.EmitLdsfld(showInstruction);
        cursor.EmitOr();
    }

    [MonoModIgnore]
    public extern void orig_RenderFrame(float deltaTime);

    public void RenderFrame(float deltaTime)
    {
        if (wtwhtdfn.wtwhtdfn.MQSettings.Instance.showInstruction.Pressed())
        {
            ShowInstruction = !ShowInstruction;
        }
        orig_RenderFrame(deltaTime);
    }
    public static bool ShowInstruction = false;
}

[MonoModPatch("SolutionEditorProgramPanel")]
public class patch_SolutionEditorProgramPanel_OutputRequirementRemover
{

    [MonoModILInject("RenderFrame")]
    public static void RenderFrame(MethodDefinition method, CustomAttribute attribute)
    {

        ILCursor cursor = new(new ILContext(method));

        cursor.TryGotoNext(MoveType.Before, instr => instr.MatchLdstr("All products must be placed."));

        cursor.Index--;
        cursor.Index--;
        cursor.Next.OpCode = OpCodes.Br;
        Instruction skipTo = cursor.Next;


        cursor.Goto(0);
        cursor.TryGotoNext(MoveType.After, instr => instr.MatchStloc(118));
        cursor.TryGotoNext(MoveType.After, instr => instr.MatchStloc(118));

        cursor.Emit(OpCodes.Br, skipTo);
        Instruction replacement = cursor.Prev;
        Instruction existing = cursor.Next;


        cursor.TryGotoPrev(MoveType.Before, instr => instr.MatchStloc(118));
        cursor.TryGotoPrev(MoveType.Before, instr => instr.MatchStloc(118));
        cursor.Index++;

        cursor.Next.Operand = replacement;

    }
}


[MonoModPatch("SolutionEditorScreen")]
public class patch_SolutionEditorScreen_OutputRemover
{
    public static float AverageSpeed = 4f;

    [MonoModILInject("GetSimulationSpeed")]

    public static void GetSimulationSpeed(MethodDefinition method, CustomAttribute attribute)
    {


        //want to make sure your code isn't secretly empty? do this
        /* MonoModRule.Modder.Log("patching hell");
        ILCursor cursorA = new(new ILContext(method));     
            MonoModRule.Modder.Log(cursorA.Context);
        */

        ILCursor cursor = new(new ILContext(method));

        TypeDefinition sim = MonoModRule.Modder.FindType("Sim").Resolve();
        FieldDefinition outputsPlaced = sim.Fields.First(f => f.Name.Equals("OutputsPlaced"));
        FieldDefinition simStartSpeed = method.DeclaringType.Fields.First(f => f.Name.Equals("AverageSpeed"));


        cursor.Index = cursor.Index + 8;
        var instructionEnd = cursor.Next.Operand;
        Instruction instructionDefault;

        cursor.TryGotoNext(MoveType.Before, instr => instr.MatchLdcR4(1));

        cursor.Emit(OpCodes.Ldsfld, outputsPlaced);

        Instruction lastPos = cursor.Next;
        Instruction currentPos = cursor.Previous;

        cursor.TryGotoPrev(MoveType.Before, instr => instr.MatchStloc0());
        instructionDefault = (Instruction)cursor.Previous.Previous.Operand;
        cursor.Previous.Previous.Operand = currentPos;

        cursor.TryGotoNext(MoveType.Before, instr => instr == lastPos);
        cursor.Emit(OpCodes.Brfalse_S, instructionDefault);
        cursor.Emit(OpCodes.Ldsfld, simStartSpeed);
        cursor.Emit(OpCodes.Stloc_0);
        cursor.Emit(OpCodes.Br, instructionEnd);

    }

}

