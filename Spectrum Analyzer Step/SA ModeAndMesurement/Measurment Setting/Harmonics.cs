using OpenTap;
using OpenTap.Plugins.XSA.SpectrumAnalyzerStep.Display;
using OpenTap.Plugins.XSA.SpectrumAnalyzerStep.SaModeAndMeasurement;
using OpenTap.Plugins.XSA.SpectrumAnalyzerStep.Trace;
using System;
using System.ComponentModel;
using System.Linq;

namespace OpenTap.Plugins.XSA
{

    [AllowChildrenOfType(typeof(TraceControlStep))]
    [AllowAsChildIn(typeof(OpenTap.Plugins.XSA.SpectrumAnalyzerStep.SaModeAndMeasurement.SaScreenModeMeas))]

    [Display("SA – Harmonics Settings",
        Groups: new[] { "Spectrum Analyzer Control", "SA – Mode / Measurement" },
        Description: "Fundamental frequency and maximum harmonic order for the Harmonics measurement.")]
    public class SaHarmonicsSetting : TestStep, ISaChild
    {
        // Shared context from parent (injected via ISaChild)
        [Browsable(false)] public XSA Analyzer { get; set; }
        [Browsable(false)] public XSA.AnalyzerMode Mode { get; set; }
        [Browsable(false)] public XSA.SaMeasurement Selected { get; set; }

        // ---- User parameters (read by driver ApplyHarmonics) ----
        [Display("Fundamental (Hz)",Group:"Harmonics Setting", Order: 10)]
        [Unit("Hz", UseEngineeringPrefix: true)]
        public double fundamentalHz { get; set; } 
      


        [Display("Max Order", Order: 12)]
        public int maxOrder { get; set; } = 10;

        // Parent injects analyzer, mode, and selected measurement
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
        [Display("➕ Trace ", Group: " Trace" , Order: 100)]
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
                throw new Exception("Use this under 'SA – Screen / Mode / Measurement'.");

            // only run if parent actually selected Harmonics
            if (Mode == XSA.AnalyzerMode.SpectrumAnalyzer &&
                Selected == XSA.SaMeasurement.Harmonics)
            {
                // delegate to driver (no raw SCPI here)
                Analyzer.ApplyHarmonics(fundamentalHz, maxOrder);
            }
            RunChildSteps();

            UpgradeVerdict(Verdict.Pass);
        }
    }
}
