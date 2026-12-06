using Quintessential;
using Quintessential.Settings;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using static Quintessential.CycleEvent;
using static Quintessential.PartCycleDelegate;

namespace wtwhtdfn
{
    internal class wtwhtdfn : QuintessentialMod, IDataMod
    {
        public static wtwhtdfn Instance { get; }

        
        public override string ModId => "wtwhtdfn";

        
        public override void Load() {}

        public override void LoadContent()
        {

            wtwhtdfn.Instance.Log.Debug("am i sane load");

            Resource.markerSquare = AssetLoaderHelper.LoadTexture("textures/wtwhtdfn/marker");
            Resource.markerDebugger = AssetLoaderHelper.LoadTexture("textures/wtwhtdfn/marker_debugging");
            Resource.markerSurrender = AssetLoaderHelper.LoadTexture("textures/wtwhtdfn/marker_surrender");
            Resource.markerDisposal = AssetLoaderHelper.LoadTexture("textures/wtwhtdfn/marker_disposal");

            QuintessentialMod mod = wtwhtdfn.Instance;
            Resource.GlyphOfDebugger = new()
            {
                cost = 0,
                isFullHexCover = true, // Is a glyph
                glowTexture = Assets.textures.select.single_glow, // Shadow/glow
                strokeTexture = Assets.textures.select.single_stroke, // Stroke/outline
                iconTexture = AssetLoaderHelper.LoadTexture("textures/wtwhtdfn/icon_debugging"), // Panel icon
                iconHoverTexture = AssetLoaderHelper.LoadTexture("textures/wtwhtdfn/hover_debugging"), // Hovered panel icon
                glyphHexes = new HexIndex[] { new HexIndex(0, 0) },
                permissionCategory = PuzzlePermissions.None,

            };
            QApi.AddPartType(Instance, Resource.GlyphOfDebugger, "debuggerGlyph");
            mod.AddPartTypesRenderer(Resource.DebuggerRender, (Part part) => part.GetType() == Resource.GlyphOfDebugger);

            Resource.GlyphOfSurrender = new()
            {
                cost = 0,
                isFullHexCover = true, // Is a glyph
                glowTexture = Assets.textures.select.single_glow, // Shadow/glow
                strokeTexture = Assets.textures.select.single_stroke, // Stroke/outline
                iconTexture = AssetLoaderHelper.LoadTexture("textures/wtwhtdfn/icon_surrender"), // Panel icon
                iconHoverTexture = AssetLoaderHelper.LoadTexture("textures/wtwhtdfn/hover_surrender"), // Hovered panel icon
                glyphHexes = new HexIndex[] { new HexIndex(0, 0) },
                permissionCategory = PuzzlePermissions.None,

            };
            QApi.AddPartType(Instance, Resource.GlyphOfSurrender, "surrenderGlyph");
            mod.AddPartTypesRenderer(Resource.SurrenderRender, (Part part) => part.GetType() == Resource.GlyphOfSurrender);

            Resource.PocketDisposal = new()
            {
                cost = 0,
                isFullHexCover = true, // Is a glyph
                glowTexture = Assets.textures.select.single_glow, // Shadow/glow
                strokeTexture = Assets.textures.select.single_stroke, // Stroke/outline
                iconTexture = AssetLoaderHelper.LoadTexture("textures/wtwhtdfn/icon_disposal"), // Panel icon
                iconHoverTexture = AssetLoaderHelper.LoadTexture("textures/wtwhtdfn/hover_disposal"), // Hovered panel icon
                glyphHexes = new HexIndex[] { new HexIndex(0, 0) },
                permissionCategory = PuzzlePermissions.None,

            };
            QApi.AddPartType(Instance, Resource.PocketDisposal, "pocketDisposal");
            mod.AddPartTypesRenderer(Resource.PocketDisposalRender, (Part part) => part.GetType() == Resource.PocketDisposal);
            QApi.AddRecipe(wtwhtdfn.Instance, new GlyphRecipe(), Resource.PocketDisposal.Id, Resource.PocketDisposal.Id);

            Resource.Proliferation = new()
            {
                name = Translations.Translate("Glyph of Proliferation"),
                description = Translations.Translate("The glyph of proliferation transmutes an atom of quicksilver into an atom of metal with the same metallicity as an existing atom."),
                iconTexture = Assets.textures.parts.icons.proliferation,
                iconHoverTexture = Assets.textures.parts.icons.proliferation_hover,
                cost = 40,
                isFullHexCover = true,
                glowTexture = Assets.textures.select.proliferation_glow,
                strokeTexture = Assets.textures.select.proliferation_stroke,
                glyphHexes = new HexIndex[]
            {
                new HexIndex(0, 0),
                new HexIndex(1, 0),
                new HexIndex(-1, 1),
                new HexIndex(0, 1),
                new HexIndex(1, 1),
                new HexIndex(1, -1)
            },
                permissionCategory = PuzzlePermissions.Proliferation,
                isUnique = true
            };
            mod.AddPartTypesRenderer(FlippedGlyph.ProliferationRender, (Part part) => part.GetType() == Resource.Proliferation);
            QApi.BindGlyphCycle(Resource.Proliferation, new PartCycleDelegate(PartCycleExecutionType.Normal, FlippedGlyph.ProliferationCode));


            Resource.VanBerlo = new PartType
            {
                name = Translations.Translate("Van Berlo's Wheel"),
                description = Translations.Translate("By using Van Berlo's wheel with the glyph of duplication, neutral salt can be turned into any of the four cardinal elements."),
                iconTexture = Assets.textures.parts.icons.van_berlo,
                iconHoverTexture = Assets.textures.parts.icons.van_berlo_hover,
                cost = 30,
                isUnique = true,
                layer = PartTypeLayer.Top,
                isProgrammable = true,
                attachedAtoms = new Dictionary<HexIndex, AtomType>
            {
                {
                    new HexIndex(-1, 0),
                    AtomTypes.salt
                },
                {
                    new HexIndex(1, 0),
                    AtomTypes.salt
                },
                {
                    new HexIndex(-1, 1),
                    AtomTypes.water
                },
                {
                    new HexIndex(0, 1),
                    AtomTypes.air
                },
                {
                    new HexIndex(0, -1),
                    AtomTypes.earth
                },
                {
                    new HexIndex(1, -1),
                    AtomTypes.fire
                }
            },
                canRotateInSimulation = true,
                permissionCategory = PuzzlePermissions.BaronWheel
            };
            Resource.Ravari = new PartType
            {
                name = Translations.Translate("Ravari's Wheel"),
                description = Translations.Translate("By using Ravari's wheel with the glyph of proliferation, quicksilver can be turned into any of the six metals."),
                iconTexture = Assets.textures.parts.icons.ravari,
                iconHoverTexture = Assets.textures.parts.icons.ravari_hover,
                cost = 30,
                isUnique = true,
                layer = PartTypeLayer.Top,
                isProgrammable = true,
                attachedAtoms = new Dictionary<HexIndex, AtomType>
            {
                {
                    new HexIndex(0, 1),
                    AtomTypes.gold
                },
                {
                    new HexIndex(1, 0),
                    AtomTypes.silver
                },
                {
                    new HexIndex(1, -1),
                    AtomTypes.copper
                },
                {
                    new HexIndex(0, -1),
                    AtomTypes.iron
                },
                {
                    new HexIndex(-1, 0),
                    AtomTypes.tin
                },
                {
                    new HexIndex(-1, 1),
                    AtomTypes.lead
                }
            },
                canRotateInSimulation = true,
                permissionCategory = PuzzlePermissions.RavariWheel
            };

            // QApi.AddRecipe(wtwhtdfn.Instance, new GlyphRecipe(), Resource.PocketDisposal.Id, Resource.PocketDisposal.Id);
            List<PartType> CitriusQOLGlyph= [Resource.PocketDisposal, Resource.GlyphOfDebugger, Resource.GlyphOfSurrender];
            LocString name = Translate("CitriusQOL");
            QApi.AddPartTypeSectionToPanel(CitriusQOLGlyph, name);
            
            QApi.AddCycleEvent(new CycleEvent(CycleEventExecutionType.Last, Resource.FastForwardTo));
            QApi.AddCycleEvent(new CycleEvent(CycleEventExecutionType.AfterInstructions, Resource.PocketDisposalCode));
            QApi.AddCycleEvent(new CycleEvent(CycleEventExecutionType.Last, Resource.GlyphOfDebuggingCode));

            Resource.AddRule();
        }



        public override void LoadCompatContent() { }
        public override void FinaliseContent() { }

        public override void PostLoad() { }
        public override void Unload() { }

        public override Type SettingsType => typeof(MQSettings);

        public class MQSettings
        {
            public static MQSettings Instance => wtwhtdfn.Instance.Settings as MQSettings;
            [SettingsLabelKey("wtwhtdfn.settings.enableOverlap")]
            public bool enableOverlap = false;

            [SettingsLabelKey("wtwhtdfn.settings.enableOutputCount")]
            public bool enableOutputCount = false;

            [SettingsLabelKey("wtwhtdfn.settings.disableUnique")]
            public bool disableUnique = false;

            [SettingsLabelKey("wtwhtdfn.settings.disableUniqueGlyph")]
            public bool disableUniqueGlyph = false;

            [SettingsLabelKey("wtwhtdfn.settings.enableFlippedGlyph")]
            public bool enableFlippedGlyph = false;

            [SettingsLabelKey("wtwhtdfn.settings.pauseGlyphOnce")]
            public bool pauseGlyphOnce = false;

            [SettingsLabelKey("wtwhtdfn.settings.keybinds.disjointSplit")]

            public Keybinding disjointSplit = new ("\\");

            [SettingsLabelKey("wtwhtdfn.settings.keybinds.regularSplit")]
            public Keybinding regularSplit = new("/");

            [SettingsLabelKey("wtwhtdfn.settings.keybinds.reverseTrack")]
            public Keybinding mirrorTrack = new(";");

            [SettingsLabelKey("wtwhtdfn.settings.keybinds.mergeTrack")]
            public Keybinding mergeTrack = new("'");

            [SettingsLabelKey("wtwhtdfn.settings.keybinds.mirrorHorizontal")]
            public Keybinding mirrorHorizontal = new("e");

            [SettingsLabelKey("wtwhtdfn.settings.keybinds.mirrorVertical")]
            public Keybinding mirrorVertical = new("q");

            [SettingsLabelKey("wtwhtdfn.settings.keybinds.showInstruction")]
            public Keybinding showInstruction = new("i");

        }



    }
}
