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



