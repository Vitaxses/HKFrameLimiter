using Modding;
using System.Reflection;
using Satchel.BetterMenus;
using UnityEngine;

namespace FrameLimiter
{
    internal class FrameLimiter : Mod, ICustomMenuMod, IGlobalSettings<GlobalSettings>
    {
        internal static FrameLimiter Instance { get; private set; }

        public GlobalSettings GlobalSettings { get; private set; } = new();

        public bool ToggleButtonInsideMenu => false;
        private Menu MenuRef;

        public FrameLimiter() : base("FrameLimiter") { }

        public override string GetVersion()
        {
            return Assembly.GetExecutingAssembly().GetName().Version.ToString();
        }

        public override void Initialize()
        {
            Log("Initializing");

            Instance = this;
            Application.targetFrameRate = GlobalSettings.FramesPerSecond;
            ModHooks.BeforeSceneLoadHook += SceneLoadHook;

            Log("Initialized");
        }

        public void Unload()
        {
            Application.targetFrameRate = -1;
        }

        public void OnLoadGlobal(GlobalSettings globalSettings)
        {
            GlobalSettings = globalSettings;
            Application.targetFrameRate = GlobalSettings.FramesPerSecond;
        }

        public GlobalSettings OnSaveGlobal()
        {
            return GlobalSettings;
        }

        public MenuScreen GetMenuScreen(MenuScreen modListMenu, ModToggleDelegates? toggleDelegates)
        {
            MenuRef ??= new Menu(name: "FrameLimiter",
            elements: new Element[] {
                new MenuButton(
                    "Reset to default",
                    "Resets the fps to default (-1)",
                    submitAction: (b) => {
                        GlobalSettings.FramesPerSecond = -1;
                    }
                ),
                new CustomSlider("Frames Per Second",
                    storeValue: val => {
                        GlobalSettings.FramesPerSecond = (int) val;
                        Application.targetFrameRate = (int) val;
                    },
                    loadValue: () => GlobalSettings.FramesPerSecond,
                    minValue: -1,
                    maxValue: 380,
                    wholeNumbers: true
                )
            });

            return MenuRef.GetMenuScreen(modListMenu);
        }

        public string SceneLoadHook(string sceneName)
        {
            Application.targetFrameRate = GlobalSettings.FramesPerSecond;
            return sceneName;
        }
    }
}
