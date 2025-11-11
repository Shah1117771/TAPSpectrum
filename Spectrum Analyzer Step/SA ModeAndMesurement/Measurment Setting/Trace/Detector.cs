
using OpenTap;
using System.ComponentModel;

using OpenTap.Plugins.XSA.SpectrumAnalyzerStep.SaModeAndMeasurement;

namespace OpenTap.Plugins.XSA.SpectrumAnalyzerStep.Trace
{

    [AllowAsChildIn(typeof(OpenTap.Plugins.XSA.SpectrumAnalyzerStep.Trace.TraceControlStep))]
    [Display("SA – Detector Settings",
    Groups: new[] { "Spectrum Analyzer Control", "Trace" },
    Description: "Select detector type for the active measurement.")]
    public class SaDetectorSettings : TestStep, ISaChild
    {
        [Browsable(false)] public XSA Analyzer { get; set; }
        [Browsable(false)] public XSA.AnalyzerMode Mode { get; set; }
        [Browsable(false)] public XSA.SaMeasurement Selected { get; set; }

        [Display("Detector", Group: "Detector", Order: 10)]
        public XSA.DetectorSimpleMode Detector { get; set; } = XSA.DetectorSimpleMode.POSitive;

        public void SetShared(XSA analyzer, XSA.AnalyzerMode mode, XSA.SaMeasurement selected)
        {
            Analyzer = analyzer;
            Mode = mode;
            Selected = selected;
        }

        public override void Run()
        {
            if (Analyzer == null)
                throw new System.Exception("Use this under 'SA – Screen / Mode / Measurement'.");

            if (Mode == XSA.AnalyzerMode.SpectrumAnalyzer)
                Analyzer.SetDetector(Detector);

            UpgradeVerdict(Verdict.Pass);
        }
    }
}
