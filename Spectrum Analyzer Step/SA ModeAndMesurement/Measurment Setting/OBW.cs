using OpenTap;
using OpenTap.Plugins.XSA.SpectrumAnalyzerStep.Display;
using OpenTap.Plugins.XSA.SpectrumAnalyzerStep.SaModeAndMeasurement;
using OpenTap.Plugins.XSA.SpectrumAnalyzerStep.Trace;
using System.ComponentModel;
using System.Linq;

namespace OpenTap.Plugins.XSA
{
    [AllowChildrenOfType(typeof(TraceControlStep))]
    [AllowAsChildIn(typeof(OpenTap.Plugins.XSA.SpectrumAnalyzerStep.SaModeAndMeasurement.SaScreenModeMeas))]

    [Display("SA– OBW Settings",
        Groups: new[] { "Spectrum Analyzer Control", "SA – Mode / Measurement" },
        Description: "Percent power and optional RBW for SA OBW.")]
    public class SaObwSettings : TestStep, ISaChild
    {
        [Browsable(false)] public XSA Analyzer { get; set; }
        [Browsable(false)] public XSA.AnalyzerMode Mode { get; set; }
        [Browsable(false)] public XSA.SaMeasurement Selected { get; set; }

        [Display("Percent Power (%)",Group:"OBW Setting"  , Order: 10)]
        [Unit("%", UseEngineeringPrefix: true)]
        public double ObwPercent { get; set; } = 99.0;

        [Display("OBW RBW (Hz) [optional]", Order: 20)]
        [Unit("Hz", UseEngineeringPrefix: true)]
        public string ObwRbwOpt { get; set; } = "";

        public void SetShared(XSA analyzer, XSA.AnalyzerMode mode, XSA.SaMeasurement selected)
        {
            Analyzer = analyzer;
            Mode = mode;
            Selected = selected;
        }
        [Browsable(false)]
        public bool EnableManageButton { get; set; } = true;

        [Browsable(true)]
        [EnabledIf(nameof(EnableManageButton), true, HideIfDisabled = true)]
        [Display("➕ Trace ", Group: "Trace",Order:200)]
        [Layout(LayoutMode.FullRow)]
        public void AddTrace()
        {
            // avoid duplicates if you want only one
            var existing = ChildTestSteps.OfType<TraceControlStep>().FirstOrDefault();
            if (existing != null)
            {
                Log.Info("A 'Screen Manager' step already exists under this parent.");
                return;
            }

            var child = new TraceControlStep
            {
                Analyzer = this.Analyzer // pre-wire the same instrument
            };

            child.Name = "Trace";
            ChildTestSteps.Add(child);
        }
       
        public override void Run()
        {
            if (Analyzer == null)
                throw new System.Exception("Use this under 'SA – Screen / Mode / Measurement'.");

            if (Mode == XSA.AnalyzerMode.SpectrumAnalyzer &&
                Selected == XSA.SaMeasurement.OccupiedBW)
            {
                Analyzer.ApplyObw(ObwPercent, ObwRbwOpt);
            }
            RunChildSteps();


            UpgradeVerdict(Verdict.Pass);
        }
    }
}
