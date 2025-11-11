using OpenTap;
using OpenTap.Plugins.XSA.SpectrumAnalyzerStep.Display;
using OpenTap.Plugins.XSA.SpectrumAnalyzerStep.SaModeAndMeasurement;
using OpenTap.Plugins.XSA.SpectrumAnalyzerStep.Trace;
using System.ComponentModel;
using System.Linq;

namespace OpenTap.Plugins.XSA
{

    [AllowChildrenOfType(typeof(ScreenManager))]
    [AllowChildrenOfType(typeof(TraceControlStep))]
    [AllowAsChildIn(typeof(OpenTap.Plugins.XSA.SpectrumAnalyzerStep.SaModeAndMeasurement.SaScreenModeMeas))]

    [Display("SA – ACP Settings",
        Groups: new[] { "Spectrum Analyzer Control", "SA – Mode / Measurement" },
        Description: "Channel BW, spacing, offset for SA ACP.")]
    public class SaAcpSettings : TestStep, ISaChild
    {
        [Browsable(false)] public XSA Analyzer { get; set; }
        [Browsable(false)] public XSA.AnalyzerMode Mode { get; set; }
        [Browsable(false)] public XSA.SaMeasurement Selected { get; set; }

        [Display("Channel BW (Hz)",Group:" ACP Setting" , Order: 10)]
        [Unit("Hz", UseEngineeringPrefix: true)]
        public string
            AcpChanBw { get; set; } = "1E6";

        [Display("Channel Spacing (Hz)", Order:12)]
        [Unit("Hz", UseEngineeringPrefix: true)]
        public string AcpSpacing { get; set; } = "1.2E6";

        [Display("Freq Offset (Hz)", Order: 14)]
        [Unit("Hz", UseEngineeringPrefix: true)]
        public string AcpOffset { get; set; } = "0";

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
        [Display("➕ Trace ", Group:  "Trace", Order: 1000)]
        [Layout(LayoutMode.FullRow)]
        public void AddTrace()
        {
            // avoid duplicates if you want only one
            var existing = ChildTestSteps.OfType<TraceControlStep>().FirstOrDefault();
            if (existing != null)
            {
                Log.Info("A 'Trace' step already exists under this parent.");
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
                Selected == XSA.SaMeasurement.AdjacentChannelPower)
            {
                Analyzer.ApplyAcp(AcpChanBw, AcpSpacing, AcpOffset);
            }
            RunChildSteps();

            UpgradeVerdict(Verdict.Pass);
        }
    }
}
