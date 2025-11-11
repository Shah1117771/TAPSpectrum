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

    [Display("SA – Channel Power Settings",
        Groups: new[] { "Spectrum Analyzer Control", "SA – Mode / Measurement" },
        Description: "Channel BW, averages etc. for SA Channel Power.")]
    public class SaChannelPowerSettings : TestStep, ISaChild
    {
        [Browsable(false)] public XSA Analyzer { get; set; }
        [Browsable(false)] public XSA.AnalyzerMode Mode { get; set; }
        [Browsable(false)] public XSA.SaMeasurement Selected { get; set; }

    
        [Display("Freq Type", Group: " Channel Power Setting", Order: 5)]
        public XSA.Freq FreqType { get; set; } = XSA.Freq.CenterFreq;

        [EnabledIf(nameof(FreqType), XSA.Freq.CenterFreq, HideIfDisabled = true)]
        [Display("Center (Hz)", Order: 10)]
        [Unit("Hz", UseEngineeringPrefix: true)]
        public double CenterHz { get; set; } = 2e9;

        [EnabledIf(nameof(FreqType), XSA.Freq.Span, HideIfDisabled = true)]
        [Display("Span (Hz)",Order: 12)]
        [Unit("Hz", UseEngineeringPrefix: true)]
        public double SpanHz { get; set; } = 2e6;



        [Display("Integratio BW (Hz)", Order: 15)]
        [Unit("Hz", UseEngineeringPrefix: true)]
        public double integrationBw { get; set; } = 2e9;

        [Display("Average Count",  Order: 18)]

        public int ChpAvgCount { get; set; } = 10;

 
        [Display("Averaging",Order: 5)]
        public bool AvgEnabled { get; set; } = true;

        [EnabledIf(nameof(AvgEnabled), true, HideIfDisabled = true)]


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
        [Display("➕ Trace ", Group: "Trace", Order: 100)]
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
                Selected == XSA.SaMeasurement.ChannelPower)
            {
                // 1) Set frequency BEFORE applying Channel Power
                switch (FreqType)
                {
                    case XSA.Freq.CenterFreq:
                        // If you have both values, setting both is the most robust
                        Analyzer.SetCenterFrequency(CenterHz);
                        // (optional) Analyzer.SetSpan(SpanHz); // if you want to couple a default span
                        break;

                    case XSA.Freq.Span:
                        // Safer to set center+span together if you can
                        Analyzer.SetSpan(SpanHz);
                        break;
                }

                // 2) Now apply the CHP settings (won't override your span)
                Analyzer.ApplyChannelPower(integrationBw, AvgEnabled, ChpAvgCount);
            }
            RunChildSteps();

            UpgradeVerdict(Verdict.Pass);
        }


    }

}

