using Mono.Cecil;
using MonoMod;
using MonoMod.Cil;
using MonoMod.InlineRT;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


[MonoModPatch("SolutionEditorProgramPanel")]
public class patch_SolutionEditorProgramPanel_UI

{
    [MonoModIgnore]
    public extern void orig_RenderFrame(float deltaTime);

    public void RenderFrame(float deltaTime)
    {


        Vector2 position = new Vector2(InputManager.screenSize.X - 55, InputManager.screenSize.Y / 2);
        Bounds2 bound = Bounds2.CenteredOn(position, 55, 55);

        wtwhtdfn.Resource.RenderCenter(Assets.textures.solution_editor.program_panel.instruction, position);
        wtwhtdfn.Resource.RenderCenter(Assets.textures.instructions.track_advance, position);

        if (bound.Contains(InputManager.MousePos()))
        {

            wtwhtdfn.Resource.RenderCenter(Assets.textures.solution_editor.program_panel.instruction_highlight, position);
            if (InputManager.IsClickPressed(MouseButtonType.LeftClick))
            {
                patch_SolutionEditorScreen_TurboSpeed.cm_TurboSpeed++;
            }
        }
        

        Vector2 position2 = new Vector2(InputManager.screenSize.X - 55, InputManager.screenSize.Y / 2 - 40);
        Bounds2 bound2 = Bounds2.CenteredOn(position2, 55, 55);

        wtwhtdfn.Resource.RenderCenter(Assets.textures.solution_editor.program_panel.instruction, position2);
        wtwhtdfn.Resource.RenderCenter(Assets.textures.instructions.track_retreat, position2);

        if (bound2.Contains(InputManager.MousePos()))
        {
            wtwhtdfn.Resource.RenderCenter(Assets.textures.solution_editor.program_panel.instruction_highlight, position2);
            if (InputManager.IsClickPressed(MouseButtonType.LeftClick))
            {
                patch_SolutionEditorScreen_TurboSpeed.cm_TurboSpeed--;
            }
        }


        Vector2 position3 = new Vector2(InputManager.screenSize.X - 55, InputManager.screenSize.Y / 2 - 80);
        wtwhtdfn.Resource.RenderCenter(Assets.textures.solution_editor.program_panel.instruction, position3);
        TextureRenderer.RenderText(patch_SolutionEditorScreen_TurboSpeed.cm_TurboSpeed.ToString(), position3 - new Vector2(0, 5), Assets.fonts.crimson_16_5, UIConsts.darkTextColor, TextAlignment.Center, 1f, 0.6f, float.MaxValue, float.MaxValue, 0, Color.Black, null, int.MaxValue, false, true);



        Vector2 position4 = new Vector2(InputManager.screenSize.X - 55, InputManager.screenSize.Y / 2 - 120);
        Bounds2 bound4 = Bounds2.CenteredOn(position4, 55, 55);
        wtwhtdfn.Resource.RenderCenter(Assets.textures.solution_editor.program_panel.instruction, position4);
        wtwhtdfn.Resource.RenderCenter(Assets.textures.instructions.track_advance, position4);
        if (bound4.Contains(InputManager.MousePos()))
        {
            wtwhtdfn.Resource.RenderCenter(Assets.textures.solution_editor.program_panel.instruction_highlight, position4);
            if (InputManager.IsClickPressed(MouseButtonType.LeftClick))
            {
                int count = 1;
                if (InputManager.IsModifierKeyHeld(ModifierKeyType.Alt))
                {
                    if (InputManager.IsModifierKeyHeld(ModifierKeyType.Shift)) count *= 100;
                    else count *= 10;
                }
                patch_SolutionEditorScreen_Pause.CycleTarget += count;
            }

        }


        Vector2 position5 = new Vector2(InputManager.screenSize.X - 55, InputManager.screenSize.Y / 2 - 160);
        Bounds2 bound5 = Bounds2.CenteredOn(position5, 55, 55);
        wtwhtdfn.Resource.RenderCenter(Assets.textures.solution_editor.program_panel.instruction, position5);
        wtwhtdfn.Resource.RenderCenter(Assets.textures.instructions.track_retreat, position5);
        if (bound5.Contains(InputManager.MousePos()))
        {
            wtwhtdfn.Resource.RenderCenter(Assets.textures.solution_editor.program_panel.instruction_highlight, position5);
            if (InputManager.IsClickPressed(MouseButtonType.LeftClick))
            {
                int count = 1;
                if (InputManager.IsModifierKeyHeld(ModifierKeyType.Alt))
                {
                    if (InputManager.IsModifierKeyHeld(ModifierKeyType.Shift)) count *= 100;
                    else count *= 10;
                }
                patch_SolutionEditorScreen_Pause.CycleTarget -= count;
            }

        }

        Vector2 position6 = new Vector2(InputManager.screenSize.X - 55, InputManager.screenSize.Y / 2 - 200);
        Bounds2 bound6 = Bounds2.CenteredOn(position6, 55, 55);
        wtwhtdfn.Resource.RenderCenter(patch_SolutionEditorScreen_Pause.CycleTargetActive ? Assets.textures.solution_editor.program_panel.instruction : Assets.textures.solution_editor.program_panel.instruction_disabled, position6);
        TextureRenderer.RenderText(patch_SolutionEditorScreen_Pause.CycleTarget.ToString(), position6 - new Vector2(0, 5), Assets.fonts.crimson_16_5, UIConsts.darkTextColor, TextAlignment.Center, 1f, 0.6f, float.MaxValue, float.MaxValue, 0, Color.Black, null, int.MaxValue, false, true);
        if (bound6.Contains(InputManager.MousePos()))
        {
            wtwhtdfn.Resource.RenderCenter(Assets.textures.solution_editor.program_panel.instruction_highlight, position6);
            if (InputManager.IsClickPressed(MouseButtonType.LeftClick))
            {

                patch_SolutionEditorScreen_Pause.CycleTargetActive = !patch_SolutionEditorScreen_Pause.CycleTargetActive;
            }

        }

        orig_RenderFrame(deltaTime);
    }

}


