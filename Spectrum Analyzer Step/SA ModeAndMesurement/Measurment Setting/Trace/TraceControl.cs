using OpenTap;
using System.ComponentModel;
using System.Linq;             

namespace OpenTap.Plugins.XSA.SpectrumAnalyzerStep.Trace

{

    [AllowAsChildIn(typeof(OpenTap.Plugins.XSA.SaSweptSaSettings))]
    [Display("Trace Control",
        Groups: new[] { "Spectrum Analyzer Control", "Trace" },
        Description: "Configure trace settings and add Marker/Detector child steps.")]
    public class TraceControlStep : TestStep
    {
        // ---- UI (no SCPI here) ----
        [Display("Trace # (1–6)", Group: "Trace", Order: 10)]
        public int TraceIndex { get; set; } = 1;

        [Display("Trace Type", Group: "Trace", Order: 11)]
        public XSA.TraceType Type { get; set; } = XSA.TraceType.WRITe;

        [Display("Update State", Group: "Trace", Order: 12)]
        public XSA.TriState UpdateState { get; set; } = XSA.TriState.NoChange;

        [Display("Display State", Group: "Trace", Order: 13)]
        public XSA.TriState DisplayState { get; set; } = XSA.TriState.NoChange;

       
        [Browsable(false)]
        public bool EnableButton { get; set; } = true;
        public XSA Analyzer { get; internal set; }

        [Browsable(true)]
        [EnabledIf(nameof(EnableButton), true, HideIfDisabled = true)]
        [Display("➕ Add Detector", Group: "Add Child", Order: 420)]
        [Layout(LayoutMode.FullRow)]
        public void AddDetectorChild()
        {
            var child = new SaDetectorSettings();
            var n = ChildTestSteps.Count(ts => ts is SaDetectorSettings);
            child.Name = n == 0 ? "Detector" : $"Detector_{(char)('A' + n)}";
            ChildTestSteps.Add(child);
        }

        public override void Run()
        {
            // Pure UI/config step — no SCPI here
            Log.Info("Trace Control:");
            Log.Info($"  TraceIndex={TraceIndex}, Type={Type}, Update={UpdateState}, Display={DisplayState}");
            int n = TraceIndex;
            if (n < 1) n = 1; if (n > 6) n = 6;

            // Send SCPI via driver
            Analyzer.SetTraceType(n, Type);
            Analyzer.SetTraceUpdate(n, UpdateState);
            Analyzer.SetTraceDisplay(n, DisplayState);


            // Run any added Marker/Detector children
            RunChildSteps();
            UpgradeVerdict(Verdict.Pass);
        }
    }
}

