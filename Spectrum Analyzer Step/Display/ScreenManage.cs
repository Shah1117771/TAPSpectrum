using OpenTap;
using System;
using System.ComponentModel;
using System.Linq;
using OpenTap.Plugins.XSA.SpectrumAnalyzerStep.SaModeAndMeasurement;

namespace OpenTap.Plugins.XSA.SpectrumAnalyzerStep.Display
{


 

    [AllowChildrenOfType(typeof(ViewSelect))]
    [Display("Manage Screen",
     Groups: new[] { "Spectrum Analyzer Control", "Display" },
        Description: "Manage analyzer screens: list, show active, activate, rename, or delete.")]

    public class ScreenManager : TestStep
    {
        // -------------------- Connection --------------------

        public XSA Analyzer { get; set; }

        // -------------------- Action & UI -------------------
        private XSA.ScreenAction _action = XSA.ScreenAction.ListAllScreens;

        [Display("Action", Group: "Screen", Order: 1)]
        public XSA.ScreenAction Action
        {
            get => _action;
            set
            {
                _action = value;
                OnPropertyChanged(nameof(Action));
                OnPropertyChanged(nameof(ActionDescription));
            }
        }

        [Display("Description", Group: "Screen", Order: 2)]
        [ReadOnly(true)]
        public string ActionDescription => GetDescription(Action);

        // only for ActivateByName
        [EnabledIf(nameof(Action), XSA.ScreenAction.ActivateByName, HideIfDisabled = true)]
        [Display("Screen Name (Activate)", Group: "Screen", Order: 10)]
        public string ScreenNameToActivate { get; set; } = "";

        // only for Create or RenameActive
        [EnabledIf(nameof(Action), XSA.ScreenAction.RenameActive, HideIfDisabled = true)]
        [Display("New Screen Name", Group: "Screen", Order: 11)]
        public string NewScreenName { get; set; } = "Spectrum Analyzer 2";

        // outputs
        [Output] public int ScreenCount { get; private set; }
        [Output] public string ActiveScreen { get; private set; }

        [Browsable(false)]
        public bool EnableButton { get; set; } = true;

        [Browsable(true)]
        [EnabledIf(nameof(EnableButton), true, HideIfDisabled = true)]
        [Display("➕ Add View Select", Group: "Screen Setup", Order: 16)]
        [Layout(LayoutMode.FullRow)]
        public void AddViewSelect()
        {
            if (Analyzer == null) { Log.Warning("Select Analyzer first."); return; }

            var child = new ViewSelect { Analyzer = Analyzer };
            var n = ChildTestSteps.Count(ts => ts is ViewSelect);
            child.Name = n == 0 ? "View" : $"View_{(char)('A' + n)}";
            ChildTestSteps.Add(child);
        }

        public override void Run()
        {
            if (Analyzer == null)
                throw new Exception("Select VISA Resource.");

            // call instrument (all SCPI is in XSA, not here)
            Analyzer.DoScreenAction(Action, ScreenNameToActivate, NewScreenName);

            // refresh outputs
            var all = Analyzer.ListScreens();
            ScreenCount = all.Length;
            ActiveScreen = Analyzer.GetActiveScreen();




            RunChildSteps();

            UpgradeVerdict(Verdict.Pass);
        }

        private static string GetDescription(XSA.ScreenAction action)
        {
            switch (action)
            {
                case XSA.ScreenAction.ListAllScreens:
                    return "List all screens";
                case XSA.ScreenAction.ShowActiveScreen:
                    return "Show the current active screen ";
                case XSA.ScreenAction.Create:
                    return "Create a new screen ";
                case XSA.ScreenAction.ActivateByName:
                    return "Activate a screen by name ";
                case XSA.ScreenAction.DeleteActive:
                    return "Delete the active screen ";
                case XSA.ScreenAction.RenameActive:
                    return "Rename the active screen ";
                case XSA.ScreenAction.DeleteAllScreen:
                    return "Delete all screens ";
                default:
                    return "";
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string name)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
