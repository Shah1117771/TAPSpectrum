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

    [Display("SA – CCDF Settings",
        Groups: new[] { "Spectrum Analyzer Control", "SA – Mode / Measurement" })]
    public class SaCCDFSetting : TestStep , ISaChild
    {
   
        [Browsable(false)] public XSA Analyzer { get; set; }
        [Browsable(false)] public XSA.AnalyzerMode Mode { get; set; }
        [Browsable(false)] public XSA.SaMeasurement Selected { get; set; }


        [Display("Sample Count", Group: "CCDF", Order: 10, Description: "E.g., 1000 samples.")]
        [Unit("pts",  UseEngineeringPrefix: true)]
        public int CcdfSampleCount { get; set; } = 1000;


        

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
        [Display("➕ Trace ", Group: "Trace", Order: 15)]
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

            // only run if parent actually selected Swept SA
            if (Mode == XSA.AnalyzerMode.SpectrumAnalyzer &&
                Selected == XSA.SaMeasurement.CCDF)

            {
            Analyzer.ApplyCcdf(CcdfSampleCount);
            }
            RunChildSteps();

            UpgradeVerdict(Verdict.Pass);
        }
    }
}
