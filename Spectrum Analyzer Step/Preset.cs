using OpenTap.Plugins.XSA;
using OpenTap;
using System;
using System.ComponentModel;

namespace OpenTap.Plugins.XSA
{
    [Display("Preset", Groups: new[] { "Spectrum Analyzer Control" },
        Description: "Instrument and application preset / power / system state actions.")]
    public class PresetStep : TestStep
    {

        public XSA Analyzer { get; set; }

        private XSA.PresetAction _action = XSA.PresetAction.AppDefault;

        [Display("Action", Group: "Reset Options")]
        public XSA.PresetAction Action
        {
            get => _action;
            set
            {
                _action = value;
                OnPropertyChanged(nameof(Action));
                OnPropertyChanged(nameof(ActionDescription));
            }
        }

        
        [Display("Description", Group: "Reset Options")]
        [Browsable(true)]
        [ReadOnly(true)]
        public string ActionDescription => GetDescriptionForAction(Action);

        private string GetDescriptionForAction(XSA.PresetAction action)
        {
            switch (action)
            {
                case XSA.PresetAction.ModePreset:
                    return "Mode Preset  — Resets mode to known state.";
                case XSA.PresetAction.AppDefault:
                    return "Restore Mode Defaults  — Reset mode to factory defaults.";
                case XSA.PresetAction.ScreenDefault:
                    return "Screen Default  — Reset all screens to default.";
                case XSA.PresetAction.FullModePreset:
                    return "Full Mode Preset  — Complete mode reset.";
                case XSA.PresetAction.RestoreDefaultAllMode:
                    return "Restore All Mode Defaults  — Reset all mode variables.";
                case XSA.PresetAction.MeasurementPreset:
                    return "Measurement Preset — Reset measurement settings.";
                case XSA.PresetAction.PowerUp:
                    return "Restart Instrument  — Reboot instrument.";
                case XSA.PresetAction.RestartApp:
                    return "Restart App  — Restart analyzer app.";
                case XSA.PresetAction.ShutdownNormal:
                    return "Shutdown Normal  — Graceful shutdown.";
                case XSA.PresetAction.ShutdownForce:
                    return "Shutdown Force  — Force shutdown.";
                case XSA.PresetAction.Logoff:
                    return "System Logoff  — Log off Windows user.";
                default:
                    return "";
            }
        }

        public override void Run()
        {
            if (Analyzer == null)
            {
                Log.Error("No XSA instrument selected.");
                UpgradeVerdict(Verdict.Error);
                return;
            }

            Analyzer.DoPreset(Action); // call method in XSA.cs
            UpgradeVerdict(Verdict.Pass);
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string name)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
